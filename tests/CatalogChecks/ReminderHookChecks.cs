using CrewHop.Models;
using CrewHop.Services;

static class ReminderHookChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        var now = new DateTime(2026, 11, 14, 12, 0, 0);
        var store = new CreationTestStore();
        var catalog = new SampleCatalog();
        var callbacks = 0;
        IReadOnlyList<CreatedActivity> observed = [];
        var service = new CreatedActivities(catalog, store, async () => { callbacks++; observed = await store.ReadAsync(); });
        var plan = new CreatedActivity("local-" + Guid.NewGuid().ToString("N"), "Reminder plan", now.AddDays(2), "Library");
        check(await service.SaveAsync(plan) is null && callbacks == 1 && observed.Single() == plan,
            "Create reminder hook observes the durably saved activity");
        var edited = plan with { StartsAt = now.AddDays(3) };
        check(await service.UpdateAsync(edited) is null && callbacks == 2 && observed.Single().StartsAt == edited.StartsAt,
            "Schedule edit reminder hook runs after the updated schedule is durable");
        check(await service.SetCancelledAsync(plan.Id, true) is null && callbacks == 3 && observed.Single().IsCancelled,
            "Cancellation reminder hook observes persisted cancellation");
        store.FailWrite = true;
        check(await service.DeleteAsync(plan.Id) is not null && callbacks == 3 && (await store.ReadAsync()).Count == 1,
            "Failed activity write does not call reminder hook or alter saved state");
        check(await service.UpdateAsync(edited with { Name = "Unsaved edit" }) is not null &&
            await service.SetCancelledAsync(plan.Id, false) is not null &&
            await service.SaveAsync(plan with { Id = "local-" + Guid.NewGuid().ToString("N") }) is not null && callbacks == 3,
            "Failed create, edit and cancellation writes never dispatch reminder updates");
        store.FailWrite = false;
        check(await service.DeleteAsync(plan.Id) is null && callbacks == 4 && observed.Count == 0,
            "Delete reminder hook observes removal from durable storage");
        var brokenHook = new CreatedActivities(catalog, store, () => throw new InvalidOperationException("Reminder unavailable"));
        check(await brokenHook.SaveAsync(plan) is null && (await store.ReadAsync()).Single() == plan,
            "Reminder hook failure does not invalidate a successful activity save");

        var joinedStore = new TestStore();
        callbacks = 0;
        IReadOnlyCollection<string> joinedObserved = [];
        var participation = new ActivityParticipation(catalog, joinedStore,
            async () => { callbacks++; joinedObserved = await joinedStore.ReadAsync(); }, () => now);
        check(await participation.SetJoinedAsync("coffee-conversation", true) is null && callbacks == 1 && joinedObserved.Contains("coffee-conversation"),
            "Join reminder hook observes durably saved membership");
        joinedStore.FailWrite = true;
        check(await participation.SetJoinedAsync("coffee-conversation", false) is not null && callbacks == 1 && (await joinedStore.ReadAsync()).Contains("coffee-conversation"),
            "Failed membership write does not call reminder hook or remove saved membership");
        joinedStore.FailWrite = false;
        check(await participation.SetJoinedAsync("coffee-conversation", false) is null && callbacks == 2 && joinedObserved.Count == 0,
            "Leave reminder hook observes durably removed membership");
        var brokenJoinHook = new ActivityParticipation(catalog, joinedStore,
            () => throw new InvalidOperationException("Reminder unavailable"), () => now);
        check(await brokenJoinHook.SetJoinedAsync("coffee-conversation", true) is null && (await joinedStore.ReadAsync()).Contains("coffee-conversation"),
            "Reminder hook failure does not invalidate a successful join");
    }
}
