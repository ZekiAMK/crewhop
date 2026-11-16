using CrewHop.Services;
using CrewHop.ViewModels;

static class ParticipationChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        var directory = Path.Combine(Path.GetTempPath(), "crewhop-checks-" + Guid.NewGuid());
        try
        {
            var store = new FileJoinedActivityStore(directory);
            var catalog = new SampleCatalog();
            var participation = new ActivityParticipation(catalog, store, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            check(await participation.LoadAsync() is null && participation.JoinedActivities.Count == 0, "First launch starts with no joined activities");
            var detail = new ActivityDetailViewModel(catalog, participation, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            detail.Load("coffee-conversation");
            await detail.RefreshParticipationAsync();
            await detail.ToggleParticipationAsync();
            check(detail.Activity.IsJoined && detail.ActionText == "Leave activity" && detail.Activity.DisplayParticipantCount == 5, "Join updates detail action and shared participant count");
            await participation.SetJoinedAsync("coffee-conversation", true);
            check(detail.Activity.DisplayParticipantCount == 5, "Repeated join does not inflate attendance");
            await Task.WhenAll(participation.SetJoinedAsync("friendly-kickabout", true), participation.SetJoinedAsync("study-company", true));
            var restarted = new ActivityParticipation(new SampleCatalog(), new FileJoinedActivityStore(directory), localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            await restarted.LoadAsync();
            check(restarted.JoinedActivities.Count == 3, "Concurrent joins survive a fresh service and file read");
            await restarted.SetJoinedAsync("coffee-conversation", false);
            var afterLeave = new ActivityParticipation(new SampleCatalog(), store, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            await afterLeave.LoadAsync();
            check(afterLeave.JoinedActivities.Count == 2 && afterLeave.JoinedActivities.All(a => a.Id != "coffee-conversation"), "Leaving persists without removing other choices");
            var mine = new MyActivitiesViewModel(afterLeave, new CreatedActivities(catalog, new CreationTestStore()), catalog);
            await mine.RefreshAsync();
            mine.Reclassify(new DateTime(2026, 11, 14, 12, 0, 0));
            check(mine.ShowResults && !mine.IsEmpty && mine.Activities.Count == 2, "My activities loads persisted membership");
            foreach (var activity in mine.Activities) await afterLeave.SetJoinedAsync(activity.Id, false);
            await mine.RefreshAsync();
            mine.Reclassify(new DateTime(2026, 11, 14, 12, 0, 0));
            check(mine.IsEmpty && mine.Summary == "Upcoming · 0 activities", "Leaving all activities restores the empty state");
            check(await afterLeave.SetJoinedAsync("missing", true) is not null, "Unknown activity cannot be joined");
            await store.WriteAsync(["future-activity"]);
            var future = new ActivityParticipation(new SampleCatalog(), store, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            await future.SetJoinedAsync("coffee-conversation", true);
            check((await store.ReadAsync()).Contains("future-activity"), "Unavailable catalog IDs are preserved for future app versions");

            var path = Path.Combine(directory, "joined-activities.json");
            foreach (var invalid in new[] { "{broken", "{\"Version\":2,\"ActivityIds\":[]}", "{\"Version\":1,\"ActivityIds\":[null]}" })
            {
                await File.WriteAllTextAsync(path, invalid);
                var invalidService = new ActivityParticipation(new SampleCatalog(), store, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
                check(await invalidService.SetJoinedAsync("coffee-conversation", true) is not null && !invalidService.IsLoaded && await File.ReadAllTextAsync(path) == invalid,
                    "Unreadable or unsupported saved data is reported and never overwritten");
            }
            await store.WriteAsync(["coffee-conversation"]);
            var before = await File.ReadAllTextAsync(path);
            Directory.CreateDirectory(path + ".tmp");
            var blocked = new ActivityParticipation(new SampleCatalog(), store, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            check(await blocked.SetJoinedAsync("coffee-conversation", false) is not null && blocked.JoinedActivities.Count == 1 && await File.ReadAllTextAsync(path) == before,
                "Failed file replacement preserves disk and displayed choices");
            Directory.Delete(path + ".tmp");
            check(await blocked.SetJoinedAsync("coffee-conversation", false) is null, "A failed save can be retried");

            var testStore = new TestStore();
            await testStore.WriteAsync(["coffee-conversation"]);
            testStore.FailRead = true;
            var failureCatalog = new SampleCatalog();
            var failureService = new ActivityParticipation(failureCatalog, testStore, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            var failureDetail = new ActivityDetailViewModel(failureCatalog, failureService, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            failureDetail.Load("coffee-conversation");
            check(!failureDetail.HasParticipationMessage && failureDetail.ParticipationMessage.Length == 0,
                "Detail hides the participation message before reading the saved choice");
            await failureDetail.RefreshParticipationAsync();
            check(failureDetail.NeedsLoadRetry && !failureDetail.CanChangeParticipation, "Load failure disables changes and offers retry");
            check(!failureDetail.HasParticipationMessage && failureDetail.ParticipationMessage.Length == 0,
                "A failed read leaves the participation message hidden");
            var failedMine = new MyActivitiesViewModel(failureService, new CreatedActivities(failureCatalog, new CreationTestStore()), failureCatalog);
            await failedMine.RefreshAsync();
            check(failedMine.HasError && !failedMine.IsEmpty && !failedMine.ShowResults, "Load failure is not shown as an empty saved list");
            testStore.FailRead = false;
            await failureDetail.RefreshParticipationAsync();
            check(failureDetail.HasParticipationMessage && failureDetail.ParticipationMessage.StartsWith("Joined locally", StringComparison.Ordinal),
                "A successful retry shows the stored joined status");
            testStore.FailWrite = true;
            await failureDetail.ToggleParticipationAsync();
            check(failureDetail.HasError && failureDetail.Activity.IsJoined && failureDetail.CanChangeParticipation, "Failed save keeps original state and allows retry");
            testStore.FailWrite = false;
            testStore.WriteGate = new(TaskCreationOptions.RunContinuationsAsynchronously);
            var firstTap = failureDetail.ToggleParticipationAsync();
            await failureDetail.ToggleParticipationAsync();
            check(failureDetail.IsBusy && !failureDetail.CanChangeParticipation, "Repeated taps are ignored during a save");
            testStore.WriteGate.SetResult();
            await firstTap;
            check(!failureDetail.Activity.IsJoined && !failureDetail.HasError, "Retry saves successfully after storage recovers");
            Console.WriteLine("Participation checks passed.");
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true); }
    }
}

sealed class TestStore : IJoinedActivityStore
{
    public bool FailRead { get; set; }
    public bool FailWrite { get; set; }
    public TaskCompletionSource? WriteGate { get; set; }
    private string[] ids = [];
    public Task<IReadOnlyCollection<string>> ReadAsync() => FailRead
        ? throw new IOException("Simulated read failure")
        : Task.FromResult<IReadOnlyCollection<string>>(ids);
    public async Task WriteAsync(IReadOnlyCollection<string> activityIds)
    {
        if (FailWrite) throw new IOException("Simulated write failure");
        if (WriteGate is not null) await WriteGate.Task;
        ids = activityIds.ToArray();
    }
}
