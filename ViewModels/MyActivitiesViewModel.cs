using System.ComponentModel;
using CityLink.Services;
using Activity = CityLink.Models.Activity;

namespace CityLink.ViewModels;

public class MyActivitiesViewModel(ActivityParticipation participation) : INotifyPropertyChanged
{
    public IReadOnlyList<Activity> Activities { get; private set; } = [];
    public bool IsBusy { get; private set; }
    public string ErrorMessage { get; private set; } = "";
    public bool HasError => ErrorMessage.Length > 0;
    public bool ShowResults => !IsBusy && !HasError;
    public bool IsEmpty => ShowResults && Activities.Count == 0;
    public string Summary => $"{Activities.Count} joined demo {(Activities.Count == 1 ? "activity" : "activities")}";

    public async Task RefreshAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        Notify();
        try
        {
            ErrorMessage = await participation.LoadAsync() ?? "";
            Activities = participation.JoinedActivities;
        }
        finally { IsBusy = false; Notify(); }
    }

    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    public event PropertyChangedEventHandler? PropertyChanged;
}
