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
