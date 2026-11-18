using CrewHop.Models;
using CrewHop.Services;

static class ProfileSeedChecks
{
    private static readonly DateTime Now = new(2026, 11, 18, 18, 0, 0);
    private static readonly DateTime Late = Now.AddYears(1);

    public static async Task Run(Action<bool, string> check)
    {
        var directory = Path.Combine(Path.GetTempPath(), "crewhop-profile-seed-" + Guid.NewGuid().ToString("N"));
        try
        {
            await InitialAndMutationChecks(Path.Combine(directory, "initial"), check);
            await PreservationChecks(Path.Combine(directory, "preserve"), check);
            await FallbackChecks(Path.Combine(directory, "fallback"), check);
            await FailureChecks(Path.Combine(directory, "failure"), check);
            foreach (var failure in new[] { "created", "joined", "complete" })
                await ReplayChecks(Path.Combine(directory, failure), failure, check);
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    private static async Task InitialAndMutationChecks(string directory, Action<bool, string> check)
    {
        var fixture = new Fixture(directory, Now);
        var original = fixture.Catalog.SampleActivities.Select(a => (a.Id, a.StartsAt)).ToArray();
        // The first two screens can load simultaneously through the same initialization gate.
        var loadErrors = await Task.WhenAll(fixture.Participation.LoadAsync(), fixture.Created.LoadAsync());
        var initial = (await fixture.Journal.ReadAsync())!;
        check(loadErrors.All(error => error is null) && initial.Complete &&
            fixture.Catalog.Created.Count(a => a.StartsAt > Now) == 5 &&
            fixture.Catalog.Created.Count(a => a.StartsAt < Now) == 5 &&
            fixture.Participation.JoinedActivities.Count == 5 &&
            fixture.Participation.JoinedActivities.All(a => a.StartsAt > Now && a.IsSample),
            "Both personal loaders share one durable 5 created, 5 joined and 5 past setup");
        check(fixture.Catalog.SampleActivities.Select(a => (a.Id, a.StartsAt)).SequenceEqual(original) &&
            initial.AdditionalOccurrences.Length == 0 &&
            fixture.Catalog.SampleActivities.Any(a => !a.IsJoined && a.CanJoinAt(Now)),
            "A current catalogue uses existing general activities and leaves discovery joinable");
        check(fixture.Reconciles == 0 && initial.SuppressedReminderIds.Length == 15 &&
            fixture.Catalog.Created.All(a => a.HasCoordinates && a.PlaceId is not null) &&
            fixture.Catalog.Created.Any(a => a.HasPromotionLabel),
            "Seed setup keeps mapped venues and applicable offers and suppresses all fifteen reminders");

        var created = initial.CreatedActivities.First(a => a.StartsAt > Now);
        var joined = initial.JoinedIds[0];
        check(await fixture.Participation.SetJoinedAsync(joined, false) is null &&
            (await fixture.Journal.ReadAsync())!.SuppressedReminderIds.Contains(joined),
            "Leaving a seeded activity keeps its reminder suppressed");
        var failingParticipation = new ActivityParticipation(fixture.Catalog, new FailingJoined(fixture.JoinedStore),
            localNow: () => Now, initializeProfile: fixture.Seed.EnsureAsync, userChanged: fixture.Seed.EnableRemindersAsync);
        check(await failingParticipation.SetJoinedAsync(joined, true) is not null &&
            (await fixture.Journal.ReadAsync())!.SuppressedReminderIds.Contains(joined),
            "A failed join write cannot enable a seeded reminder");
        check(await fixture.Participation.SetJoinedAsync(joined, true) is null &&
            !(await fixture.Journal.ReadAsync())!.SuppressedReminderIds.Contains(joined),
            "Rejoining a seeded activity enables its reminder");
        var failedCreated = new CreatedActivities(fixture.Catalog, new FailingCreated(fixture.CreatedStore),
            initializeProfile: fixture.Seed.EnsureAsync, userChanged: fixture.Seed.EnableRemindersAsync);
        check(await failedCreated.UpdateAsync(created with { Name = "Unsaved title" }) is not null &&
            (await fixture.Journal.ReadAsync())!.SuppressedReminderIds.Contains(created.Id),
            "A failed activity write cannot enable a seeded reminder");
        var edited = created with { Name = "Updated local title" };
        check(await fixture.Created.UpdateAsync(edited) is null &&
            (await fixture.CreatedStore.ReadAsync()).Contains(edited) &&
            !(await fixture.Journal.ReadAsync())!.SuppressedReminderIds.Contains(created.Id),
            "A saved edit enables that activity's reminder and retains its identity");
        var restored = initial.CreatedActivities.First(a => a.Id != created.Id && a.StartsAt > Now);
        check(await fixture.Created.SetCancelledAsync(restored.Id, true) is null &&
            (await fixture.Journal.ReadAsync())!.SuppressedReminderIds.Contains(restored.Id) &&
            await fixture.Created.SetCancelledAsync(restored.Id, false) is null &&
            !(await fixture.Journal.ReadAsync())!.SuppressedReminderIds.Contains(restored.Id),
            "Cancellation keeps a seeded reminder suppressed and an explicit restore enables it");

        check(await fixture.Created.DeleteAsync(created.Id) is null &&
            await fixture.Participation.SetJoinedAsync(joined, false) is null, "Seeded records support normal removal");
        var restarted = new Fixture(directory, Late);
        await restarted.Created.LoadAsync();
        await restarted.Participation.LoadAsync();
        var persisted = (await restarted.Journal.ReadAsync())!;
        check(restarted.Catalog.Created.Count == 9 && restarted.Catalog.Created.All(a => a.StartsAt < Late) &&
            restarted.Participation.JoinedActivities.Count == 4 &&
            restarted.Catalog.FindActivity(joined) is { IsJoined: false } &&
            persisted.Anchor == initial.Anchor && persisted.CreatedActivities.SequenceEqual(initial.CreatedActivities) &&
            persisted.JoinedIds.SequenceEqual(initial.JoinedIds) && restarted.Reconciles == 0,
            "Restart and a later clock neither resurrect removed relationships nor reschedule any initial records");
    }

    private static async Task PreservationChecks(string directory, Action<bool, string> check)
    {
        var fixture = new Fixture(directory, Now);
        var existing = new CreatedActivity("local-" + Guid.NewGuid().ToString("N"), "User's own plan",
            Now.AddDays(-3), "User's meeting point", Description: "Original note", IsCancelled: true);
        string[] existingJoins = ["dinner-company", "language-table", "legacy-activity"];
        await fixture.CreatedStore.WriteAsync([existing]);
        await fixture.JoinedStore.WriteAsync(existingJoins);
        await fixture.Seed.EnsureAsync();
        var state = (await fixture.Journal.ReadAsync())!;
        var records = await fixture.CreatedStore.ReadAsync();
        var joins = await fixture.JoinedStore.ReadAsync();
        check(records.Count == 11 && records.Contains(existing) && joins.Count == 8 && existingJoins.All(joins.Contains) &&
            !state.JoinedIds.Intersect(existingJoins).Any(),
            "Initial setup preserves prior records, cancellation, current and historical joins, and unknown IDs");
    }

    private static async Task FallbackChecks(string directory, Action<bool, string> check)
    {
        var fixture = new Fixture(directory, Late);
        var originals = fixture.Catalog.SampleActivities.Select(a => (a.Id, a.StartsAt)).ToArray();
        await fixture.Participation.LoadAsync();
        var added = fixture.Participation.JoinedActivities.ToArray();
        await fixture.Created.LoadAsync();
        var state = (await fixture.Journal.ReadAsync())!;
        check(added.Length == 5 && state.AdditionalOccurrences.Length == 6 &&
            added.All(a => a.IsJoined && a.StartsAt > Late && ReferenceEquals(a, fixture.Catalog.FindActivity(a.Id))) &&
            fixture.Catalog.SampleActivities.Any(a => !a.IsJoined && a.CanJoinAt(Late)),
            "Fallback seeds five dated joins, preserves their loaded objects, and leaves one general activity available");
        check(fixture.Catalog.SampleActivities.Take(16).Select(a => (a.Id, a.StartsAt)).SequenceEqual(originals) &&
            state.AdditionalOccurrences.All(o => fixture.Catalog.FindActivity(o.Id) is { HasCoordinates: true } occurrence &&
                fixture.Catalog.FindActivity(o.SourceActivityId) is { } source && occurrence.PlaceId == source.PlaceId &&
                occurrence.Latitude == source.Latitude && occurrence.Longitude == source.Longitude &&
                occurrence.Category == source.Category && occurrence.StartsAt == o.StartsAt),
            "Additional occurrences use existing category and map metadata while preserving the original catalogue");
        var restarted = new Fixture(directory, Late);
        var extra = state.AdditionalOccurrences.Single(o => !state.JoinedIds.Contains(o.Id));
        check(await restarted.Participation.SetJoinedAsync(extra.Id, true) is null &&
            restarted.Participation.JoinedActivities.Count == 6 && restarted.Reconciles == 1 &&
            restarted.Catalog.SampleActivities.Select(a => a.Id).Distinct().Count() == 22,
            "Participation restores fallback discovery before validating a direct join after restart");
    }

    private static async Task ReplayChecks(string directory, string failure, Action<bool, string> check)
    {
        var first = new Fixture(directory, Now, failure);
        check(await first.Created.LoadAsync() is not null && !first.Created.IsLoaded &&
            (await first.Journal.ReadAsync()) is { Complete: false }, $"Failure at {failure} leaves a pending seed journal");
        var pending = (await first.Journal.ReadAsync())!;
        var createdBeforeRetry = await first.CreatedStore.ReadAsync();
        var joinedBeforeRetry = await first.JoinedStore.ReadAsync();
        check(createdBeforeRetry.Count == (failure == "created" ? 0 : 10) &&
            joinedBeforeRetry.Count == (failure == "complete" ? 5 : 0),
            $"Failure at {failure} preserves exactly the committed portion");

        var retry = new Fixture(directory, Late);
        var errors = await Task.WhenAll(retry.Created.LoadAsync(), retry.Participation.LoadAsync());
        var complete = (await retry.Journal.ReadAsync())!;
        check(errors.All(e => e is null) && complete.Complete &&
            pending.CreatedActivities.SequenceEqual(await retry.CreatedStore.ReadAsync()) &&
            pending.JoinedIds.Order().SequenceEqual((await retry.JoinedStore.ReadAsync()).Order()) &&
            pending.Anchor == complete.Anchor && retry.Reconciles == 0,
            $"Retry after {failure} reuses the same IDs and dates without duplicate writes or alarms");
    }

    private static async Task FailureChecks(string directory, Action<bool, string> check)
    {
        foreach (var badFile in new[] { "created-activities.json", "joined-activities.json", "profile-seed.json" })
        {
            var instanceDirectory = Path.Combine(directory, badFile);
            var fixture = new Fixture(instanceDirectory, Now);
            Directory.CreateDirectory(instanceDirectory);
            var path = Path.Combine(instanceDirectory, badFile);
            const string invalid = "{";
            await File.WriteAllTextAsync(path, invalid);
            check(await fixture.Created.LoadAsync() is not null && await fixture.Participation.LoadAsync() is not null &&
                await File.ReadAllTextAsync(path) == invalid && Directory.GetFiles(instanceDirectory).Length == 1,
                $"{badFile} read failure leaves all storage untouched");
        }

        var activationDirectory = Path.Combine(directory, "activation");
        var fixtureWithActivation = new Fixture(activationDirectory, Now);
        await fixtureWithActivation.Created.LoadAsync();
        var initial = (await fixtureWithActivation.Journal.ReadAsync())!;
        var statePath = Path.Combine(activationDirectory, "profile-seed.json");
        var validJson = await File.ReadAllTextAsync(statePath);
        await File.WriteAllTextAsync(statePath, validJson.Replace("\"Complete\":true,", "", StringComparison.Ordinal));
        var corruptedRestart = new Fixture(activationDirectory, Now);
        check(await corruptedRestart.Created.LoadAsync() is not null &&
            (await corruptedRestart.CreatedStore.ReadAsync()).SequenceEqual(initial.CreatedActivities),
            "A structurally valid journal missing the completion flag cannot be replayed");
        await File.WriteAllTextAsync(statePath, validJson);

        var created = initial.CreatedActivities[0];
        fixtureWithActivation.JournalAdapter.FailActivation = true;
        check(await fixtureWithActivation.Created.UpdateAsync(created with { Name = "Durable edit" }) is null &&
            (await fixtureWithActivation.CreatedStore.ReadAsync()).Any(a => a.Name == "Durable edit") &&
            fixtureWithActivation.Reconciles == 0 &&
            (await fixtureWithActivation.Journal.ReadAsync())!.SuppressedReminderIds.Contains(created.Id),
            "A failed suppression update leaves the edit durable and skips reminder reconciliation");
        fixtureWithActivation.JournalAdapter.FailActivation = false;
        await fixtureWithActivation.Seed.RetryPendingActivationsAsync();
        var recovered = (await fixtureWithActivation.Journal.ReadAsync())!;
        check(!recovered.SuppressedReminderIds.Contains(created.Id) && recovered.SuppressedReminderIds.Length == 14 &&
            recovered.CreatedActivities.SequenceEqual(initial.CreatedActivities),
            "Reminder activation retry persists only the changed suppression and preserves provenance");
    }

    private sealed class Fixture
    {
        public SampleCatalog Catalog { get; } = new();
        public FileCreatedActivityStore CreatedStore { get; }
        public FileJoinedActivityStore JoinedStore { get; }
        public FileProfileSeedStore Journal { get; }
        public FailingJournal JournalAdapter { get; }
        public ProfileSeedService Seed { get; }
        public CreatedActivities Created { get; }
        public ActivityParticipation Participation { get; }
        public int Reconciles { get; private set; }

        public Fixture(string directory, DateTime now, string? fail = null)
        {
            CreatedStore = new(directory);
            JoinedStore = new(directory);
            Journal = new(directory);
            JournalAdapter = new(Journal, fail == "complete");
            Seed = new(Catalog, fail == "created" ? new FailingCreated(CreatedStore) : CreatedStore,
                fail == "joined" ? new FailingJoined(JoinedStore) : JoinedStore, JournalAdapter, () => now);
            Created = new(Catalog, CreatedStore, ReconcileAsync, Seed.EnsureAsync, Seed.EnableRemindersAsync);
            Participation = new(Catalog, JoinedStore, ReconcileAsync, () => now, Seed.EnsureAsync, Seed.EnableRemindersAsync);
        }

        private Task ReconcileAsync()
        {
            Reconciles++;
            return Task.CompletedTask;
        }
    }

    private sealed class FailingCreated(ICreatedActivityStore inner) : ICreatedActivityStore
    {
        public Task<IReadOnlyList<CreatedActivity>> ReadAsync() => inner.ReadAsync();
        public Task WriteAsync(IReadOnlyList<CreatedActivity> activities) => throw new IOException("Created write failed.");
    }

    private sealed class FailingJoined(IJoinedActivityStore inner) : IJoinedActivityStore
    {
        public Task<IReadOnlyCollection<string>> ReadAsync() => inner.ReadAsync();
        public Task WriteAsync(IReadOnlyCollection<string> ids) => throw new IOException("Joined write failed.");
    }

    private sealed class FailingJournal(IProfileSeedStore inner, bool failComplete) : IProfileSeedStore
    {
        public bool FailActivation { get; set; }
        public Task<ProfileSeedState?> ReadAsync() => inner.ReadAsync();
        public Task WriteAsync(ProfileSeedState state)
        {
            if (state.Complete && (failComplete || FailActivation)) throw new IOException("Journal write failed.");
            return inner.WriteAsync(state);
        }
    }
}
