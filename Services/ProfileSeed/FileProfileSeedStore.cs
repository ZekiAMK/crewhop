using System.Text.Json;
using System.Text.Json.Serialization;

namespace CrewHop.Services;

public interface IProfileSeedStore
{
    Task<ProfileSeedState?> ReadAsync();
    Task WriteAsync(ProfileSeedState state);
}

public sealed class FileProfileSeedStore(string directory) : IProfileSeedStore
{
    private readonly string path = Path.Combine(directory, "profile-seed.json");

    public async Task<ProfileSeedState?> ReadAsync()
    {
        string json;
        try { json = await File.ReadAllTextAsync(path); }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }

        var state = JsonSerializer.Deserialize(json, ProfileSeedJsonContext.Default.ProfileSeedState)
            ?? throw new InvalidDataException("Invalid profile setup data.");
        state.Validate();
        return state;
    }

    public async Task WriteAsync(ProfileSeedState state)
    {
        state.Validate();
        Directory.CreateDirectory(directory);
        var temporaryPath = path + ".tmp";
        var bytes = JsonSerializer.SerializeToUtf8Bytes(state, ProfileSeedJsonContext.Default.ProfileSeedState);
        try
        {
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

[JsonSerializable(typeof(ProfileSeedState))]
internal partial class ProfileSeedJsonContext : JsonSerializerContext { }
