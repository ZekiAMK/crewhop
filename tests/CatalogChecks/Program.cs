using System.Globalization;
using CrewHop.Services;
using CrewHop.ViewModels;

var catalog = new SampleCatalog();
var search = new CatalogSearch(catalog);
var checks = 0;
void Check(bool condition, string description)
{
    if (!condition)
        throw new Exception(description);
    Console.WriteLine($"PASS: {description}");
    checks++;
}

foreach (var query in new string?[] { null, "", "  \t " })
{
    var all = search.Search(query);
    Check(all.Places.Select(p => p.Id).Order().SequenceEqual(catalog.Places.Select(p => p.Id).Order()) && all.Activities.Select(a => a.Id).Order().SequenceEqual(catalog.Activities.Select(a => a.Id).Order()), "Empty search returns the full sample catalog");
}
Check(search.Search("  STREET  Brammersgade ").Places.Single().Id == "sample-kitchen", "Names ignore case and surrounding whitespace");
Check(search.Search("cafés").Places.Any(p => p.Id == "sample-kitchen") && search.Search("cafés").Places.All(p => p.Category == "Cafés"), "Café category is searchable and includes preserved venue");
Check(search.Search("coffee break").Places.Single().Id == "sample-kitchen", "Place descriptions are searchable");
Check(search.Search("Salling Strøget").Places.Single().Id == "sample-clothing", "Place areas are searchable");
Check(search.Search("coffee newcomers").Activities.Single().Id == "coffee-conversation", "Terms can match across name and description");
Check(search.Search("quiet coursework").Activities.Single().Id == "study-company", "Activity descriptions are searchable");
Check(search.Search("cafe newcomers").Activities.Single().Id == "coffee-conversation", "Unaccented cafe matches café");
Check(search.Search("football 21").Activities.Single().Id == "friendly-kickabout", "Category and dated schedule can be combined");
var originalCulture = CultureInfo.CurrentCulture;
try
{
    CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
    Check(search.Search("STREET Brammersgade").Places.Single().Id == "sample-kitchen", "English sample search works under the phone's Turkish locale");
}
finally { CultureInfo.CurrentCulture = originalCulture; }
Check(search.Search("coffee barber").Activities.Count == 0 && search.Search("coffee barber").Places.Count == 0,
    "Unrelated words must all match the same record");

var vm = new SearchViewModel(search);
var notifications = 0;
vm.PropertyChanged += (_, _) => notifications++;
vm.Query = "zzzz-no-match";
Check(vm.IsEmpty && !vm.HasPlaces && !vm.HasActivities && notifications == 1, "No matches updates the empty state");
vm.Query = "coffee";
Check(vm.HasActivities && vm.HasPlaces && vm.ResultsSummary.Contains($"{vm.Activities.Count} activit"), "Groups and singular count update with results");
vm.Query = "";
Check(vm.Places.Select(p => p.Id).Order().SequenceEqual(catalog.Places.Select(p => p.Id).Order()) && vm.Activities.Select(a => a.Id).Order().SequenceEqual(catalog.Activities.Select(a => a.Id).Order()) && !vm.IsEmpty, "Clearing search restores both groups");
Check(vm.Groups.SelectMany(group => group).SequenceEqual(vm.Places.Cast<object>().Concat(vm.Activities)), "Virtual search groups retain every original result once in display order");
Check(vm.Groups.Select(group => group.Name).SequenceEqual(new[] { "Places", "Activities" }), "Search groups label place and activity sections");
vm.Query = "zzzz-no-match";
Check(vm.Groups.Count == 0, "Empty search exposes no empty groups to native list");
vm.Query = "";
var previousNotifications = notifications;
vm.Query = "";
Check(notifications == previousNotifications, "An unchanged query does not refresh results");

