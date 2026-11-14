using System.Globalization;
using CrewHop.Models;
using CrewHop.Services;
using CrewHop.ViewModels;

static class CreationChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        var directory = Path.Combine(Path.GetTempPath(), "crewhop-create-checks-" + Guid.NewGuid());
        var now = new DateTime(2030, 5, 1, 12, 0, 0);
        try
        {
            var catalog = new SampleCatalog();
            var store = new FileCreatedActivityStore(directory);
            var created = new CreatedActivities(catalog, store);
            var form = new CreateActivityViewModel(created) { Date = now.Date.AddDays(1), Time = new(18, 30, 0) };
            check(!await form.SaveAsync(now) && form.ErrorMessage == "Enter an activity name.", "Blank name is rejected");
            form.Name = "Evening walk";
            check(!await form.SaveAsync(now) && form.ErrorMessage == "Enter a meeting location.", "Blank location is rejected");
            form.Location = "Harbour entrance";
            form.Date = now.Date;
            form.Time = new(11, 0, 0);
            check(!await form.SaveAsync(now) && form.ErrorMessage.Contains("future"), "Past date and time are rejected");
            form.Date = null;
            check(!await form.SaveAsync(now) && form.ErrorMessage == "Choose a date and time.", "Missing date is rejected");
            form.Date = now.Date.AddDays(1);
            form.Time = null;
            check(!await form.SaveAsync(now), "Missing time is rejected");
            form.Time = new(18, 30, 0);
            form.Name = new string('a', 101);
            check(!await form.SaveAsync(now), "Overlong name is rejected");
            form.Name = "  Walk & kaffe ☕  ";
            form.Location = new string('a', 201);
            check(!await form.SaveAsync(now), "Overlong location is rejected");
            form.Location = "  Sønderborg harbour  ";
            check(await form.SaveAsync(now) && form.IsSaved && !form.CanEdit, "Valid activity saves once and locks the saved form");
            check(!await form.SaveAsync(now) && catalog.Created.Count == 1, "Repeated save does not create duplicates");
            var record = (await store.ReadAsync()).Single();
            check(record.Name == "Walk & kaffe ☕" && record.Location == "Sønderborg harbour" && record.StartsAt == new DateTime(2030, 5, 2, 18, 30, 0), "All four fields round-trip with Unicode and trimmed text");
            var freshCatalog = new SampleCatalog();
            var restarted = new CreatedActivities(freshCatalog, new FileCreatedActivityStore(directory));
            await restarted.LoadAsync();
            check(freshCatalog.Created.Single().Id == record.Id && freshCatalog.Activities.Select(a => a.Id).Order().SequenceEqual(freshCatalog.SampleActivities.Select(a => a.Id).Append(record.Id).Order()), "Fresh startup restores own activities alongside samples");
            check(new CatalogSearch(freshCatalog).Search("kaffe harbour").Activities.Single().Id == record.Id, "Created name and location are searchable after restart");
            var participation = new ActivityParticipation(freshCatalog, new TestStore(), localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            await participation.SetJoinedAsync("coffee-conversation", true);
            var mine = new MyActivitiesViewModel(participation, restarted, freshCatalog);
            await mine.RefreshAsync();
            mine.Reclassify(new DateTime(2026, 11, 14, 12, 0, 0));
            check(mine.Activities.Count == 2 && mine.Activities[1].IsCreatedByYou, "My activities combines own plans with joined samples");
            var detail = new ActivityDetailViewModel(freshCatalog, participation, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            detail.Load(record.Id);
            check(detail.IsAvailable && !detail.CanChangeParticipation && detail.Activity.IsCreatedByYou && !detail.HasParticipationMessage,
                "Own detail shows ownership without demo participation controls or messages");
            check(await participation.SetJoinedAsync(record.Id, true) is not null, "Created plans cannot acquire demo membership");
            await participation.SetJoinedAsync("coffee-conversation", false);
            await mine.RefreshAsync();
            mine.Reclassify(new DateTime(2026, 11, 14, 12, 0, 0));
            check(mine.Activities.Single().Id == record.Id, "Leaving a sample preserves the user's own plan");

            var second = record with { Id = "local-" + Guid.NewGuid().ToString("N"), Name = "Another plan" };
            await Task.WhenAll(restarted.SaveAsync(second), restarted.SaveAsync(second));
            check((await store.ReadAsync()).Count == 2, "Concurrent saves preserve prior records and deduplicate stable IDs");
            var path = Path.Combine(directory, "created-activities.json");
            var before = await File.ReadAllTextAsync(path);
            Directory.CreateDirectory(path + ".tmp");
            check(await restarted.SaveAsync(second with { Id = "local-" + Guid.NewGuid().ToString("N") }) is not null && await File.ReadAllTextAsync(path) == before && freshCatalog.Created.Count == 2, "Failed file replacement preserves saved and visible activities");
            Directory.Delete(path + ".tmp");
            foreach (var invalid in new[] { "{broken", "{\"Version\":2,\"Activities\":[]}", "{\"Version\":1,\"Activities\":[null]}", "{\"Version\":1,\"Activities\":[{}]}" })
            {
                await File.WriteAllTextAsync(path, invalid);
                var bad = new CreatedActivities(new SampleCatalog(), store);
                check(await bad.SaveAsync(record) is not null && !bad.IsLoaded && await File.ReadAllTextAsync(path) == invalid, "Unreadable creation data cannot be overwritten by a new save");
            }
            var fake = new CreationTestStore { FailWrite = true };
            var retryCatalog = new SampleCatalog();
            var retry = new CreateActivityViewModel(new CreatedActivities(retryCatalog, fake))
                { Name = "Retry plan", Location = "Library", Date = now.Date.AddDays(1), Time = new(10, 0, 0) };
            check(!await retry.SaveAsync(now) && retry.CanEdit && retry.Name == "Retry plan" && retry.Location == "Library" && retryCatalog.Created.Count == 0, "Failed save retains form entries and adds no phantom activity");
            fake.FailWrite = false;
            fake.WriteGate = new(TaskCreationOptions.RunContinuationsAsynchronously);
            var pending = retry.SaveAsync(now);
            check(retry.IsBusy && !await retry.SaveAsync(now), "A second tap is ignored while saving");
            fake.WriteGate.SetResult();
            check(await pending && retryCatalog.Created.Count == 1, "Retry after storage recovery saves one activity");
            await CheckCalendarChange(check, Path.Combine(directory, "calendar"), now);
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }

    private static async Task CheckCalendarChange(Action<bool, string> check, string directory, DateTime now)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            var store = new FileCreatedActivityStore(directory);
            var startsAt = new DateTime(2090, 5, 2, 18, 30, 0);
            var form = new CreateActivityViewModel(new CreatedActivities(new SampleCatalog(), store))
            {
                Name = "Future harbour walk",
                Location = "North pier",
                Date = startsAt.Date,
                Time = startsAt.TimeOfDay
            };
            CultureInfo.CurrentCulture = new CultureInfo("en-US", useUserOverride: false);
            check(await form.SaveAsync(now) && form.SavedSchedule == "Tue, 2 May 2090 · 18:30",
                "A far-future plan saves with the ordinary English schedule");
            var path = Path.Combine(directory, "created-activities.json");
            var before = await File.ReadAllBytesAsync(path);

            CultureInfo.CurrentCulture = new CultureInfo("ar-SA", useUserOverride: false);
            var catalog = new SampleCatalog();
            var restarted = new CreatedActivities(catalog, store);
            check(await restarted.LoadAsync() is null, "A plan outside the active calendar range still loads");
            var result = new CatalogSearch(catalog).Search("future pier").Activities.Single();
            var detail = new ActivityDetailViewModel(catalog, new ActivityParticipation(catalog, new TestStore(), localNow: () => new DateTime(2026, 11, 14, 12, 0, 0)), localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            detail.Load(result.Id);
            var after = await File.ReadAllBytesAsync(path);
            check(detail.IsAvailable && detail.Activity.Schedule == "Tue, 2 May 2090 · 18:30" &&
                form.SavedSchedule == detail.Activity.Schedule && before.SequenceEqual(after),
                "Search, detail and save confirmation display the fallback schedule without changing the saved file");

            var turkish = CultureInfo.CurrentCulture = new CultureInfo("tr-TR", useUserOverride: false);
            check(form.SavedSchedule == startsAt.ToString("ddd, d MMM yyyy · HH:mm", turkish),
                "A supported date keeps the current locale's schedule format");
        }
        finally { CultureInfo.CurrentCulture = originalCulture; }
    }
}

sealed class CreationTestStore : ICreatedActivityStore
{
    public bool FailWrite { get; set; }
    public TaskCompletionSource? WriteGate { get; set; }
    private IReadOnlyList<CreatedActivity> records = [];
    public Task<IReadOnlyList<CreatedActivity>> ReadAsync() => Task.FromResult(records);
    public async Task WriteAsync(IReadOnlyList<CreatedActivity> activities)
    {
        if (FailWrite) throw new IOException("Simulated failure");
        if (WriteGate is not null) await WriteGate.Task;
        records = activities.ToArray();
    }
}
