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
            var profile = new ProfileViewModel(mine, catalog);
            profile.RefreshSummary(now);
            check(profile.Upcoming.Single().Id == saved.Id && profile.Summary.Contains("1 created") && profile.Summary.Contains("0 joined"),
                "Profile previews actual saved upcoming plans with no fabricated participation");
            profile.RefreshSummary(now.AddDays(2));
            check(profile.IsEmpty && profile.Summary.Contains("1 past"), "Profile history uses the same time boundary as My activities");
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
            var example = catalog.SampleActivities.First();
            check(example.ContentNotice == "Example activity" && example.AttendanceLabel.StartsWith("Example participants:"),
                "Illustrative activity and participant counts stay clearly labelled");
            await CheckProfileExamples(Path.Combine(directory, "profile"), check);
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }

    private static async Task CheckProfileExamples(string directory, Action<bool, string> check)
    {
        var catalog = new SampleCatalog();
        var createdStore = new FileCreatedActivityStore(directory);
        var joinedStore = new FileJoinedActivityStore(directory);
        var reminderUpdates = 0;
        Task ReminderUpdate()
        {
            reminderUpdates++;
            return Task.CompletedTask;
        }

        var now = new DateTime(2026, 12, 31, 23, 59, 59);
        var local = new CreatedActivity("local-" + Guid.NewGuid().ToString("N"), "Saved plan", now.AddDays(7), "Library");
        const string joinedId = "coffee-conversation";
        await createdStore.WriteAsync([local]);
        await joinedStore.WriteAsync([joinedId]);
        var created = new CreatedActivities(catalog, createdStore, ReminderUpdate);
        var participation = new ActivityParticipation(catalog, joinedStore, ReminderUpdate);
        var mine = new MyActivitiesViewModel(participation, created, catalog);
        var profile = new ProfileViewModel(mine, catalog);

        await profile.RefreshAsync();
        var sharedActivities = catalog.Activities.ToArray();
        var originalSchedules = sharedActivities.Select(a => a.Schedule).ToArray();
        await profile.RefreshAsync();
        foreach (var reference in new[] { now, now.AddYears(2).AddSeconds(1) })
        {
            profile.RefreshSummary(reference);
            check(profile.CreatedExamples.Count == 5 && profile.JoinedExamples.Count == 5 && profile.PastExamples.Count == 5,
                "Profile has five Created, five Joined and five Past examples");
            var upcoming = profile.CreatedExamples.Concat(profile.JoinedExamples);
            check(upcoming.All(a => MyActivitiesViewModel.Classify(a, reference) == "Upcoming") &&
                profile.PastExamples.All(a => MyActivitiesViewModel.Classify(a, reference) == "Past"),
                "Profile examples remain correctly dated across a year boundary and in later years");
            var examples = upcoming.Concat(profile.PastExamples).ToArray();
            check(examples.Select(a => a.Id).Distinct().Count() == 15 &&
                examples.All(a => catalog.FindActivity(a.Id) is null && !a.IsCreatedByYou && !a.IsJoined && a.ParticipantCount == 0),
                "Profile examples have separate IDs without saved membership or fictional attendees");
            check(examples.All(a => catalog.FindActivity(a.Id["profile-example-".Length..]) is Activity sample &&
                catalog.FindPlace(a.PlaceId)?.Name == a.Location && a.Category == sample.Category &&
                a.StartsAt is DateTime start && a.DisplaySchedule == CreatedActivity.FormatSchedule(start)),
                "Profile example cards show catalogue venues and categories with their own formatted dates and times");
        }

        profile.RefreshSummary(now);
        check(profile.Upcoming.Single().Id == local.Id && profile.Summary == "1 created - 1 joined locally - 1 past" &&
            mine.SavedActivities.Select(a => a.Id).ToHashSet().SetEquals([local.Id, joinedId]),
            "Profile examples leave the actual saved summary and upcoming preview intact");
        var detail = new ActivityDetailViewModel(catalog, participation);
        detail.Load(profile.Upcoming.Single().Id);
        check(detail.IsAvailable && detail.Activity.Id == local.Id, "The real Profile preview still resolves its activity details");
        check(catalog.Activities.SequenceEqual(sharedActivities) && catalog.Activities.Select(a => a.Schedule).SequenceEqual(originalSchedules),
            "Refreshing Profile examples does not change the shared catalogue or its fixed schedules");
        check((await createdStore.ReadAsync()).Single() == local && (await joinedStore.ReadAsync()).SequenceEqual([joinedId]) &&
            reminderUpdates == 0, "Refreshing Profile examples preserves both saved activity files and never invokes reminder updates");
    }
}
