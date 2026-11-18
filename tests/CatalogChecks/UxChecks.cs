using CrewHop.Models;
using CrewHop.Services;
using CrewHop.ViewModels;

static class UxChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        var directory = Path.Combine(Path.GetTempPath(), "crewhop-place-ux-" + Guid.NewGuid());
        var now = new DateTime(2030, 5, 1, 12, 0, 0);
        try
        {
            var catalog = new SampleCatalog();
            var created = new CreatedActivities(catalog, new FileCreatedActivityStore(directory));
            var participation = new ActivityParticipation(catalog, new TestStore());
            var form = new CreateActivityViewModel(created);
            var gym = catalog.Places.First(p => p.Category == "Fitness & Sports");
            form.ApplyPlace(catalog.Places.First(p => p.Category == "Caf\u00e9s"));
            check(form.Category == "Coffee meetup", "Cafe place suggests a coffee meetup category");
            form.ApplyPromotion(catalog.Promotions.First());
            form.ApplyPlace(gym);
            check(form.SelectedPlace == gym && form.Location == gym.Name && form.Category == "Gym session" && !form.HasPromotion,
                "Place draft selects its venue, suggests category and never retains a promotion");
            form.Name = "Workout partner"; form.Description = "Bring water";
            form.Date = now.AddDays(1).Date; form.Time = new TimeSpan(18, 0, 0);
            check(await form.SaveAsync(now), "Place-based activity saves through the existing activity store");
            var saved = catalog.Created.Single();
            check(saved.PlaceId == gym.Id && saved.Latitude == gym.Latitude && saved.Longitude == gym.Longitude && saved.PromotionId is null,
                "Place-created activity retains its venue coordinates without a promotion");
            var reloadedCatalog = new SampleCatalog();
            var reloaded = new CreatedActivities(reloadedCatalog, new FileCreatedActivityStore(directory));
            await reloaded.LoadAsync();
            var edit = new CreateActivityViewModel(reloaded);
            check(await edit.LoadForEditAsync(saved.Id) && edit.SelectedPlace?.Id == gym.Id && !edit.HasPromotion,
                "Place association survives restart and editing");
            var similar = new CreateActivityViewModel(reloaded);
            similar.ApplySimilar(reloadedCatalog.Created.Single(), null, now);
            check(similar.SelectedPlace?.Id == gym.Id && !similar.HasPromotion && similar.Date is null,
                "Creating a similar place plan preserves the venue and requests a fresh schedule");
            var mine = new MyActivitiesViewModel(participation, created, catalog);
            await mine.RefreshAsync();
            var profile = new ProfileViewModel(mine);
            profile.RefreshSummary(now);
            check(profile.Upcoming.Single().Id == saved.Id && profile.SavedCount == 1 &&
                profile.Created.Single().Id == saved.Id && profile.Joined.Count == 0,
                "Profile previews actual saved upcoming plans with no fabricated participation");
            profile.RefreshForTime(saved.StartsAt!.Value);
            check(profile.IsEmpty && profile.Past.Single().Id == saved.Id && profile.Past.Single().IsCreatedByYou && profile.Created.Count == 0,
                "At its scheduled start, a visible plan moves to Past and retains its Created relationship");
            var osm = catalog.Places.First(p => p.DataSource.Contains("OpenStreetMap"));
            check(!osm.HasAbout && osm.Description.Length > 0 && osm.Details.Length > 0 && osm.LocationSourceUrl.Length > 0,
                "OSM boilerplate is omitted from presentation while source metadata stays intact");
            var football = catalog.SampleActivities.Single(a => a.Id == "friendly-kickabout");
            check(football.DisplayDescription.Contains("not a football pitch") && !football.DisplayDescription.Contains("Fictional demo only")
                && football.Description.Contains("Fictional demo only"), "Display descriptions retain meeting caveats and untouched source text");
            var offer = catalog.Promotions.First();
            check(!offer.DisplayDescription.Contains("not offered or endorsed") && offer.Description.Contains("not offered or endorsed")
                && !offer.DisplayConditions.Contains("No redeemable entitlement"), "Offer display omits only repeated shared boilerplate");
            var personal = new Activity { IsCreatedByYou = true, Description = football.Description };
            check(personal.DisplayDescription == personal.Description, "Personal activity descriptions are never stripped");
            check(saved.CardParticipationSummary == "1 participant · Created by you" &&
                football.CardParticipationSummary == "8 / 14 places",
                "Shared cards show a count and the local relationship without repeated prototype labels");
            await CheckProfileActivities(Path.Combine(directory, "profile"), check);
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }

    private static async Task CheckProfileActivities(string directory, Action<bool, string> check)
    {
        const string joinedId = "coffee-conversation";
        const string joinedPastId = "language-table";
        const string discoveryId = "dinner-company";
        const string undatedId = "undated-test";
        var now = new DateTime(2026, 11, 18, 10, 0, 0);
        var catalog = new SampleCatalog();
        var undated = new Activity { Id = undatedId, Name = "Undated test plan" };
        catalog.PublishProfileSeedOccurrences(catalog.SampleActivities.Append(undated).ToArray());
        var createdStore = new FileCreatedActivityStore(directory);
        var joinedStore = new FileJoinedActivityStore(directory);
        var local = new CreatedActivity("local-" + Guid.NewGuid().ToString("N"), "Local plan", now.AddHours(1), "Library");
        var localLater = new CreatedActivity("local-" + Guid.NewGuid().ToString("N"), "Later local plan", now.AddDays(5), "Library");
        var past = new CreatedActivity("local-" + Guid.NewGuid().ToString("N"), "Previous plan", now.AddDays(-2), "Library");
        var cancelled = new CreatedActivity("local-" + Guid.NewGuid().ToString("N"), "Cancelled plan",
            now.AddDays(-1), "Library", IsCancelled: true);
        await createdStore.WriteAsync([local, localLater, past, cancelled]);
        await joinedStore.WriteAsync([joinedId, joinedPastId, undatedId]);
        var created = new CreatedActivities(catalog, createdStore);
        var participation = new ActivityParticipation(catalog, joinedStore, localNow: () => now);
        var mine = new MyActivitiesViewModel(participation, created, catalog);
        var profile = new ProfileViewModel(mine);

        async Task Refresh()
        {
            await profile.RefreshAsync();
            profile.RefreshSummary(now);
        }

        await Refresh();
        check(profile.Created.Select(a => a.Id).SequenceEqual([local.Id, localLater.Id]) &&
            profile.Joined.Single().Id == joinedId && profile.Past.Select(a => a.Id).SequenceEqual([joinedPastId, past.Id]) &&
            profile.Past.Any(a => a.IsCreatedByYou) && profile.Past.Any(a => a.IsJoined),
            "Profile groups upcoming Created, upcoming Joined and Past without overlapping IDs");
        check(profile.SavedCount == 7 && profile.UpcomingCount == 3 && profile.PastCount == 2 &&
            profile.CancelledCount == 1 && profile.UndatedCount == 1 &&
            profile.Created.Concat(profile.Joined).Concat(profile.Past).Select(a => a.Id).Distinct().Count() == 5 &&
            mine.SavedActivities.Select(a => a.Id).ToHashSet().SetEquals(
                [local.Id, localLater.Id, joinedId, joinedPastId, past.Id, cancelled.Id, undatedId]),
            "Profile counts each personal record once while My Activities retains undated and cancelled records");
        check(profile.Summary == "7 activities" && profile.CreatedLink == "Created\n2" &&
            profile.JoinedLink == "Joined\n1" && profile.PastLink == "Past\n2" &&
            profile.Upcoming.Select(a => a.Id).SequenceEqual([local.Id, joinedId, localLater.Id]),
            "Profile navigation counts and nearest upcoming plans use the same data");

        profile.SelectGroup(ProfileActivityGroup.Created);
        check(profile.GroupActivities == profile.Created, "Created navigation uses the upcoming owned records");
        profile.SelectGroup(ProfileActivityGroup.Joined);
        var detail = new ActivityDetailViewModel(catalog, participation);
        detail.Load(profile.GroupActivities.Single().Id);
        check(detail.IsAvailable && ReferenceEquals(detail.Activity, catalog.FindActivity(joinedId)) &&
            detail.Activity.IsJoined && detail.Activity.CardParticipationSummary == "5 / 8 places · Joined",
            "Joined cards open the original shared discovery record with the local relationship");

        profile.RefreshForTime(local.StartsAt);
        check(profile.Created.Single().Id == localLater.Id && profile.Past.First().Id == local.Id &&
            profile.Past.First().IsCreatedByYou, "Exactly at its start an owned plan moves to Past and remains owned");
        profile.RefreshForTime(catalog.FindActivity(joinedId)!.StartsAt!.Value);
        profile.SelectGroup(ProfileActivityGroup.Past);
        detail.Load(profile.GroupActivities.First().Id);
        check(profile.Joined.Count == 0 && detail.IsAvailable && detail.Activity.Id == joinedId &&
            detail.Activity.IsJoined && profile.SavedCount == 7,
            "A joined plan moves to Past at its start while keeping its stable discovery ID and relationship");

        var joined = await participation.SetJoinedAsync(discoveryId, true);
        await Refresh();
        check(joined is null && profile.Joined.Select(a => a.Id).SequenceEqual([discoveryId, joinedId]) &&
            profile.Upcoming.Select(a => a.Id).SequenceEqual([local.Id, discoveryId, joinedId]),
            "Returning from joining adds the relationship and recalculates the three nearest plans");
        var left = await participation.SetJoinedAsync(discoveryId, false);
        await Refresh();
        check(left is null && profile.Joined.Single().Id == joinedId &&
            catalog.FindActivity(discoveryId) is { IsJoined: false },
            "Returning from leaving removes only the personal relationship");

        var extra = new CreatedActivity("local-" + Guid.NewGuid().ToString("N"), "New plan", now.AddMinutes(30), "Library");
        var saved = await created.SaveAsync(extra);
        await Refresh();
        check(saved is null && profile.Created.First().Id == extra.Id && profile.Upcoming.First().Id == extra.Id &&
            profile.SavedCount == 8, "Returning from creation updates Profile counts, groups and preview");
        var edited = await created.UpdateAsync(extra with { StartsAt = now.AddDays(-4) });
        await Refresh();
        check(edited is null && profile.Created.All(a => a.Id != extra.Id) &&
            profile.Past.Any(a => a.Id == extra.Id && a.IsCreatedByYou),
            "Returning from editing a schedule moves the same plan between groups");
        var deleted = await created.DeleteAsync(extra.Id);
        await Refresh();
        check(deleted is null && profile.Past.All(a => a.Id != extra.Id) && profile.SavedCount == 7,
            "Returning from deletion removes the record from Profile counts and history");

        var reopenedCatalog = new SampleCatalog();
        var reopenedCreated = new CreatedActivities(reopenedCatalog, createdStore);
        var failedStore = new TestStore { FailRead = true };
        await failedStore.WriteAsync([joinedId, joinedPastId]);
        var incompleteParticipation = new ActivityParticipation(reopenedCatalog, failedStore);
        var reopened = new ProfileViewModel(new MyActivitiesViewModel(incompleteParticipation, reopenedCreated, reopenedCatalog));
        await reopened.RefreshAsync();
        reopened.RefreshSummary(now);
        check(reopened.HasError && !reopened.ShowSummary && reopened.ShowGroups && reopened.ShowGroupActivities &&
            reopened.GroupActivities.Count == 2 && reopened.HasUpcoming && !reopened.IsEmpty &&
            reopened.CreatedLink == "Created",
            "Partial load exposes the available records without publishing incomplete counts or an empty status");
        reopened.SelectGroup(ProfileActivityGroup.Joined);
        check(!reopened.GroupIsEmpty, "An unreadable Joined group does not claim to be empty");
        failedStore.FailRead = false;
        await reopened.RefreshAsync();
        reopened.RefreshSummary(now);
        check(reopened.ShowSummary && !reopened.HasError && reopened.CreatedLink == "Created\n2" &&
            reopened.GroupActivities.Single().Id == joinedId && reopened.Past.Any(a => a.Id == joinedPastId),
            "Retry exposes complete counts and correctly filters the reloaded relationships");
    }
}
