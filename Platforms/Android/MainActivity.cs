using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Content;
using CrewHop.Services.Reminders;

namespace CrewHop;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        ReadReminderIntent(Intent);
    }
    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        ReadReminderIntent(intent);
    }
    private static void ReadReminderIntent(Intent? intent)
    {
        if (intent?.GetStringExtra("reminder-activity") is { Length: > 0 } id)
        {
            intent.RemoveExtra("reminder-activity");
            ReminderNavigation.Open(id);
        }
    }
}
