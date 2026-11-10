namespace CrewHop.Models;

public sealed record CreatedActivity(string Id, string Name, DateTime StartsAt, string Location)
{
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsValid => Id is not null && Id.StartsWith("local-", StringComparison.Ordinal) && Guid.TryParse(Id[6..], out _) &&
        !string.IsNullOrWhiteSpace(Name) && Name.Length <= 100 &&
        !string.IsNullOrWhiteSpace(Location) && Location.Length <= 200 &&
        StartsAt != default && StartsAt.Kind == DateTimeKind.Unspecified;

    // Reuse the activity cards and detail page while storing only the plan's own fields.
    public Activity ToActivity() => new()
    {
        Id = Id, Name = Name, Location = Location, IsCreatedByYou = true,
        Schedule = StartsAt.ToString("ddd, d MMM yyyy · HH:mm", System.Globalization.CultureInfo.CurrentCulture),
        Category = "Your activity", Kind = "Created on this device",
        Description = "Your own plan, saved on this phone. It has not been published or shared with other people."
    };
}
