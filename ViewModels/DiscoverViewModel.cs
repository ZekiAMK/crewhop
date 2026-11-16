using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services.Location;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public class DiscoverViewModel : INotifyPropertyChanged
{
    private readonly SampleCatalog catalog;
    private readonly CatalogSearch search;
    public LocationDiscovery? Nearby { get; }
    private int nearbyRevision;
    private bool observingNearby;
    public void AttachNearby()
    {
        if (Nearby is null || observingNearby) return;
        observingNearby = true;
        Nearby.PropertyChanged += OnNearbyChanged;
        OnNearbyChanged(null, new PropertyChangedEventArgs(null));
    }
    public void DetachNearby()
    {
        if (Nearby is not null) Nearby.PropertyChanged -= OnNearbyChanged;
        observingNearby = false;
    }
    private void OnNearbyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (Nearby is null || nearbyRevision == Nearby.Revision) return;
        nearbyRevision = Nearby.Revision;
        Refresh();
    }
    private string selectedCategory = "All";

    public IReadOnlyList<string> Categories => catalog.Categories;
    public string City => Nearby?.CityName ?? catalog.City;
    public IReadOnlyList<Place> Places { get; private set; } = [];
    public IReadOnlyList<Activity> Activities { get; private set; } = [];
    public bool HasActivities => Activities.Count > 0;
    public IReadOnlyList<Place> FeaturedPlaces => Nearby?.Sort == "Nearest first" ? [] : Places.Where(place => place.IsFeatured).ToList();
    public IReadOnlyList<Place> OtherPlaces => Nearby?.Sort == "Nearest first" ? Places : Places.Where(place => !place.IsFeatured).ToList();
    // Distance belongs to this reference-dependent view, never to the shared venue record.
    public IReadOnlyList<MapResult> FeaturedPlaceResults => FeaturedPlaces.Select(ToResult).ToArray();
    public IReadOnlyList<MapResult> OtherPlaceResults => OtherPlaces.Select(ToResult).ToArray();
    public string PlacesHeading => Nearby?.Sort == "Nearest first" ? "Nearest places" : "More places";
    private MapResult ToResult(Place place) => new() { Place = place, DistanceKm = Nearby?.Distance(place.Latitude, place.Longitude) };
    public bool HasFeaturedPlaces => FeaturedPlaces.Count > 0;
    public bool HasOtherPlaces => OtherPlaces.Count > 0;
    // Deals are a separate browse context; place filters stay ready when returning to Places.
    public IReadOnlyList<Promotion> Promotions => catalog.Promotions.Where(p => Nearby?.IncludesCity(p.Place.Latitude, p.Place.Longitude) ?? true).ToArray();
    private bool showingStudentDeals;
    public bool ShowingStudentDeals
    {
        get => showingStudentDeals;
        set
        {
            if (showingStudentDeals == value) return;
            showingStudentDeals = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }
    }
    public bool ShowingPlaces => !ShowingStudentDeals;
    public bool HasPromotions => Promotions.Count > 0;
    public string ResultsSummary
    {
        get
        {
            var noun = Places.Count == 1 ? "place" : "places";
            return $"{Places.Count} {noun} · {Activities.Count} activities · {SelectedCategory}";
        }
    }
    public string EmptyMessage => Nearby is { SelectedCity: null } ? "No local catalogue is available for this location. Explore the map or choose a supported city." : Nearby is not null && Nearby.SelectedCity?.Id != CityConfiguration.Default.Id ? $"The {City} place catalogue is not available yet. Explore its map or create a local activity." : "No matches. Widen the distance or choose another category.";
    public bool IsEmpty => Places.Count == 0 && Activities.Count == 0;

    public string SelectedCategory
    {
        get => selectedCategory;
        set
        {
            // Ignore unsupported route values and the Picker's temporary null selection.
            if (!Categories.Contains(value) || selectedCategory == value)
                return;

            selectedCategory = value;
            Refresh();
        }
    }

    public DiscoverViewModel(SampleCatalog catalog, LocationDiscovery? nearby = null)
    {
        this.catalog = catalog;
        Nearby = nearby;
        nearbyRevision = nearby?.Revision ?? 0;
        search = new CatalogSearch(catalog);
        Refresh();
    }

    public void Refresh()
    {
        // Discovery and its map route apply the same filter to the same shared catalog.
        (Places, Activities) = search.Search("", SelectedCategory);
        if (Nearby is not null)
        {
            Places = Places.Where(p => Nearby.IncludesCity(p.Latitude, p.Longitude)).Where(p => Nearby.Includes(Nearby.Distance(p.Latitude, p.Longitude))).ToArray();
            Activities = Activities.Where(a => Nearby.IncludesCity(a.Latitude, a.Longitude, a.IsCreatedByYou)).Where(a => Nearby.Includes(Nearby.Distance(a.Latitude, a.Longitude))).ToArray();
            if (Nearby.Sort == "Nearest first")
            {
                Places = Places.OrderBy(p => Nearby.Distance(p.Latitude, p.Longitude) ?? double.MaxValue).ToArray();
                Activities = Activities.OrderBy(a => Nearby.Distance(a.Latitude, a.Longitude) ?? double.MaxValue).ToArray();
            }
        }
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

}
