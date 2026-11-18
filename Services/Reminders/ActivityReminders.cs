using System.Text.Json;
using System.Text.Json.Serialization;

namespace CrewHop.Services.Reminders;

public static class ActivityReminders
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static string? directory;
    private static IReminderPlatform? platform;
    private static Func<Task>? preparePendingChanges;
    private static readonly object InitializationLock = new();
    public static string? LastError { get; private set; }
    public static event EventHandler? Changed;
    public static Task<bool> IsPermissionGrantedAsync() => Task.FromResult(platform?.CanNotify == true);
    private static string? Status(string? error)
    {
        LastError = error;
        Changed?.Invoke(null, EventArgs.Empty);
        return error;
    }
    public static void ReportUpdateFailure() => Status(Failure);
    public static void Initialize(string dataDirectory, IReminderPlatform adapter, Func<Task>? prepareChanges = null)
    {
        lock (InitializationLock)
        {
            directory ??= dataDirectory;
            platform ??= adapter;
            preparePendingChanges ??= prepareChanges;
        }
    }

    public static async Task<ReminderChoice> GetChoiceAsync()
    {
        await Gate.WaitAsync();
        try { return directory is null ? ReminderChoice.None : (await ReadAsync()).Choice; }
        catch (Exception ex) when (IsExpected(ex)) { LastError = Failure; return ReminderChoice.None; }
        finally { Gate.Release(); }
    }

    public static async Task<string?> SetChoiceAsync(ReminderChoice choice)
    {
        if (platform is null || directory is null) return Status("Reminders are unavailable on this device.");
        if (!Enum.IsDefined(choice)) return Status("Choose a reminder option.");
        // Permission is requested only in response to an explicit choice to enable reminders.
        try
        {
            if (choice != ReminderChoice.None && !await platform.RequestPermissionAsync())
                return Status("Notifications are disabled. You can enable them in Android settings; your activities are still saved.");
        }
        catch (Exception ex) when (IsExpected(ex)) { return Status("Notification permission couldn't be requested. Your activities are still saved."); }
        await Gate.WaitAsync();
        try
        {
            var state = await ReadAsync();
            await WriteAsync(state with { Choice = choice });
            return Status(await ReconcileCoreAsync());
        }
        catch (Exception ex) when (IsExpected(ex)) { return Status(Failure); }
        finally { Gate.Release(); }
    }

    public static async Task<string?> ReconcileAsync()
    {
        if (platform is null || directory is null) return null;
        await Gate.WaitAsync();
        try { return Status(await ReconcileCoreAsync()); }
        catch (Exception ex) when (IsExpected(ex)) { return Status(Failure); }
        finally { Gate.Release(); }
    }

    private static async Task<string?> ReconcileCoreAsync()
    {
        // Retry a failed eligibility write before scheduling, without re-running profile setup.
        if (preparePendingChanges is not null) await preparePendingChanges();
        var state = await ReadAsync();
        var activities = await ReadActivitiesAsync();
        var now = DateTimeOffset.Now;
        var choice = platform!.CanNotify ? state.Choice : ReminderChoice.None;
        var valid = ReminderPlanner.Plan(activities, choice, now, TimeZoneInfo.Local, [], includeElapsed: true);
        var next = valid.Where(r => r.Trigger > now && !state.Delivered.Contains(r.Key)).ToArray();
        // Android can deliver an inexact alarm after its trigger. Keep an existing due alarm alive,
        // but never create a fresh alarm for a trigger that has already passed.
        var pending = next.Select(r => r.Key).Concat(state.Scheduled.Where(key =>
            !state.Delivered.Contains(key) && valid.Any(r => r.Key == key))).Distinct().ToArray();
        var displayed = state.Displayed.Where(key => valid.Any(r => r.Key == key)).ToArray();
        // Journal every possible OS alarm before changing it, so a failed operation remains cancellable.
        await WriteAsync(state with { Scheduled = state.Scheduled.Concat(next.Select(r => r.Key)).Distinct().ToArray() });
        foreach (var key in state.Scheduled.Except(pending).Concat(state.Displayed.Except(displayed)).Distinct()) platform.Cancel(key);
        foreach (var reminder in next) platform.Schedule(reminder);
        await WriteAsync(state with { Scheduled = pending, Displayed = displayed });
        return null;
    }

    public static async Task DeliverAsync(string key)
    {
        if (platform is null || directory is null) return;
        await Gate.WaitAsync();
        try
        {
            var state = await ReadAsync();
            if (!platform.CanNotify || !state.Scheduled.Contains(key)) return;
            var now = DateTimeOffset.Now;
            var reminder = ReminderPlanner.Plan(await ReadActivitiesAsync(), state.Choice, now,
                TimeZoneInfo.Local, state.Delivered, includeElapsed: true).FirstOrDefault(r => r.Key == key && r.Trigger <= now);
            if (reminder is null) return;
            // Persist first: a process death can lose one notification, but cannot deliver the same occurrence twice.
            await WriteAsync(state with { Delivered = state.Delivered.Append(key).ToArray(), Displayed = state.Displayed.Append(key).Distinct().ToArray(), Scheduled = state.Scheduled.Where(k => k != key).ToArray() });
            platform.Show(reminder);
        }
        catch (Exception ex) when (IsExpected(ex)) { System.Diagnostics.Debug.WriteLine($"Reminder delivery skipped: {ex.GetType().Name}"); }
        finally { Gate.Release(); }
    }

    private static async Task<IReadOnlyList<Models.Activity>> ReadActivitiesAsync()
    {
        var created = await new FileCreatedActivityStore(directory!).ReadAsync();
        var joined = await new FileJoinedActivityStore(directory!).ReadAsync();
        // Read the setup journal after the activity snapshots: setup writes this journal first,
        // so a concurrent first launch cannot publish seeded records without their suppression.
        var profileSeed = await new FileProfileSeedStore(directory!).ReadAsync();
        var catalog = new SampleCatalog();
        profileSeed?.ApplyToCatalog(catalog);
        catalog.SetCreatedActivities(created);
        foreach (var activity in catalog.SampleActivities) activity.SetParticipation(joined.Contains(activity.Id));
        return catalog.Activities.Where(a => profileSeed is null ||
            !profileSeed.SuppressedReminderIds.Contains(a.Id, StringComparer.Ordinal)).ToArray();
    }

    private static string PathName => Path.Combine(directory!, "activity-reminders.json");
    private static async Task<ReminderState> ReadAsync()
    {
        string json;
        try { json = await File.ReadAllTextAsync(PathName); }
        catch (FileNotFoundException) { return new(); }
        catch (DirectoryNotFoundException) { return new(); }
        var state = JsonSerializer.Deserialize(json, ReminderJsonContext.Default.ReminderState);
        if (state is null || state.Version != 1 || !Enum.IsDefined(state.Choice) || state.Delivered is null || state.Scheduled is null || state.Displayed is null)
            throw new InvalidDataException("Invalid reminder preferences.");
        if (state.Scheduled.Concat(state.Delivered).Concat(state.Displayed).Any(string.IsNullOrWhiteSpace))
            throw new InvalidDataException("Invalid reminder journal key.");
        return state;
    }
    private static async Task WriteAsync(ReminderState state)
    {
        Directory.CreateDirectory(directory!);
        var temporary = PathName + ".tmp";
        await using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await stream.WriteAsync(JsonSerializer.SerializeToUtf8Bytes(state, ReminderJsonContext.Default.ReminderState));
            stream.Flush(true);
        }
        File.Move(temporary, PathName, true);
    }
    private const string Failure = "Your activity is saved, but reminders couldn't be updated. Open My Activities to retry.";
    private static bool IsExpected(Exception ex) => ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or NotSupportedException or InvalidOperationException or System.Security.SecurityException
        || ex.GetType().Namespace?.StartsWith("Java.", StringComparison.Ordinal) == true;
}

internal sealed record ReminderState
{
    public int Version { get; init; } = 1;
    public ReminderChoice Choice { get; init; } = ReminderChoice.None;
    public string[] Scheduled { get; init; } = [];
    public string[] Delivered { get; init; } = [];
    public string[] Displayed { get; init; } = [];
}
[JsonSerializable(typeof(ReminderState))]
internal partial class ReminderJsonContext : JsonSerializerContext { }
