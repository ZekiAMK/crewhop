using System.ComponentModel;
using CrewHop.Models;

namespace CrewHop.ViewModels;

public class ProfileViewModel(MyActivitiesViewModel myActivities) : INotifyPropertyChanged
{
    public IReadOnlyList<Activity> Upcoming { get; private set; } = [];
    public bool HasUpcoming => Upcoming.Count > 0;
    public bool IsEmpty => !HasUpcoming && !HasError;
    public string Summary { get; private set; } = "";
    public string ErrorMessage => myActivities.ErrorMessage;
    public bool HasError => myActivities.HasError;

    public async Task RefreshAsync()
    {
        await myActivities.RefreshAsync();
        RefreshSummary(DateTime.Now);
    }

    public void RefreshSummary(DateTime now)
    {
        var saved = myActivities.SavedActivities;
        Upcoming = saved.Where(a => MyActivitiesViewModel.Classify(a, now) == "Upcoming")
            .OrderBy(a => a.StartsAt).ThenBy(a => a.Name).Take(3).ToArray();
        Summary = $"{saved.Count(a => a.IsCreatedByYou)} created - {saved.Count(a => a.IsJoined)} joined locally - {saved.Count(a => MyActivitiesViewModel.Classify(a, now) == "Past")} past";
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }
    public event PropertyChangedEventHandler? PropertyChanged;
}
