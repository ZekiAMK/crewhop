namespace CrewHop.Models;

public class Place
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Category { get; init; } = "";
    public string Description { get; init; } = "";
    public string Area { get; init; } = "";
    public string Icon { get; init; } = "";
    public string Details { get; init; } = "";
    public string Address { get; init; } = "";
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public bool HasCoordinates => GeoCoordinates.IsValid(Latitude, Longitude);
    public string LocationSourceUrl { get; init; } = "";
    public string ContentNotice => "Real location · no CrewHop partnership";
    // Editorial selection in the demo catalog, never a popularity or distance ranking.
    public bool IsFeatured { get; init; }
}
