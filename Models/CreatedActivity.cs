using System.Globalization;

namespace CrewHop.Models;

public sealed record CreatedActivity(string Id, string Name, DateTime StartsAt, string Location,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] string? PlaceId = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] double? Latitude = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] double? Longitude = null,
    string Description = "", string Category = "Your activity", int? Capacity = null,
    bool IsCancelled = false, string? PromotionId = null)
{
    // A saved plan remains valid after its scheduled time passes.
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsValid => Id is not null && Id.StartsWith("local-", StringComparison.Ordinal) && Guid.TryParse(Id[6..], out _) &&
        !string.IsNullOrWhiteSpace(Name) && Name.Length <= 100 &&
        !string.IsNullOrWhiteSpace(Location) && Location.Length <= 200 &&
        StartsAt != default && StartsAt.Kind == DateTimeKind.Unspecified &&
        GeoCoordinates.IsOptionalPairValid(Latitude, Longitude) &&
        (PlaceId is null || !string.IsNullOrWhiteSpace(PlaceId) && PlaceId.Length <= 100) &&
        Description is not null && Description.Length <= 2000 &&
        !string.IsNullOrWhiteSpace(Category) && Category.Length <= 100 &&
        (Capacity is null or >= 1 and <= 1000) &&
        (PromotionId is null || !string.IsNullOrWhiteSpace(PromotionId) && PromotionId.Length <= 100);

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
    public Activity ToActivity(Place? place = null) => new()
    {
        Id = Id, Name = Name, Location = Location, IsCreatedByYou = true,
        PlaceId = PlaceId, Latitude = place?.Latitude ?? Latitude, Longitude = place?.Longitude ?? Longitude,
        Schedule = FormatSchedule(StartsAt), StartsAt = StartsAt, Capacity = Capacity,
        IsCancelled = IsCancelled, PromotionId = PromotionId, ParticipantCount = 1,
        Category = Category, Kind = "Created on this device",
        Description = string.IsNullOrWhiteSpace(Description)
            ? "Your own plan, saved on this phone. It has not been published or shared with other people." : Description
    };
}
