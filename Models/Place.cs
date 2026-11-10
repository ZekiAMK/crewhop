namespace CrewHop.Models;

public class Place
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Category { get; init; } = "";
    public string Description { get; init; } = "";
    public string Area { get; init; } = "";
    public string Icon { get; init; } = "";
    public string Details { get; init; } = "";
    // Editorial selection in the demo catalog, never a popularity or distance ranking.
    public bool IsFeatured { get; init; }
}
