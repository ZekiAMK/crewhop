using Android.App;
using Android.Runtime;

namespace CrewHop;

[Application]
public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

	public override void OnCreate()
	{
		// Match native pickers and system-bar contrast to the app's light XAML resources.
		// This is an app preference; it does not change the phone's system theme.
		if (OperatingSystem.IsAndroidVersionAtLeast(31))
			(GetSystemService(UiModeService) as UiModeManager)?.SetApplicationNightMode((int)UiNightMode.No);
		AndroidX.AppCompat.App.AppCompatDelegate.DefaultNightMode = AndroidX.AppCompat.App.AppCompatDelegate.ModeNightNo;
		base.OnCreate();
	}
}
