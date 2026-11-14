using Activity = CrewHop.Models.Activity;

namespace CrewHop.Services.Reminders;

public enum ReminderChoice { None, DayBefore, HourBefore, Both }
public sealed record ActivityReminder(string Key, string ActivityId, string Title, DateTime StartsAt, int LeadHours, DateTimeOffset Trigger);

public static class ReminderPlanner
{
    public static IReadOnlyList<ActivityReminder> Plan(IEnumerable<Activity> activities, ReminderChoice choice,
        DateTimeOffset now, TimeZoneInfo zone, IReadOnlyCollection<string> delivered, bool includeElapsed = false)
    {
        var result = new List<ActivityReminder>();
        foreach (var activity in activities.Where(a => (a.IsCreatedByYou || a.IsJoined) && !a.IsCancelled && a.StartsAt.HasValue))
        {
            var local = DateTime.SpecifyKind(activity.StartsAt!.Value, DateTimeKind.Unspecified);
            // Skip nonexistent spring times. For an autumn overlap use the later (standard-time) occurrence.
            if (zone.IsInvalidTime(local)) continue;
            var offset = zone.IsAmbiguousTime(local) ? zone.GetAmbiguousTimeOffsets(local).Min() : zone.GetUtcOffset(local);
            var start = new DateTimeOffset(local, offset);
            if (start <= now) continue;
            foreach (var hours in new[] { 24, 1 })
            {
                if (!(choice == ReminderChoice.Both || hours == 24 && choice == ReminderChoice.DayBefore || hours == 1 && choice == ReminderChoice.HourBefore)) continue;
                var key = $"{activity.Id}/{local.Ticks}/{hours}";
                var trigger = start.AddHours(-hours);
                if (!delivered.Contains(key) && (includeElapsed || trigger > now))
                    result.Add(new(key, activity.Id, activity.Name, local, hours, trigger));
            }
        }
        return result.DistinctBy(r => r.Key).OrderBy(r => r.Trigger).ToArray();
    }
}

public interface IReminderPlatform
{
    Task<bool> RequestPermissionAsync();
    bool CanNotify { get; }
    void Schedule(ActivityReminder reminder);
    void Cancel(string key);
    void Show(ActivityReminder reminder);
}

// A notification can arrive before the MAUI Shell is ready; retain its destination until consumed.
public static class ReminderNavigation
{
    public static string? PendingActivityId { get; set; }
    public static event Action<string>? Requested;
    public static void Open(string id) { PendingActivityId = id; Requested?.Invoke(id); }
    public static string? Consume() { var id = PendingActivityId; PendingActivityId = null; return id; }
}
