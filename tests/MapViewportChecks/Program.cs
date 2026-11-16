using CrewHop.Services;
using CrewHop.Services.Mapping;
using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Projections;

var catalog = new SampleCatalog();
var map = new Map();
var markers = new MemoryLayer("markers") { Style = null, SortFeatures = features => features };
var checksPassed = 0;
var worldBounds = new MRect(-20037508, -20037508, 20037508, 20037508);
map.Layers.Add(markers);
map.Navigator.OverridePanBounds = worldBounds;
map.Navigator.OverrideZoomBounds = new MMinMax(0.29858214173896974, 156543.03392804097);
map.Navigator.SetSize(360, 220);

var city = SphericalMercator.FromLonLat(catalog.CityConfiguration.Longitude, catalog.CityConfiguration.Latitude);
map.Navigator.CenterOnAndZoomTo(new MPoint(city.x, city.y), 9.554628535647032, duration: 0);
var restaurants = catalog.Places
    .Where(place => place.Category == "Restaurants" && place.Latitude.HasValue && place.Longitude.HasValue)
    .Select(place => new CityMapPin(place.Id, place.Name, place.Latitude!.Value, place.Longitude!.Value, false))
    .ToArray();

// Replay manual exploration followed by a category filter using the real catalog.
map.Navigator.CenterOn(new MPoint(city.x + 2000, city.y + 2000), duration: 0);
SetPins(restaurants);
var cachedCount = markers.GetFeatures(worldBounds, 1).Count();
Console.WriteLine($"REPRO Restaurants: filtered={restaurants.Length}, featureCache={cachedCount}, visible={Visible()}");
if (args.Contains("--baseline"))
{
    Check(Visible() == restaurants.Length, "category markers must appear immediately after filtering");
    return;
}

Check(MapViewport.Fit(map.Navigator, restaurants), "fit accepts a measured viewport");
Check(Visible() == restaurants.Length, "restaurant immediately visible after pan then filter");

// Cover portrait and landscape canvases, coincident positions, and degenerate bounds.
var activities = catalog.SampleActivities
    .Where(activity => activity.Latitude.HasValue && activity.Longitude.HasValue)
    .Select(activity => new CityMapPin(activity.Id, activity.Name, activity.Latitude!.Value, activity.Longitude!.Value, true))
    .ToArray();
// The phone canvas places Dokk1 beside the zoom stack; its whole symbol must stay clear.
map.Navigator.SetSize(370, 435);
SetPins(activities);
MapViewport.Fit(map.Navigator, activities);
var zoomViewport = map.Navigator.Viewport;
var zoomLeft = zoomViewport.Width - 10 - 48;
const double symbolRadius = 12;
foreach (var feature in markers.Features.Cast<PointFeature>())
{
    var screen = zoomViewport.WorldToScreen(feature.Point.X, feature.Point.Y);
    foreach (var buttonTop in new[] { 10d, 64d })
    {
        var nearestX = Math.Clamp(screen.X, zoomLeft, zoomViewport.Width - 10);
        var nearestY = Math.Clamp(screen.Y, buttonTop, buttonTop + 48);
        var distanceSquared = Math.Pow(screen.X - nearestX, 2) + Math.Pow(screen.Y - nearestY, 2);
        Check(distanceSquared > symbolRadius * symbolRadius,
            $"Events symbol at ({screen.X:F1}, {screen.Y:F1}) clears zoom button at y={buttonTop}");
    }
}
var pinSets = new IReadOnlyList<CityMapPin>[]
{
    activities,
    restaurants,
    catalog.Places.Select(p => new CityMapPin(p.Id, p.Name, p.Latitude!.Value, p.Longitude!.Value, false)).ToArray(),
    activities.Take(1).ToArray(),
    activities.Where(pin => pin.Latitude == activities[1].Latitude).ToArray(),
    [activities[0], activities[0] with { Id = "horizontal", Longitude = activities[0].Longitude + 0.01 }],
    [activities[0], activities[0] with { Id = "vertical", Latitude = activities[0].Latitude + 0.01 }],
    []
};
foreach (var size in new[] { (360d, 220d), (360d, 480d), (780d, 220d) })
{
    map.Navigator.SetSize(size.Item1, size.Item2);
    foreach (var pins in pinSets)
    {
        SetPins(pins);
        MapViewport.Fit(map.Navigator, pins);
        Check(Visible() == pins.Count, $"all {pins.Count} pins visible in {size}");

        var viewport = map.Navigator.Viewport;
        var horizontalMargin = Math.Min(80, viewport.Width / 4);
        var verticalMargin = Math.Min(32, viewport.Height / 4);
        foreach (var feature in markers.Features.Cast<PointFeature>())
        {
            var screen = viewport.WorldToScreen(feature.Point.X, feature.Point.Y);
            if (screen.X < horizontalMargin - 0.001 || screen.X > viewport.Width - horizontalMargin + 0.001 ||
                screen.Y < verticalMargin - 0.001 || screen.Y > viewport.Height - verticalMargin + 0.001)
            {
                throw new Exception("Marker overlaps reserved controls margin");
            }
        }
    }
}

