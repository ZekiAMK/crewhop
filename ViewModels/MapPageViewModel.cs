using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services.Location;
using CrewHop.Services;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.ViewModels;

// This is a view of catalog records, not a second database of map locations.
public sealed class MapResult
{
    public double? DistanceKm { get; init; }
    public string DistanceLabel => DistanceKm is null ? "" : LocationDiscovery.FormatDistance(DistanceKm).Replace(" · straight-line", "");
    public string DistanceText => LocationDiscovery.FormatDistance(DistanceKm);
    public Place? Place { get; init; }
    public Activity? Activity { get; init; }
    public string PromotionText { get; init; } = "";
    public bool HasPromotion => PromotionText.Length > 0;
    public bool IsActivity => Activity is not null;
    public string Id => Activity?.Id ?? Place!.Id;
    public string Key => (IsActivity ? "activity:" : "place:") + Id;
    public string Name => Activity?.Name ?? Place!.Name;
    public string Category => Activity?.Category ?? Place!.Category;
    public string Location => Activity?.Location ?? Place!.Address;
    public string Description => Activity is { } activity ? activity.DisplaySchedule + "\n" + activity.DisplayDescription : Place!.DisplayDescription;
    public string Notice => Activity?.ContentNotice ?? Place!.ContentNotice;
    public double? Latitude => Activity is not null ? Activity.Latitude : Place!.Latitude;
    public double? Longitude => Activity is not null ? Activity.Longitude : Place!.Longitude;
    public bool HasCoordinates => Activity?.HasCoordinates ?? Place!.HasCoordinates;
    public bool IsUnmapped => !HasCoordinates;
    public string Route => (IsActivity ? "activity-details" : "place-details") + "?id=" + Uri.EscapeDataString(Id);
}

