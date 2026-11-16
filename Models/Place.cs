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
    public string OpeningHours { get; init; } = "";
    public string Website { get; init; } = "";
    public string Phone { get; init; } = "";
    public string DataSource { get; init; } = "Official venue / VisitAarhus";
    public string SourceRetrievedAt { get; init; } = "2026-11-13";
    public bool HasAddress => !string.IsNullOrWhiteSpace(Address);
    public bool HasOpeningHours => !string.IsNullOrWhiteSpace(OpeningHours);
    public bool HasWebsite => Uri.TryCreate(Website, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https";
    public bool HasPhone => !string.IsNullOrWhiteSpace(Phone);
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public bool HasCoordinates => GeoCoordinates.IsValid(Latitude, Longitude);
    public string LocationSourceUrl { get; init; } = "";
    public string ContentNotice => "";
    // Preserve the catalogue's provenance; show useful descriptions separately.
    public string DisplayDescription => Description.StartsWith("Listed in OpenStreetMap", StringComparison.OrdinalIgnoreCase)
        ? "" : Description.Replace("A real ", "A ");
    public bool HasDescription => !string.IsNullOrWhiteSpace(DisplayDescription);
    public string DisplayDetails => DataSource.Contains("OpenStreetMap", StringComparison.OrdinalIgnoreCase) ? "" :
        string.Join(". ", Details.Split(". ").Where(sentence => !new[] { "checked", "partnership", "fictional", "Sample CrewHop", "reserved" }
            .Any(word => sentence.Contains(word, StringComparison.OrdinalIgnoreCase))));
    public bool HasDetails => !string.IsNullOrWhiteSpace(DisplayDetails);
    public bool HasAbout => HasDescription || HasDetails;
    // Editorial selection in the demo catalog, never a popularity or distance ranking.
    public bool IsFeatured { get; init; }
}
