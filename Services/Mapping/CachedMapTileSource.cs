using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BruTile;
using BruTile.Predefined;
using BruTile.Web;

namespace CrewHop.Services.Mapping;

/// <summary>Only viewport requests reach this source. Cache entries survive app restarts.</summary>
public sealed class CachedMapTileSource : HttpTileSource
{
    private readonly string _directory;
    private readonly MapTileOptions _options;
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();
    public event EventHandler<TileRequestState>? RequestStateChanged;

    public CachedMapTileSource(MapTileOptions options, string cacheDirectory)
        : base(new GlobalSphericalMercator(), options.UrlTemplate,
            name: "CrewHop city map", attribution: new Attribution(options.Attribution, options.AttributionUrl))
    {
        options.Validate();
        _options = options;
        // A provider switch must never reuse another provider's tiles.
        var provider = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(options.UrlTemplate)))[..16];
        _directory = Path.Combine(cacheDirectory, "map-tiles", provider);
        Directory.CreateDirectory(_directory);
    }

    public override async Task<byte[]?> GetTileAsync(HttpClient httpClient, TileInfo tileInfo,
        CancellationToken? cancellationToken = null)
    {
        var token = cancellationToken ?? CancellationToken.None;
        var key = $"{tileInfo.Index.Level}-{tileInfo.Index.Col}-{tileInfo.Index.Row}";
        var gate = _locks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            var imagePath = Path.Combine(_directory, key + ".png");
            var metadataPath = Path.Combine(_directory, key + ".json");
            TileMetadata? metadata = null;
            byte[]? cached = null;
            try
            {
                if (File.Exists(imagePath) && File.Exists(metadataPath))
                {
                    metadata = JsonSerializer.Deserialize(await File.ReadAllTextAsync(metadataPath, token), MapTileJsonContext.Default.TileMetadata);
                    cached = await File.ReadAllBytesAsync(imagePath, token);
                }
            }
            catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
            {
                // A damaged cache entry is a cache miss, never an app failure.
            }
            if (cached is { Length: > 0 } && metadata?.ExpiresUtc > DateTimeOffset.UtcNow)
            {
                Report(TileRequestState.Ready);
                return cached;
            }

            Report(TileRequestState.Loading);
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, GetUrl(tileInfo));
                request.Headers.TryAddWithoutValidation("User-Agent", _options.UserAgent);
                if (cached is { Length: > 0 } && metadata is not null)
                {
                    if (metadata.ETag is not null)
                        request.Headers.TryAddWithoutValidation("If-None-Match", metadata.ETag);
                    if (metadata.LastModifiedUtc is not null)
                        request.Headers.IfModifiedSince = metadata.LastModifiedUtc;
                }
                using var response = await httpClient.SendAsync(request, token).ConfigureAwait(false);
                if (response.StatusCode != HttpStatusCode.NotModified)
                    response.EnsureSuccessStatusCode();
                var bytes = response.StatusCode == HttpStatusCode.NotModified && cached is { Length: > 0 }
                    ? cached : await response.Content.ReadAsByteArrayAsync(token).ConfigureAwait(false);
                var now = DateTimeOffset.UtcNow;
                // Respect server expiry; when absent use the OSM policy's seven-day fallback.
                var expires = response.Headers.CacheControl?.MaxAge is { } maxAge
                    ? now + maxAge - (response.Headers.Age ?? TimeSpan.Zero)
                    : response.Content.Headers.Expires ?? now.AddDays(7);
                if (response.Headers.CacheControl?.NoCache == true)
                    expires = now;
                var revalidated = response.StatusCode == HttpStatusCode.NotModified;
                var next = new TileMetadata(expires,
                    response.Headers.ETag?.ToString() ?? (revalidated ? metadata?.ETag : null),
                    response.Content.Headers.LastModified ?? (revalidated ? metadata?.LastModifiedUtc : null));
                if (response.Headers.CacheControl?.NoStore != true)
                {
                    try
                    {
                        await File.WriteAllBytesAsync(imagePath + ".tmp", bytes, token).ConfigureAwait(false);
                        File.Move(imagePath + ".tmp", imagePath, true);
                        await File.WriteAllTextAsync(metadataPath, JsonSerializer.Serialize(next, MapTileJsonContext.Default.TileMetadata), token).ConfigureAwait(false);
                    }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        Report(TileRequestState.CacheUnavailable);
                        return bytes;
                    }
                }
                else
                {
                    try
                    {
                        // A newly received no-store directive also invalidates an older disk copy.
                        File.Delete(imagePath);
                        File.Delete(metadataPath);
                    }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        Report(TileRequestState.CacheUnavailable);
                        return bytes;
                    }
                }
                Report(TileRequestState.Ready);
                return bytes;
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
            {
                // Previously viewed tiles remain useful during a connection failure.
                Report(cached is { Length: > 0 } ? TileRequestState.CachedOffline : TileRequestState.Unavailable);
                if (cached is { Length: > 0 })
                    return cached;
                throw;
            }
        }
        finally { gate.Release(); }
    }

    private void Report(TileRequestState state) => RequestStateChanged?.Invoke(this, state);
}

internal sealed record TileMetadata(DateTimeOffset ExpiresUtc, string? ETag, DateTimeOffset? LastModifiedUtc);

public enum TileRequestState { Loading, Ready, CachedOffline, Unavailable, CacheUnavailable }
