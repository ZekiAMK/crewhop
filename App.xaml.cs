using Microsoft.Extensions.DependencyInjection;

namespace CrewHop;

public partial class App : Application
{
	private readonly Services.ActivityParticipation participation;
	public App(Services.ActivityParticipation participation)
	{
		InitializeComponent();
		this.participation = participation;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		// Give Shell the same participation service used by the activity pages.
		return new Window(new AppShell(participation));
	}
}
