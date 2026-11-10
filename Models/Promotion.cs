namespace CrewHop.Models;

// An illustrative offer links existing sample records; it grants no real entitlement.
public class Promotion
{
    public string Id { get; init; } = "";
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public required Place Place { get; init; }
    public Activity? RelatedActivity { get; init; }
    public string PlaceId => Place.Id;
    public string PlaceName => Place.Name;
    public string ActivityId => RelatedActivity?.Id ?? "";
    public string ActivityName => RelatedActivity?.Name ?? "";
    public bool HasRelatedActivity => RelatedActivity is not null;
    public string Disclosure => "Demo offer · not redeemable";
}
