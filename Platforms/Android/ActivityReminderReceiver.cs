using Android.App;
using Android.Content;
using CrewHop.Services.Reminders;

namespace CrewHop;

[BroadcastReceiver(Enabled = true, Exported = false)]
public sealed class ActivityReminderReceiver : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is null || intent?.GetStringExtra("reminder-key") is not { } key) return;
        var pending = GoAsync();
        _ = RunAsync(context.ApplicationContext!, key, pending);
    }
    private static async Task RunAsync(Context context, string key, PendingResult? pending)
    {
        try
        {
            ActivityReminders.Initialize(context.FilesDir!.AbsolutePath, new AndroidReminderPlatform(context));
            await ActivityReminders.DeliverAsync(key);
        }
        catch (Exception ex) { Android.Util.Log.Warn("CrewHop", $"Reminder skipped: {ex.GetType().Name}"); }
        finally { pending?.Finish(); }
    }
}

[BroadcastReceiver(Enabled = true, Exported = true)]
[IntentFilter([Intent.ActionBootCompleted, Intent.ActionTimezoneChanged, Intent.ActionTimeChanged, Intent.ActionMyPackageReplaced])]
public sealed class ReminderRescheduleReceiver : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is null || intent?.Action is not (Intent.ActionBootCompleted or Intent.ActionTimezoneChanged or Intent.ActionTimeChanged or Intent.ActionMyPackageReplaced)) return;
        var pending = GoAsync();
        _ = RunAsync(context.ApplicationContext!, pending);
    }
    private static async Task RunAsync(Context context, PendingResult? pending)
    {
        try
        {
            TimeZoneInfo.ClearCachedData();
            ActivityReminders.Initialize(context.FilesDir!.AbsolutePath, new AndroidReminderPlatform(context));
            await ActivityReminders.ReconcileAsync();
        }
        catch (Exception ex) { Android.Util.Log.Warn("CrewHop", $"Reminder reschedule skipped: {ex.GetType().Name}"); }
        finally { pending?.Finish(); }
    }
}
