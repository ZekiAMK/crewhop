using System.Globalization;
using CityLink.Models;
using Activity = CityLink.Models.Activity;

namespace CityLink.Services;

public class CatalogSearch(SampleCatalog catalog)
{
    public (IReadOnlyList<Place> Places, IReadOnlyList<Activity> Activities) Search(string? query)
    {
        var terms = (query ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return (
            catalog.Places.Where(place => Matches(terms, place.Name, place.Category,
                place.Description, place.Details, place.Area)).ToList(),
            catalog.Activities.Where(activity => Matches(terms, activity.Name, activity.Category,
                activity.Description, activity.Location, activity.Schedule)).ToList());
    }

    private static bool Matches(string[] terms, params string[] fields) =>
        terms.All(term => fields.Any(field => CultureInfo.InvariantCulture.CompareInfo.IndexOf(
            field, term, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0));
}
