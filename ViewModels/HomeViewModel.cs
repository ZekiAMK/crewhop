using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public class HomeViewModel
{
    public string AppName => AppInfo.Current.Name;
    public string City { get; }
    public IReadOnlyList<Place> Places { get; }
    public IReadOnlyList<Activity> Activities { get; }

    public HomeViewModel(SampleCatalog catalog)
    {
        City = catalog.City;
        Places = catalog.Places.Take(2).ToList();
        Activities = catalog.Activities.Take(1).ToList();
    }
}
