using System.Globalization;
using CrewHop.Models;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.Services;

public class CatalogSearch(SampleCatalog catalog)
{
    public (IReadOnlyList<Place> Places, IReadOnlyList<Activity> Activities) Search(string? query, string category = "All")
    {
        var terms = (query ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return (
            catalog.Places.Where(place => (category == "All" || place.Category == category) && Matches(terms, place.Name, place.Category,
                place.Description, place.Details, place.Area, place.Address)).ToList(),
            catalog.Activities.Where(activity => (category is "All" or "Events & Activities" || activity.Category == category || catalog.FindPlace(activity.PlaceId)?.Category == category) && Matches(terms, activity.Name, activity.Category,
                activity.Description, activity.Location, activity.Schedule)).ToList());
    }

    // Different words can match different fields, such as a category and a neighbourhood.
    private static bool Matches(string[] terms, params string[] fields) =>
        terms.All(term => fields.Any(field => CultureInfo.InvariantCulture.CompareInfo.IndexOf(
            field, term, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0));
}
