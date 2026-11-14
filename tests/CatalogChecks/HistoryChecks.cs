using CrewHop.Models;
using CrewHop.Services;
using CrewHop.ViewModels;
using Activity = CrewHop.Models.Activity;

static class HistoryChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        var now = new DateTime(2026, 11, 14, 12, 0, 0);
        check(MyActivitiesViewModel.Classify(new Activity { StartsAt = now.AddTicks(1) }, now) == "Upcoming" &&
            MyActivitiesViewModel.Classify(new Activity { StartsAt = now }, now) == "Past" &&
            MyActivitiesViewModel.Classify(new Activity { StartsAt = now.AddTicks(-1) }, now) == "Past",
            "History uses an inclusive start boundary without claiming attendance");
        check(MyActivitiesViewModel.Classify(new Activity { StartsAt = now.AddDays(1), IsCancelled = true }, now) == "Cancelled" &&
            MyActivitiesViewModel.Classify(new Activity(), now) == "Undated", "Cancellation takes precedence and legacy undated plans remain accessible");
        check(!new Activity { StartsAt = now }.CanJoinAt(now), "New joins are rejected at the start boundary");
        var catalog = new SampleCatalog();
        var store = new CreationTestStore();
        var created = new CreatedActivities(catalog, store);
        var original = new CreatedActivity("local-" + Guid.NewGuid().ToString("N"), "Old plan", now.AddDays(-2),
            "Unknown venue", "legacy-venue", 56, 10, "Keep description", "Legacy category", 9, true, "unavailable-offer");
        await created.SaveAsync(original);
        var form = new CreateActivityViewModel(created);
        form.ApplySimilar(original.ToActivity(), null, now);
        check(form.Date is null && form.Time is null && !form.IsEditing && !form.HasPromotion && form.SimilarNotice.Contains("removed"),
            "Similar drafts clear both schedule fields and explain removal of unavailable offers");
        check(!await form.SaveAsync(now) && form.ErrorMessage == "Choose a date and time.", "Similar draft cannot save without a new schedule");
        form.Date = now.AddDays(1); form.Time = new(18, 0, 0);
        check(await form.SaveAsync(now), "A copied legacy category can be saved with a new schedule");
        var records = await store.ReadAsync();
        var copy = records.Single(a => a.Id != original.Id);
        check(records.Contains(original) && copy.Name == original.Name && copy.Description == original.Description && copy.Category == original.Category &&
            copy.PlaceId == original.PlaceId && copy.Latitude == original.Latitude && copy.Longitude == original.Longitude && copy.Capacity == 9 && !copy.IsCancelled,
            "Similar save gets a new ID and preserves source data, venue references and coordinates without overwriting history");
        form = new CreateActivityViewModel(created);
        var offer = catalog.FindPromotion("student-coffee-break")!;
        form.ApplySimilar(offer.RelatedActivity!, offer, now);
        check(form.PromotionId == offer.Id && form.Date is null, "Known unexpired offer is retained conditionally while date remains unset");
        form.Date = new(2030, 1, 1); form.Time = new(18, 0, 0);
        check(form.PromotionNotice.Contains("will not be retained"), "Copied offer clearly explains removal for the newly chosen date");
        check(await form.SaveAsync(now), "Similar plan can save outside the original offer period");
        var withoutOffer = (await store.ReadAsync()).Single(a => a.StartsAt.Year == 2030);
        check(withoutOffer.PromotionId is null && withoutOffer.PlaceId == offer.PlaceId,
            "Initially valid copied offer is not persisted outside its period and copied venue remains");
        await created.DeleteAsync(withoutOffer.Id);
        var expired = catalog.FindPromotion("board-games-past")!;
        form.ApplySimilar(expired.RelatedActivity!, expired, now);
        check(!form.HasPromotion && form.SimilarNotice.Contains("removed"), "Already expired offers never become active on a copy");
        var history = new MyActivitiesViewModel(new ActivityParticipation(catalog, new TestStore(), localNow: () => new DateTime(2026, 11, 14, 12, 0, 0)), created, catalog);
        var selectionNotifications = 0;
        history.PropertyChanged += (_, _) => selectionNotifications++;
        history.Section = null!; history.Filter = null!; history.Section = "Unknown"; history.Filter = "Unknown";
        history.Section = "Upcoming"; history.Filter = "All";
        check(history.Section == "Upcoming" && history.Filter == "All" && selectionNotifications == 0 && history.EmptyMessage.Length > 0,
            "Picker null, unsupported and unchanged values preserve selection without notifications");
        await history.RefreshAsync(); history.Reclassify(now);
        check(history.Activities.Single().Id == copy.Id, "Upcoming excludes cancelled originals");
        history.Filter = "Joined"; history.Reclassify(now);
        check(history.Activities.Count == 0, "Joined filter excludes owned plans");
        history.Filter = "Created"; history.Section = "Cancelled"; history.Reclassify(now);
        check(history.Activities.Single().Id == original.Id, "Created filter retains original cancelled history");
        await created.SaveAsync(copy with { Id = "local-" + Guid.NewGuid().ToString("N"), Name = "Later plan", StartsAt = now.AddDays(5) });
        await history.RefreshAsync(); history.Section = "Upcoming"; history.Filter = "All"; history.Reclassify(now);
        check(history.Activities.Count == 2 && history.Activities[0].Id == copy.Id && history.Activities.Select(a => a.Id).Distinct().Count() == 2,
            "Upcoming plans sort nearest first with no duplicate IDs");
        history.Section = "Upcoming"; history.Reclassify(now.AddDays(6));
        check(history.Activities.Count == 0, "Visible history reclassifies when time advances");
        history.Section = "Past"; history.Reclassify(now.AddDays(2));
        check(history.Activities.Single().Id == copy.Id, "Elapsed plans move into Past without altering persistence");
    }
}
