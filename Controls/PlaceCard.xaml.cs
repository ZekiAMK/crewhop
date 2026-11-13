namespace CrewHop.Controls;

public partial class PlaceCard : ContentView
{
    private bool opening;
    public PlaceCard()
    {
        InitializeComponent();
    }

    private async void OnOpenDetails(object? sender, EventArgs e)
    {
        if (opening || BindingContext is not Models.Place place)
            return;
        opening = true;
        try { await Shell.Current.GoToAsync($"place-details?id={Uri.EscapeDataString(place.Id)}"); }
        finally { opening = false; }
    }

    private async void OnShowMap(object? sender, EventArgs e)
    {
        if (opening || BindingContext is not Models.Place place) return;
        opening = true;
        try { await Shell.Current.GoToAsync($"city-map?focus={Uri.EscapeDataString("place:" + place.Id)}"); }
        finally { opening = false; }
    }
}
