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
    private bool refreshingResults;
    private bool routeApplied;
    private bool choosingLocation;
    private bool returnAfterChoice;
    private CrewHop.Services.Location.GeoPoint? candidate;

    public MapPage(MapPageViewModel viewModel, CreatedActivities created, SampleCatalog catalog)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        this.created = created;
        this.catalog = catalog;
        BindingContext = viewModel;
        viewModel.PropertyChanged += OnViewModelChanged;
        viewModel.FiltersChanged += (_, _) => FrameReference();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // Shell replays this route's query on Back. Each map link creates a new page;
        // apply its initial filters once so returning from details preserves exploration.
        if (routeApplied) return;
        routeApplied = true;
        if (query.TryGetValue("chooseLocation", out var choose) && choose is string mode && mode == "true") choosingLocation = returnAfterChoice = true;
        if (query.TryGetValue("query", out var term) && term is string text) viewModel.Query = Uri.UnescapeDataString(text);
        if (query.TryGetValue("category", out var category) && category is string filter) viewModel.SelectedCategory = Uri.UnescapeDataString(filter);
        if (query.TryGetValue("focus", out var focus) && focus is string key)
        {
            var decoded = Uri.UnescapeDataString(key);
            focusKey = string.IsNullOrWhiteSpace(decoded) ? null : decoded;
            viewModel.FocusKey = focusKey;
            // A deliberate venue link must remain visible even if a previous nearby radius excluded it.
            if (focusKey is not null && viewModel.Nearby is not null) viewModel.Nearby.Radius = "Any distance";
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        appearing = true;
        viewModel.AttachNearby();
        await LoadResultsAsync();
        await PrepareMapAsync();
    }

    protected override void OnDisappearing()
    {
        appearing = false;
        viewModel.DetachNearby();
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
        refreshingResults = true;
        try
        {
            viewModel.Refresh();
            if (selectedKey is not null) viewModel.Select(selectedKey);
        }
        finally { refreshingResults = false; }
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
                map.IsChoosingLocation = choosingLocation;
                map.LocationChosen += (_, point) => { candidate = point; map.SetReferenceLocation(point.Latitude, point.Longitude); ConfirmLocation.IsEnabled = true; };
                map.PinSelected += (_, pin) => viewModel.Select(pin.Id);
                MapHost.Children.Insert(0, map);
                MapSetupNotice.IsVisible = false;
                var city = viewModel.Nearby?.SelectedCity ?? catalog.CityConfiguration;
                map.Center(city.Latitude, city.Longitude);
                UpdatePins();
                UpdateUserLocation();
                // Fit once on entry, unless a list/detail route explicitly asks for one located record.
                if (!choosingLocation && !viewModel.Results.Any(r => r.Key == focusKey && r.HasCoordinates) && viewModel.PinCount > 0) map.FitPins();
                if (choosingLocation && viewModel.Nearby is { } reference) map.Center(reference.Reference.Latitude, reference.Reference.Longitude);
            }
            SelectionControls.IsVisible = choosingLocation;
            map.IsChoosingLocation = choosingLocation;
            if (viewModel.IsMap) map.Activate(); else map.Deactivate();
            if (focusKey is not null)
            {
                if (viewModel.Results.Any(r => r.Key == focusKey && r.HasCoordinates))
                {
                    viewModel.Select(focusKey);
                    map.FocusPin(focusKey);
                }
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
        if (e.PropertyName == nameof(MapPageViewModel.Results)) { UpdatePins(); UpdateUserLocation(); }
        if (e.PropertyName == nameof(MapPageViewModel.Selected))
        {
            map?.SetSelectedPin(viewModel.Selected?.Key);
            // Keep the selected point visible as its information panel changes the map's height.
            if (!refreshingResults && viewModel.Selected is { HasCoordinates: true } selected) map?.FocusPin(selected.Key);
        }
        if (e.PropertyName == nameof(MapPageViewModel.IsMap) && appearing)
        {
            if (viewModel.IsMap) map?.Activate(); else map?.Deactivate();
        }
    }

    private void UpdateUserLocation()
    {
        var point = viewModel.Nearby?.UserLocation;
        map?.SetUserLocation(point?.Latitude, point?.Longitude);
        var manual = candidate ?? (viewModel.Nearby?.ReferenceKind == Services.Location.DiscoveryReferenceKind.Manual ? viewModel.Nearby.Reference : null);
        map?.SetReferenceLocation(manual?.Latitude, manual?.Longitude);
    }
    private async void OnMyLocation(object? sender, EventArgs e)
    {
        await MapSearch.HideSoftInputAsync(CancellationToken.None);
        EndLocationChoice();
        if (viewModel.Nearby is null || !await viewModel.Nearby.LocateAsync()) return;
        UpdateUserLocation();
        if (viewModel.Nearby.UserLocation is { } point && Math.Abs(point.Latitude) <= 85.05112878) map?.Center(point.Latitude, point.Longitude);
    }
    private void OnAarhusReference(object? sender, EventArgs e)
    {
        EndLocationChoice();
        viewModel.Nearby?.UseSelectedCityCenter();
        UpdateUserLocation();
        var city = viewModel.Nearby?.SelectedCity ?? catalog.CityConfiguration;
        if (viewModel.PinCount == 0) map?.Center(city.Latitude, city.Longitude);
        else map?.FitPins();
    }

    private async void OnNearbyOptions(object? sender, EventArgs e)
    {
        if (viewModel.Nearby is not { } nearby) return;
        await MapSearch.HideSoftInputAsync(CancellationToken.None);
        // Native options keep the map canvas useful when a selected-location panel is open.
        var choice = await DisplayActionSheetAsync($"{nearby.Sort} · {nearby.Radius}", "Close", null,
            "Nearest first", "Catalog order", "Any distance", "Within 1 km", "Within 3 km", "Within 10 km", "Choose Location on Map", "Reset to Selected City");
        if (nearby.SortOptions.Contains(choice)) nearby.Sort = choice;
        else if (nearby.RadiusOptions.Contains(choice)) nearby.Radius = choice;
        else if (choice == "Reset to Selected City") OnAarhusReference(sender, e);
        else if (choice == "Choose Location on Map") BeginLocationChoice();
    }

    private void FrameReference()
    {
        if (map is null || choosingLocation) return;
        if (viewModel.Nearby is { } nearby) map.Center(nearby.Reference.Latitude is > 85.05112878 or < -85.05112878 ? nearby.SelectedCity.Latitude : nearby.Reference.Latitude, nearby.Reference.Longitude);
        if (viewModel.PinCount > 0 && viewModel.Nearby?.ReferenceKind == Services.Location.DiscoveryReferenceKind.City) map.FitPins();
    }
    private void BeginLocationChoice()
    {
        choosingLocation = true; candidate = null; viewModel.Selected = null; viewModel.IsMap = true;
        SelectionControls.IsVisible = true; ConfirmLocation.IsEnabled = false;
        if (map is not null) { map.IsChoosingLocation = true; map.Activate(); }
    }
    private async void OnConfirmLocation(object? sender, EventArgs e)
    {
        if (candidate is null || viewModel.Nearby?.SetManualReference(candidate) != true) return;
        choosingLocation = false; candidate = null; SelectionControls.IsVisible = false;
        if (map is not null) map.IsChoosingLocation = false;
        UpdateUserLocation();
        if (returnAfterChoice) await Shell.Current.GoToAsync("..");
    }
    private async void OnCancelLocation(object? sender, EventArgs e)
    {
        EndLocationChoice();
        if (returnAfterChoice) await Shell.Current.GoToAsync("..");
    }
    private void EndLocationChoice()
    {
        choosingLocation = false; candidate = null; SelectionControls.IsVisible = false;
        if (map is not null) map.IsChoosingLocation = false;
        UpdateUserLocation();
    }

    private async void OnLocationInfo(object? sender, TappedEventArgs e)
    {
        if (viewModel.Nearby is { } nearby) await DisplayAlertAsync("Location & distances", nearby.Notice, "OK");
    }

    private void UpdatePins() => map?.SetPins(viewModel.Results.Where(r => r.HasCoordinates)
        .Select(r => new CityMapPin(r.Key, r.Name, r.Latitude!.Value, r.Longitude!.Value, r.IsActivity)).ToArray());
    private async void OnMapClicked(object? sender, EventArgs e)
    {
        // Android's keyboard can cover the canvas without changing the navigator's dimensions.
        await MapSearch.HideSoftInputAsync(CancellationToken.None);
        viewModel.IsMap = true;
        await PrepareMapAsync();
    }
    private void OnListClicked(object? sender, EventArgs e)
    {
        EndLocationChoice();
        viewModel.IsMap = false;
    }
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
        await MapSearch.HideSoftInputAsync(CancellationToken.None);
        viewModel.IsMap = true;
        focusKey = result.Key;
        await PrepareMapAsync();
    }
}
