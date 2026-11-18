using CrewHop.Services;
using CrewHop.ViewModels;

static class PersonalDiscoveryChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        var catalog = new SampleCatalog();
        var bowling = catalog.SampleActivities.Single(a => a.Id == "bowling-together");
        var now = bowling.StartsAt!.Value.AddDays(-1);
        var search = new CatalogSearch(catalog);
        var discover = new DiscoverViewModel(catalog) { SelectedCategory = "Bowling" };
        var map = new MapPageViewModel(catalog, search) { SelectedCategory = "Bowling", Query = "bowling" };
        var participation = new ActivityParticipation(catalog, new TestStore(), localNow: () => now);
        var createdStore = new CreationTestStore();
        var created = new CreatedActivities(catalog, createdStore);
        var mine = new MyActivitiesViewModel(participation, created, catalog);

        // The discovery surfaces must all point at the same example and its existing offer.
        var offer = catalog.FindPromotion("student-bowling")!;
        check(ReferenceEquals(discover.Activities.Single(), bowling) &&
            ReferenceEquals(search.Search("bowling", "Bowling").Activities.Single(), bowling) &&
            bowling.PromotionLabel == offer.Title,
            "General discovery cards share the bowling record and show its illustrative offer before joining");
        map.Select("activity:bowling-together");
        check(map.HasSelection && map.Selected is { HasCoordinates: true } marker &&
            ReferenceEquals(marker.Activity, bowling) && marker.PromotionText.Contains(offer.Title),
            "The bowling marker shares the activity and reports its illustrative offer");
        map.IsMap = false;
        check(map.IsList && map.Results.Single().Route == "activity-details?id=bowling-together",
            "The same bowling result opens its stable activity details in List view");

        await mine.RefreshAsync();
        check(mine.SavedActivities.Count == 0, "General demonstrations start outside personal activity history");
        var detail = new ActivityDetailViewModel(catalog, participation, localNow: () => now);
        detail.Load(map.Results.Single().Id);
        await detail.RefreshParticipationAsync();
        await detail.ToggleParticipationAsync();
        await mine.RefreshAsync();
        mine.Filter = "Joined";
        mine.Reclassify(now);
        check(ReferenceEquals(mine.Activities.Single(), bowling) && ReferenceEquals(discover.Activities.Single(), bowling),
            "Joining a discovered activity adds the existing record to personal Joined while preserving discovery");
        mine.Filter = "Created";
        mine.Reclassify(now);
        check(mine.Activities.Count == 0 && (await createdStore.ReadAsync()).Count == 0,
            "Joining an example does not create an owned activity or a duplicate saved record");

        await detail.ToggleParticipationAsync();
        await mine.RefreshAsync();
        map.Refresh();
        check(mine.SavedActivities.Count == 0 && !bowling.IsJoined &&
            ReferenceEquals(map.Results.Single().Activity, bowling) && catalog.SampleActivities.Count == 16,
            "Leaving removes the personal relationship while preserving the original general catalogue and map result");

        var form = new CreateActivityViewModel(created);
        form.ApplyPromotion(offer);
        form.Date = now.AddDays(1).Date;
        form.Time = new(19, 0, 0);
        check(await form.SaveAsync(now), "An activity created from the bowling offer saves separately from the general example");
        var id = catalog.Created.Single().Id;
        var reopenedCatalog = new SampleCatalog();
        var reopened = new CreatedActivities(reopenedCatalog, createdStore);
        await reopened.LoadAsync();
        var saved = reopenedCatalog.Created.Single();
        check(saved.Id == id && saved.PromotionLabel == offer.Title &&
            reopenedCatalog.Activities.Count(a => a.Id == id) == 1,
            "Reloading a promotion-created plan exposes its label on the single shared catalog record");
        var edit = new CreateActivityViewModel(reopened);
        await edit.LoadForEditAsync(id);
        edit.Name = "Another name for our bowling plan";
        check(await edit.SaveAsync(now) && reopenedCatalog.Created.Single().PromotionLabel == offer.Title,
            "Editing a promoted plan preserves its offer label in discovery");
        edit = new CreateActivityViewModel(reopened);
        await edit.LoadForEditAsync(id);
        edit.RemovePromotion();
        check(await edit.SaveAsync(now) && !reopenedCatalog.Created.Single().HasPromotionLabel &&
            reopenedCatalog.FindActivity(bowling.Id)!.PromotionLabel == offer.Title,
            "Removing a saved plan's promotion clears its label while retaining the general example's offer");
    }
}
