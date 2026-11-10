using System.ComponentModel;
using System.Runtime.CompilerServices;
using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public class DiscoverViewModel : INotifyPropertyChanged
{
    private readonly SampleCatalog catalog;
    private string selectedCategory = "All";

    public IReadOnlyList<string> Categories => catalog.Categories;
    public string City => catalog.City;
    public IReadOnlyList<Place> Places { get; private set; }
    public string ResultsSummary
    {
        get
        {
            var noun = Places.Count == 1 ? "place" : "places";
            return $"{Places.Count} fictional sample {noun} · {SelectedCategory}";
        }
    }
    public bool IsEmpty => Places.Count == 0;

    public string SelectedCategory
    {
        get => selectedCategory;
        set
        {
            // Ignore unsupported route values and the Picker's temporary null selection.
            if (!Categories.Contains(value) || selectedCategory == value)
                return;

            selectedCategory = value;
            Places = value == "All"
                ? catalog.Places
                : catalog.Places.Where(place => place.Category == value).ToList();
            OnPropertyChanged();
            OnPropertyChanged(nameof(Places));
            OnPropertyChanged(nameof(ResultsSummary));
            OnPropertyChanged(nameof(IsEmpty));
        }
    }

    public DiscoverViewModel(SampleCatalog catalog)
    {
        this.catalog = catalog;
        Places = catalog.Places;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
