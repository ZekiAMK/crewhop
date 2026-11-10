using System.Text.Json;
using System.Text.Json.Serialization;
using CrewHop.Models;

namespace CrewHop.Services;

public sealed class FileCreatedActivityStore(string directory) : ICreatedActivityStore
{
    private readonly string path = Path.Combine(directory, "created-activities.json");

    public async Task<IReadOnlyList<CreatedActivity>> ReadAsync()
    {
        string json;
        try { json = await File.ReadAllTextAsync(path); }
        catch (FileNotFoundException) { return []; }
        catch (DirectoryNotFoundException) { return []; }
        var data = JsonSerializer.Deserialize(json, CreatedActivityJsonContext.Default.CreatedActivityData);
        if (data is null || data.Version != 1 || data.Activities is null ||
            data.Activities.Any(a => a is null || !a.IsValid) ||
            data.Activities.Select(a => a.Id).Distinct(StringComparer.Ordinal).Count() != data.Activities.Length)
            throw new InvalidDataException("Invalid or unsupported activity data.");
        return data.Activities;
    }

    public async Task WriteAsync(IReadOnlyList<CreatedActivity> activities)
    {
        Directory.CreateDirectory(directory);
        var temporaryPath = path + ".tmp";
        var bytes = JsonSerializer.SerializeToUtf8Bytes(new CreatedActivityData(1, activities.ToArray()),
            CreatedActivityJsonContext.Default.CreatedActivityData);
        try
        {
            // Keep the previous file in place until the replacement has been written and flushed.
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

internal sealed record CreatedActivityData(int Version, CreatedActivity[] Activities);
[JsonSerializable(typeof(CreatedActivityData))]
internal partial class CreatedActivityJsonContext : JsonSerializerContext { }
