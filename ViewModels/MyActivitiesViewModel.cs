using System.ComponentModel;
using CrewHop.Services;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.ViewModels;

public class MyActivitiesViewModel(ActivityParticipation participation, CreatedActivities created, SampleCatalog catalog) : INotifyPropertyChanged
{
    private IReadOnlyList<Activity> saved = [];
    public IReadOnlyList<string> Sections { get; } = ["Upcoming", "Past", "Cancelled", "Undated"];
    public IReadOnlyList<string> Filters { get; } = ["All", "Created", "Joined"];
    private string section = "Upcoming";
    private string filter = "All";
    public string Section { get => section; set { if (section == value || !Sections.Contains(value)) return; section = value; Reclassify(DateTime.Now); } }
    public string Filter { get => filter; set { if (filter == value || !Filters.Contains(value)) return; filter = value; Reclassify(DateTime.Now); } }
    public IReadOnlyList<Activity> Activities { get; private set; } = [];
    // Profile shares this loaded projection so its preview and history use the same rules.
    public IReadOnlyList<Activity> SavedActivities => saved;
    public bool IsBusy { get; private set; }
    public string ErrorMessage { get; private set; } = "";
    public bool HasError => ErrorMessage.Length > 0;
    public bool ShowResults => !IsBusy && !HasError;
    public bool IsEmpty => ShowResults && Activities.Count == 0;
    public string Summary => $"{Section} · {Activities.Count} {(Activities.Count == 1 ? "activity" : "activities")}";
    public string SectionNotice => Section switch {
        "Past" => "Past plans do not confirm that you attended.",
        "Cancelled" => "Cancelled plans are kept here with their original schedule.",
        "Undated" => "These saved plans have no scheduled date. Open a plan to review it.",
        _ => "Your next plans, nearest first." };
    public string EmptyMessage => $"No {Section.ToLowerInvariant()} activities for this filter.";

    // A start at the current instant belongs to history; cancellation always takes precedence.
    public static string Classify(Activity activity, DateTime now) => activity.IsCancelled ? "Cancelled"
        : activity.StartsAt is not DateTime start ? "Undated" : start <= now ? "Past" : "Upcoming";

    public void Reclassify(DateTime now)
    {
        var result = saved.Where(a => Classify(a, now) == Section &&
            (Filter == "All" || Filter == "Created" && a.IsCreatedByYou || Filter == "Joined" && a.IsJoined));
        Activities = (Section == "Past" ? result.OrderByDescending(a => a.StartsAt) : result.OrderBy(a => a.StartsAt))
            .ThenBy(a => a.Name).ToArray();
        Notify();
    }

    public async Task RefreshAsync()
    {
        if (IsBusy) return;
        IsBusy = true; Notify();
        try
        {
            var createdError = await created.LoadAsync();
            var joinedError = await participation.LoadAsync();
            ErrorMessage = string.Join("\n", new[] { createdError, joinedError }.Where(e => e is not null));
            saved = catalog.Created.Concat(participation.JoinedActivities).DistinctBy(a => a.Id).ToArray();
            foreach (var activity in saved)
                activity.PromotionLabel = string.Join(", ", catalog.PromotionsForActivity(activity.Id).Select(p => p.Title));
            Reclassify(DateTime.Now);
        }
        finally { IsBusy = false; Notify(); }
    }
    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    public event PropertyChangedEventHandler? PropertyChanged;
}
