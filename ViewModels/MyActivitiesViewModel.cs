using System.ComponentModel;
using CrewHop.Services;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.ViewModels;

public class MyActivitiesViewModel(ActivityParticipation participation, CreatedActivities created, SampleCatalog catalog) : INotifyPropertyChanged
{
    public IReadOnlyList<Activity> Activities { get; private set; } = [];
    public bool IsBusy { get; private set; }
    public string ErrorMessage { get; private set; } = "";
    public bool HasError => ErrorMessage.Length > 0;
    public bool ShowResults => !IsBusy && !HasError;
    public bool IsEmpty => ShowResults && Activities.Count == 0;
    public string Summary => $"{Activities.Count} saved {(Activities.Count == 1 ? "activity" : "activities")}";

    public async Task RefreshAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        Notify();
        try
        {
            var createdError = await created.LoadAsync();
            var joinedError = await participation.LoadAsync();
            // This screen reports both stores' errors and only shows results when both loads succeed.
            ErrorMessage = string.Join("\n", new[] { createdError, joinedError }.Where(e => e is not null));
            Activities = catalog.Created.Concat(participation.JoinedActivities).ToList();
        }
        finally { IsBusy = false; Notify(); }
    }

    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    public event PropertyChangedEventHandler? PropertyChanged;
}
