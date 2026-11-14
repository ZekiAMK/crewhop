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
Check(map.Results.Count == catalog.Places.Count + catalog.Activities.Count, "Location marker never enters catalog results");
Check(map.Results.Select(r => r.DistanceKm ?? double.MaxValue).SequenceEqual(map.Results.Select(r => r.DistanceKm ?? double.MaxValue).Order()), "Map/list use ascending real distances");
var keys = map.Results.Select(r => r.Key).ToArray();
map.IsMap = false;
Check(map.Results.Select(r => r.Key).SequenceEqual(keys), "Map/list retain identical sorted results");
discovery.Radius = "Within 1 km";
Check(map.Results.All(r => r.DistanceKm <= 1), "Radius applied to map/list results");
Check(discover.Places.All(p => discovery.Distance(p.Latitude,p.Longitude) <= 1), "Discover applies shared radius");
Check(discover.OtherPlaces.SequenceEqual(discover.Places), "Nearest discovery does not put featured venues before nearer ones");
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
Console.WriteLine($"{checks} location checks passed.");
sealed class FakeProvider : ILocationProvider
{
    public int Calls;
    public LocationResult Result = new(LocationStatus.Unavailable);
    public Task<LocationResult> LocateAsync(CancellationToken cancellationToken = default) { Calls++; return Task.FromResult(Result); }
}
