using Microsoft.Extensions.DependencyInjection;

namespace CrewHop;

public partial class App : Application
{
	private readonly Services.ActivityParticipation participation;
	public App(Services.ActivityParticipation participation)
	{
		InitializeComponent();
		// Keep the approved cream theme even when Android itself is set to dark mode.
		UserAppTheme = AppTheme.Light;
		this.participation = participation;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		// Give Shell the same participation service used by the activity pages.
		return new Window(new AppShell(participation));
	}
}
