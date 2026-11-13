namespace CrewHop.Models;

public static class GeoCoordinates
{
    // OSM street tiles use Web Mercator, whose finite coverage ends before the poles.
    public const double MaximumLatitude = 85.05112878;
    public static bool IsValid(double? latitude, double? longitude) =>
        latitude is double lat && longitude is double lon && double.IsFinite(lat) && double.IsFinite(lon) &&
        lat >= -MaximumLatitude && lat <= MaximumLatitude && lon is >= -180 and <= 180;

    public static bool IsOptionalPairValid(double? latitude, double? longitude) =>
        latitude is null && longitude is null || IsValid(latitude, longitude);
}
