using System.Text.Json.Serialization;

namespace CrewHop.Services.Mapping;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(MapTileOptions))]
[JsonSerializable(typeof(TileMetadata))]
internal partial class MapTileJsonContext : JsonSerializerContext;
