using CityLink.Services;
using Activity = CityLink.Models.Activity;

namespace CityLink.ViewModels;

public class ActivitiesViewModel
{
    public IReadOnlyList<Activity> Activities { get; }

    public ActivitiesViewModel(SampleCatalog catalog)
    {
        Activities = catalog.SampleActivities;
    }
}
