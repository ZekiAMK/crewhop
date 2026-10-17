namespace CityLink;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
        Routing.RegisterRoute("search", typeof(Views.SearchPage));
        Routing.RegisterRoute("place-details", typeof(Views.PlaceDetailPage));
        Routing.RegisterRoute("activity-details", typeof(Views.ActivityDetailPage));
	}
}
