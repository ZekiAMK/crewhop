using System.ComponentModel;
using System.Globalization;
using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public class CreateActivityViewModel(CreatedActivities activities) : INotifyPropertyChanged
{
    // Reuse one ID if this form has to retry saving the same draft.
    private readonly string draftId = "local-" + Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public IReadOnlyList<Place> KnownPlaces => activities.KnownPlaces;
    private Place? selectedPlace;
    public Place? SelectedPlace
    {
        get => selectedPlace;
        set
        {
            selectedPlace = value;
            if (value is not null) Location = value.Name;
            Notify();
        }
    }
    public string LatitudeText { get; set; } = "";
    public string LongitudeText { get; set; } = "";
    public bool IsCustomLocation => SelectedPlace is null;
    public DateTime? Date { get; set; } = DateTime.Today.AddDays(1);
    public TimeSpan? Time { get; set; } = new(18, 0, 0);
    public bool IsBusy { get; private set; }
    public bool IsSaved { get; private set; }
    public bool CanEdit => !IsBusy && !IsSaved;
    public bool ShowForm => !IsSaved;
    public string TitleText => IsSaved ? "Activity saved" : "Make a plan";
    public string SavedSchedule => Date is not null && Time is not null
        ? CreatedActivity.FormatSchedule(Date.Value.Date + Time.Value) : "";
    public string SaveText => IsBusy ? "Saving…" : "Save activity";
    public string ErrorMessage { get; private set; } = "";
    public bool HasError => ErrorMessage.Length > 0;

    public async Task<bool> SaveAsync(DateTime now)
    {
        if (IsBusy || IsSaved) return false;
        ErrorMessage = Validate(now);
        if (HasError) { Notify(); return false; }
        IsBusy = true;
        Notify();
        try
        {
            // Preserve the clock time the user entered without applying a timezone conversion.
            var startsAt = DateTime.SpecifyKind(Date!.Value.Date + Time!.Value, DateTimeKind.Unspecified);
            // A known venue supplies its own position; free text never implies a guessed location.
            var lat = SelectedPlace?.Latitude ?? ParseCoordinate(LatitudeText);
            var lon = SelectedPlace?.Longitude ?? ParseCoordinate(LongitudeText);
            ErrorMessage = await activities.SaveAsync(new CreatedActivity(draftId, Name.Trim(), startsAt,
                SelectedPlace?.Name ?? Location.Trim(), SelectedPlace?.Id, lat, lon)) ?? "";
            IsSaved = !HasError;
            return IsSaved;
        }
        finally { IsBusy = false; Notify(); }
    }

    private string Validate(DateTime now)
    {
        if (string.IsNullOrWhiteSpace(Name)) return "Enter an activity name.";
        if (Name.Trim().Length > 100) return "Keep the activity name to 100 characters or fewer.";
        if (Date is null || Time is null || Time < TimeSpan.Zero || Time >= TimeSpan.FromDays(1))
            return "Choose a date and time.";
        if (Date.Value.Date + Time.Value <= now) return "Choose a date and time in the future.";
        if (string.IsNullOrWhiteSpace(Location)) return "Enter a meeting location.";
        if (Location.Trim().Length > 200) return "Keep the location to 200 characters or fewer.";
        if (SelectedPlace is null && (!string.IsNullOrWhiteSpace(LatitudeText) || !string.IsNullOrWhiteSpace(LongitudeText)) &&
            !GeoCoordinates.IsValid(ParseCoordinate(LatitudeText), ParseCoordinate(LongitudeText)))
            return "Enter both coordinates: latitude -85.05112878 to 85.05112878 and longitude -180 to 180. Use a decimal point.";
        return "";
    }

    private static double? ParseCoordinate(string text) => double.TryParse(text, NumberStyles.Float,
        CultureInfo.InvariantCulture, out var value) ? value : null;

    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    public event PropertyChangedEventHandler? PropertyChanged;
}
