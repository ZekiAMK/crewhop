namespace CrewHop.Models;

public sealed record CityConfiguration(string Id, string Name, string Country, double Latitude, double Longitude)
{
    // Deliberate city-centre viewport at ARoS, from VisitAarhus's published directions.
    // https://www.visitaarhus.com/aarhus-region/plan-your-trip/aros-aarhus-art-museum-gdk1077501
    public static CityConfiguration Default { get; } = new("aarhus", "Aarhus", "Denmark", 56.153919, 10.199548);
    public string DisplayName => $"{Name}, {Country}";
}