// City mode fits the full real catalogue while preserving the selected city anchor.
// Asymmetric outskirts must not move the named centre or disappear behind controls.
var cityAnchor = new MPoint(city.x, city.y);
foreach (var size in new[] { (360d, 220d), (360d, 480d), (780d, 220d), (320d, 140d) })
{
    map.Navigator.SetSize(size.Item1, size.Item2);
    foreach (var pins in pinSets.Where(pins => pins.Count > 0))
    {
        SetPins(pins);
        Check(MapViewport.Fit(map.Navigator, pins, cityAnchor), $"anchored fit accepts {pins.Count} pins in {size}");
        var viewport = map.Navigator.Viewport;
        var anchoredScreen = viewport.WorldToScreen(cityAnchor.X, cityAnchor.Y);
        Check(Math.Abs(anchoredScreen.X - viewport.Width / 2) < .00001 && Math.Abs(anchoredScreen.Y - viewport.Height / 2) < .00001,
            $"anchored fit preserves exact Aarhus centre for {pins.Count} pins in {size}");
        var horizontalMargin = Math.Min(80, viewport.Width / 4);
        var verticalMargin = Math.Min(32, viewport.Height / 4);
        Check(markers.Features.Cast<PointFeature>().All(feature =>
        {
            var screen = viewport.WorldToScreen(feature.Point.X, feature.Point.Y);
            return screen.X >= horizontalMargin - .001 && screen.X <= viewport.Width - horizontalMargin + .001 &&
                screen.Y >= verticalMargin - .001 && screen.Y <= viewport.Height - verticalMargin + .001;
        }), $"all {pins.Count} anchored markers retain control margins in {size}");
        Check(Visible() == pins.Count, $"all {pins.Count} anchored markers remain visible in {size}");
    }
}

// A fit requested before layout must be retried with its original city anchor.
var deferred = new Navigator();
var beforeDeferred = deferred.Viewport;
Check(!MapViewport.Fit(deferred, restaurants, cityAnchor) && deferred.Viewport == beforeDeferred,
    "anchored fit defers without moving an unmeasured viewport");
deferred.SetSize(360, 220);
Check(MapViewport.Fit(deferred, restaurants, cityAnchor), "anchored fit succeeds after deferred measurement");
var deferredCenter = deferred.Viewport.WorldToScreen(cityAnchor.X, cityAnchor.Y);
Check(Math.Abs(deferredCenter.X - 180) < .00001 && Math.Abs(deferredCenter.Y - 110) < .00001,
    "deferred anchored fit retains original exact city centre");
var beforeEmpty = deferred.Viewport;
Check(MapViewport.Fit(deferred, [], cityAnchor) && deferred.Viewport == beforeEmpty,
    "empty city catalogue preserves its already-centred camera");

// No camera command may use an unmeasured canvas.
var unmeasured = new Navigator();
Check(!MapViewport.Fit(unmeasured, restaurants), "fit waits for actual canvas measurement");
unmeasured.SetSize(360, 220);
Check(MapViewport.Fit(unmeasured, restaurants), "fit succeeds after measurement");

// Refreshing features alone must update the SDK cache without resetting exploration.
map.Navigator.CenterOn(new MPoint(city.x + 5000, city.y), duration: 0);
var explored = map.Navigator.Viewport;
SetPins(restaurants);
Check(map.Navigator.Viewport == explored, "feature refresh preserves manual exploration");
Check(markers.GetFeatures(worldBounds, 1).Count() == restaurants.Length,
    "MemoryLayer feature replacement refreshes its cache");
Console.WriteLine($"Map viewport checks passed: {checksPassed}; symbol margins checked for every fitted pin.");

void SetPins(IReadOnlyList<CityMapPin> pins)
{
    markers.Features = pins
        .Select(pin => new PointFeature(SphericalMercator.FromLonLat(pin.Longitude, pin.Latitude)))
        .ToArray();
    map.RefreshGraphics();
}

int Visible() => markers.Features.Cast<PointFeature>()
    .Count(feature => map.Navigator.Viewport.ToExtent().Contains(feature.Point));

void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
    checksPassed++;
    Console.WriteLine("PASS: " + message);
}
