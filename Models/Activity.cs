namespace CityLink.Models;

public class Activity
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Category { get; init; } = "";
    public string Location { get; init; } = "";
    public string Schedule { get; init; } = "";
    public int ParticipantCount { get; init; }
    public string Kind { get; init; } = "Social activity";
    public string Description { get; init; } = "";
    public string AttendanceLabel => $"{ParticipantCount} sample participants · not real attendance";
}
