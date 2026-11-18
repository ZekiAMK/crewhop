using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public enum ProfileActivityGroup { Created, Joined, Past }

public class ProfileViewModel(MyActivitiesViewModel myActivities, SampleCatalog catalog) : INotifyPropertyChanged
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
    public int UpcomingCount { get; private set; }
    public int PastCount => PastSaved.Count;
    public int CancelledCount { get; private set; }
    public int UndatedCount { get; private set; }
    public string Summary => $"{SavedCount} saved {(SavedCount == 1 ? "activity" : "activities")}";
    public string StatusSummary => $"{UpcomingCount} upcoming · {PastCount} past · {CancelledCount} cancelled · {UndatedCount} undated";
    public bool IsBusy { get; private set; }
    public bool ShowSummary => hasLoaded && !IsBusy && !HasError;
    public string ErrorMessage => myActivities.ErrorMessage;
    public bool HasError => !IsBusy && myActivities.HasError;
    public IReadOnlyList<Activity> CreatedSaved { get; private set; } = [];
    public IReadOnlyList<Activity> JoinedSaved { get; private set; } = [];
    public IReadOnlyList<Activity> PastSaved { get; private set; } = [];
    public IReadOnlyList<Activity> CreatedExamples { get; private set; } = [];
    public IReadOnlyList<Activity> JoinedExamples { get; private set; } = [];
    public IReadOnlyList<Activity> PastExamples { get; private set; } = [];

    public string CreatedLink => LinkLabel(ProfileActivityGroup.Created, CreatedSaved, CreatedExamples);
    public string JoinedLink => LinkLabel(ProfileActivityGroup.Joined, JoinedSaved, JoinedExamples);
    public string PastLink => LinkLabel(ProfileActivityGroup.Past, PastSaved, PastExamples);
    public string GroupTitle => $"{group} Activities";
    public string GroupDescription => group switch
    {
        ProfileActivityGroup.Joined => "Activities you've joined on this device.",
        ProfileActivityGroup.Past => "Saved activities whose start time has passed. Past plans do not confirm attendance.",
        _ => "Activities you've created on this device."
    };
    public IReadOnlyList<Activity> GroupSaved => group switch
    {
        ProfileActivityGroup.Joined => JoinedSaved,
        ProfileActivityGroup.Past => PastSaved,
        _ => CreatedSaved
    };
    public IReadOnlyList<Activity> GroupExamples => group switch
    {
        ProfileActivityGroup.Joined => JoinedExamples,
        ProfileActivityGroup.Past => PastExamples,
        _ => CreatedExamples
    };
    public string SavedHeading => ShowSummary ? $"Saved on this device ({GroupSaved.Count})" : "Saved on this device";
    public bool ShowGroupSaved => ShowSummary || (!IsBusy && GroupSaved.Count > 0);
    public bool GroupIsEmpty => ShowSummary && GroupSaved.Count == 0;
    public bool HasExamples => GroupExamples.Count > 0;

    private string LinkLabel(ProfileActivityGroup activityGroup, IReadOnlyList<Activity> saved, IReadOnlyList<Activity> examples)
    {
        var count = ShowSummary ? $" · {saved.Count} saved" : "";
        return $"{activityGroup} Activities ›\n{examples.Count} examples{count}";
    }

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
        if (lastProjection is null)
            RefreshSummary(DateTime.Now);
        else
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
        var upcoming = byStatus["Upcoming"].OrderBy(a => a.StartsAt).ThenBy(a => a.Name).ToArray();
        var byDate = saved.OrderByDescending(a => a.StartsAt).ThenBy(a => a.Name).ToArray();
        Upcoming = upcoming.Take(3).ToArray();
        nextStart = upcoming.FirstOrDefault()?.StartsAt;
        SavedCount = saved.Count;
        UpcomingCount = upcoming.Length;
        CancelledCount = byStatus["Cancelled"].Count();
        UndatedCount = byStatus["Undated"].Count();
        // These relationship lists may overlap history. Only the status counts partition the saved total.
        CreatedSaved = byDate.Where(a => a.IsCreatedByYou).ToArray();
        JoinedSaved = byDate.Where(a => a.IsJoined).ToArray();
        PastSaved = byStatus["Past"].OrderByDescending(a => a.StartsAt).ThenBy(a => a.Name).ToArray();
        hasLoaded = true;

        if (lastProjection?.Date != now.Date)
            RefreshExamples(now.Date);
        lastProjection = now;
        Notify();
    }

    private void RefreshExamples(DateTime today)
    {
        // Base the fictional dates on today so these examples stay in the intended sections.
        CreatedExamples = [
            Example("friendly-kickabout", today.AddDays(1)),
            Example("coffee-conversation", today.AddDays(3)),
            Example("gym-company", today.AddDays(5)),
            Example("bowling-together", today.AddDays(7)),
            Example("study-company", today.AddDays(9))
        ];
        JoinedExamples = [
            Example("language-table", today.AddDays(2)),
            Example("board-games", today.AddDays(4)),
            Example("easy-run", today.AddDays(6)),
            Example("dinner-company", today.AddDays(8)),
            Example("basketball-plan", today.AddDays(10))
        ];
        PastExamples = [
            Example("cinema-company", today.AddDays(-1)),
            Example("harbour-hello", today.AddDays(-3)),
            Example("escape-team", today.AddDays(-5)),
            Example("gaming-evening", today.AddDays(-7)),
            Example("international-hello", today.AddDays(-9))
        ];
    }

    private Activity Example(string sampleId, DateTime date)
    {
        var sample = catalog.SampleActivities.Single(activity => activity.Id == sampleId);
        var start = date.Add(sample.StartsAt.GetValueOrDefault().TimeOfDay);

        // Copy only card metadata. Profile examples never enter the shared catalogue or saved activity flow.
        return new Activity
        {
            Id = $"profile-example-{sample.Id}",
            Name = sample.Name,
            Category = sample.Category,
            Location = sample.Location,
            PlaceId = sample.PlaceId,
            StartsAt = start,
            Schedule = CreatedActivity.FormatSchedule(start)
        };
    }

    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    public event PropertyChangedEventHandler? PropertyChanged;
}
