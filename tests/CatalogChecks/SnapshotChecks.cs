using System.Reflection;
using System.Text.Json;
using CrewHop.Services;

static class SnapshotChecks
{
    public static void Run(SampleCatalog catalog, Action<bool,string> check)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("CrewHop.aarhus-places.json")!;
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;
        var records = root.GetProperty("places").EnumerateArray().ToArray();
        var expectedIds = new[] { "sample-kitchen", "sample-barber", "sample-clothing", "aros", "dokk1" }
            .Concat(records.Select(r => r.GetProperty("id").GetString()!)).Order().ToArray();
        check(catalog.Places.Select(p => p.Id).Order().SequenceEqual(expectedIds), "Bundled export and five preserved venues are integrated exactly once");
        check(catalog.Places.Count is >= 70 and <= 100, "Real venue catalog meets the useful initial dataset target");
        check(catalog.Places.Select(p => p.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() == catalog.Places.Count, "Venue names do not duplicate existing or imported records");
        check(new[] { "Restaurants", "Cafés", "Barbershops", "Clothing stores", "Entertainment", "Fitness & Sports", "Other local businesses" }.All(category => catalog.Places.Any(p => p.Category == category)), "Real data covers every required business category");
        foreach (var record in records)
        {
            var id = record.GetProperty("id").GetString()!;
            var place = catalog.FindPlace(id)!;
            string Text(string key) => record.TryGetProperty(key, out var property) ? property.GetString() ?? "" : "";
            check(place.Name == Text("name") && place.Category == Text("category") && place.Address == Text("address")
                && place.OpeningHours == Text("openingHours") && place.Website == Text("website") && place.Phone == Text("phone")
                && place.Latitude == record.GetProperty("latitude").GetDouble() && place.Longitude == record.GetProperty("longitude").GetDouble(),
                $"Exported venue facts survive loading without invented missing fields: {id}");
            check(place.LocationSourceUrl == $"https://www.openstreetmap.org/{Text("osmType")}/{record.GetProperty("osmId").GetInt64()}"
                && place.DataSource == root.GetProperty("attribution").GetString() && place.SourceRetrievedAt == root.GetProperty("retrievedAt").GetString(),
                $"Imported venue retains exact source identity and snapshot provenance: {id}");
        }
    }
}
