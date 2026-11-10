using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.ViewModels;

public class SearchViewModel : INotifyPropertyChanged
{
    private readonly CatalogSearch search;
    private string query = "";

    public string Query
    {
        get => query;
        set
        {
            var next = value ?? "";
            if (query == next)
                return;
            query = next;
            Refresh();
        }
    }

    public IReadOnlyList<Place> Places { get; private set; } = [];
    public IReadOnlyList<Activity> Activities { get; private set; } = [];
    public bool HasPlaces => Places.Count > 0;
    public bool HasActivities => Activities.Count > 0;
    public bool IsEmpty => !HasPlaces && !HasActivities;
    public string ResultsSummary => $"{Places.Count} {(Places.Count == 1 ? "place" : "places")} · " +
        $"{Activities.Count} {(Activities.Count == 1 ? "activity" : "activities")} · local results";

    public SearchViewModel(CatalogSearch search)
    {
        this.search = search;
        Refresh();
    }

    public void Refresh()
    {
        // Re-run the same query after personal plans load as well as when the search text changes.
        (Places, Activities) = search.Search(query);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
