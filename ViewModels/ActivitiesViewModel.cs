using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public class ActivitiesViewModel(SampleCatalog catalog) : INotifyPropertyChanged
{
    private string selectedCategory = "All";
    public IReadOnlyList<Activity> Activities { get; private set; } = [];
    public IReadOnlyList<string> Categories => new[] { "All" }.Concat(ActivityCategories.All)
        .Concat(catalog.Created.Select(a => a.Category)).Distinct().ToArray();
    public string SelectedCategory
    {
        get => selectedCategory;
        set { if (value == selectedCategory || !Categories.Contains(value)) return; selectedCategory = value; Refresh(); }
    }
    public bool IsEmpty => Activities.Count == 0;
    public string Summary => $"{Activities.Count} activities · {SelectedCategory}";
    public void Refresh()
    {
        // Personal plans and examples use the same cards and detail routes.
        Activities = catalog.Created.Concat(catalog.SampleActivities)
            .Where(a => SelectedCategory == "All" || a.Category == SelectedCategory).ToArray();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }
    public event PropertyChangedEventHandler? PropertyChanged;
}
