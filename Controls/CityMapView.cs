using System.ComponentModel;
using CrewHop.Services.Mapping;
using Mapsui;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using Mapsui.Tiling.Fetcher;
using Mapsui.Tiling.Layers;
using Mapsui.UI.Maui;
using MapColor = Mapsui.Styles.Color;

namespace CrewHop.Controls;

/// <summary>Native, pannable map with selectable catalog points and viewport-only tile fetching.</summary>
public sealed class CityMapView : ContentView
{
    private readonly MapControl _control;
    private readonly Mapsui.Map _map;
    private readonly TileLayer _tiles;
    private readonly MemoryLayer _markers = new("CrewHop places and activities") { Style = null };
    private readonly MemoryLayer _userLocation = new("Your approximate location") { Style = null };
    private readonly MemoryLayer _referenceLocation = new("Selected reference") { Style = null };
    public bool IsChoosingLocation { get; set; }
    public event EventHandler<CrewHop.Services.Location.GeoPoint>? LocationChosen;
    private readonly CachedMapTileSource _source;
    private IReadOnlyList<CityMapPin> _pins = [];
    private string? _selectedId;
    private bool _hasTileError;
    private bool _active = true;
    private bool _fitPending;
    private MPoint? _pendingFitCenter;
    private readonly Label _statusLabel;
    private readonly ActivityIndicator _spinner;
    private readonly Button _retryButton;

    public string Status { get; private set; } = "Loading map…";
    public bool IsLoading { get; private set; } = true;
    public event EventHandler<CityMapPin>? PinSelected;
    public event EventHandler<string>? StatusChanged;

    public CityMapView() : this(MapTileOptions.OpenStreetMap) { }

