namespace CityLink.Controls;

public partial class CityMapLink : ContentView
{
    public CityMapLink()
    {
        InitializeComponent();
    }

    private async void OnOpenMapClicked(object? sender, EventArgs e)
    {
        OpenMapButton.IsEnabled = false;
        MapError.IsVisible = false;
        try
        {
            // Search for the real demo city, never a fictional venue or the user's location.
            var city = new Placemark { Locality = "Sønderborg", CountryName = "Denmark" };
            MapError.IsVisible = !await Map.Default.TryOpenAsync(city, new MapLaunchOptions { Name = "Sønderborg, Denmark" });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Could not open city map: {ex.GetType().Name}");
            MapError.IsVisible = true;
        }
        finally
        {
            OpenMapButton.IsEnabled = true;
        }
    }
}
