using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.ViewModels;

// Each group retains the original catalog objects used by its existing card template.
public sealed class SearchResultGroup(string name, IEnumerable<object> results) : List<object>(results)
{
    public string Name { get; } = name;
}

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
    public IReadOnlyList<SearchResultGroup> Groups { get; private set; } = [];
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
        var groups = new List<SearchResultGroup>();
        if (HasPlaces) groups.Add(new("Places", Places));
        if (HasActivities) groups.Add(new("Activities", Activities));
        Groups = groups;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
