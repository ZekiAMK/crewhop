using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public class CreateActivityViewModel(CreatedActivities activities) : INotifyPropertyChanged
{
    // Reuse one ID if this form has to retry saving the same draft.
    private readonly string draftId = "local-" + Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public DateTime? Date { get; set; } = DateTime.Today.AddDays(1);
    public TimeSpan? Time { get; set; } = new(18, 0, 0);
    public bool IsBusy { get; private set; }
    public bool IsSaved { get; private set; }
    public bool CanEdit => !IsBusy && !IsSaved;
    public bool ShowForm => !IsSaved;
    public string TitleText => IsSaved ? "Activity saved" : "Make a plan";
    public string SavedSchedule => Date is not null && Time is not null
        ? (Date.Value.Date + Time.Value).ToString("ddd, d MMM yyyy · HH:mm") : "";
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
            ErrorMessage = await activities.SaveAsync(new CreatedActivity(draftId, Name.Trim(), startsAt, Location.Trim())) ?? "";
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
        return "";
    }

    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    public event PropertyChangedEventHandler? PropertyChanged;
}
