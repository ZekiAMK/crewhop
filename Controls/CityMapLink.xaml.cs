namespace CrewHop.Controls;

public partial class CityMapLink : ContentView
{
    public static readonly BindableProperty FocusKeyProperty = BindableProperty.Create(nameof(FocusKey), typeof(string), typeof(CityMapLink), "");
    public static readonly BindableProperty CategoryProperty = BindableProperty.Create(nameof(Category), typeof(string), typeof(CityMapLink), "All");
    public string FocusKey { get => (string)GetValue(FocusKeyProperty); set => SetValue(FocusKeyProperty, value); }
    public string Category { get => (string)GetValue(CategoryProperty); set => SetValue(CategoryProperty, value); }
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
            // These routes stay inside CrewHop and retain the selected catalog record.
            await Shell.Current.GoToAsync($"city-map?category={Uri.EscapeDataString(Category)}&focus={Uri.EscapeDataString(FocusKey)}");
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
