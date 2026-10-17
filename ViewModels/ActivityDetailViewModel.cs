using System.ComponentModel;
using CityLink.Services;
using Activity = CityLink.Models.Activity;

namespace CityLink.ViewModels;

public class ActivityDetailViewModel(SampleCatalog catalog) : INotifyPropertyChanged
{
    public Activity Activity { get; private set; } = new();
    public bool IsAvailable { get; private set; }
    public bool IsMissing => !IsAvailable;

    public void Load(string? id)
    {
        var activity = catalog.FindActivity(id);
        IsAvailable = activity is not null;
        Activity = activity ?? new Activity();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
