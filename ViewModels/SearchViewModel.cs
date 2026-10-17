using System.ComponentModel;
using CityLink.Models;
using CityLink.Services;
using Activity = CityLink.Models.Activity;

namespace CityLink.ViewModels;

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
        $"{Activities.Count} {(Activities.Count == 1 ? "activity" : "activities")} · fictional samples";

    public SearchViewModel(CatalogSearch search)
    {
        this.search = search;
        Refresh();
    }

    private void Refresh()
    {
        (Places, Activities) = search.Search(query);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
