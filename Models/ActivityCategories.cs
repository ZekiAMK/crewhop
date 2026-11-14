namespace CrewHop.Models;

// Flat labels shared by the form, sample activities and category filters.
public static class ActivityCategories
{
    public static IReadOnlyList<string> All { get; } = Array.AsReadOnly(new[]
    {
        "Coffee meetup", "Dinner group", "Language exchange", "Board games", "Casual meetup",
        "Football", "Basketball", "Running", "Gym session", "Other sports",
        "Bowling", "Cinema", "Escape room", "Gaming", "Study group", "University meetup",
        "International students", "Other student activities"
    });
}
