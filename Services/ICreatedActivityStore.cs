using CityLink.Models;

namespace CityLink.Services;

public interface ICreatedActivityStore
{
    Task<IReadOnlyList<CreatedActivity>> ReadAsync();
    Task WriteAsync(IReadOnlyList<CreatedActivity> activities);
}
