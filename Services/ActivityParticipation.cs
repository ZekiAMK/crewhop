using System.Text.Json;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.Services;

public sealed class ActivityParticipation(SampleCatalog catalog, IJoinedActivityStore store,
    Func<Task>? remindersChanged = null, Func<DateTime>? localNow = null,
    Func<Task>? initializeProfile = null, Func<string, Task>? userChanged = null)
{
    // Serialize the read, write and catalog update so simultaneous taps cannot lose a choice.
    private readonly SemaphoreSlim gate = new(1, 1);
    private HashSet<string> joinedIds = new(StringComparer.Ordinal);

    public bool IsLoaded { get; private set; }
    public IReadOnlyList<Activity> JoinedActivities => catalog.Activities.Where(a => a.IsJoined).ToList();

    public async Task<string?> LoadAsync()
    {
        await gate.WaitAsync();
        try { return await LoadCoreAsync(); }
        finally { gate.Release(); }
    }

    public async Task<string?> SetJoinedAsync(string id, bool joined)
    {
        await gate.WaitAsync();
        try
        {
            var loadError = await LoadCoreAsync();
            if (loadError is not null)
                return loadError;
            // Check under the same gate as the write; leaving remains possible after cancellation/full capacity.
            if (catalog.FindActivity(id) is not { IsSample: true } activity)
                return "This activity is no longer available. Go back and choose another one.";
            if (joinedIds.Contains(id) == joined)
                return null;
            var now = localNow?.Invoke() ?? DateTime.Now;
            if (joined && !activity.CanJoinAt(now))
                return activity.IsCancelled ? "This activity has been cancelled."
                    : activity.StartsAt <= now ? "This activity is in the past. You can create a similar plan with a new date."
                    : "This activity has reached its capacity.";

            var next = new HashSet<string>(joinedIds, StringComparer.Ordinal);
            if (joined) next.Add(id);
            else next.Remove(id);
            try { await store.WriteAsync(next); }
            catch (Exception ex) when (IsStorageError(ex))
            {
                return "Your change couldn't be saved. Your previous choices are unchanged. Try again.";
            }

            // Publish the choice to other screens only after the file replacement succeeds.
            joinedIds = next;
            ApplyToCatalog();
            // Participation is already saved; reminder failures are reported separately by the reminder service.
            try
            {
                if (joined && userChanged is not null) await userChanged(id);
                if (remindersChanged is not null) await remindersChanged();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Reminder update failed: {ex.GetType().Name}"); }
            return null;
        }
        finally { gate.Release(); }
    }

    private async Task<string?> LoadCoreAsync()
    {
        if (IsLoaded)
            return null;
        try
        {
            if (initializeProfile is not null) await initializeProfile();
            // Keep IDs absent from this catalog so they survive subsequent saves.
            joinedIds = new HashSet<string>(await store.ReadAsync(), StringComparer.Ordinal);
            IsLoaded = true;
            ApplyToCatalog();
            return null;
        }
        catch (Exception ex) when (IsStorageError(ex))
        {
            // A failed read must not be treated as an empty list and overwrite saved choices.
            return "Your saved activities couldn't be loaded. Your previous choices are preserved. Try again.";
        }
    }

    private void ApplyToCatalog()
    {
        foreach (var activity in catalog.Activities)
            activity.SetParticipation(joinedIds.Contains(activity.Id));
    }

    private static bool IsStorageError(Exception ex) =>
        ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or NotSupportedException;
}
