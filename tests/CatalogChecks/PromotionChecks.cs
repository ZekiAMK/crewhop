using CrewHop.Models;
using CrewHop.Services;
using CrewHop.ViewModels;

static class PromotionChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        var catalog = new SampleCatalog();
        var nearby = new CrewHop.Services.Location.LocationDiscovery(new UnavailableLocationProvider());
        var discover = new DiscoverViewModel(catalog, nearby) { SelectedCategory = "Barbershops" };
        nearby.Radius = "Within 1 km";
        nearby.Sort = "Nearest first";
        discover.Refresh();
        var filteredPlaces = discover.Places.Select(p => p.Id).ToArray();
        discover.ShowingStudentDeals = true;
        check(discover.ShowingStudentDeals && !discover.ShowingPlaces && discover.Promotions.Count == 6 &&
            discover.Promotions.SequenceEqual(catalog.Promotions), "Student deals exposes every offer independently of retained place filters");
        discover.ShowingStudentDeals = false;
        check(discover.ShowingPlaces && discover.SelectedCategory == "Barbershops" && nearby.Radius == "Within 1 km" &&
            nearby.Sort == "Nearest first" && discover.Places.Select(p => p.Id).SequenceEqual(filteredPlaces),
            "Returning to Places preserves category, radius, sort and results");
        var detail = new PromotionDetailViewModel(catalog);
        check(detail.IsMissing && detail.CreateActivityRoute == "", "Unloaded promotion detail cannot create an activity");
        foreach (var offer in catalog.Promotions)
        {
            var draft = new CreateActivityViewModel(new CreatedActivities(catalog, new FileCreatedActivityStore(Path.GetTempPath())));
            draft.ApplyPromotion(offer);
            check(draft.PromotionId == offer.Id && draft.SelectedPlace?.Id == offer.PlaceId && draft.Name == offer.Title && draft.Category == offer.SuggestedCategory,
                "Every discoverable deal prefills its own activity draft: " + offer.Id);
            var first = offer.ValidFrom.ToDateTime(TimeOnly.MinValue);
            var last = offer.ValidUntil.ToDateTime(new TimeOnly(23,59,59));
            check(offer.AppliesOn(first) && offer.AppliesOn(last) && !offer.AppliesOn(first.AddDays(-1)) && !offer.AppliesOn(last.AddDays(1)),
                "Promotion period includes both boundaries: " + offer.Id);
            detail.Load(offer.Id, offer.ValidUntil.AddDays(1));
            check(detail.IsAvailable && detail.Availability == "Example period ended" && detail.PeriodNotice.Contains("ended") && detail.CreateActivityRoute.Contains(offer.Id),
                "Expired example remains actionable with a clear warning: " + offer.Id);
            detail.Load(offer.Id, offer.ValidFrom.AddDays(-1));
            check(detail.Availability.Contains("starts") && detail.PeriodNotice.Contains("not started"), "Future period is not presented as active: " + offer.Id);
            check(detail.VenueRoute == "place-details?id=" + Uri.EscapeDataString(offer.PlaceId), "Promotion links its stable venue: " + offer.Id);
        }
        detail.Load("missing");
        check(detail.IsMissing && detail.Promotion is null && detail.Availability == "" && detail.PeriodNotice == "" && detail.CreateActivityRoute == "" && detail.VenueRoute == "",
            "Unknown promotion clears stale detail and navigation state");

        var directory = Path.Combine(Path.GetTempPath(), "crewhop-promotion-" + Guid.NewGuid());
        try
        {
            var offer = catalog.FindPromotion("student-bowling")!;
            var service = new CreatedActivities(catalog, new FileCreatedActivityStore(directory));
            var form = new CreateActivityViewModel(service);
            form.ApplyPromotion(offer);
            check(!Directory.Exists(directory) && catalog.Created.Count == 0, "Opening a promotion creation draft never writes or publishes an activity");
            check(form.PromotionId == offer.Id && form.SelectedPlace!.Id == offer.PlaceId && form.Category == offer.SuggestedCategory && form.Name == offer.Title,
                "Promotion prefill supplies venue, category, suggestion and stable association");
            var now = offer.ValidFrom.AddDays(-1).ToDateTime(TimeOnly.MinValue);
            form.Date = offer.ValidFrom.AddDays(1).ToDateTime(TimeOnly.MinValue); form.Time = new(18,30,0);
            form.Name = "Our own bowling plan"; form.Description = "Meet outside, then check lane availability."; form.CapacityText = "5";
            check(await form.SaveAsync(now), "Edited promotion draft saves through ordinary local creation");
            var saved = (await new FileCreatedActivityStore(directory).ReadAsync()).Single();
            check(saved.PromotionId == offer.Id && saved.PlaceId == offer.PlaceId && saved.Latitude == offer.Place.Latitude && saved.Longitude == offer.Place.Longitude
                && saved.Name == "Our own bowling plan" && saved.Category == offer.SuggestedCategory,
                "Promotion and venue references persist alongside editable plan fields and exact coordinates");
            var freshCatalog = new SampleCatalog();
            var fresh = new CreatedActivities(freshCatalog, new FileCreatedActivityStore(directory));
            check(await fresh.LoadAsync() is null, "Fresh service reloads promotion-created plan");
            var activity = freshCatalog.FindActivity(saved.Id)!;
            check(activity.PromotionId == offer.Id && freshCatalog.PromotionsForActivity(activity.Id).Single().Id == offer.Id
                && freshCatalog.FindPlace(activity.PlaceId)!.Id == offer.PlaceId,
                "Reloaded activity resolves the same promotion and venue without copying business records");
            var map = new MapPageViewModel(freshCatalog, new CatalogSearch(freshCatalog)); map.Refresh();
            var pin = map.Results.Single(r => r.Key == "activity:" + saved.Id);
            check(pin.HasCoordinates && pin.Latitude == offer.Place.Latitude && pin.Longitude == offer.Place.Longitude
                && pin.Route == "activity-details?id=" + saved.Id,
                "Promotion-created plan is marker eligible and routes to its own details at its venue");
            var edit = new CreateActivityViewModel(fresh); await edit.LoadForEditAsync(saved.Id); edit.Description = "Updated meeting notes";
            check(await edit.SaveAsync(now) && (await fresh.FindAsync(saved.Id))!.PromotionId == offer.Id && (await fresh.FindAsync(saved.Id))!.PlaceId == offer.PlaceId,
                "Editing meeting details preserves both stable associations");
            var outside = new CreateActivityViewModel(fresh); outside.ApplyPromotion(offer);
            var changes = 0; outside.PropertyChanged += (_,_) => changes++;
            outside.Date = offer.ValidUntil.AddDays(1).ToDateTime(TimeOnly.MinValue);
            check(changes > 0 && outside.PromotionNotice.Contains("outside"), "Changing the activity date immediately publishes an out-of-period warning");
            var unchanged = changes; outside.Date = outside.Date;
            check(changes == unchanged, "Unchanged date does not emit redundant form notifications");
            var remove = new CreateActivityViewModel(fresh); await remove.LoadForEditAsync(saved.Id); remove.RemovePromotion();
            check(await remove.SaveAsync(now) && (await fresh.FindAsync(saved.Id))!.PromotionId is null && (await fresh.FindAsync(saved.Id))!.PlaceId == offer.PlaceId,
                "Explicitly removing an offer preserves the venue and saves the removal");
            await fresh.UpdateAsync(saved);
            var venueEdit = new CreateActivityViewModel(fresh); await venueEdit.LoadForEditAsync(saved.Id); venueEdit.SelectedPlace = freshCatalog.FindPlace("dokk1");
            check(await venueEdit.SaveAsync(now) && (await fresh.FindAsync(saved.Id))!.PromotionId is null && (await fresh.FindAsync(saved.Id))!.PlaceId == "dokk1",
                "Explicit incompatible venue selection clears the offer and saves the new venue");
            await fresh.UpdateAsync(saved with { PromotionId = "retired-offer", PlaceId = "retired-venue" });
            var unknown = new CreateActivityViewModel(fresh); await unknown.LoadForEditAsync(saved.Id); unknown.Name = "Keep old references";
            check(await unknown.SaveAsync(now) && (await fresh.FindAsync(saved.Id))!.PromotionId == "retired-offer" && (await fresh.FindAsync(saved.Id))!.PlaceId == "retired-venue",
                "Unavailable legacy promotion and venue IDs survive an unrelated edit");
            check(freshCatalog.PromotionsForActivity(saved.Id).Count == 0, "Unavailable promotion is not replaced with an unrelated offer");
            Console.WriteLine("Promotion journey checks passed.");
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true); }
    }
    private sealed class UnavailableLocationProvider : CrewHop.Services.Location.ILocationProvider
    {
        public Task<CrewHop.Services.Location.LocationResult> LocateAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new CrewHop.Services.Location.LocationResult(CrewHop.Services.Location.LocationStatus.Unavailable));
    }
}
