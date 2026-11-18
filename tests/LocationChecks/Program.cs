using CrewHop.Models;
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
    Check(discovery.HasLocationError, status + " is available for the unified selector's failure feedback");
}
fake.Result = new(LocationStatus.Success, new GeoPoint(56.16, 10.20, 500));
Check(await discovery.LocateAsync(), "Successful approximate fix");
Check(!discovery.HasLocationError, "A successful retry clears previous failure feedback");
Check(discovery.Notice.Contains("500") && discovery.UserLocation is not null, "Accuracy displayed");
fake.Result = new(LocationStatus.Success, new GeoPoint(55.6761, 12.5683, 100));
Check(await discovery.LocateAsync(), "Outside Aarhus fix accepted");
Check(discovery.SelectedCity?.Id == "copenhagen" && discovery.Reference == fake.Result.Point && discovery.CitySelectorLabel.StartsWith("Copenhagen"), "GPS replaces the previous city while retaining actual coordinates");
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
Check(restored.SelectedCity?.Id == "copenhagen" && restored.ReferenceKind == DiscoveryReferenceKind.Manual && restored.Reference == choices.Reference, "Selected city and manual reference restore together");
var locate = choices.LocateAsync();
choices.SelectCity("sonderborg");
pending.Completion.SetResult(new(LocationStatus.Success, new(56.15,10.2)));
Check(!await locate && choices.SelectedCity?.Id == "sonderborg" && choices.ReferenceKind == DiscoveryReferenceKind.City && choices.UserLocation is null, "Late GPS result cannot overwrite a newer city selection");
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
// The selector order is a product requirement; the first item must not change the default.
Check(CityConfiguration.Supported.Select(c => c.Name).SequenceEqual(new[] { "Copenhagen", "Aarhus", "Odense", "Aalborg", "Esbjerg", "Randers", "Horsens", "Kolding", "Vejle", "Sønderborg" }), "Exact supported city list and order");
Check(CityConfiguration.Default.Id == "aarhus" && new LocationDiscovery(fake).SelectedCity?.Id == "aarhus", "Aarhus remains first-run default despite Copenhagen-first selector");
foreach (var city in CityConfiguration.Supported)
{
    Check(CityConfiguration.Detect(city.Latitude, city.Longitude)?.Id == city.Id, city.Name + " centre detects itself");
    var near = new GeoPoint(city.Latitude + .005, city.Longitude + .005, 30);
    fake.Result = new(LocationStatus.Success, near);
    discovery.SelectCity(city.Id == "aarhus" ? "copenhagen" : "aarhus");
    Check(await discovery.LocateAsync() && discovery.SelectedCity?.Id == city.Id && discovery.Reference == near && discovery.UserLocation == near && discovery.ReferenceKind == DiscoveryReferenceKind.Gps, city.Name + " GPS replaces a different manual city and uses actual point");
}
Check(CityConfiguration.CityMatchRadiusKm == 15, "City matching has an explainable 15 km bound");
var capital = CityConfiguration.Find("copenhagen");
var degreesPerKm = 180 / (Math.PI * 6371.0088);
Check(CityConfiguration.Detect(capital.Latitude - 14.9 * degreesPerKm, capital.Longitude)?.Id == capital.Id && CityConfiguration.Detect(capital.Latitude - 15.1 * degreesPerKm, capital.Longitude) is null, "Just inside and outside radius do not reduce to unrestricted nearest-city matching");
foreach (var point in new[] { new GeoPoint(51.5074, -.1278), new GeoPoint(37.422, -122.084), new GeoPoint(0, 0), new GeoPoint(double.NaN, 10), new GeoPoint(56, double.PositiveInfinity), new GeoPoint(91, 10) })
    Check(CityConfiguration.Detect(point.Latitude, point.Longitude) is null, "Unsupported or invalid coordinates have no detected city");

