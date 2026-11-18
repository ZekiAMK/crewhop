using System.Text.Json;
using CrewHop.Models;

namespace CrewHop.Services;

public sealed class CreatedActivities(SampleCatalog catalog, ICreatedActivityStore store,
    Func<Task>? remindersChanged = null, Func<Task>? initializeProfile = null, Func<string, Task>? userChanged = null)
{
    // Each save appends to the full snapshot, so it must wait for any earlier write.
    private readonly SemaphoreSlim gate = new(1, 1);
    private IReadOnlyList<CreatedActivity> records = [];
    public bool IsLoaded { get; private set; }
    public IReadOnlyList<Place> KnownPlaces => catalog.Places;
    public IReadOnlyList<Promotion> KnownPromotions => catalog.Promotions;

    public async Task<CreatedActivity?> FindAsync(string id)
    {
        await gate.WaitAsync();
        try
        {
            if (await LoadCoreAsync() is not null) return null;
            return records.FirstOrDefault(a => a.Id == id);
        }
        finally { gate.Release(); }
    }

    // Editing details must not undo a cancellation saved while an older form was open.
    public Task<string?> UpdateAsync(CreatedActivity activity) =>
        ChangeAsync(activity.Id, current => activity with { IsCancelled = current.IsCancelled }, enableReminders: true);
    public Task<string?> DeleteAsync(string id) => ChangeAsync(id, _ => null);
    public Task<string?> SetCancelledAsync(string id, bool cancelled) =>
        ChangeAsync(id, current => current with { IsCancelled = cancelled }, enableReminders: !cancelled);

    private async Task<string?> ChangeAsync(string id, Func<CreatedActivity, CreatedActivity?> change, bool enableReminders = false)
    {
        await gate.WaitAsync();
        try
        {
            var error = await LoadCoreAsync();
            if (error is not null) return error;
            var current = records.FirstOrDefault(a => a.Id == id);
            if (current is null) return "This activity is no longer available. Only your own saved activities can be changed.";
            var replacement = change(current);
            if (replacement is not null && (!replacement.IsValid || replacement.Id != current.Id))
                return "Check the activity details and capacity, then try again.";
            var next = replacement is null ? records.Where(a => a.Id != id).ToArray()
                : records.Select(a => a.Id == id ? replacement : a).ToArray();
            try { await store.WriteAsync(next); }
            catch (Exception ex) when (IsStorageError(ex))
            {
                return "Your change couldn't be saved. Your previous activity is unchanged. Try again.";
            }
            records = next;
            catalog.SetCreatedActivities(records);
            await UpdateRemindersAsync(enableReminders ? id : null);
            return null;
        }
        finally { gate.Release(); }
    }

    public async Task<string?> LoadAsync()
    {
        await gate.WaitAsync();
        try { return await LoadCoreAsync(); }
        finally { gate.Release(); }
    }

    public async Task<string?> SaveAsync(CreatedActivity activity)
    {
        if (!activity.IsValid) return "Check the name, date, time and location, then try again.";
        await gate.WaitAsync();
        try
        {
            var error = await LoadCoreAsync();
            if (error is not null) return error;
            // A stable draft ID makes retrying the same save idempotent.
            if (records.Any(a => a.Id == activity.Id)) return null;
            var next = records.Append(activity).ToArray();
            try { await store.WriteAsync(next); }
            catch (Exception ex) when (IsStorageError(ex))
            {
                return "Your activity couldn't be saved. Your entries are still here. Try again.";
            }
            // Search and My activities only see a new plan after it is saved.
            records = next;
            catalog.SetCreatedActivities(records);
            await UpdateRemindersAsync(activity.Id);
            return null;
        }
        finally { gate.Release(); }
    }

    private async Task<string?> LoadCoreAsync()
    {
        if (IsLoaded) return null;
        try
        {
            if (initializeProfile is not null) await initializeProfile();
            records = await store.ReadAsync();
            catalog.SetCreatedActivities(records);
            IsLoaded = true;
            return null;
        }
        catch (Exception ex) when (IsStorageError(ex))
        {
            return "Your created activities couldn't be loaded. Your previous activities are preserved. Try again.";
        }
    }

    private async Task UpdateRemindersAsync(string? changedId)
    {
        // The activity is already durable. Reminder failure must not turn a successful save into a retry.
        try
        {
            if (changedId is not null && userChanged is not null) await userChanged(changedId);
            if (remindersChanged is not null) await remindersChanged();
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Reminder update failed: {ex.GetType().Name}"); }
    }

    private static bool IsStorageError(Exception ex) =>
        ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or NotSupportedException;
}