public sealed class MapPageViewModel : INotifyPropertyChanged
{
    private readonly SampleCatalog catalog;
    private readonly CatalogSearch search;
    public LocationDiscovery? Nearby { get; }
    private int nearbyRevision;
    private string? nearbyRadius;
    private GeoPoint? nearbyReference;
    private string? nearbyCityId;
    private DiscoveryReferenceKind? nearbyReferenceKind;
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
        var referenceChanged = nearbyReference != Nearby.Reference || nearbyCityId != Nearby.SelectedCity?.Id || nearbyReferenceKind != Nearby.ReferenceKind;
        var needsFit = nearbyRadius != Nearby.Radius || referenceChanged;
        // A previous detail link must not leak its venue into a newly selected city.
        if (referenceChanged) FocusKey = null;
        nearbyRevision = Nearby.Revision;
        nearbyRadius = Nearby.Radius;
        nearbyReference = Nearby.Reference;
        nearbyCityId = Nearby.SelectedCity?.Id;
        nearbyReferenceKind = Nearby.ReferenceKind;
        Refresh();
        if (needsFit) FiltersChanged?.Invoke(this, EventArgs.Empty);
    }
    public MapPageViewModel(SampleCatalog catalog, CatalogSearch search, LocationDiscovery? nearby = null)
    {
        this.catalog = catalog;
        this.search = search;
        Nearby = nearby;
        nearbyRevision = nearby?.Revision ?? 0;
        nearbyRadius = nearby?.Radius;
        nearbyReference = nearby?.Reference;
        nearbyCityId = nearby?.SelectedCity?.Id;
        nearbyReferenceKind = nearby?.ReferenceKind;
    }
    private string query = "";
    private string category = "All";
    private bool isMap = true;
    private MapResult? selected;
    public string City => Nearby?.CityName ?? catalog.City;
    public IReadOnlyList<string> Categories => catalog.Categories;
    public string Query
    {
        get => query;
        set
        {
            var next = value ?? "";
            if (query == next) return;
            query = next;
            Refresh();
            FiltersChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public string SelectedCategory
    {
        get => category;
        set
        {
            if (category == value || !Categories.Contains(value)) return;
            category = value;
            Refresh();
            FiltersChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public bool IsMap { get => isMap; set { isMap = value; Notify(nameof(IsMap), nameof(IsList), nameof(HasSelection)); } }
    public bool IsList => !IsMap;
    public IReadOnlyList<MapResult> Results { get; private set; } = [];
    public IReadOnlyList<MapResult> SelectionGroup { get; private set; } = [];
    public bool HasMultipleAtLocation => SelectionGroup.Count > 1;
    public string SelectionSummary => HasMultipleAtLocation ? $"{SelectionGroup.Count} at this location" : "Selected location";
    public MapResult? Selected
    {
        get => selected;
        set { selected = value; Notify(nameof(Selected), nameof(HasSelection)); }
    }
    public bool HasSelection => IsMap && Selected is not null;
    public bool IsEmpty => Results.Count == 0;
    public string EmptyMessage => Nearby is { SelectedCity: null } ? "No local catalogue is available for this location. Explore the map or choose a supported city." : Nearby is not null && Nearby.SelectedCity?.Id != CityConfiguration.Default.Id ? $"The {City} place catalogue is not available yet. Explore its map or create a local activity." : "No matches. Clear the search, widen the nearby radius or choose another category.";
    public int PinCount => Results.Count(r => r.HasCoordinates);
    public int MappedLocationCount => Results.Where(r => r.HasCoordinates).Select(r => (r.Latitude, r.Longitude)).Distinct().Count();
    public string Summary => $"{Results.Count} {(Results.Count == 1 ? "result" : "results")} · {PinCount} mapped · {MappedLocationCount} {(MappedLocationCount == 1 ? "location" : "locations")}";
    public bool HasUnmapped => Results.Any(r => !r.HasCoordinates);
    public string UnmappedNotice => "Plans without coordinates are available in List view.";

    public string? FocusKey { get; set; }
    public void Refresh()
    {
        // Both views use exactly the same search and category result set. Only unlocated plans lack a pin.
        var result = search.Search(Query, SelectedCategory);
        Results = result.Places.Select(p => new MapResult { Place = p, DistanceKm = Nearby?.Distance(p.Latitude, p.Longitude), PromotionText = Offers(catalog.PromotionsForPlace(p.Id)) })
            .Concat(result.Activities.Select(a => new MapResult { Activity = a, DistanceKm = Nearby?.Distance(a.Latitude, a.Longitude), PromotionText = Offers(catalog.PromotionsForActivity(a.Id)) })).ToArray();
        if (Nearby is not null)
        {
            Results = Results.Where(r => r.Key == FocusKey || (Nearby.IncludesCity(r.Latitude, r.Longitude, r.Activity?.IsCreatedByYou == true) && Nearby.Includes(r.DistanceKm))).ToArray();
            if (Nearby.Sort == "Nearest first") Results = Results.OrderBy(r => r.DistanceKm ?? double.MaxValue).ToArray();
        }
        selected = null;
        SelectionGroup = [];
        Notify(nameof(City), nameof(Query), nameof(SelectedCategory), nameof(Results), nameof(Summary), nameof(IsEmpty),
            nameof(EmptyMessage), nameof(HasUnmapped), nameof(Selected), nameof(SelectionGroup), nameof(HasMultipleAtLocation), nameof(SelectionSummary), nameof(HasSelection));
    }

    public void Select(string key)
    {
        var item = Results.FirstOrDefault(r => r.Key == key);
        if (item is null) return;
        // A real venue and a demo activity can share a position. Let the user select either record.
        SelectionGroup = Results.Where(r => r.HasCoordinates && r.Latitude == item.Latitude && r.Longitude == item.Longitude).ToArray();
        Notify(nameof(SelectionGroup), nameof(HasMultipleAtLocation), nameof(SelectionSummary));
        // Update Picker.ItemsSource before selecting, otherwise Android can coerce the new item to null.
        Selected = item;
    }

    private static string Offers(IReadOnlyList<Promotion> promotions) =>
        string.Join(" · ", promotions.Select(p => p.Title + " (demo, not redeemable)"));
    private void Notify(params string[] names)
    {
        foreach (var name in names) PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    // User filter changes request framing; a data refresh or view switch must not undo manual exploration.
    public event EventHandler? FiltersChanged;
}
