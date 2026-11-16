namespace CrewHop.Models;

// An illustrative offer links existing sample records; it grants no real entitlement.
public class Promotion
{
    public string Id { get; init; } = "";
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public string Conditions { get; init; } = "";
    // The nearby illustrative-offer badge carries the shared disclaimer without repeating it in every paragraph.
    public string DisplayDescription => WithoutSuffix(Description, " Fictional example; not offered or endorsed by the venue.");
    public string DisplayConditions => WithoutSuffix(Conditions, " No redeemable entitlement.");
    private static string WithoutSuffix(string text, string suffix) => text.EndsWith(suffix, StringComparison.Ordinal)
        ? text[..^suffix.Length] : text;
    public DateOnly ValidFrom { get; init; } = new(2026, 11, 1);
    public DateOnly ValidUntil { get; init; } = new(2027, 12, 31);
    public string SuggestedCategory { get; init; } = "Casual meetup";
    public required Place Place { get; init; }
    public Activity? RelatedActivity { get; init; }
    public string PlaceId => Place.Id;
    public string PlaceName => Place.Name;
    public string ActivityId => RelatedActivity?.Id ?? "";
    public string ActivityName => RelatedActivity?.Name ?? "";
    public bool HasRelatedActivity => RelatedActivity is not null;
    public string Disclosure => "Illustrative offer - not redeemable";
    public string Availability => AvailabilityOn(DateOnly.FromDateTime(DateTime.Today));
    public bool AppliesOn(DateTime startsAt) => DateOnly.FromDateTime(startsAt) >= ValidFrom && DateOnly.FromDateTime(startsAt) <= ValidUntil;
    public string AvailabilityOn(DateOnly today) => today > ValidUntil ? "Example period ended" : today < ValidFrom
        ? $"Example period starts {ValidFrom:dd MMM yyyy}" : $"Example period: {ValidFrom:dd MMM yyyy} – {ValidUntil:dd MMM yyyy}";
}
