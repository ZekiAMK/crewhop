using System.ComponentModel;

namespace CityLink.Models;

public class Activity : INotifyPropertyChanged
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Category { get; init; } = "";
    public string Location { get; init; } = "";
    public string Schedule { get; init; } = "";
    public int ParticipantCount { get; init; }
    public string Kind { get; init; } = "Social activity";
    public string Description { get; init; } = "";
    public bool IsJoined { get; private set; }
    public bool ParticipationLoaded { get; private set; }
    public int DisplayParticipantCount => ParticipantCount + (IsJoined ? 1 : 0);
    public string AttendanceLabel => IsJoined
        ? $"{DisplayParticipantCount} demo participants · includes you locally"
        : $"{ParticipantCount} sample participants · not real attendance";
    public string ParticipationLabel => !ParticipationLoaded ? "Saved status not loaded"
        : IsJoined ? "Joined on this device" : "Not joined · demo activity";

    internal void SetParticipation(bool joined)
    {
        if (ParticipationLoaded && IsJoined == joined)
            return;
        IsJoined = joined;
        ParticipationLoaded = true;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
