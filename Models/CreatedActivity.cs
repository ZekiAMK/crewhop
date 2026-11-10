using System.Globalization;

namespace CrewHop.Models;

public sealed record CreatedActivity(string Id, string Name, DateTime StartsAt, string Location)
{
    // A saved plan remains valid after its scheduled time passes.
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsValid => Id is not null && Id.StartsWith("local-", StringComparison.Ordinal) && Guid.TryParse(Id[6..], out _) &&
        !string.IsNullOrWhiteSpace(Name) && Name.Length <= 100 &&
        !string.IsNullOrWhiteSpace(Location) && Location.Length <= 200 &&
        StartsAt != default && StartsAt.Kind == DateTimeKind.Unspecified;

    internal static string FormatSchedule(DateTime startsAt)
    {
        var culture = CultureInfo.CurrentCulture;
        var calendar = culture.DateTimeFormat.Calendar;
        // A plan saved under another locale may fall outside this calendar's supported dates.
        if (startsAt < calendar.MinSupportedDateTime || startsAt > calendar.MaxSupportedDateTime)
            culture = CultureInfo.InvariantCulture;

        return startsAt.ToString("ddd, d MMM yyyy · HH:mm", culture);
    }

    // Reuse the activity cards and detail page while storing only the plan's own fields.
    public Activity ToActivity() => new()
    {
        Id = Id, Name = Name, Location = Location, IsCreatedByYou = true,
        Schedule = FormatSchedule(StartsAt),
        Category = "Your activity", Kind = "Created on this device",
        Description = "Your own plan, saved on this phone. It has not been published or shared with other people."
    };
}