    public CityMapView(MapTileOptions options)
    {
        _source = new CachedMapTileSource(options, FileSystem.Current.CacheDirectory);
        _tiles = new TileLayer(_source, dataFetchStrategy: new DataFetchStrategy(0, 0)) { Name = "City streets" };
        // The linked footer owns attribution; retain the tile source's licence metadata.
        _tiles.Attribution.Enabled = false;
        _markers.SortFeatures = features => features;
        _map = new Mapsui.Map();
        _map.Navigator.RotationLock = true;
        _map.Navigator.ViewportChanged += (_, _) => ApplyPendingFit();
        _map.Layers.Add(_tiles);
        _map.Layers.Add(_markers);
        _map.Layers.Add(_userLocation);
        _map.Layers.Add(_referenceLocation);
        _map.Tapped += MapTapped;
        _tiles.PropertyChanged += TilePropertyChanged;
        _source.RequestStateChanged += TileRequestStateChanged;
        _control = new MapControl { Map = _map, AutomationId = "CityMapCanvas" };
        SemanticProperties.SetDescription(_control, "Interactive city map. Drag to pan and pinch to zoom. Select a marker to see its details.");
        var grid = new Grid { RowDefinitions = { new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto) } };
        grid.Add(_control);
        var footer = new VerticalStackLayout
        {
            Padding = new Thickness(10, 5), Spacing = 4, BackgroundColor = Microsoft.Maui.Graphics.Colors.White
        };
        _spinner = new ActivityIndicator { IsRunning = true, WidthRequest = 16, HeightRequest = 16 };
        _statusLabel = new Label { Text = Status, FontSize = 11, TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#4C5A55"), VerticalOptions = LayoutOptions.Center };
        var status = new Grid { ColumnSpacing = 5, ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) } };
        status.Add(_spinner);
        status.Add(_statusLabel, 1);
        _retryButton = new Button { Text = "Retry", AutomationId = "RetryTilesButton", IsVisible = false, FontSize = 12, Padding = new Thickness(8, 0), MinimumHeightRequest = 44, BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#526B58") };
        _retryButton.Clicked += (_, _) => Retry();
        status.Add(_retryButton, 2);
        footer.Add(status);
        footer.Add(new Label { Text = "● Places · ▲ Activities · blue circle: GPS · sand square: selected", FontSize = 11, TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#526B58") });
        var attribution = new Label
        {
            Text = options.Attribution, FontSize = 11, TextDecorations = TextDecorations.Underline,
            TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#194D3B"), VerticalOptions = LayoutOptions.Center
        };
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) =>
        {
            try
            {
                if (!await Launcher.Default.OpenAsync(options.AttributionUrl))
                    SetStatus("Could not open map copyright link", IsLoading);
            }
            catch (Exception)
            {
                SetStatus("Could not open map copyright link", IsLoading);
            }
        };
        attribution.GestureRecognizers.Add(tap);
        SemanticProperties.SetDescription(attribution, "Open map copyright and contributors");
        footer.Add(attribution);
        grid.Add(footer, 0, 1);
        var buttons = new VerticalStackLayout { Spacing = 6, Margin = 10, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Start };
        buttons.Add(MapButton("+", "Zoom in", "ZoomInButton", () => _map.Navigator.ZoomIn()));
        buttons.Add(MapButton("−", "Zoom out", "ZoomOutButton", () => _map.Navigator.ZoomOut()));
        grid.Add(buttons);
        Content = grid;
    }

    // The user marker is separate: catalog fit, lists and overlap choices exclude it.
    public void SetUserLocation(double? latitude, double? longitude)
    {
        if (latitude is not double lat || longitude is not double lon || Math.Abs(lat) > 85.05112878 || Math.Abs(lon) > 180)
            _userLocation.Features = [];
        else
        {
            var feature = new PointFeature(SphericalMercator.FromLonLat(lon, lat));
            feature.Styles.Add(new SymbolStyle { SymbolType = SymbolType.Ellipse, SymbolScale = 0.85,
                Fill = new Mapsui.Styles.Brush(MapColor.FromString("#436C79")), Outline = new Pen(MapColor.White, 4) });
            _userLocation.Features = [feature];
        }
        _map.RefreshGraphics();
    }

    public void SetReferenceLocation(double? latitude, double? longitude)
    {
        _referenceLocation.Features = [];
        if (latitude is double lat && longitude is double lon && double.IsFinite(lat) && double.IsFinite(lon) && Math.Abs(lat) <= 85.05112878 && Math.Abs(lon) <= 180)
        {
            var feature = new PointFeature(SphericalMercator.FromLonLat(lon, lat));
            feature.Styles.Add(new SymbolStyle { SymbolType = SymbolType.Rectangle, SymbolScale = 0.9, Fill = new Mapsui.Styles.Brush(MapColor.FromString("#E7D0AA")), Outline = new Pen(MapColor.FromString("#526B58"), 3) });
            _referenceLocation.Features = [feature];
        }
        _map.RefreshGraphics();
    }

    public void SetPins(IReadOnlyList<CityMapPin> pins)
    {
        _pins = pins.Where(pin => double.IsFinite(pin.Latitude) && Math.Abs(pin.Latitude) <= 85.05112878 &&
            double.IsFinite(pin.Longitude) && Math.Abs(pin.Longitude) <= 180).ToArray();
        DrawPins();
    }

    public void SetSelectedPin(string? id) { _selectedId = id; DrawPins(); }

    public void FitPins(CrewHop.Services.Location.GeoPoint? center = null)
    {
        if (center is not null)
        {
            if (!center.IsValid || Math.Abs(center.Latitude) > 85.05112878)
                throw new ArgumentOutOfRangeException(nameof(center));
            var projected = SphericalMercator.FromLonLat(center.Longitude, center.Latitude);
            _pendingFitCenter = new MPoint(projected.x, projected.y);
        }
        else _pendingFitCenter = null;
        _fitPending = true;
        ApplyPendingFit();
    }

    private void ApplyPendingFit()
    {
        if (!_fitPending || !_active || _map.Navigator.Viewport.Width <= 0 || _map.Navigator.Viewport.Height <= 0) return;
        // Clear before navigating: navigation itself raises ViewportChanged synchronously.
        _fitPending = false;
        var center = _pendingFitCenter;
        _pendingFitCenter = null;
        MapViewport.Fit(_map.Navigator, _pins, center);
    }

    public void Center(double latitude, double longitude, double resolution = 9.554628535647032)
    {
        if (!double.IsFinite(latitude) || Math.Abs(latitude) > 85.05112878 ||
            !double.IsFinite(longitude) || Math.Abs(longitude) > 180 || !double.IsFinite(resolution) || resolution <= 0)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Map center must be a valid Web Mercator coordinate with a positive resolution.");
        _fitPending = false;
        _pendingFitCenter = null;
        var point = SphericalMercator.FromLonLat(longitude, latitude);
        _map.Navigator.CenterOnAndZoomTo(new MPoint(point.x, point.y), resolution);
    }

    public void FocusPin(string id)
    {
        var pin = _pins.FirstOrDefault(pin => pin.Id == id);
        if (pin is null) return;
        _fitPending = false;
        _pendingFitCenter = null;
        SetSelectedPin(id);
        var point = SphericalMercator.FromLonLat(pin.Longitude, pin.Latitude);
        _map.Navigator.CenterOn(new MPoint(point.x, point.y));
    }

    public void Retry()
    {
        _hasTileError = false;
        SetStatus("Loading map…", true);
        _tiles.ClearCache();
        _map.Refresh();
    }

    public void Activate() { _active = true; _tiles.Enabled = true; ApplyPendingFit(); _map.Refresh(); }
    public void Deactivate() { _active = false; _tiles.Enabled = false; _map.AbortFetch(); }

    private void DrawPins()
    {
        _markers.Features = _pins.OrderBy(pin => pin.Id == _selectedId).Select(pin =>
        {
            var feature = new PointFeature(SphericalMercator.FromLonLat(pin.Longitude, pin.Latitude));
            feature["pin"] = pin;
            feature.Styles.Add(new SymbolStyle
            {
                SymbolType = pin.IsActivity ? SymbolType.Triangle : SymbolType.Ellipse,
                SymbolScale = pin.Id == _selectedId ? 1.0 : 0.72,
                Fill = new Mapsui.Styles.Brush(MapColor.FromString(pin.Id == _selectedId ? "#E7D0AA" : pin.IsActivity ? "#61747A" : "#526B58")),
                Outline = new Pen(MapColor.White, pin.Id == _selectedId ? 4 : 2)
            });
            return (IFeature)feature;
        }).ToArray();
        _map.RefreshGraphics();
    }

    private void MapTapped(object? sender, MapEventArgs e)
    {
        if (IsChoosingLocation)
        {
            var point = SphericalMercator.ToLonLat(e.WorldPosition.X, e.WorldPosition.Y);
            LocationChosen?.Invoke(this, new CrewHop.Services.Location.GeoPoint(point.lat, point.lon));
            e.Handled = true;
            return;
        }
        if (e.GetMapInfo([_markers]).Feature?["pin"] is not CityMapPin pin) return;
        SetSelectedPin(pin.Id);
        PinSelected?.Invoke(this, pin);
        e.Handled = true;
    }

    private void TilePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(TileLayer.Busy)) return;
        Dispatcher.Dispatch(() =>
        {
            if (!_active) return;
            if (!_hasTileError) SetStatus(_tiles.Busy ? "Loading map…" : "Drag to explore · pinch to zoom", _tiles.Busy);
            else SetStatus(Status, _tiles.Busy);
        });
    }

    private void TileRequestStateChanged(object? sender, TileRequestState state)
    {
        if (state is TileRequestState.Ready or TileRequestState.Loading) return;
        Dispatcher.Dispatch(() =>
        {
            if (!_active) return;
            _hasTileError = true;
            SetStatus(state switch
            {
                TileRequestState.CachedOffline => "Map service unavailable · showing saved tiles",
                TileRequestState.CacheUnavailable => "Map cache unavailable · tiles may reload",
                _ => "Some map tiles unavailable · retry later"
            }, _tiles.Busy);
        });
    }

    private void SetStatus(string status, bool loading)
    {
        Status = status;
        IsLoading = loading;
        _statusLabel.Text = status;
        _spinner.IsRunning = loading;
        _spinner.IsVisible = loading;
        _retryButton.IsVisible = _hasTileError;
        OnPropertyChanged(nameof(Status));
        OnPropertyChanged(nameof(IsLoading));
        StatusChanged?.Invoke(this, status);
    }

    private static Button MapButton(string text, string description, string automationId, Action action)
    {
        var button = new Button { Text = text, AutomationId = automationId, WidthRequest = 44, HeightRequest = 44, Padding = 0, FontSize = 23, BackgroundColor = Microsoft.Maui.Graphics.Colors.White, TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#526B58") };
        SemanticProperties.SetDescription(button, description);
        button.Clicked += (_, _) => action();
        return button;
    }
}
