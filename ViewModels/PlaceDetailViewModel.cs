using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public class PlaceDetailViewModel(SampleCatalog catalog, Services.Location.LocationDiscovery? nearby = null) : INotifyPropertyChanged
{
    public Place Place { get; private set; } = new();
    public bool IsAvailable { get; private set; }
    public bool IsMissing => !IsAvailable;
    public IReadOnlyList<Promotion> Promotions => catalog.PromotionsForPlace(Place.Id);
    public bool HasPromotions => Promotions.Count > 0;
    public IReadOnlyList<Activity> RelatedActivities => catalog.Activities.Where(a => a.PlaceId == Place.Id).ToArray();
    public bool HasActivities => RelatedActivities.Count > 0;
    public string DistanceText => Services.Location.LocationDiscovery.FormatDistance(nearby?.Distance(Place.Latitude, Place.Longitude));
    public bool HasDistance => nearby is not null && Place.HasCoordinates;
    public string SourceLabel => $"{Place.DataSource} · snapshot {Place.SourceRetrievedAt}";
    public bool IsOpenStreetMap => Place.DataSource.Contains("OpenStreetMap", StringComparison.Ordinal);

    public void Load(string? id)
    {
        var place = catalog.FindPlace(id);
        IsAvailable = place is not null;
        Place = place ?? new Place();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
