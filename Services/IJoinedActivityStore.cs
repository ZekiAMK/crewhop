namespace CityLink.Services;

public interface IJoinedActivityStore
{
    Task<IReadOnlyCollection<string>> ReadAsync();
    Task WriteAsync(IReadOnlyCollection<string> activityIds);
}
