namespace CrewHop.Models;

public sealed record CityConfiguration(string Id, string Name, string Country, double Latitude, double Longitude)
{
    // Deliberate city-centre viewport at ARoS, from VisitAarhus's published directions.
    // https://www.visitaarhus.com/aarhus-region/plan-your-trip/aros-aarhus-art-museum-gdk1077501
    public static CityConfiguration Default { get; } = new("aarhus", "Aarhus", "Denmark", 56.153919, 10.199548);
    // Copenhagen: VisitCopenhagen City Hall Square (gdk414247); Sønderborg: central Perlegade area.
    public static IReadOnlyList<CityConfiguration> Supported { get; } = [Default,
        new("copenhagen", "Copenhagen", "Denmark", 55.675902629, 12.568809986),
        new("sonderborg", "Sønderborg", "Denmark", 54.9138, 9.7922)];
    public static CityConfiguration Find(string? id) => Supported.FirstOrDefault(c => c.Id == id) ?? Default;
    // Discovery boundaries are deliberately local; an Aarhus venue cannot become a Copenhagen result.
    public bool Contains(double? latitude, double? longitude) => latitude is double lat && longitude is double lon &&
        GeoCoordinates.IsValid(lat, lon) && Math.Abs(lat - Latitude) <= 0.27 && Math.Abs(lon - Longitude) <= 0.48;
    public string DisplayName => $"{Name}, {Country}";
}
