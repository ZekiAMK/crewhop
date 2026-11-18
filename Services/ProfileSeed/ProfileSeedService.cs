using CrewHop.Models;

namespace CrewHop.Services;

public sealed class ProfileSeedService(
    SampleCatalog catalog,
    ICreatedActivityStore createdStore,
    IJoinedActivityStore joinedStore,
    IProfileSeedStore seedStore,
    Func<DateTime>? localNow = null)
{
    private readonly SemaphoreSlim gate = new(1, 1);
    private readonly HashSet<string> pendingActivations = new(StringComparer.Ordinal);
    private ProfileSeedState? completed;

    public async Task EnsureAsync()
    {
        await gate.WaitAsync();
        try
        {
            if (completed is not null) return;
            var state = await seedStore.ReadAsync();
            if (state is { Complete: true })
            {
                state.ApplyToCatalog(catalog);
                completed = state;
                return;
            }

            // Validate both stores before planning or replaying the journal. Never replace an unreadable file.
            var created = await createdStore.ReadAsync();
            var joined = (await joinedStore.ReadAsync()).ToHashSet(StringComparer.Ordinal);
            var needsJournal = state is null;
            state ??= CreatePlan(created, joined);
            state.Validate();
            var activities = catalog.BuildProfileSeedOccurrences(state);
            if (needsJournal) await seedStore.WriteAsync(state);

            // A pending journal may already have saved either snapshot. Compare IDs and preserve any existing values.
            var existingCreatedIds = created.Select(a => a.Id).ToHashSet(StringComparer.Ordinal);
            var missingCreated = state.CreatedActivities.Where(a => !existingCreatedIds.Contains(a.Id)).ToArray();
            if (missingCreated.Length > 0) await createdStore.WriteAsync(created.Concat(missingCreated).ToArray());
            var previousJoinedCount = joined.Count;
            joined.UnionWith(state.JoinedIds);
            if (joined.Count > previousJoinedCount) await joinedStore.WriteAsync(joined);

            state = state with { Complete = true };
            await seedStore.WriteAsync(state);
            catalog.PublishProfileSeedOccurrences(activities);
            completed = state;
        }
        finally { gate.Release(); }
    }

    public async Task EnableRemindersAsync(string activityId)
    {
        await gate.WaitAsync();
        try
        {
            if (completed is null || !completed.SuppressedReminderIds.Contains(activityId, StringComparer.Ordinal))
                return;
            pendingActivations.Add(activityId);
            await FlushPendingActivationsAsync();
        }
        finally { gate.Release(); }
    }

    public async Task RetryPendingActivationsAsync()
    {
        await gate.WaitAsync();
        try { await FlushPendingActivationsAsync(); }
        finally { gate.Release(); }
    }

    private async Task FlushPendingActivationsAsync()
    {
        if (completed is null || pendingActivations.Count == 0) return;
        var updated = completed with
        {
            SuppressedReminderIds = completed.SuppressedReminderIds.Where(id => !pendingActivations.Contains(id)).ToArray()
        };
        await seedStore.WriteAsync(updated);
        completed = updated;
        pendingActivations.Clear();
    }

    private ProfileSeedState CreatePlan(IReadOnlyList<CreatedActivity> created, HashSet<string> joined)
    {
        var anchor = DateTime.SpecifyKind(localNow?.Invoke() ?? DateTime.Now, DateTimeKind.Unspecified);
        var samples = catalog.SampleActivities.ToDictionary(a => a.Id, StringComparer.Ordinal);
        string[] upcomingTemplates = ["friendly-kickabout", "coffee-conversation", "gym-company", "bowling-together", "study-company"];
        string[] historicalTemplates = ["cinema-company", "harbour-hello", "escape-team", "gaming-evening", "international-hello"];
        var reservedIds = created.Select(a => a.Id).Concat(joined).Concat(samples.Keys).ToHashSet(StringComparer.Ordinal);

        string ReserveId(string prefix)
        {
            string id;
            do { id = prefix + Guid.NewGuid().ToString("N"); }
            while (!reservedIds.Add(id));
            return id;
        }

        DateTime At(Activity sample, int offset) => anchor.Date.AddDays(offset).Add(sample.StartsAt.GetValueOrDefault().TimeOfDay);
        CreatedActivity Plan(string templateId, int offset)
        {
            var sample = samples[templateId];
            var startsAt = At(sample, offset);
            return new CreatedActivity(ReserveId("local-"), sample.Name, startsAt, sample.Location,
                sample.PlaceId, sample.Latitude, sample.Longitude, sample.DisplayDescription, sample.Category,
                sample.Capacity, PromotionId: catalog.ApplicablePromotionId(sample, startsAt));
        }

        var initialCreated = upcomingTemplates.Select((id, i) => Plan(id, 2 * i + 1))
            .Concat(historicalTemplates.Select((id, i) => Plan(id, -(2 * i + 1)))).ToArray();
        var eligible = catalog.SampleActivities
            .Where(a => a.StartsAt > anchor && !joined.Contains(a.Id) && a.CanJoinAt(anchor))
            .OrderBy(a => a.StartsAt).ThenBy(a => a.Id, StringComparer.Ordinal).ToArray();
        var originalJoined = eligible.Take(ProfileSeedState.GroupSize).Select(a => a.Id).ToArray();
        var missingJoined = ProfileSeedState.GroupSize - originalJoined.Length;
        // Keep one discoverable joinable option when the fixed dates or existing joins exhaust the catalogue.
        var additionalCount = missingJoined + (eligible.Length <= ProfileSeedState.GroupSize ? 1 : 0);
        var additional = catalog.SampleActivities
            .Where(a => !a.IsCancelled && (a.Capacity is null || a.ParticipantCount < a.Capacity) && a.HasCoordinates)
            .OrderBy(a => a.StartsAt > anchor).ThenBy(a => a.StartsAt).ThenBy(a => a.Id, StringComparer.Ordinal)
            .Take(additionalCount)
            .Select((a, i) => new ProfileSeedOccurrence(ReserveId(ProfileSeedState.OccurrencePrefix), a.Id, At(a, 2 * i + 2)))
            .ToArray();
        var initialJoined = originalJoined.Concat(additional.Take(missingJoined).Select(a => a.Id)).ToArray();
        return new ProfileSeedState(1, false, anchor, initialCreated, initialJoined, additional,
            initialCreated.Select(a => a.Id).Concat(initialJoined).ToArray());
    }
}
