using CrewHop.Services;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.ViewModels;

public class ActivitiesViewModel
{
    public IReadOnlyList<Activity> Activities { get; }

    public ActivitiesViewModel(SampleCatalog catalog)
    {
        Activities = catalog.SampleActivities;
    }
}
