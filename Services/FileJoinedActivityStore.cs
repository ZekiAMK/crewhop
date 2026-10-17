using System.Text.Json;
using System.Text.Json.Serialization;

namespace CityLink.Services;

public sealed class FileJoinedActivityStore(string directory) : IJoinedActivityStore
{
    private readonly string path = Path.Combine(directory, "joined-activities.json");

    public async Task<IReadOnlyCollection<string>> ReadAsync()
    {
        string json;
        try { json = await File.ReadAllTextAsync(path); }
        catch (FileNotFoundException) { return Array.Empty<string>(); }
        catch (DirectoryNotFoundException) { return Array.Empty<string>(); }

        var data = JsonSerializer.Deserialize(json, JoinedActivityJsonContext.Default.JoinedActivityData);
        if (data is null || data.Version != 1 || data.ActivityIds is null ||
            data.ActivityIds.Any(string.IsNullOrWhiteSpace))
            throw new InvalidDataException("Unsupported or invalid saved activity data.");

        return data.ActivityIds;
    }

    public async Task WriteAsync(IReadOnlyCollection<string> activityIds)
    {
        Directory.CreateDirectory(directory);
        var temporaryPath = path + ".tmp";
        var data = new JoinedActivityData(1, activityIds.Order(StringComparer.Ordinal).ToArray());
        var bytes = JsonSerializer.SerializeToUtf8Bytes(data, JoinedActivityJsonContext.Default.JoinedActivityData);
        try
        {
            // Write beside the existing file, then replace it only after the new data is complete.
            await using (var stream = new FileStream(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await stream.WriteAsync(bytes);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            try { File.Delete(temporaryPath); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}

internal sealed record JoinedActivityData(int Version, string[] ActivityIds);

[JsonSerializable(typeof(JoinedActivityData))]
internal partial class JoinedActivityJsonContext : JsonSerializerContext { }
