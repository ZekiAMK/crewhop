using Android.App;
using Android.Content;
using Android.Content.PM;
using CrewHop.Services.Reminders;

namespace CrewHop;

public sealed class AndroidReminderPlatform(Context context) : IReminderPlatform
{
    private const string ChannelId = "activity-reminders";
    public bool CanNotify => (!OperatingSystem.IsAndroidVersionAtLeast(33) ||
        context.CheckSelfPermission("android.permission.POST_NOTIFICATIONS") == Permission.Granted) &&
        (!OperatingSystem.IsAndroidVersionAtLeast(24) || ((NotificationManager)context.GetSystemService(Context.NotificationService)!).AreNotificationsEnabled()) &&
        (!OperatingSystem.IsAndroidVersionAtLeast(26) || ((NotificationManager)context.GetSystemService(Context.NotificationService)!).GetNotificationChannel(ChannelId)?.Importance != NotificationImportance.None);

    public async Task<bool> RequestPermissionAsync()
    {
        EnsureChannel();
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
            await MainThread.InvokeOnMainThreadAsync(() => Permissions.RequestAsync<ReminderNotificationPermission>());
        return CanNotify;
    }

    private PendingIntent AlarmIntent(string key)
    {
        var intent = new Intent(context, typeof(ActivityReminderReceiver));
        // Extras do not contribute to PendingIntent identity; the occurrence URI does.
        intent.SetData(Android.Net.Uri.Parse("crewhop-reminder://alarm/" + System.Uri.EscapeDataString(key)));
        intent.PutExtra("reminder-key", key);
        var flags = PendingIntentFlags.UpdateCurrent;
        if (OperatingSystem.IsAndroidVersionAtLeast(23)) flags |= PendingIntentFlags.Immutable;
        return PendingIntent.GetBroadcast(context, 0, intent, flags)!;
    }
    public void Schedule(ActivityReminder reminder)
    {
        var alarms = (AlarmManager)context.GetSystemService(Context.AlarmService)!;
        using var pending = AlarmIntent(reminder.Key);
        if (OperatingSystem.IsAndroidVersionAtLeast(23))
            alarms.SetAndAllowWhileIdle(AlarmType.RtcWakeup, reminder.Trigger.ToUnixTimeMilliseconds(), pending);
        else alarms.Set(AlarmType.RtcWakeup, reminder.Trigger.ToUnixTimeMilliseconds(), pending);
    }
    public void Cancel(string key)
    {
        using var pending = AlarmIntent(key);
        ((AlarmManager)context.GetSystemService(Context.AlarmService)!).Cancel(pending);
        pending.Cancel();
        ((NotificationManager)context.GetSystemService(Context.NotificationService)!).Cancel(key, 0);
    }
    public void Show(ActivityReminder reminder)
    {
        EnsureChannel();
        var intent = new Intent(context, typeof(MainActivity));
        intent.SetData(Android.Net.Uri.Parse("crewhop-reminder://activity/" + System.Uri.EscapeDataString(reminder.ActivityId)));
        intent.PutExtra("reminder-activity", reminder.ActivityId);
        intent.AddFlags(ActivityFlags.ClearTop | ActivityFlags.SingleTop);
        var flags = PendingIntentFlags.UpdateCurrent;
        if (OperatingSystem.IsAndroidVersionAtLeast(23)) flags |= PendingIntentFlags.Immutable;
        using var tap = PendingIntent.GetActivity(context, 0, intent, flags);
        // Inexact alarms may arrive late, so always display the real scheduled time.
        var text = $"{reminder.Title} · {reminder.StartsAt:ddd, d MMM · HH:mm}";
        var builder = OperatingSystem.IsAndroidVersionAtLeast(26)
            ? new Notification.Builder(context, ChannelId) : new Notification.Builder(context);
        using var notification = builder.SetContentTitle("Upcoming activity").SetContentText(text)
            .SetSmallIcon(Android.Resource.Drawable.IcDialogInfo).SetAutoCancel(true).SetContentIntent(tap).Build();
        ((NotificationManager)context.GetSystemService(Context.NotificationService)!).Notify(reminder.Key, 0, notification);
    }
    private void EnsureChannel()
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(26)) return;
        using var channel = new NotificationChannel(ChannelId, "Activity reminders", NotificationImportance.Default)
        { Description = "Optional reminders for activities saved on this device" };
        ((NotificationManager)context.GetSystemService(Context.NotificationService)!).CreateNotificationChannel(channel);
    }
}

public sealed class ReminderNotificationPermission : Permissions.BasePlatformPermission
{
    public override (string androidPermission, bool isRuntime)[] RequiredPermissions => [("android.permission.POST_NOTIFICATIONS", true)];
}
