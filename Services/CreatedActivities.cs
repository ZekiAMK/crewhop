using System.Text.Json;
using CrewHop.Models;

namespace CrewHop.Services;

public sealed class CreatedActivities(SampleCatalog catalog, ICreatedActivityStore store)
{
    // Each save appends to the full snapshot, so it must wait for any earlier write.
    private readonly SemaphoreSlim gate = new(1, 1);
    private IReadOnlyList<CreatedActivity> records = [];
    public bool IsLoaded { get; private set; }
    public IReadOnlyList<Place> KnownPlaces => catalog.Places;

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
            return null;
        }
        finally { gate.Release(); }
    }

    private async Task<string?> LoadCoreAsync()
    {
        if (IsLoaded) return null;
        try
        {
            records = await store.ReadAsync();
            catalog.SetCreatedActivities(records);
            IsLoaded = true;
            return null;
        }
        catch (Exception ex) when (IsStorageError(ex))
        {
            return "Your created activities couldn't be loaded. Try again. Your saved file has not been changed.";
        }
    }

    private static bool IsStorageError(Exception ex) =>
        ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or NotSupportedException;
}
