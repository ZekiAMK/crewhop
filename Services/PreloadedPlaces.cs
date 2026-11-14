using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using CrewHop.Models;

namespace CrewHop.Services;

// A bundled snapshot keeps discovery available offline; Overpass is never an application backend.
public static class PreloadedPlaces
{
    private static readonly Lazy<PlaceSnapshot> Snapshot = new(ReadSnapshot);
    private static readonly Lazy<IReadOnlyList<Place>> Places = new(CreatePlaces);
    public static string Attribution => Snapshot.Value.Attribution;
    public static string LicenseUrl => Snapshot.Value.LicenseUrl;
    public static string RetrievedAt => Snapshot.Value.RetrievedAt;
    public static IReadOnlyList<Place> Load() => Places.Value;

    private static PlaceSnapshot ReadSnapshot()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("CrewHop.aarhus-places.json")
            ?? throw new InvalidDataException("The bundled Aarhus place snapshot is missing.");
        return JsonSerializer.Deserialize(stream, PlaceSnapshotJsonContext.Default.PlaceSnapshot)
            ?? throw new InvalidDataException("The bundled Aarhus place snapshot is empty.");
    }

    private static IReadOnlyList<Place> CreatePlaces()
    {
        var snapshot = Snapshot.Value;
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string[] categories = ["Restaurants", "Cafés", "Barbershops", "Clothing stores", "Entertainment", "Fitness & Sports", "Other local businesses"];
        var result = new List<Place>();
        foreach (var record in snapshot.Places)
        {
            // Reject a damaged snapshot rather than placing misleading markers or opening unsafe links.
            if (string.IsNullOrWhiteSpace(record.Name) || !ids.Add(record.Id) || !names.Add(record.Name)
                || !categories.Contains(record.Category) || record.OsmType is not ("node" or "way" or "relation")
                || record.OsmId <= 0 || record.Id != $"osm-{record.OsmType}-{record.OsmId}"
                || record.SourceUrl != $"https://www.openstreetmap.org/{record.OsmType}/{record.OsmId}"
                || !GeoCoordinates.IsValid(record.Latitude, record.Longitude)
                || record.Latitude is not (>= 56.125 and <= 56.185) || record.Longitude is not (>= 10.165 and <= 10.235)
                || (!string.IsNullOrWhiteSpace(record.Website) && (!Uri.TryCreate(record.Website, UriKind.Absolute, out var website)
                    || website.Scheme is not ("http" or "https"))))
                throw new InvalidDataException($"Invalid bundled Aarhus place: {record.Id}");
            result.Add(new Place
            {
                Id = record.Id, Name = record.Name, Category = record.Category, Area = "Aarhus",
                Address = record.Address ?? "", Latitude = record.Latitude, Longitude = record.Longitude,
                OpeningHours = record.OpeningHours ?? "", Website = record.Website ?? "", Phone = record.Phone ?? "",
                LocationSourceUrl = record.SourceUrl, DataSource = snapshot.Attribution, SourceRetrievedAt = snapshot.RetrievedAt,
                Icon = record.Category switch { "Restaurants" or "Cafés" => "place_food.png", "Barbershops" => "place_cut.png", _ => "place_shop.png" },
                Description = $"Listed in OpenStreetMap under {record.Category.ToLowerInvariant()} in Aarhus.",
                Details = $"OpenStreetMap snapshot retrieved {snapshot.RetrievedAt}. Confirm current details directly with the venue. No CrewHop partnership is implied."
            });
        }
        return result.AsReadOnly();
    }
}

internal sealed class PlaceSnapshot
{
    public string Attribution { get; set; } = "";
    public string LicenseUrl { get; set; } = "";
    public string RetrievedAt { get; set; } = "";
    public List<PlaceSnapshotRecord> Places { get; set; } = [];
}

internal sealed class PlaceSnapshotRecord
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? OpeningHours { get; set; }
    public string? Website { get; set; }
    public string? Phone { get; set; }
    public string SourceUrl { get; set; } = "";
    public string OsmType { get; set; } = "";
    public long OsmId { get; set; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(PlaceSnapshot))]
internal partial class PlaceSnapshotJsonContext : JsonSerializerContext { }
