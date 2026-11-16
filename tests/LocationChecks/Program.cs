using CrewHop.Services.Location;

int checks = 0;
void Check(bool condition, string message) { if (!condition) throw new Exception(message); checks++; }
var fake = new FakeProvider();
var discovery = new LocationDiscovery(fake);
Check(fake.Calls == 0, "Construction never requests location");
Check(discovery.Reference == LocationDiscovery.AarhusCenter, "Default is explicitly manual Aarhus");
foreach (var status in new[] { LocationStatus.Denied, LocationStatus.Disabled, LocationStatus.Unavailable, LocationStatus.Timeout })
{
    fake.Result = new(status);
    Check(!await discovery.LocateAsync(), status + " does not invent a fix");
    Check(discovery.UserLocation is null && discovery.Reference == LocationDiscovery.AarhusCenter, status + " preserves manual reference");
    Check(!discovery.IsBusy && discovery.Notice.Length > 30, status + " gives usable feedback");
}
fake.Result = new(LocationStatus.Success, new GeoPoint(56.16, 10.20, 500));
Check(await discovery.LocateAsync(), "Successful approximate fix");
Check(discovery.Notice.Contains("500") && discovery.UserLocation is not null, "Accuracy displayed");
fake.Result = new(LocationStatus.Success, new GeoPoint(55.6761, 12.5683, 100));
Check(await discovery.LocateAsync(), "Outside Aarhus fix accepted");
Check(discovery.Notice.Contains("outside Aarhus") && discovery.Notice.Contains("stays Aarhus"), "Outside does not change discovery city");
Check(Math.Abs(LocationDiscovery.DistanceKm(new(0,0), 0,1) - 111.195) < .01, "Known equatorial distance");
Check(LocationDiscovery.DistanceKm(new(56,10),56,10) == 0, "Same point distance");
Check(double.IsFinite(LocationDiscovery.DistanceKm(new(90,0),-90,180)), "Antipodal distance finite");
discovery.UseAarhusCenter();
Check(discovery.UserLocation is null && discovery.Reference == LocationDiscovery.AarhusCenter, "Manual fallback clears location marker");
discovery.Radius = "Within 1 km";
Check(discovery.Includes(.9) && !discovery.Includes(1.1) && !discovery.Includes(null), "Radius filters actual distances and excludes unknowns");
var distances = new[] { discovery.Distance(56.18,10.20), discovery.Distance(56.153919,10.199548), discovery.Distance(55,10) };
var ordered = distances.OrderBy(d => d).ToArray();
Check(ordered[0] == 0 && ordered[2] > 100, "Actual distance order");
fake.Result = new(LocationStatus.Success, new GeoPoint(double.NaN, 5));
Check(!await discovery.LocateAsync() && discovery.UserLocation is null, "Invalid GPS rejected");
Check(LocationDiscovery.FormatDistance(1.23).Contains("1.2 km") && LocationDiscovery.FormatDistance(null).Contains("unavailable"), "Distance presentation");
var catalog = new CrewHop.Services.SampleCatalog();
var map = new CrewHop.ViewModels.MapPageViewModel(catalog, new CrewHop.Services.CatalogSearch(catalog), discovery);
var discover = new CrewHop.ViewModels.DiscoverViewModel(catalog, discovery);
map.AttachNearby();
discover.AttachNearby();
discovery.Radius = "Any distance";
discovery.Sort = "Nearest first";
map.Refresh();
var expectedKeys = catalog.Places.Select(p => "place:" + p.Id).Concat(catalog.Activities.Select(a => "activity:" + a.Id)).Order().ToArray();
Check(map.Results.Select(r => r.Key).Order().SequenceEqual(expectedKeys), "Every catalog ID appears exactly once with no invented user record");
var expectedOrder = catalog.Places.Select(p => (Key: "place:" + p.Id, Distance: OracleDistance(p.Latitude!.Value, p.Longitude!.Value)))
    .Concat(catalog.Activities.Select(a => (Key: "activity:" + a.Id, Distance: OracleDistance(a.Latitude!.Value,a.Longitude!.Value))))
    .OrderBy(x => x.Distance).Select(x => x.Key).ToArray();
Check(map.Results.Select(r => r.Key).SequenceEqual(expectedOrder), "All venue and activity IDs follow independently calculated geodesic order");
Check(catalog.Places.All(p => Math.Abs(discovery.Distance(p.Latitude,p.Longitude)!.Value - OracleDistance(p.Latitude!.Value,p.Longitude!.Value)) < 0.00001), "Every catalog distance matches independent spherical cosine oracle");
Check(map.Results.Select(r => r.DistanceKm ?? double.MaxValue).SequenceEqual(map.Results.Select(r => r.DistanceKm ?? double.MaxValue).Order()), "Map/list use ascending real distances");
var keys = map.Results.Select(r => r.Key).ToArray();
map.IsMap = false;
Check(map.Results.Select(r => r.Key).SequenceEqual(keys), "Map/list retain identical sorted results");
discovery.Radius = "Within 1 km";
var expectedNearby = catalog.Places.Where(p => OracleDistance(p.Latitude!.Value,p.Longitude!.Value) <= 1).Select(p => "place:" + p.Id)
    .Concat(catalog.Activities.Where(a => OracleDistance(a.Latitude!.Value,a.Longitude!.Value) <= 1).Select(a => "activity:" + a.Id)).Order().ToArray();
