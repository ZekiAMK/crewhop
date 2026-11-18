namespace CrewHop;

public partial class AppShell : Shell
{
	private readonly Services.ActivityParticipation participation;
	public AppShell(Services.ActivityParticipation participation)
	{
		InitializeComponent();
		this.participation = participation;
        // These routes open pages above the current tab so Back can return to it.
        Routing.RegisterRoute("search", typeof(Views.SearchPage));
        Routing.RegisterRoute("city-map", typeof(Views.MapPage));
        Routing.RegisterRoute("place-details", typeof(Views.PlaceDetailPage));
        Routing.RegisterRoute("activity-details", typeof(Views.ActivityDetailPage));
        Routing.RegisterRoute("promotion-details", typeof(Views.PromotionDetailPage));
        Routing.RegisterRoute("my-activities", typeof(Views.MyActivitiesPage));
        Routing.RegisterRoute("profile-activities", typeof(Views.ProfileActivitiesPage));
        Routing.RegisterRoute("create-activity", typeof(Views.CreateActivityPage));
        Routing.RegisterRoute("data-licenses", typeof(Views.DataLicensesPage));
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Hydrate saved status for shared cards. Detail and My activities handle retries.
        await participation.LoadAsync();
    }
}
