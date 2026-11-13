using System.Net;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using BruTile;
using CrewHop.Services.Mapping;

var root = Path.Combine(Path.GetTempPath(), "CrewHop-MapTileChecks-" + Guid.NewGuid());
Directory.CreateDirectory(root);
try
{
    var handler = new TileHandler();
    using var client = new HttpClient(handler);
    var source = new CachedMapTileSource(MapTileOptions.OpenStreetMap, root);
    var tile = new TileInfo { Index = new TileIndex(1, 1, 2) };
    var states = new List<TileRequestState>();
    source.RequestStateChanged += (_, state) => states.Add(state);
    var first = await source.GetTileAsync(client, tile);
    var again = await new CachedMapTileSource(MapTileOptions.OpenStreetMap, root).GetTileAsync(client, tile);
    Check(handler.Calls == 1 && first!.SequenceEqual(again!), "fresh cache survives source recreation");
    Check(handler.UserAgent?.Contains("CrewHop/0.7") == true, "identified User-Agent");
    Check(!handler.BypassedCache, "requests do not bypass caches");
    var json = Directory.GetFiles(root, "*.json", SearchOption.AllDirectories).Single();
    var metadata = JsonNode.Parse(File.ReadAllText(json))!;
    Check(metadata["ExpiresUtc"]!.GetValue<DateTimeOffset>() > DateTimeOffset.UtcNow.AddDays(6.99), "seven-day fallback expiry");

    Expire(json);
    handler.Status = HttpStatusCode.NotModified;
    var validated = await source.GetTileAsync(client, tile);
    Check(handler.Calls == 2 && handler.Conditional && first!.SequenceEqual(validated!), "expired cache uses validators and 304 body reuse");

    Expire(json);
    handler.Offline = true;
    var fallback = await source.GetTileAsync(client, tile);
    Check(first!.SequenceEqual(fallback!) && states.Contains(TileRequestState.CachedOffline), "connection failure serves previously viewed tile");
    await ExpectHttpFailure(source, new TileInfo { Index = new TileIndex(2, 2, 2) }, "uncached connection failure");
    Check(states.Contains(TileRequestState.Unavailable), "missing offline tile reports unavailable");

    handler.Offline = false;
    foreach (var status in new[] { HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden })
    {
        handler.Status = status;
        await ExpectHttpFailure(source, new TileInfo { Index = new TileIndex((int)status, 0, 10) }, $"HTTP {(int)status} reports failure");
    }

    handler.Status = HttpStatusCode.OK;
    handler.NoStore = true;
    var noStoreTile = new TileInfo { Index = new TileIndex(3, 3, 3) };
    var before = handler.Calls;
    await source.GetTileAsync(client, noStoreTile);
    await source.GetTileAsync(client, noStoreTile);
    Check(handler.Calls == before + 2 && !Directory.GetFiles(root, "3-3-3.png", SearchOption.AllDirectories).Any(), "no-store response is not persisted");

    // The same directive must remove a copy that was cacheable before the policy changed.
    Expire(json);
    await source.GetTileAsync(client, tile);
    Check(!File.Exists(json) && !File.Exists(Path.ChangeExtension(json, ".png")), "no-store invalidates previous cache pair");
    handler.Offline = true;
    await ExpectHttpFailure(source, tile, "no-store tile cannot fall back to previous cached data");
    handler.Offline = false;

    handler.NoStore = false;
    handler.MaxAge = TimeSpan.FromMinutes(10);
    await source.GetTileAsync(client, new TileInfo { Index = new TileIndex(4, 4, 4) });
    var shortExpiry = JsonNode.Parse(File.ReadAllText(Directory.GetFiles(root, "4-4-4.json", SearchOption.AllDirectories).Single()))!["ExpiresUtc"]!.GetValue<DateTimeOffset>();
    Check(shortExpiry < DateTimeOffset.UtcNow.AddMinutes(11), "server max-age takes precedence over fallback");

    foreach (var invalid in new[]
    {
        MapTileOptions.OpenStreetMap with { UrlTemplate = "http://tile.example/{z}/{x}/{y}.png" },
        MapTileOptions.OpenStreetMap with { UrlTemplate = "https://user:secret@tile.example/{z}/{x}/{y}.png" },
        MapTileOptions.OpenStreetMap with { UrlTemplate = "https://tile.example/static.png" },
        MapTileOptions.OpenStreetMap with { AttributionUrl = "http://example.com" },
        MapTileOptions.OpenStreetMap with { UserAgent = "" }
    })
    {
        try { invalid.Validate(); throw new Exception("Invalid provider accepted"); }
        catch (InvalidDataException) { }
    }
    Console.WriteLine("PASS: provider validation");

    async Task ExpectHttpFailure(CachedMapTileSource mapSource, TileInfo requestedTile, string name)
    {
        try { await mapSource.GetTileAsync(client, requestedTile); throw new Exception(name + " did not throw"); }
        catch (HttpRequestException) { Console.WriteLine("PASS: " + name); }
    }
}
finally
{
    Directory.Delete(root, recursive: true);
}

static void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
}

static void Expire(string path)
{
    var data = JsonNode.Parse(File.ReadAllText(path))!;
    data["ExpiresUtc"] = DateTimeOffset.UtcNow.AddMinutes(-1);
    File.WriteAllText(path, data.ToJsonString());
}

sealed class TileHandler : HttpMessageHandler
{
    public int Calls;
    public string? UserAgent;
    public bool Conditional;
    public bool BypassedCache;
    public bool NoStore;
    public bool Offline;
    public TimeSpan? MaxAge;
    public HttpStatusCode Status = HttpStatusCode.OK;
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Calls++;
        UserAgent = request.Headers.UserAgent.ToString();
        Conditional = request.Headers.Contains("If-None-Match");
        BypassedCache |= request.Headers.CacheControl?.NoCache == true || request.Headers.Pragma.Any();
        if (Offline) throw new HttpRequestException("Simulated connection failure");
        var response = new HttpResponseMessage(Status) { Content = new ByteArrayContent([1, 2, 3]) };
        response.Headers.ETag = new EntityTagHeaderValue("\"tile-v1\"");
        response.Headers.CacheControl = new CacheControlHeaderValue { NoStore = NoStore, MaxAge = MaxAge };
        return Task.FromResult(response);
    }
}

// The linked configuration source uses this small MAUI filesystem seam; HTTP and disk caching are real.
public sealed class FileSystem
{
    public static FileSystem Current { get; } = new();
    public string AppDataDirectory => Path.GetTempPath();
    public Task<Stream> OpenAppPackageFileAsync(string name) => throw new FileNotFoundException();
}
