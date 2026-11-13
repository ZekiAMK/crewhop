using System.Text.Json;

namespace CrewHop.Services.Mapping;

/// <summary>The tile service can be replaced without changing the map control.</summary>
public sealed record MapTileOptions(
    string UrlTemplate,
    string Attribution,
    string AttributionUrl,
    string UserAgent)
{
    public static MapTileOptions OpenStreetMap { get; } = new(
        "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
        "© OpenStreetMap contributors",
        "https://www.openstreetmap.org/copyright",
        "CrewHop/0.7 (dk.citylink.studentprototype; SDU student prototype)");

    public static async Task<MapTileOptions> LoadAsync()
    {
        var options = OpenStreetMap;
        try
        {
            using var bundled = await FileSystem.Current.OpenAppPackageFileAsync("map-tiles.json");
            options = await JsonSerializer.DeserializeAsync(bundled, MapTileJsonContext.Default.MapTileOptions) ?? options;
        }
        catch (FileNotFoundException) { }
        var overridePath = Path.Combine(FileSystem.Current.AppDataDirectory, "map-tiles.json");
        if (File.Exists(overridePath))
        {
            using var local = File.OpenRead(overridePath);
            options = await JsonSerializer.DeserializeAsync(local, MapTileJsonContext.Default.MapTileOptions) ?? options;
        }
        options.Validate();
        return options;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(UrlTemplate) ||
            !new[] { "{z}", "{x}", "{y}" }.All(UrlTemplate.Contains) ||
            !IsPublicHttps(UrlTemplate.Replace("{z}", "0").Replace("{x}", "0").Replace("{y}", "0")) ||
            !IsPublicHttps(AttributionUrl) || string.IsNullOrWhiteSpace(Attribution) ||
            string.IsNullOrWhiteSpace(UserAgent) || UserAgent.Contains('\r') || UserAgent.Contains('\n'))
            throw new InvalidDataException("Map tile configuration requires HTTPS URLs, attribution and an application User-Agent.");
    }

    private static bool IsPublicHttps(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps &&
        string.IsNullOrEmpty(uri.UserInfo);
}
