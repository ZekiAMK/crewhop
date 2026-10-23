using CrewHop.Models;

namespace CrewHop.Services;

public interface ICreatedActivityStore
{
    Task<IReadOnlyList<CreatedActivity>> ReadAsync();
    Task WriteAsync(IReadOnlyList<CreatedActivity> activities);
}
