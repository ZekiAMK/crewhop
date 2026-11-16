using System.Text.Json;
using System.Text.Json.Serialization;

namespace CrewHop.Services.Location;
public sealed class MauiDiscoveryPreferences : IDiscoveryPreferences
{
    private const string Key = "discovery-reference-v1";
    public DiscoveryPreference? Load()
    {
        var value = Preferences.Default.Get(Key, "");
        return string.IsNullOrEmpty(value) ? null : JsonSerializer.Deserialize(value, DiscoveryPreferenceJsonContext.Default.DiscoveryPreference);
    }
    public void Save(DiscoveryPreference preference) => Preferences.Default.Set(Key, JsonSerializer.Serialize(preference, DiscoveryPreferenceJsonContext.Default.DiscoveryPreference));
}

// Preserve the small preference contract when Android Release trims reflection metadata.
[JsonSerializable(typeof(DiscoveryPreference))]
internal partial class DiscoveryPreferenceJsonContext : JsonSerializerContext { }
