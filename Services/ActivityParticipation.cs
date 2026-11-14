using System.Text.Json;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.Services;

public sealed class ActivityParticipation(SampleCatalog catalog, IJoinedActivityStore store, Func<Task>? remindersChanged = null, Func<DateTime>? localNow = null)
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
        if (catalog.FindActivity(id) is not { IsSample: true })
            return "This activity is no longer available. Go back and choose another one.";

        await gate.WaitAsync();
        try
        {
            var loadError = await LoadCoreAsync();
            if (loadError is not null)
                return loadError;
            if (joinedIds.Contains(id) == joined)
                return null;
            // Check under the same gate as the write; leaving remains possible after cancellation/full capacity.
            if (catalog.FindActivity(id) is not { IsSample: true } activity)
                return "This activity is no longer available. Go back and choose another one.";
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
            if (remindersChanged is not null)
            {
                try { await remindersChanged(); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Reminder update failed: {ex.GetType().Name}"); }
            }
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
            // Keep IDs absent from this catalog so they survive subsequent saves.
            joinedIds = new HashSet<string>(await store.ReadAsync(), StringComparer.Ordinal);
            IsLoaded = true;
            ApplyToCatalog();
            return null;
        }
        catch (Exception ex) when (IsStorageError(ex))
        {
            // A failed read must not be treated as an empty list and overwrite saved choices.
            return "Your saved activities couldn't be loaded. Try again. Your saved file has not been changed.";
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
