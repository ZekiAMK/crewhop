using CrewHop.Models;

namespace CrewHop.Controls;

// Reuse the same cards and navigation while the native list recycles heterogeneous rows.
public sealed class CatalogResultTemplateSelector : DataTemplateSelector
{
    public DataTemplate PlaceTemplate { get; set; } = null!;
    public DataTemplate ActivityTemplate { get; set; } = null!;
    protected override DataTemplate OnSelectTemplate(object item, BindableObject container) => item switch
    {
        Place => PlaceTemplate,
        CrewHop.Models.Activity => ActivityTemplate,
        _ => throw new ArgumentException("Unsupported catalog result.", nameof(item))
    };
}