var sessionPreferences = new FakePreferences();
var sessionProvider = new FakeProvider();
var session = new LocationDiscovery(sessionProvider, sessionPreferences);
var sessionMap = new CrewHop.ViewModels.MapPageViewModel(catalog, new CrewHop.Services.CatalogSearch(catalog), session);
var sessionDiscover = new CrewHop.ViewModels.DiscoverViewModel(catalog, session);
sessionMap.AttachNearby();
sessionDiscover.AttachNearby();
foreach (var city in CityConfiguration.Supported)
{
    session.SelectCity(city.Id);
    Check(session.Reference == new GeoPoint(city.Latitude, city.Longitude) && session.ReferenceKind == DiscoveryReferenceKind.City && session.UserLocation is null && sessionProvider.Calls == 0, city.Name + " manual selection sets city centre without GPS permission");
    Check(new LocationDiscovery(fake, sessionPreferences).SelectedCity?.Id == city.Id, city.Name + " choice restores after restart");
    if (city.Id != "aarhus")
        Check(sessionDiscover.Places.Count == 0 && sessionDiscover.Activities.Count == 0 && sessionDiscover.Promotions.Count == 0 && sessionMap.Results.Count == 0, city.Name + " has no borrowed Aarhus catalogue");
}
session.SelectCity("horsens");
Check(CityConfiguration.Default.Contains(56, 10) && session.SelectedCity!.Contains(56, 10) && !session.IncludesCity(56, 10) && session.IncludesCity(56, 10, true), "Overlapping browsing bounds cannot assign bundled records to another city, while personal plans remain geographic");
session.SelectCity("aarhus");
Check(session.IncludesCity(null, null, true) && sessionDiscover.Places.Count == catalog.Places.Count && sessionDiscover.Activities.Count == catalog.Activities.Count, "Aarhus catalogue and unmapped legacy plan access remain intact");
session.SelectCity("odense");
Check(!session.IncludesCity(null, null, true), "Unlocated legacy plans are not assigned invented non-Aarhus coordinates");

sessionProvider.Result = new(LocationStatus.Success, new GeoPoint(37.422, -122.084, 20));
sessionMap.FocusKey = "place:" + catalog.Places.First().Id;
sessionMap.Refresh();
Check(await session.LocateAsync(), "Unsupported GPS is still a successful current reference");
Check(session.SelectedCity is null && session.CityName == "Current Location" && session.CitySelectorLabel.StartsWith("Current Location") && session.Reference == sessionProvider.Result.Point && session.UserLocation == sessionProvider.Result.Point, "Unsupported fix has an honest label and actual reference");
Check(sessionMap.FocusKey is null && sessionMap.Results.Count == 0 && sessionDiscover.Places.Count == 0 && sessionDiscover.Activities.Count == 0 && sessionDiscover.Promotions.Count == 0 && sessionDiscover.EmptyMessage.Contains("No local catalogue") && sessionMap.EmptyMessage.Contains("No local catalogue"), "Unsupported GPS removes old focused venue and all bundled local results");
Check(sessionPreferences.Load() is { CityId: null, Latitude: null, Longitude: null }, "Unsupported GPS persists no city and no coordinates");
var unsupportedRestart = new LocationDiscovery(fake, sessionPreferences);
Check(unsupportedRestart.SelectedCity?.Id == "aarhus" && unsupportedRestart.Reference == LocationDiscovery.AarhusCenter && unsupportedRestart.ReferenceKind == DiscoveryReferenceKind.City && unsupportedRestart.ReferenceLabel == "Aarhus City Centre" && unsupportedRestart.UserLocation is null, "Unsupported session restarts at Aarhus without pretending an old fix is current");
var unsupportedReference = session.Reference;
var unsupportedRevision = session.Revision;
sessionProvider.Result = new(LocationStatus.Denied);
Check(!await session.LocateAsync() && session.SelectedCity is null && session.Reference == unsupportedReference && session.UserLocation == unsupportedReference && session.ReferenceKind == DiscoveryReferenceKind.Gps && session.Revision == unsupportedRevision, "Denied retry preserves an existing unsupported GPS session honestly");
sessionProvider.Result = new(LocationStatus.Success, new GeoPoint(double.NaN, 10));
Check(!await session.LocateAsync() && session.Reference == unsupportedReference && session.Revision == unsupportedRevision && session.SelectedCity is null, "Invalid successful provider response cannot replace previous reference or city");
Check(session.SetManualReference(new(37.42, -122.08)), "Explicit manual reference remains available after unsupported GPS");
var manualRestart = new LocationDiscovery(fake, sessionPreferences);
Check(manualRestart.SelectedCity is null && manualRestart.Reference == session.Reference && manualRestart.ReferenceKind == DiscoveryReferenceKind.Manual && manualRestart.CityName == "Selected Location" && manualRestart.UserLocation is null, "Explicit manual point restores its unknown-city context distinctly from GPS");

