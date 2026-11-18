using CrewHop.Models;

namespace CrewHop.Services;

// Existing venues keep their official sources and IDs; the bundled OSM snapshot adds local places.
// Activities and offers are separate fictional content, never claims made by those venues.
public class SampleCatalog
{
    public CityConfiguration CityConfiguration { get; } = CrewHop.Models.CityConfiguration.Default;
    public string City => CityConfiguration.DisplayName;
    public IReadOnlyList<string> Categories { get; } = new[] { "All", "Restaurants", "Cafés", "Barbershops", "Clothing stores", "Entertainment", "Fitness & Sports", "Other local businesses", "Events & Activities" }.Concat(ActivityCategories.All).ToArray();

    // Stable internal IDs preserve existing navigation and local participation records.
    // Coordinates are the destinations published in the cited pages' directions links (checked 2026-11-13).
    public IReadOnlyList<Place> Places { get; } = new List<Place>
    {
        new Place { Id = "sample-kitchen", Name = "Street Coffee Brammersgade", Category = "Cafés", Area = "Frederiksbjerg, Aarhus", Address = "Brammersgade 15, 8000 Aarhus C", Latitude = 56.147216, Longitude = 10.204643, LocationSourceUrl = "https://www.visitaarhus.com/aarhus-region/plan-your-trip/street-coffee-brammersgade-gdk754949", Icon = "place_food.png", IsFeatured = true, Description = "A real café in Frederiksbjerg for a coffee break.", Details = "Street Coffee's Brammersgade café. Location checked against VisitAarhus and streetcoffee.dk. Check the venue directly for current opening hours and availability. CrewHop has no partnership with this venue." },
        new Place { Id = "sample-barber", Name = "Aarhus Barber · Borggade", Category = "Barbershops", Area = "Latinerkvarteret, Aarhus", Address = "Borggade 9, 8000 Aarhus C", Latitude = 56.1599369, Longitude = 10.2087238, LocationSourceUrl = "https://aarhusbarber.dk/", Icon = "place_cut.png", Description = "A real barbershop in central Aarhus.", Details = "Borggade branch. Address and map destination checked against aarhusbarber.dk. Appointments, services and prices must be confirmed directly with the venue. No CrewHop partnership or offer is implied." },
        new Place { Id = "sample-clothing", Name = "Salling Aarhus", Category = "Clothing stores", Area = "Strøget, Aarhus", Address = "Søndergade 27, 8000 Aarhus C", Latitude = 56.15459084117, Longitude = 10.206955969334, LocationSourceUrl = "https://www.visitaarhus.dk/aarhusregionen/planlaeg-ferien/salling-aarhus-gdk604084", Icon = "place_shop.png", Description = "A real department store with clothing and retail departments.", Details = "Location checked against VisitAarhus and salling.dk. Check directly for stock, opening hours and current services. CrewHop has no commercial partnership with Salling." },
        new Place { Id = "aros", Name = "ARoS Aarhus Art Museum", Category = "Entertainment", Area = "City centre, Aarhus", Address = "Aros Allé 2, 8000 Aarhus C", Latitude = 56.153919, Longitude = 10.199548, LocationSourceUrl = "https://www.visitaarhus.com/aarhus-region/plan-your-trip/aros-aarhus-art-museum-gdk1077501", Icon = "place_shop.png", Description = "A real art museum in Aarhus city centre.", Details = "Address and location checked against VisitAarhus and aros.dk. Admission, exhibitions and opening hours must be confirmed with the museum. Sample CrewHop meetups are not museum events." },
        new Place { Id = "dokk1", Name = "Dokk1", Category = "Other local businesses", Area = "Harbour, Aarhus", Address = "Hack Kampmanns Plads 2, 8000 Aarhus C", Latitude = 56.153450116643, Longitude = 10.214152336121, LocationSourceUrl = "https://www.visitaarhus.dk/aarhusregionen/planlaeg-ferien/turistinformation-i-informationen-i-dokk1-gdk1077572", Icon = "place_shop.png", Description = "A real public library and culture centre on the harbour.", Details = "A public service location, included alongside local businesses. Address and map destination checked against VisitAarhus and dokk1.dk. No room has been reserved for CrewHop's fictional study activity." }
    }.Concat(PreloadedPlaces.Load()).ToArray();

    public IReadOnlyList<Activity> Created { get; private set; } = [];
    public IReadOnlyList<Activity> Activities => SampleActivities.Concat(Created).ToList();
    internal void SetCreatedActivities(IReadOnlyList<CreatedActivity> activities)
    {
        var plans = activities.OrderBy(a => a.StartsAt).Select(a => a.ToActivity(FindPlace(a.PlaceId))).ToArray();
        SetPromotionLabels(plans);
        Created = plans;
    }
    public IReadOnlyList<Activity> SampleActivities { get; }
    public IReadOnlyList<Promotion> Promotions { get; }

    public SampleCatalog()
    {
        SampleActivities = DemoCatalog.Activities(Places);
        Promotions = DemoCatalog.Promotions(Places, SampleActivities);
        SetPromotionLabels(SampleActivities);
    }
    public Place? FindPlace(string? id) => Places.FirstOrDefault(p => p.Id == id);
    public Promotion? FindPromotion(string? id) => Promotions.FirstOrDefault(p => p.Id == id);
    public Activity? FindActivity(string? id) => Activities.FirstOrDefault(a => a.Id == id);
    public IReadOnlyList<Promotion> PromotionsForPlace(string? id) => Promotions.Where(p => p.PlaceId == id).ToList();
    public IReadOnlyList<Promotion> PromotionsForActivity(string? id) => PromotionsForActivity(id, FindActivity(id)?.PromotionId);

    private IReadOnlyList<Promotion> PromotionsForActivity(string? id, string? promotionId) =>
        Promotions.Where(p => (p.HasRelatedActivity && p.ActivityId == id) || p.Id == promotionId).ToList();

    private void SetPromotionLabels(IReadOnlyList<Activity> activities)
    {
        // Every activity card can show its related offers as soon as the catalogue publishes the record.
        foreach (var activity in activities)
            activity.PromotionLabel = string.Join(", ", PromotionsForActivity(activity.Id, activity.PromotionId).Select(p => p.Title));
    }
}
