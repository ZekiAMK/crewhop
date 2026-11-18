using CrewHop.Models;
using System.Text.Json.Serialization;

namespace CrewHop.Services;

public sealed record ProfileSeedOccurrence(string Id, string SourceActivityId, DateTime StartsAt);

// Keep the initial identities after completion so their provenance survives edits and removal.
public sealed record ProfileSeedState(
    int Version,
    [property: JsonRequired] bool Complete,
    DateTime Anchor,
    CreatedActivity[] CreatedActivities,
    string[] JoinedIds,
    ProfileSeedOccurrence[] AdditionalOccurrences,
    string[] SuppressedReminderIds)
{
    internal const int GroupSize = 5;
    internal const string OccurrencePrefix = "profile-occurrence-";

    internal void Validate()
    {
        if (Version != 1 || Anchor == default || Anchor.Kind != DateTimeKind.Unspecified ||
            CreatedActivities is null || CreatedActivities.Length != 2 * GroupSize ||
            CreatedActivities.Any(a => a is null || !a.IsValid || a.IsCancelled ||
                a.StartsAt == Anchor || a.PlaceId is null || !GeoCoordinates.IsValid(a.Latitude, a.Longitude)) ||
            CreatedActivities.Count(a => a.StartsAt > Anchor) != GroupSize ||
            JoinedIds is null || JoinedIds.Length != GroupSize || JoinedIds.Any(string.IsNullOrWhiteSpace) ||
            AdditionalOccurrences is null || AdditionalOccurrences.Length > GroupSize + 1 ||
            AdditionalOccurrences.Any(a => a is null || string.IsNullOrWhiteSpace(a.Id) ||
                !a.Id.StartsWith(OccurrencePrefix, StringComparison.Ordinal) ||
                !Guid.TryParseExact(a.Id[OccurrencePrefix.Length..], "N", out _) ||
                string.IsNullOrWhiteSpace(a.SourceActivityId) || a.Id == a.SourceActivityId ||
                a.StartsAt <= Anchor || a.StartsAt.Kind != DateTimeKind.Unspecified) ||
            AdditionalOccurrences.Count(a => !JoinedIds.Contains(a.Id, StringComparer.Ordinal)) > 1 ||
            AdditionalOccurrences.Select(a => a.Id).Distinct(StringComparer.Ordinal).Count() != AdditionalOccurrences.Length ||
            AdditionalOccurrences.Select(a => a.SourceActivityId).Distinct(StringComparer.Ordinal).Count() != AdditionalOccurrences.Length ||
            SuppressedReminderIds is null)
            throw new InvalidDataException("Invalid or unsupported profile setup data.");

        var initialIds = CreatedActivities.Select(a => a.Id).Concat(JoinedIds).ToHashSet(StringComparer.Ordinal);
        if (initialIds.Count != CreatedActivities.Length + JoinedIds.Length ||
            (!Complete && SuppressedReminderIds.Length != initialIds.Count) ||
            SuppressedReminderIds.Distinct(StringComparer.Ordinal).Count() != SuppressedReminderIds.Length ||
            SuppressedReminderIds.Any(id => !initialIds.Contains(id)))
            throw new InvalidDataException("Invalid profile setup identifiers.");
    }

    public void ApplyToCatalog(SampleCatalog catalog)
    {
        Validate();
        catalog.PublishProfileSeedOccurrences(catalog.BuildProfileSeedOccurrences(this));
    }
}
