using Microsoft.Extensions.DependencyInjection;

namespace CityLink;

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
		return new Window(new AppShell(participation));
	}
}