var placeDetail = new PlaceDetailViewModel(catalog);
var activityDetail = new ActivityDetailViewModel(catalog, new ActivityParticipation(catalog, new TestStore(), localNow: () => new DateTime(2026, 11, 14, 12, 0, 0)), localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
foreach (var place in catalog.Places)
{
    placeDetail.Load(place.Id);
    Check(placeDetail.IsAvailable && ReferenceEquals(placeDetail.Place, place) && place.Details.Length > 0,
        $"Place ID resolves the correct details: {place.Id}");
}
foreach (var activity in catalog.Activities)
{
    activityDetail.Load(activity.Id);
    Check(activityDetail.IsAvailable && ReferenceEquals(activityDetail.Activity, activity) && activity.Description.Length > 0,
        $"Activity ID resolves the correct details: {activity.Id}");
}
foreach (var id in new string?[] { null, "", "missing", "../sample-kitchen" })
{
    placeDetail.Load(id);
    activityDetail.Load(id);
    Check(placeDetail.IsMissing && activityDetail.IsMissing && placeDetail.Place.Name == "" && activityDetail.Activity.Name == "",
        "Invalid IDs show missing state and clear previously selected details");
}
Check(catalog.Places.Select(p => p.Id).Distinct().Count() == catalog.Places.Count &&
    catalog.Activities.Select(a => a.Id).Distinct().Count() == catalog.Activities.Count, "Detail route IDs are unique");

var discover = new DiscoverViewModel(catalog) { SelectedCategory = "Barbershops" };
Check(discover.Places.Select(p => p.Id).Order().SequenceEqual(catalog.Places.Where(p => p.Category == "Barbershops").Select(p => p.Id).Order()) && discover.Places.Any(p => p.Id == "sample-barber"), "Barbershop category returns exactly its catalog members");
discover.SelectedCategory = "All";
Check(discover.Places.Select(p => p.Id).Order().SequenceEqual(catalog.Places.Select(p => p.Id).Order()), "Resetting the category still restores every place");
Check(discover.FeaturedPlaces.Concat(discover.OtherPlaces).Select(p => p.Id).Order()
    .SequenceEqual(discover.Places.Select(p => p.Id).Order()), "Featured and other sections contain every place exactly once");
var offer = discover.Promotions.Single(p => p.Id == "student-coffee-break");
Check(ReferenceEquals(catalog.FindPlace(offer.PlaceId), offer.Place) &&
    ReferenceEquals(catalog.FindActivity(offer.ActivityId), offer.RelatedActivity), "Offer routes resolve the shared sample place and activity");
discover.SelectedCategory = "Barbershops";
Check(!discover.HasFeaturedPlaces && discover.OtherPlaces.Any(p => p.Id == "sample-barber"),
    "Place category filtering excludes unrelated featured places");
discover.SelectedCategory = catalog.FindPlace("sample-kitchen")!.Category;
Check(discover.FeaturedPlaces.Any(p => p.Id == "sample-kitchen") && discover.Promotions.Contains(offer) && discover.Places.Select(p => p.Id).Distinct().Count() == discover.Places.Count,
    "Venue category restores its featured place and offer without duplicates");
placeDetail.Load(offer.PlaceId);
activityDetail.Load(offer.ActivityId);
Check(placeDetail.Promotions.Contains(offer) && activityDetail.Promotions.Contains(offer),
    "Place and activity details share the matching offer");
placeDetail.Load(catalog.Places.First(p => !catalog.Promotions.Any(promo => promo.PlaceId == p.Id)).Id);
activityDetail.Load(catalog.Activities.First(a => !catalog.Promotions.Any(promo => promo.ActivityId == a.Id)).Id);
Check(!placeDetail.HasPromotions && !activityDetail.HasPromotions, "Unrelated details never inherit a previous offer");
placeDetail.Load("missing");
activityDetail.Load("missing");
Check(!placeDetail.HasPromotions && !activityDetail.HasPromotions, "Missing detail routes clear related offers");
Console.WriteLine($"{checks} catalog checks passed.");
SnapshotChecks.Run(catalog, Check);
await ParticipationChecks.Run(Check);
await PersonalDiscoveryChecks.Run(Check);
await CreationChecks.Run(Check);
await ActivityManagementChecks.Run(Check);
await PromotionChecks.Run(Check);
await LocationChecks.Run(Check);
await HistoryChecks.Run(Check);
await ReminderHookChecks.Run(Check);
await ProfileSeedChecks.Run(Check);
await UxChecks.Run(Check);
Console.WriteLine($"{checks} total checks passed.");
