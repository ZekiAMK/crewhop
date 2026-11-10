using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public class PlaceDetailViewModel(SampleCatalog catalog) : INotifyPropertyChanged
{
    public Place Place { get; private set; } = new();
    public bool IsAvailable { get; private set; }
    public bool IsMissing => !IsAvailable;
    public IReadOnlyList<Promotion> Promotions => catalog.PromotionsForPlace(Place.Id);
    public bool HasPromotions => Promotions.Count > 0;

    public void Load(string? id)
    {
        var place = catalog.FindPlace(id);
        IsAvailable = place is not null;
        Place = place ?? new Place();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
