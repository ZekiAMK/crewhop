using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public class ProfileViewModel(MyActivitiesViewModel myActivities, SampleCatalog catalog) : INotifyPropertyChanged
{
    public IReadOnlyList<Activity> Upcoming { get; private set; } = [];
    public bool HasUpcoming => Upcoming.Count > 0;
    public bool IsEmpty => !HasUpcoming && !HasError;
    public string Summary { get; private set; } = "";
    public string ErrorMessage => myActivities.ErrorMessage;
    public bool HasError => myActivities.HasError;
    public IReadOnlyList<Activity> CreatedExamples { get; private set; } = [];
    public IReadOnlyList<Activity> JoinedExamples { get; private set; } = [];
    public IReadOnlyList<Activity> PastExamples { get; private set; } = [];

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

        // Base the fictional dates on today so these examples stay in the intended sections.
        var today = now.Date;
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
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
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

    public event PropertyChangedEventHandler? PropertyChanged;
}
