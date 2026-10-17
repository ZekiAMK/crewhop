using System.ComponentModel;
using CityLink.Models;
using CityLink.Services;

namespace CityLink.ViewModels;

public class PlaceDetailViewModel(SampleCatalog catalog) : INotifyPropertyChanged
{
    public Place Place { get; private set; } = new();
    public bool IsAvailable { get; private set; }
    public bool IsMissing => !IsAvailable;

    public void Load(string? id)
    {
        var place = catalog.FindPlace(id);
        IsAvailable = place is not null;
        Place = place ?? new Place();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