Check(map.Results.Select(r => r.Key).Order().SequenceEqual(expectedNearby), "Radius returns exactly every venue/activity within independently calculated kilometre");
Check(discover.Places.Select(p => "place:" + p.Id).Order().SequenceEqual(expectedNearby.Where(key => key.StartsWith("place:"))), "Discover returns exact same nearby venues as map/list");
Check(discover.OtherPlaces.SequenceEqual(discover.Places), "Nearest discovery does not put featured venues before nearer ones");
Check(discover.OtherPlaceResults.Select(r => r.Place).SequenceEqual(discover.Places) && discover.FeaturedPlaceResults.Count == 0, "Virtual nearest rows retain all venue objects without featured duplicates");
Check(discover.OtherPlaceResults.All(r => r.DistanceText.Contains("straight-line") && Math.Abs(r.DistanceKm!.Value - OracleDistance(r.Latitude!.Value,r.Longitude!.Value)) < 0.00001), "Every virtual discovery row presents its reference-dependent straight-line distance");
Check(catalog.CityConfiguration.Name == "Aarhus", "Discovery city remains Aarhus");
map.Select(map.Results.First().Key);
var selected = map.Selected;
fake.Result = new(LocationStatus.Denied);
await discovery.LocateAsync();
Check(ReferenceEquals(map.Selected, selected), "Permission failure and busy state preserve selected catalog record");
var frozen = map.Results;
map.DetachNearby();
discover.DetachNearby();
discovery.Radius = "Any distance";
Check(ReferenceEquals(map.Results, frozen), "Inactive view detaches from shared location state");
map.AttachNearby();
Check(map.Results.Count == catalog.Places.Count + catalog.Activities.Count, "Returning view catches up with shared reference filters");
fake.Result = new(LocationStatus.Success, new GeoPoint(89, 10));
await discovery.LocateAsync();
Check(discovery.UserLocation?.Latitude == 89 && discovery.Notice.Contains("outside the street map range"), "Polar fix remains valid distance reference with clear map limitation");
var fits = 0;
map.FiltersChanged += (_, _) => fits++;
discovery.Radius = "Within 3 km";
Check(fits == 1, "Changing nearby radius requests catalog framing once");
discovery.Sort = "Catalog order";
Check(fits == 1, "Sort-only change preserves manual camera");
fake.Result = new(LocationStatus.Timeout);
await discovery.LocateAsync();
Check(fits == 1, "Busy and failure notices never request camera fit");
// City and manual reference preferences survive relaunch; a GPS fix does not.
var preferences = new FakePreferences();
var pending = new PendingProvider();
var choices = new LocationDiscovery(pending, preferences);
choices.SelectCity("copenhagen");
var copenhagen = new CrewHop.ViewModels.DiscoverViewModel(catalog, choices);
var cityMap = new CrewHop.ViewModels.MapPageViewModel(catalog, new CrewHop.Services.CatalogSearch(catalog), choices);
cityMap.Refresh();
Check(copenhagen.Places.Count == 0 && copenhagen.Promotions.Count == 0 && cityMap.Results.Count == 0, "Aarhus catalogue never masquerades as Copenhagen data");
choices.SetManualReference(new(55.68, 12.57));
var restored = new LocationDiscovery(fake, preferences);
Check(restored.SelectedCity.Id == "copenhagen" && restored.ReferenceKind == DiscoveryReferenceKind.Manual && restored.Reference == choices.Reference, "Selected city and manual reference restore together");
var locate = choices.LocateAsync();
choices.SelectCity("sonderborg");
pending.Completion.SetResult(new(LocationStatus.Success, new(56.15,10.2)));
Check(!await locate && choices.SelectedCity.Id == "sonderborg" && choices.ReferenceKind == DiscoveryReferenceKind.City && choices.UserLocation is null, "Late GPS result cannot overwrite a newer city selection");
Check(!choices.SetManualReference(new(double.NaN, 1)) && !choices.SetManualReference(new(89, 1)), "Invalid or unmappable manual points are rejected");
choices.SelectCity("aarhus");
Check(choices.Reference == LocationDiscovery.AarhusCenter, "Changing city resets reference to its centre");
choices.SelectCity("copenhagen");
cityMap.FocusKey = "place:" + catalog.Places.First().Id;
cityMap.Refresh();
Check(cityMap.Results.Count == 1 && cityMap.Results[0].Key == cityMap.FocusKey, "Explicit detail focus remains available outside selected discovery city");
fake.Result = new(LocationStatus.Success, new(55.68,12.57));
await restored.LocateAsync();
var afterGps = new LocationDiscovery(fake, preferences);
Check(afterGps.UserLocation is null && afterGps.ReferenceKind == DiscoveryReferenceKind.City, "Relaunch does not label a stale GPS fix as current");
Console.WriteLine($"{checks} location checks passed.");
// Spherical cosine form gives an independent oracle for the production haversine calculation.
double OracleDistance(double latitude, double longitude)
{
    var lat = latitude * Math.PI / 180;
    var origin = LocationDiscovery.AarhusCenter.Latitude * Math.PI / 180;
    var delta = (longitude - LocationDiscovery.AarhusCenter.Longitude) * Math.PI / 180;
    return 6371.0088 * Math.Acos(Math.Clamp(Math.Sin(origin) * Math.Sin(lat) + Math.Cos(origin) * Math.Cos(lat) * Math.Cos(delta), -1, 1));
}
sealed class FakeProvider : ILocationProvider
{
    public int Calls;
    public LocationResult Result = new(LocationStatus.Unavailable);
    public Task<LocationResult> LocateAsync(CancellationToken cancellationToken = default) { Calls++; return Task.FromResult(Result); }
}

sealed class FakePreferences : IDiscoveryPreferences
{
    private DiscoveryPreference? saved;
    public DiscoveryPreference? Load() => saved;
    public void Save(DiscoveryPreference preference) => saved = preference;
}
sealed class PendingProvider : ILocationProvider
{
    public TaskCompletionSource<LocationResult> Completion { get; } = new();
    public Task<LocationResult> LocateAsync(CancellationToken cancellationToken = default) => Completion.Task;
}
