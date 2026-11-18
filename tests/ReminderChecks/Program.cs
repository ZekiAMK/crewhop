using CrewHop.Models;
using CrewHop.Services;
using CrewHop.Services.Reminders;
using Activity = CrewHop.Models.Activity;

var checks = 0;
void Check(bool condition, string message) { if (!condition) throw new Exception(message); checks++; }
var now = new DateTimeOffset(2026, 11, 14, 12, 0, 0, TimeSpan.Zero);
Activity Plan(DateTime date, bool cancelled = false) => new() { Id = "test", Name = "Bowling", IsCreatedByYou = true, StartsAt = date, IsCancelled = cancelled };
var activity = Plan(new DateTime(2026, 11, 16, 12, 0, 0));
var planned = ReminderPlanner.Plan([activity, activity], ReminderChoice.Both, now, TimeZoneInfo.Utc, []);
Check(planned.Count == 2, "Distinct activity/lead alarms");
Check(ReminderPlanner.Plan([activity], ReminderChoice.None, now, TimeZoneInfo.Utc, []).Count == 0, "Opt-in default");
Check(ReminderPlanner.Plan([Plan(activity.StartsAt!.Value, true)], ReminderChoice.Both, now, TimeZoneInfo.Utc, []).Count == 0, "Cancelled excluded");
Check(ReminderPlanner.Plan([Plan(now.DateTime)], ReminderChoice.Both, now, TimeZoneInfo.Utc, []).Count == 0, "Start boundary is past");
Check(ReminderPlanner.Plan([Plan(now.DateTime.AddHours(1))], ReminderChoice.Both, now, TimeZoneInfo.Utc, []).Count == 0, "Elapsed trigger excluded at equality");
Check(ReminderPlanner.Plan([activity], ReminderChoice.Both, now, TimeZoneInfo.Utc, [planned[0].Key]).Count == 1, "Delivered journal suppresses replay");
Check(ReminderPlanner.Plan([Plan(activity.StartsAt!.Value.AddMinutes(1))], ReminderChoice.Both, now, TimeZoneInfo.Utc, planned.Select(p => p.Key).ToArray()).Count == 2, "Date edit creates new occurrence");
var zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");
Check(ReminderPlanner.Plan([Plan(new DateTime(2027, 3, 28, 2, 30, 0))], ReminderChoice.Both, now, zone, []).Count == 0, "Invalid DST wall time skipped");
var autumn = ReminderPlanner.Plan([Plan(new DateTime(2027, 10, 31, 2, 30, 0))], ReminderChoice.HourBefore, now, zone, []).Single();
Check(autumn.Trigger.UtcDateTime == new DateTime(2027, 10, 31, 0, 30, 0), "Ambiguous DST chooses later occurrence then elapsed lead");
var directory = Path.Combine(Path.GetTempPath(), "crewhop-reminders-" + Guid.NewGuid());
Directory.CreateDirectory(directory);
try
{
    var platform = new FakePlatform();
    ActivityReminders.Initialize(directory, platform);
    Check(await ActivityReminders.GetChoiceAsync() == ReminderChoice.None, "Missing settings safely disabled");
    var created = new FileCreatedActivityStore(directory);
    var id = "local-" + Guid.NewGuid();
    var start = DateTime.SpecifyKind(DateTime.Now.AddHours(25), DateTimeKind.Unspecified);
    await created.WriteAsync([new(id, "Bowling", start, "Venue")]);
    Check(await ActivityReminders.SetChoiceAsync(ReminderChoice.Both) is null && platform.Scheduled.Count == 2, "Enable schedules saved activity");
    Check(await ActivityReminders.ReconcileAsync() is null && platform.Scheduled.Count == 2, "Repeated reconcile replaces pending alarms");
    await created.WriteAsync([new(id, "Bowling", start, "Venue", IsCancelled: true)]);
    var stale = platform.Scheduled.Keys.First();
    await ActivityReminders.DeliverAsync(stale);
    Check(platform.Shown == 0, "Receiver rejects cancellation even before OS reconciliation");
    await ActivityReminders.ReconcileAsync();
    Check(platform.Scheduled.Count == 0, "Cancellation removes alarms");
    await created.WriteAsync([new(id, "Bowling", start.AddMinutes(10), "Venue")]);
    await ActivityReminders.ReconcileAsync();
    Check(platform.Scheduled.Count == 2 && !platform.Scheduled.ContainsKey(stale), "Edit removes old occurrence");
    platform.FailSchedule = true;
    Check(await ActivityReminders.ReconcileAsync() is not null, "OS failure is reported without failing source save");
    platform.FailSchedule = false;
    Check(await ActivityReminders.ReconcileAsync() is null && platform.Scheduled.Count == 2, "Journal retries interrupted OS scheduling");
    await created.WriteAsync([]);
    await ActivityReminders.ReconcileAsync();
    Check(platform.Scheduled.Count == 0, "Deletion removes alarms");
    var dueStart = DateTime.SpecifyKind(DateTime.Now.AddMinutes(59), DateTimeKind.Unspecified);
    var dueActivity = new CreatedActivity(id, "Due soon", dueStart, "Venue");
    await created.WriteAsync([dueActivity]);
    var due = ReminderPlanner.Plan([dueActivity.ToActivity()], ReminderChoice.HourBefore, DateTimeOffset.Now,
        TimeZoneInfo.Local, [], includeElapsed: true).Single();
    await File.WriteAllBytesAsync(Path.Combine(directory, "activity-reminders.json"),
        System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new ReminderState { Choice = ReminderChoice.HourBefore, Scheduled = [due.Key] }, ReminderJsonContext.Default.ReminderState));
    platform.Scheduled[due.Key] = due;
    await ActivityReminders.ReconcileAsync();
    Check(platform.Scheduled.ContainsKey(due.Key), "Unrelated reconciliation retains valid inexact alarm delayed beyond trigger");
    var journalPath = Path.Combine(directory, "activity-reminders.json");
    var originalJournal = await File.ReadAllTextAsync(journalPath);
    Directory.CreateDirectory(journalPath + ".tmp");
    await ActivityReminders.DeliverAsync(due.Key);
    Check(platform.Shown == 0 && await File.ReadAllTextAsync(journalPath) == originalJournal, "Failed delivered write prevents notification and preserves durable journal");
    Directory.Delete(journalPath + ".tmp");
    await Task.WhenAll(ActivityReminders.DeliverAsync(due.Key), ActivityReminders.DeliverAsync(due.Key));
    Check(platform.Shown == 1, "Concurrent receiver deliveries are serialized and deduplicated");
    ActivityReminders.Initialize(directory, new FakePlatform());
    await ActivityReminders.DeliverAsync(due.Key);
    Check(platform.Shown == 1, "Durable delivered key suppresses duplicate and initialize preserves runtime adapter");
    await ActivityReminders.ReconcileAsync();
    Check(platform.Scheduled.Count == 0, "Elapsed trigger never rescheduled after delivery");
    Check(platform.Displayed.Contains(due.Key), "Reconciliation preserves still-relevant displayed notification");
    await ActivityReminders.SetChoiceAsync(ReminderChoice.None);
    Check(platform.Displayed.Count == 0, "Disabling dismisses delivered notification while retaining dedup journal");
    platform.Granted = false;
    Check(await ActivityReminders.SetChoiceAsync(ReminderChoice.Both) is not null && await ActivityReminders.GetChoiceAsync() == ReminderChoice.None, "Permission denial preserves disabled preference");
    await File.WriteAllTextAsync(Path.Combine(directory, "created-activities.json"), "broken data");
    Check(await ActivityReminders.ReconcileAsync() is not null, "Corrupt source fails closed");
    Check(await File.ReadAllTextAsync(Path.Combine(directory, "created-activities.json")) == "broken data", "Reminder failure does not alter source");

    await created.WriteAsync([]);
    var joined = new FileJoinedActivityStore(directory);
    await joined.WriteAsync([]);
    var seedStore = new FileProfileSeedStore(directory);
    var seedCatalog = new SampleCatalog();
    // Keep this test independent of the fixed original catalogue dates and the day it runs.
    var localNow = DateTime.Now;
    var anchor = localNow >= new DateTime(2027, 1, 1) ? localNow.AddDays(2) : new DateTime(2027, 1, 1);
    var seedService = new ProfileSeedService(seedCatalog, created, joined, seedStore, () => anchor);
    await seedService.EnsureAsync();
    var completedSeed = (await seedStore.ReadAsync())!;
    ActivityReminders.Initialize(directory, platform, seedService.RetryPendingActivationsAsync);
    platform.Granted = true;
    Check(completedSeed.Complete && completedSeed.AdditionalOccurrences.Length == 6 &&
        await ActivityReminders.SetChoiceAsync(ReminderChoice.DayBefore) is null && platform.Scheduled.Count == 0,
        "Enabling reminders schedules none of the fifteen seeded plans, including additional general occurrences");

    var seedPlan = completedSeed.CreatedActivities.First(a => a.StartsAt > completedSeed.Anchor);
    var dueSeed = seedPlan with { StartsAt = DateTime.SpecifyKind(DateTimeOffset.Now.AddHours(2).LocalDateTime, DateTimeKind.Unspecified) };
    await created.WriteAsync(completedSeed.CreatedActivities.Select(a => a.Id == seedPlan.Id ? dueSeed : a).ToArray());
    var staleSeedAlarm = ReminderPlanner.Plan([dueSeed.ToActivity()], ReminderChoice.DayBefore, DateTimeOffset.Now,
        TimeZoneInfo.Local, [], includeElapsed: true).Single();
    await File.WriteAllBytesAsync(journalPath, System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(
        new ReminderState { Choice = ReminderChoice.DayBefore, Scheduled = [staleSeedAlarm.Key] }, ReminderJsonContext.Default.ReminderState));
    platform.Scheduled[staleSeedAlarm.Key] = staleSeedAlarm;
    var beforeSuppressedDelivery = await File.ReadAllTextAsync(journalPath);
    var shownBeforeSeed = platform.Shown;
    await seedStore.WriteAsync(completedSeed with { Complete = false });
    await ActivityReminders.DeliverAsync(staleSeedAlarm.Key);
    Check(platform.Shown == shownBeforeSeed && await File.ReadAllTextAsync(journalPath) == beforeSuppressedDelivery,
        "Receiver rejects a due stale alarm for a suppressed activity while seed replay is pending");
    var replay = new ProfileSeedService(new SampleCatalog(), created, joined, seedStore, () => anchor.AddDays(30));
    await replay.EnsureAsync();
    Check((await seedStore.ReadAsync()) is { Complete: true } &&
        (await created.ReadAsync()).Contains(dueSeed), "Seed replay retains an existing record with the seeded ID");
    await ActivityReminders.DeliverAsync(staleSeedAlarm.Key);
    Check(platform.Shown == shownBeforeSeed && await ActivityReminders.ReconcileAsync() is null && platform.Scheduled.Count == 0,
        "Receiver and reconciliation continue suppressing initial alarms after completed replay");

    async Task ActivateSeedReminderAsync(string activityId)
    {
        try { await seedService.EnableRemindersAsync(activityId); }
        catch
        {
            ActivityReminders.ReportUpdateFailure();
            throw;
        }
    }

    var participation = new ActivityParticipation(seedCatalog, joined, () => ActivityReminders.ReconcileAsync(),
        () => anchor, seedService.EnsureAsync, ActivateSeedReminderAsync);
    var joinedSeedId = completedSeed.JoinedIds[0];
    Check(await participation.SetJoinedAsync(joinedSeedId, false) is null &&
        await participation.SetJoinedAsync(joinedSeedId, true) is null &&
        platform.Scheduled.Values.Select(r => r.ActivityId).SequenceEqual([joinedSeedId]),
        "An explicit rejoin schedules only that additional general occurrence");

    var createdActivities = new CreatedActivities(seedCatalog, created, () => ActivityReminders.ReconcileAsync(),
        seedService.EnsureAsync, ActivateSeedReminderAsync);
    var seedPath = Path.Combine(directory, "profile-seed.json");
    Directory.CreateDirectory(seedPath + ".tmp");
    Check(await createdActivities.UpdateAsync(seedPlan) is null && (await created.ReadAsync()).Contains(seedPlan) &&
        ActivityReminders.LastError is not null && platform.Scheduled.Values.All(r => r.ActivityId != seedPlan.Id) &&
        await ActivityReminders.ReconcileAsync() is not null,
        "Activation storage failure is visible while the activity edit stays durable and suppressed");
    Directory.Delete(seedPath + ".tmp");
    Check(await ActivityReminders.ReconcileAsync() is null && ActivityReminders.LastError is null &&
        platform.Scheduled.Values.Select(r => r.ActivityId).ToHashSet().SetEquals([joinedSeedId, seedPlan.Id]),
        "Reconciliation retries pending activation and schedules only the explicitly changed activities");

    var beforeInvalidSeed = await File.ReadAllTextAsync(journalPath);
    await File.WriteAllTextAsync(seedPath, "{");
    Check(await ActivityReminders.ReconcileAsync() is not null &&
        await File.ReadAllTextAsync(journalPath) == beforeInvalidSeed && platform.Scheduled.Count == 2,
        "Malformed seed state fails closed without replacing the reminder journal or changing alarms");
}
finally { Directory.Delete(directory, true); }
Console.WriteLine($"PASS: {checks} reminder checks");

sealed class FakePlatform : IReminderPlatform
{
    public bool Granted = true;
    public bool CanNotify => Granted;
    public Dictionary<string, ActivityReminder> Scheduled { get; } = [];
    public int Shown;
    public bool FailSchedule;
    public HashSet<string> Displayed { get; } = [];
    public Task<bool> RequestPermissionAsync() => Task.FromResult(Granted);
    public void Schedule(ActivityReminder reminder)
    {
        if (FailSchedule) throw new InvalidOperationException("OS unavailable");
        Scheduled[reminder.Key] = reminder;
    }
    public void Cancel(string key) { Scheduled.Remove(key); Displayed.Remove(key); }
    public void Show(ActivityReminder reminder) { Scheduled.Remove(reminder.Key); Displayed.Add(reminder.Key); Shown++; }
}
