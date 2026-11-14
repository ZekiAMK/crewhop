using CrewHop.Models;
using CrewHop.Services;
using CrewHop.ViewModels;

static class LocationChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        var catalog = new SampleCatalog();
        check(catalog.City == "Aarhus, Denmark" && catalog.Places.All(p => p.HasCoordinates && p.LocationSourceUrl.StartsWith("https://") && p.DataSource.Length > 0), "Aarhus venues carry valid positions and explicit provenance");
        foreach (var activity in catalog.SampleActivities)
        {
            var place = catalog.FindPlace(activity.PlaceId);
            check(place is not null && activity.Latitude == place.Latitude && activity.Longitude == place.Longitude && activity.IsSample, "Fictional activities reuse real venue coordinates");
        }
        var search = new CatalogSearch(catalog);
        foreach (var category in catalog.Categories)
        {
            var result = search.Search("", category);
            // The UI passes these same record objects to both views; marker eligibility adds no copies.
            check(result.Places.All(p => ReferenceEquals(p, catalog.FindPlace(p.Id))) && result.Activities.All(a => ReferenceEquals(a, catalog.FindActivity(a.Id))), "Filtered map/list results retain catalog identity");
        }
        check(search.Search("", "Events & Activities").Places.Count == 0 && search.Search("", "Events & Activities").Activities.Select(a => a.Id).Order().SequenceEqual(catalog.SampleActivities.Select(a => a.Id).Order()), "Activity category excludes place markers");
        check(search.Search("Borggade 9").Places.Single().Id == "sample-barber", "Verified addresses participate in search");
        var map = new MapPageViewModel(catalog, search);
        var fitRequests = 0;
        map.FiltersChanged += (_, _) => fitRequests++;
        map.Refresh();
        check(fitRequests == 0, "Refreshing map data does not request a camera reset");
        check(map.Results.Count == catalog.Places.Count + catalog.Activities.Count && map.PinCount == map.Results.Count, "Map and list share all located catalog results");
        check(map.MappedLocationCount == catalog.Places.Select(p => (p.Latitude, p.Longitude)).Distinct().Count(), "Mapped venue and activity records share their actual catalog positions");
        map.Select("place:sample-kitchen");
        check(map.SelectionGroup.Any(r => r.Key == "place:sample-kitchen") && map.SelectionGroup.Any(r => r.Key == "activity:coffee-conversation") && map.SelectionGroup.All(r => r.Latitude == catalog.FindPlace("sample-kitchen")!.Latitude && r.Longitude == catalog.FindPlace("sample-kitchen")!.Longitude), "Coincident place and activity remain individually selectable");
        map.SelectedCategory = "Barbershops";
        check(map.Selected is null && map.Results.Any(r => r.Key == "place:sample-barber") && map.Results.Where(r => !r.IsActivity).Select(r => r.Id).Order().SequenceEqual(catalog.Places.Where(p => p.Category == "Barbershops").Select(p => p.Id).Order()), "Changing filters clears stale marker selection");
        map.Query = "Borggade";
        check(map.Results.Count == search.Search("Borggade", "Barbershops").Places.Count, "Map results apply the same query and category search");
        check(fitRequests == 2, "Each category or query change requests framing once");
        map.Query = "Borggade";
        map.SelectedCategory = "Barbershops";
        map.IsMap = false;
        map.IsMap = true;
        map.Refresh();
        check(fitRequests == 2, "Same filters, Map/List switching and refresh preserve the user's camera");
        check(!GeoCoordinates.IsValid(double.NaN, 10) && !GeoCoordinates.IsValid(56, double.PositiveInfinity) && !GeoCoordinates.IsOptionalPairValid(56, null) && !GeoCoordinates.IsValid(90, 10) && !GeoCoordinates.IsValid(-90, 10), "Invalid, nonfinite, polar and partial coordinates are rejected");
        var directory = Path.Combine(Path.GetTempPath(), "crewhop-location-checks-" + Guid.NewGuid());
        try
        {
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, "created-activities.json");
            var legacy = "{\"Version\":1,\"Activities\":[{\"Id\":\"local-00000000000000000000000000000001\",\"Name\":\"Old plan\",\"StartsAt\":\"2030-05-02T18:00:00\",\"Location\":\"Sønderborg harbour\"}]}";
            await File.WriteAllTextAsync(path, legacy);
            var before = await File.ReadAllBytesAsync(path);
            var created = new CreatedActivities(catalog, new FileCreatedActivityStore(directory));
            var loadError = await created.LoadAsync();
            var after = await File.ReadAllBytesAsync(path);
            check(loadError is null && before.SequenceEqual(after) && !catalog.Created.Single().HasCoordinates && catalog.Created.Single().Location == "Sønderborg harbour", "Loading legacy v1 plans preserves bytes, city and unmapped position");
            map.Query = "";
            map.SelectedCategory = "Events & Activities";
            check(map.HasUnmapped && map.Results.Select(r => r.Id).Order().SequenceEqual(catalog.Activities.Select(a => a.Id).Order()) && map.PinCount == catalog.SampleActivities.Count(a => a.HasCoordinates), "Unmapped legacy activity remains in shared results without an invented pin");
            check(map.Results.Single(r => r.Activity?.IsCreatedByYou == true).IsUnmapped && map.MappedLocationCount == catalog.SampleActivities.Where(a => a.HasCoordinates).Select(a => (a.Latitude,a.Longitude)).Distinct().Count(),
                "Legacy plan remains unmapped while located demos retain their catalog positions");
            var form = new CreateActivityViewModel(created) { Name = "Museum plan", SelectedPlace = catalog.FindPlace("aros"), Date = new DateTime(2030, 5, 2), Time = new TimeSpan(18, 0, 0) };
            check(await form.SaveAsync(new DateTime(2030, 5, 1)), "Known-place activity saves without manual coordinates");
            var saved = catalog.Created.Single(a => a.Name == "Museum plan");
            check(saved.PlaceId == "aros" && saved.Latitude == catalog.FindPlace("aros")!.Latitude && saved.HasCoordinates, "Known-place activity retains its venue and position");
            var invalid = new CreateActivityViewModel(created) { Name = "Invalid pin", Location = "New location", LatitudeText = "56", LongitudeText = "NaN", Date = new DateTime(2030, 5, 2), Time = new TimeSpan(18, 0, 0) };
            check(!await invalid.SaveAsync(new DateTime(2030, 5, 1)) && invalid.ErrorMessage.Contains("coordinates"), "Creation form rejects invalid manual positions");
            invalid.LatitudeText = "90";
            invalid.LongitudeText = "10";
            check(!await invalid.SaveAsync(new DateTime(2030, 5, 1)), "Creation form rejects polar positions outside street tile coverage");
            invalid.LatitudeText = "56.15";
            invalid.LongitudeText = "10.21";
            check(await invalid.SaveAsync(new DateTime(2030, 5, 1)), "Creation form accepts an explicit valid manual position");
            var roundTrip = (await new FileCreatedActivityStore(directory).ReadAsync()).Single(a => a.Name == "Invalid pin");
            check(roundTrip.PlaceId is null && roundTrip.Latitude == 56.15 && roundTrip.Longitude == 10.21, "Manual coordinates round-trip without an invented venue association");
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }
}
