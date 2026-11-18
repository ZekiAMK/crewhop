using System.ComponentModel;
using CrewHop.Models;

namespace CrewHop.ViewModels;

public enum ProfileActivityGroup { Created, Joined, Past }

public class ProfileViewModel(MyActivitiesViewModel myActivities) : INotifyPropertyChanged
{
    private DateTime? lastProjection;
    private DateTime? nextStart;
    private bool hasLoaded;
    private ProfileActivityGroup group;

    public IReadOnlyList<Activity> Upcoming { get; private set; } = [];
    public bool HasUpcoming => !IsBusy && Upcoming.Count > 0;
    public bool IsEmpty => ShowSummary && Upcoming.Count == 0;
    public bool ShowUpcoming => HasUpcoming || IsEmpty;
    public int SavedCount { get; private set; }
    public int UpcomingCount => Created.Count + Joined.Count;
    public int PastCount => Past.Count;
    public int CancelledCount { get; private set; }
    public int UndatedCount { get; private set; }
    public string Summary => $"{SavedCount} {(SavedCount == 1 ? "activity" : "activities")}";
    public string StatusSummary => string.Join(" · ", new[]
    {
        UpcomingCount > 0 ? $"{UpcomingCount} upcoming" : null,
        PastCount > 0 ? $"{PastCount} past" : null,
        CancelledCount > 0 ? $"{CancelledCount} cancelled" : null,
        UndatedCount > 0 ? $"{UndatedCount} undated" : null
    }.OfType<string>());
    public bool HasStatusSummary => ShowSummary && SavedCount > 0;
    public bool IsBusy { get; private set; }
    public bool ShowGroups => hasLoaded && !IsBusy;
    public bool ShowSummary => ShowGroups && !HasError;
    public string ErrorMessage => "We couldn’t load all your activities.";
    public bool HasError => !IsBusy && myActivities.HasError;
    public IReadOnlyList<Activity> Created { get; private set; } = [];
    public IReadOnlyList<Activity> Joined { get; private set; } = [];
    public IReadOnlyList<Activity> Past { get; private set; } = [];

    public string CreatedLink => LinkLabel(ProfileActivityGroup.Created, Created.Count);
    public string JoinedLink => LinkLabel(ProfileActivityGroup.Joined, Joined.Count);
    public string PastLink => LinkLabel(ProfileActivityGroup.Past, Past.Count);
    public string GroupTitle => $"{group} Activities";
    public string GroupEmptyMessage => group switch
    {
        ProfileActivityGroup.Joined => "You haven’t joined any upcoming activities.",
        ProfileActivityGroup.Past => "You don’t have any past activities yet.",
        _ => "You haven’t created any upcoming activities."
    };
    public IReadOnlyList<Activity> GroupActivities => group switch
    {
        ProfileActivityGroup.Joined => Joined,
        ProfileActivityGroup.Past => Past,
        _ => Created
    };
    public bool ShowGroupActivities => !IsBusy && GroupActivities.Count > 0;
    public bool GroupIsEmpty => ShowSummary && GroupActivities.Count == 0;

    private string LinkLabel(ProfileActivityGroup activityGroup, int count) =>
        ShowSummary ? $"{activityGroup}\n{count}" : activityGroup.ToString();

    public void SelectGroup(ProfileActivityGroup selectedGroup)
    {
        if (group == selectedGroup) return;
        group = selectedGroup;
        Notify();
    }

    public async Task RefreshAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        Notify();
        try { await myActivities.RefreshAsync(); }
        finally
        {
            IsBusy = false;
            RefreshSummary(DateTime.Now);
        }
    }

    public void RefreshForTime(DateTime now)
    {
        // Keep the visible cards stable between scheduled starts and changes of day.
        if (lastProjection is not DateTime last || now < last || last.Date != now.Date ||
            nextStart is DateTime start && now >= start)
            RefreshSummary(now);
    }

    public void RefreshSummary(DateTime now)
    {
        var saved = myActivities.SavedActivities;
        var byStatus = saved.ToLookup(a => MyActivitiesViewModel.Classify(a, now));
        var upcoming = byStatus["Upcoming"].Where(a => a.IsCreatedByYou || a.IsJoined)
            .OrderBy(a => a.StartsAt).ThenBy(a => a.Name).ToArray();
        Created = upcoming.Where(a => a.IsCreatedByYou).ToArray();
        Joined = upcoming.Where(a => !a.IsCreatedByYou && a.IsJoined).ToArray();
        Past = byStatus["Past"].OrderByDescending(a => a.StartsAt).ThenBy(a => a.Name).ToArray();
        Upcoming = upcoming.Take(3).ToArray();
        nextStart = upcoming.FirstOrDefault()?.StartsAt;
        SavedCount = saved.Count;
        CancelledCount = byStatus["Cancelled"].Count();
        UndatedCount = byStatus["Undated"].Count();
        hasLoaded = true;
        lastProjection = now;
        Notify();
    }

    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    public event PropertyChangedEventHandler? PropertyChanged;
}
