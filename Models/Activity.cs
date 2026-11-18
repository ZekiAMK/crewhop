using System.ComponentModel;

namespace CrewHop.Models;

public class Activity : INotifyPropertyChanged
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Category { get; init; } = "";
    public string Location { get; init; } = "";
    public string? PlaceId { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public bool HasCoordinates => GeoCoordinates.IsValid(Latitude, Longitude);
    public string Schedule { get; init; } = "";
    public int ParticipantCount { get; init; }
    public DateTime? StartsAt { get; init; }
    public int? Capacity { get; init; }
    public bool IsCancelled { get; init; }
    public string PromotionLabel { get; internal set; } = "";
    public bool HasPromotionLabel => PromotionLabel.Length > 0;
    public string? PromotionId { get; init; }
    public bool CanJoinAt(DateTime now) => IsSample && !IsCancelled && (StartsAt is null || StartsAt > now) && (Capacity is null || DisplayParticipantCount < Capacity);
    public bool CanJoin => CanJoinAt(DateTime.Now);
    public string StateLabel => IsCancelled ? "Cancelled" : "Available";
    public string CapacityLabel => Capacity is null ? "No capacity limit" : $"{DisplayParticipantCount} / {Capacity} places";
    public string Kind { get; init; } = "Social activity";
    public string Description { get; init; } = "";
    // Only the shared catalogue disclaimer is omitted; personal text and activity-specific caveats stay intact.
    public string DisplayDescription
    {
        get
        {
            const string suffix = " Fictional demo only: no host, reservation or confirmed gathering. The venue has not organised this activity.";
            return IsSample && Description.EndsWith(suffix, StringComparison.Ordinal)
                ? Description[..^suffix.Length] : Description;
        }
    }
    public string DisplaySchedule => IsSample && Schedule.StartsWith("Demo \u00b7 ", StringComparison.Ordinal) ? Schedule[7..] : Schedule;
    public bool IsCreatedByYou { get; init; }
    public bool IsSample => !IsCreatedByYou;
    public string ContentNotice => IsCreatedByYou ? "Your activity - saved on this device" : "Example activity";
    public bool IsJoined { get; private set; }
    public bool ParticipationLoaded { get; private set; }
    public int DisplayParticipantCount => ParticipantCount + (IsJoined ? 1 : 0);
    public string CardParticipationSummary
    {
        get
        {
            var count = DisplayParticipantCount;
            var places = Capacity is int capacity ? $"{count} / {capacity} places"
                : $"{count} {(count == 1 ? "participant" : "participants")}";
            return IsCreatedByYou ? $"{places} · Created by you" : IsJoined ? $"{places} · Joined" : places;
        }
    }
    public string AttendanceLabel => IsCreatedByYou ? "You are the organiser" : IsJoined
        ? $"Example participants: {ParticipantCount} - joined locally" : $"Example participants: {ParticipantCount}";
    public string ParticipationLabel => IsCreatedByYou ? "Created by you" : !ParticipationLoaded ? "Saved status not loaded"
        : IsJoined ? "Joined on this device" : "Not joined";

    internal void SetParticipation(bool joined)
    {
        // The local organiser is already counted once; a stale joined ID cannot count them twice.
        joined = joined && IsSample;
        if (ParticipationLoaded && IsJoined == joined)
            return;
        IsJoined = joined;
        ParticipationLoaded = true;
        // Status, button labels and the demo count all depend on these two flags.
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