sessionProvider.Result = new(LocationStatus.Success, new GeoPoint(capital.Latitude, capital.Longitude));
await session.LocateAsync();
Check(sessionPreferences.Load() is { CityId: "copenhagen", Latitude: null, Longitude: null }, "Supported GPS persists detected city without coordinates");
var supportedRestart = new LocationDiscovery(fake, sessionPreferences);
Check(supportedRestart.SelectedCity?.Id == capital.Id && supportedRestart.Reference == new GeoPoint(capital.Latitude, capital.Longitude) && supportedRestart.ReferenceKind == DiscoveryReferenceKind.City && supportedRestart.UserLocation is null, "Supported GPS restarts at detected city's centre without stale GPS marker");
sessionMap.FocusKey = "place:" + catalog.Places.First().Id;
sessionMap.Refresh();
session.SelectCity(capital.Id);
Check(sessionMap.FocusKey is null && sessionMap.Results.Count == 0, "GPS-to-city selection at identical coordinates expires old focus by reference kind");
sessionMap.FocusKey = "place:" + catalog.Places.First().Id;
sessionMap.Refresh();
session.SelectCity("odense");
Check(sessionMap.FocusKey is null && sessionMap.Results.Count == 0, "Manual city context change expires detail focus");
foreach (var status in new[] { LocationStatus.Denied, LocationStatus.Disabled, LocationStatus.Timeout, LocationStatus.Unavailable })
{
    var oldReference = session.Reference;
    var oldCity = session.SelectedCity;
    var oldRevision = session.Revision;
    var oldPreference = sessionPreferences.Load();
    sessionProvider.Result = new(status);
    Check(!await session.LocateAsync() && session.SelectedCity == oldCity && session.Reference == oldReference && session.ReferenceKind == DiscoveryReferenceKind.City && session.Revision == oldRevision && sessionPreferences.Load() == oldPreference && !session.IsBusy, status + " preserves city, reference, revision and preference");
}
var busyProvider = new PendingProvider();
var busySession = new LocationDiscovery(busyProvider);
var revisionBeforeRequest = busySession.Revision;
var busyRequest = busySession.LocateAsync();
Check(busySession.CitySelectorLabel == "Locating… ▾" && !busySession.CanLocate && !busySession.HasLocationError,
    "Location progress stays in the selector without exposing an old error");
Check(busySession.IsBusy && busySession.Revision == revisionBeforeRequest && !await busySession.LocateAsync(), "Busy state does not revise results or allow overlapping location requests");
busyProvider.Completion.SetResult(new(LocationStatus.Denied));
Check(!await busyRequest && !busySession.IsBusy && busySession.Revision == revisionBeforeRequest, "Pending failure completes without a result revision");
Check(busySession.HasLocationError && busySession.CanLocate && busySession.CitySelectorLabel == "Aarhus ▾",
    "Completed denial restores the city selector and exposes feedback without changing the city");
var staleProvider = new PendingProvider();
var staleSession = new LocationDiscovery(staleProvider);
var staleRequest = staleSession.LocateAsync();
staleSession.SetManualReference(new(56.17, 10.22));
var manualRevision = staleSession.Revision;
staleProvider.Completion.SetResult(new(LocationStatus.Success, new(capital.Latitude, capital.Longitude)));
Check(!await staleRequest && staleSession.Reference == new GeoPoint(56.17, 10.22) && staleSession.ReferenceKind == DiscoveryReferenceKind.Manual && staleSession.SelectedCity?.Id == "aarhus" && staleSession.Revision == manualRevision && !staleSession.IsBusy, "Late GPS cannot overwrite newer manual point or advance revision");
Check(!staleSession.HasLocationError, "A superseded GPS request cannot report a failure for the newer manual choice");

var pickerProvider = new PendingProvider();
var pickerPreferences = new FakePreferences();
var pickerSession = new LocationDiscovery(pickerProvider, pickerPreferences);
pickerSession.SelectCity("copenhagen");
var pickerReference = pickerSession.Reference;
var pickerPreference = pickerPreferences.Load();
var pickerRevision = pickerSession.Revision;
var pickerRequest = pickerSession.LocateAsync();
pickerSession.CancelPendingLocationRequest();
Check(!pickerSession.IsBusy && pickerSession.Reference == pickerReference && pickerSession.Revision == pickerRevision && pickerPreferences.Load() == pickerPreference,
    "Opening the manual picker releases GPS progress without changing the existing reference or preferences");
pickerProvider.Completion.SetResult(new(LocationStatus.Success, LocationDiscovery.AarhusCenter));
Check(!await pickerRequest && pickerSession.SelectedCity?.Id == "copenhagen" && pickerSession.Reference == pickerReference && !pickerSession.HasLocationError,
    "GPS completing after the manual picker opens cannot change its city context");
pickerSession.CancelPendingLocationRequest();
Check(pickerSession.Revision == pickerRevision && pickerPreferences.Load() == pickerPreference,
    "Cancelling a picker without confirming a point leaves the previously saved choice intact");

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
