using CrewHop.Models;
using CrewHop.Services;
using CrewHop.ViewModels;

static class ActivityManagementChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        var directory = Path.Combine(Path.GetTempPath(), "crewhop-management-" + Guid.NewGuid());
        Directory.CreateDirectory(directory);
        try
        {
            var id = "local-" + Guid.NewGuid().ToString("N");
            var path = Path.Combine(directory, "created-activities.json");
            var legacy = $$"""{"Version":1,"Activities":[{"Id":"{{id}}","Name":"Legacy plan","StartsAt":"2020-01-02T18:00:00","Location":"Old meeting point","PlaceId":"retired-venue","Latitude":56.15,"Longitude":10.20}]}""";
            await File.WriteAllTextAsync(path, legacy);
            var before = await File.ReadAllBytesAsync(path);
            var catalog = new SampleCatalog();
            var service = new CreatedActivities(catalog, new FileCreatedActivityStore(directory));
            var loadError = await service.LoadAsync();
            var afterLoad = await File.ReadAllBytesAsync(path);
            check(loadError is null && before.SequenceEqual(afterLoad), "Loading legacy activities preserves file bytes");
            var record = (await service.FindAsync(id))!;
            check(record.Description == "" && record.Category == "Your activity" && record.Capacity is null && !record.IsCancelled && record.PromotionId is null,
                "Version 1 records receive optional defaults");
            check(record.PlaceId == "retired-venue" && record.StartsAt.Kind == DateTimeKind.Unspecified && record.StartsAt.Year == 2020, "Unknown venue and past local clock survive load");
            check(catalog.Created.Single().ParticipantCount == 1 && catalog.Created.Single().DisplayParticipantCount == 1, "Local creator is the single real local participant");
            catalog.Created.Single().SetParticipation(true);
            check(!catalog.Created.Single().IsJoined && catalog.Created.Single().DisplayParticipantCount == 1,
                "A stale joined ID cannot count the local owner twice");
            var edit = new CreateActivityViewModel(service);
            check(await edit.LoadForEditAsync(id) && edit.IsEditing, "Existing local activity opens for editing");
            edit.Description = "Updated notes";
            check(await edit.SaveAsync(new DateTime(2030, 1, 1)) && (await service.FindAsync(id))!.PlaceId == "retired-venue", "Unchanged past schedule and unknown venue survive an edit");
            check((await service.FindAsync(id))!.Latitude == 56.15, "Manual source coordinate survives editing");
            var reschedule = new CreateActivityViewModel(service);
            await reschedule.LoadForEditAsync(id); reschedule.Date = new DateTime(2020, 2, 1);
            check(!await reschedule.SaveAsync(new DateTime(2030, 1, 1)) && reschedule.ErrorMessage.Contains("future"), "Rescheduling to another past date is rejected");
            check(await service.SetCancelledAsync(id, true) is null && catalog.Created.Single().IsCancelled, "Cancellation saved and published");
            var cancelledEdit = new CreateActivityViewModel(service); await cancelledEdit.LoadForEditAsync(id); cancelledEdit.Name = "Still cancelled";
            check(await cancelledEdit.SaveAsync(new DateTime(2030, 1, 1)) && (await service.FindAsync(id))!.IsCancelled, "Editing preserves cancellation");
            check(await service.UpdateAsync(record with { Id = "coffee-conversation" }) is not null && await service.DeleteAsync("coffee-conversation") is not null,
                "Sample activity IDs cannot be updated or deleted");
            check(await service.DeleteAsync("local-" + Guid.NewGuid().ToString("N")) is not null, "Unknown local activity change reports an error");
            check(await service.SaveAsync(record with { Name = "Duplicate attempt" }) is null && (await service.FindAsync(id))!.Name == "Still cancelled", "Retrying Save on an existing ID does not replace it");

            var faultStore = new ManagementStore { Records = [record], FailRead = true };
            var faultCatalog = new SampleCatalog(); var faultService = new CreatedActivities(faultCatalog, faultStore);
            check(await faultService.DeleteAsync(id) is not null && faultStore.Writes == 0 && !faultService.IsLoaded, "Failed read never overwrites saved activities");
            faultStore.FailRead = false; await faultService.LoadAsync(); faultStore.FailWrite = true;
            check(await faultService.UpdateAsync(record with { Name = "Lost update" }) is not null && faultCatalog.Created.Single().Name == record.Name, "Failed edit preserves displayed record");
            check(await faultService.SetCancelledAsync(id, true) is not null && !faultCatalog.Created.Single().IsCancelled, "Failed cancellation preserves state");
            check(await faultService.DeleteAsync(id) is not null && faultCatalog.Created.Count == 1 && faultStore.Records.Count == 1, "Failed deletion preserves storage and catalogue");
            faultStore.FailWrite = false;
            faultStore.WriteGate = new(TaskCreationOptions.RunContinuationsAsynchronously);
            var updateTask = faultService.UpdateAsync(record with { Name = "Concurrent edit" });
            var cancelTask = faultService.SetCancelledAsync(id, true);
            check(!updateTask.IsCompleted && !cancelTask.IsCompleted && faultCatalog.Created.Single().Name == record.Name,
                "Overlapping operations wait and never publish before durable write");
            faultStore.WriteGate.SetResult();
            await Task.WhenAll(updateTask, cancelTask);
            var concurrent = (await faultService.FindAsync(id))!;
            check(concurrent.Name == "Concurrent edit" && concurrent.IsCancelled, "Serialized edit and cancellation retain both changes");
            await faultService.UpdateAsync(record with { Name = "Stale form edit" });
            check((await faultService.FindAsync(id))!.IsCancelled, "A stale edit cannot undo a saved cancellation");

            var now = new DateTime(2030, 5, 1);
            var offer = new Promotion { Id = "management-demo", Title = "Bowling plan", Place = catalog.FindPlace("osm-way-196531640")!, SuggestedCategory = "Bowling", ValidFrom = new(2030,5,1), ValidUntil = new(2030,5,10) };
            var form = new CreateActivityViewModel(service) { Date = now.AddDays(2), Time = new(18,0,0) };
            form.ApplyPromotion(offer); form.Description = "Meet at the entrance"; form.CapacityText = "0";
            check(!await form.SaveAsync(now) && form.ErrorMessage.Contains("capacity"), "Zero capacity rejected");
            form.CapacityText = "1.5"; check(!await form.SaveAsync(now), "Fractional capacity rejected");
            form.CapacityText = "1001"; check(!await form.SaveAsync(now), "Excessive capacity rejected");
            form.CapacityText = "6"; form.Name = "My editable bowling plan";
            check(form.HasPromotion && form.Category == "Bowling" && form.SelectedPlace!.Id == offer.PlaceId && await form.SaveAsync(now), "Promotion prefill remains editable and saves");
            var promoted = (await new FileCreatedActivityStore(directory).ReadAsync()).Single(a => a.PromotionId == offer.Id);
            check(promoted.PlaceId == offer.PlaceId && promoted.Latitude == offer.Place.Latitude && promoted.Capacity == 6 && promoted.Description == "Meet at the entrance", "Saved promotion association reuses exact venue coordinates");
            var promotedEdit = new CreateActivityViewModel(service); await promotedEdit.LoadForEditAsync(promoted.Id); promotedEdit.Name = "Renamed plan";
            check(await promotedEdit.SaveAsync(now) && (await service.FindAsync(promoted.Id))!.PromotionId == offer.Id, "Editing a promoted activity retains the association");
            var changeVenue = new CreateActivityViewModel(service); await changeVenue.LoadForEditAsync(promoted.Id); changeVenue.SelectedPlace = catalog.FindPlace("dokk1");
            check(!changeVenue.HasPromotion, "Explicit incompatible venue change clears promotion");
            var outside = new CreateActivityViewModel(service) { Date = now.AddMonths(1) }; outside.ApplyPromotion(offer);
            check(outside.PromotionNotice.Contains("outside"), "Out-of-period activity warns without promising a discount");
            outside.RemovePromotion(); check(!outside.HasPromotion && outside.SelectedPlace!.Id == offer.PlaceId, "Removing promotion retains chosen venue");
            check(await service.DeleteAsync(id) is null && await service.FindAsync(id) is null && !catalog.Created.Any(a => a.Id == id), "Deletion persists and removes activity from discovery");
            var restart = new CreatedActivities(new SampleCatalog(), new FileCreatedActivityStore(directory));
            check((await restart.FindAsync(promoted.Id))!.PromotionId == offer.Id && await restart.FindAsync(id) is null, "Restart preserves edits and deletion");
            var full = new Activity { Id = "full", ParticipantCount = 1, Capacity = 1 };
            var cancelled = new Activity { Id = "cancelled", IsCancelled = true };
            check(!full.CanJoin && !cancelled.CanJoin && new Activity { Capacity = 1 }.CanJoin, "Capacity and cancellation affect join availability");
            var joinCatalog = new SampleCatalog();
            var joinStore = new TestStore();
            var participation = new ActivityParticipation(joinCatalog, joinStore, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            check(await participation.SetJoinedAsync("board-games", true) is not null && !joinCatalog.FindActivity("board-games")!.IsJoined,
                "Full demo activity cannot be joined through the service");
            check(await participation.SetJoinedAsync("university-welcome", true) is not null,
                "Cancelled demo activity cannot be joined through the service");
            joinStore.WriteGate = new(TaskCreationOptions.RunContinuationsAsynchronously);
            var firstJoin = participation.SetJoinedAsync("gaming-evening", true);
            var duplicateJoin = participation.SetJoinedAsync("gaming-evening", true);
            check(!firstJoin.IsCompleted && !duplicateJoin.IsCompleted && joinCatalog.FindActivity("gaming-evening")!.DisplayParticipantCount == 0,
                "Concurrent joins wait for the capacity-protected durable write");
            joinStore.WriteGate.SetResult();
            await Task.WhenAll(firstJoin, duplicateJoin);
            check(firstJoin.Result is null && duplicateJoin.Result is null && joinCatalog.FindActivity("gaming-evening")!.DisplayParticipantCount == 1,
                "Concurrent identical joins are idempotent and never exceed capacity");
            check(await participation.SetJoinedAsync("gaming-evening", false) is null && joinCatalog.FindActivity("gaming-evening")!.DisplayParticipantCount == 0,
                "A locally joined full activity can always be left");
            await joinStore.WriteAsync(["university-welcome"]);
            var previouslyJoinedCancelled = new ActivityParticipation(new SampleCatalog(), joinStore, localNow: () => new DateTime(2026, 11, 14, 12, 0, 0));
            check(await previouslyJoinedCancelled.SetJoinedAsync("university-welcome", false) is null && previouslyJoinedCancelled.JoinedActivities.Count == 0,
                "A previously joined cancelled activity can always be left");
            check(ActivityCategories.All.Count == 18 && ActivityCategories.All.Distinct().Count() == 18, "Reusable activity categories are flat and unique");
            Console.WriteLine("Activity management checks passed.");
        }
        finally { Directory.Delete(directory, recursive: true); }
    }
}

sealed class ManagementStore : ICreatedActivityStore
{
    public IReadOnlyList<CreatedActivity> Records { get; set; } = [];
    public bool FailRead { get; set; }
    public bool FailWrite { get; set; }
    public int Writes { get; private set; }
    public TaskCompletionSource? WriteGate { get; set; }
    public Task<IReadOnlyList<CreatedActivity>> ReadAsync() => FailRead ? throw new IOException("Read failed") : Task.FromResult(Records);
    public async Task WriteAsync(IReadOnlyList<CreatedActivity> records)
    {
        Writes++;
        if (FailWrite) throw new IOException("Write failed");
        if (WriteGate is not null) await WriteGate.Task;
        Records = records.ToArray();
    }
}
