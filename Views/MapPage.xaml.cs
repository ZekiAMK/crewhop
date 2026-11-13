using System.ComponentModel;
using CrewHop.Controls;
using CrewHop.Services;
using CrewHop.Services.Mapping;
using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class MapPage : ContentPage, IQueryAttributable
{
    private readonly MapPageViewModel viewModel;
    private readonly CreatedActivities created;
    private readonly SampleCatalog catalog;
    private CityMapView? map;
    private string? focusKey;
    private bool appearing;
    private bool preparing;
    private bool navigating;

    public MapPage(MapPageViewModel viewModel, CreatedActivities created, SampleCatalog catalog)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        this.created = created;
        this.catalog = catalog;
        BindingContext = viewModel;
        viewModel.PropertyChanged += OnViewModelChanged;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("query", out var term) && term is string text) viewModel.Query = Uri.UnescapeDataString(text);
        if (query.TryGetValue("category", out var category) && category is string filter) viewModel.SelectedCategory = Uri.UnescapeDataString(filter);
        if (query.TryGetValue("focus", out var focus) && focus is string key) focusKey = Uri.UnescapeDataString(key);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        appearing = true;
        await LoadResultsAsync();
        await PrepareMapAsync();
    }

    protected override void OnDisappearing()
    {
        appearing = false;
        map?.Deactivate();
        base.OnDisappearing();
    }

    private async Task LoadResultsAsync()
    {
        RetryLoad.IsEnabled = false;
        var error = await created.LoadAsync();
        LoadError.Text = error;
        LoadError.IsVisible = RetryLoad.IsVisible = error is not null;
        RetryLoad.IsEnabled = true;
        // Rebuild from current catalog objects after returning, retaining a selected record if it still exists.
        var selectedKey = viewModel.Selected?.Key;
        viewModel.Refresh();
        if (selectedKey is not null) viewModel.Select(selectedKey);
    }

    private async Task PrepareMapAsync()
    {
        if (preparing || !appearing) return;
        preparing = true;
        try
        {
            if (map is null)
            {
                var options = await MapTileOptions.LoadAsync();
                if (!appearing) return;
                map = new CityMapView(options);
                map.PinSelected += (_, pin) => viewModel.Select(pin.Id);
                MapHost.Children.Insert(0, map);
                MapSetupNotice.IsVisible = false;
                var city = catalog.CityConfiguration;
                map.Center(city.Latitude, city.Longitude);
                UpdatePins();
            }
            if (viewModel.IsMap) map.Activate(); else map.Deactivate();
            if (focusKey is not null)
            {
                viewModel.Select(focusKey);
                map.FocusPin(focusKey);
                focusKey = null;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Map initialization failed: {ex.GetType().Name}");
            MapSetupNotice.IsVisible = true;
            MapSetupText.Text = "The map couldn't start. Retry, or use List to explore the saved catalog.";
        }
        finally { preparing = false; }
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MapPageViewModel.Results)) UpdatePins();
        if (e.PropertyName == nameof(MapPageViewModel.Selected))
        {
            map?.SetSelectedPin(viewModel.Selected?.Key);
            // Keep the selected point visible as its information panel changes the map's height.
            if (viewModel.Selected is { HasCoordinates: true } selected) map?.FocusPin(selected.Key);
        }
        if (e.PropertyName == nameof(MapPageViewModel.IsMap) && appearing)
        {
            if (viewModel.IsMap) map?.Activate(); else map?.Deactivate();
        }
    }

    private void UpdatePins() => map?.SetPins(viewModel.Results.Where(r => r.HasCoordinates)
        .Select(r => new CityMapPin(r.Key, r.Name, r.Latitude!.Value, r.Longitude!.Value, r.IsActivity)).ToArray());
    private async void OnMapClicked(object? sender, EventArgs e) { viewModel.IsMap = true; await PrepareMapAsync(); }
    private void OnListClicked(object? sender, EventArgs e) => viewModel.IsMap = false;
    private void OnCloseSelection(object? sender, EventArgs e) => viewModel.Selected = null;
    private async void OnRetryLoad(object? sender, EventArgs e) => await LoadResultsAsync();
    private async void OnRetryMap(object? sender, EventArgs e) { await PrepareMapAsync(); map?.Retry(); }
    private async void OnSearchSubmitted(object? sender, EventArgs e) => await MapSearch.HideSoftInputAsync(CancellationToken.None);
    private async void OnResultDetails(object? sender, EventArgs e)
    {
        if (sender is BindableObject { BindingContext: MapResult result }) await OpenDetailsAsync(result);
    }
    private async void OnSelectedDetails(object? sender, EventArgs e)
    {
        if (viewModel.Selected is not null) await OpenDetailsAsync(viewModel.Selected);
    }
    private async Task OpenDetailsAsync(MapResult result)
    {
        if (navigating) return;
        navigating = true;
        try { await Shell.Current.GoToAsync(result.Route); }
        finally { navigating = false; }
    }
    private async void OnResultMap(object? sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: MapResult result }) return;
        viewModel.IsMap = true;
        focusKey = result.Key;
        await PrepareMapAsync();
    }
}
