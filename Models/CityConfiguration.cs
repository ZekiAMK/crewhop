namespace CrewHop.Models;

public sealed record CityConfiguration(string Id, string Name, string Country, double Latitude, double Longitude)
{
    // Deliberate city-centre viewport at ARoS, from VisitAarhus's published directions.
    // https://www.visitaarhus.com/aarhus-region/plan-your-trip/aros-aarhus-art-museum-gdk1077501
    public static CityConfiguration Default { get; } = new("aarhus", "Aarhus", "Denmark", 56.153919, 10.199548);
    // Coordinates below use the official tourism pages' published Get directions destinations.
    public static IReadOnlyList<CityConfiguration> Supported { get; } = [
        // City Hall Square: https://www.visitcopenhagen.com/copenhagen/planning/city-hall-square-gdk414247
        new("copenhagen", "Copenhagen", "Denmark", 55.675902629, 12.568809986),
        Default,
        // City Hall: https://www.visitodense.com/odense-city-hall-gdk665035
        new("odense", "Odense", "Denmark", 55.39602147, 10.38857761),
        // City Hall: https://www.visitdenmark.com/denmark/plan-your-trip/aalborg-city-hall-gdk1113866
        new("aalborg", "Aalborg", "Denmark", 57.04823247353, 9.9207240343094),
        // Torvet: https://www.visitdenmark.com/denmark/plan-your-trip/equestrian-statue-of-christian-ix-on-torvet-in-esbjerg-gdk632511
        new("esbjerg", "Esbjerg", "Denmark", 55.466338543252, 8.4520241618156),
        // Old Town Hall: https://www.visitaarhus.com/aarhus-region/plan-your-trip/randers-townhall-gdk750626
        new("randers", "Randers", "Denmark", 56.46103, 10.03609),
        // Historic city centre: https://www.visitdenmark.dk/danmark/explore/horsens-gdk1147067
        new("horsens", "Horsens", "Denmark", 55.861830577383, 9.848478435888),
        // Akseltorv / City Hall: https://www.visitdenmark.com/denmark/plan-your-trip/historic-city-walk-in-kolding-a-pleasant-guided-tour-of-kolding-gdk1119658
        new("kolding", "Kolding", "Denmark", 55.49036315, 9.47328295),
        // Town Hall: https://www.visitdenmark.com/denmark/plan-your-trip/vejle-town-hall-gdk607929
        new("vejle", "Vejle", "Denmark", 55.707988699, 9.5324176),
        // Perlegade 50: https://www.visitsonderjylland.dk/turist/planlaeg-din-ferie/visitsoenderborg-gdk1112432
        new("sonderborg", "Sønderborg", "Denmark", 54.912343195635, 9.7927974164486)];
    public static CityConfiguration Find(string? id) => Supported.FirstOrDefault(c => c.Id == id) ?? Default;

    // A local discovery radius, not an administrative boundary. Never label a distant GPS fix as a city.
    public const double CityMatchRadiusKm = 15;

    public static CityConfiguration? Detect(double latitude, double longitude)
    {
        if (!GeoCoordinates.IsValid(latitude, longitude))
            return null;

        CityConfiguration? nearest = null;
        var nearestDistance = CityMatchRadiusKm;
        const double radiansPerDegree = Math.PI / 180;
        foreach (var city in Supported)
        {
            var latitudeDifference = (city.Latitude - latitude) * radiansPerDegree;
            var longitudeDifference = (city.Longitude - longitude) * radiansPerDegree;
            var a = Math.Pow(Math.Sin(latitudeDifference / 2), 2) +
                Math.Cos(latitude * radiansPerDegree) * Math.Cos(city.Latitude * radiansPerDegree) *
                Math.Pow(Math.Sin(longitudeDifference / 2), 2);
            var distance = 6371.0088 * 2 * Math.Asin(Math.Sqrt(Math.Clamp(a, 0, 1)));
            if (distance <= nearestDistance)
            {
                nearest = city;
                nearestDistance = distance;
            }
        }

        return nearest;
    }
    // Discovery boundaries are deliberately local; an Aarhus venue cannot become a Copenhagen result.
    public bool Contains(double? latitude, double? longitude) => latitude is double lat && longitude is double lon &&
        GeoCoordinates.IsValid(lat, lon) && Math.Abs(lat - Latitude) <= 0.27 && Math.Abs(lon - Longitude) <= 0.48;
    public string DisplayName => $"{Name}, {Country}";
}
