using CrewHop.Models;

namespace CrewHop.Services;

// Venue facts are checked against official venue/tourism pages; activities and offers remain fictional.
public class SampleCatalog
{
    public CityConfiguration CityConfiguration { get; } = CrewHop.Models.CityConfiguration.Default;
    public string City => CityConfiguration.DisplayName;
    public IReadOnlyList<string> Categories { get; } = new[] { "All", "Restaurants", "Barbershops", "Clothing stores", "Entertainment", "Other local businesses", "Events & Activities" };

    // Stable internal IDs preserve existing navigation and local participation records.
    // Coordinates are the destinations published in the cited pages' directions links (checked 2026-11-13).
    public IReadOnlyList<Place> Places { get; } = new List<Place>
    {
        new Place { Id = "sample-kitchen", Name = "Street Coffee Brammersgade", Category = "Restaurants", Area = "Frederiksbjerg, Aarhus", Address = "Brammersgade 15, 8000 Aarhus C", Latitude = 56.147216, Longitude = 10.204643, LocationSourceUrl = "https://www.visitaarhus.com/aarhus-region/plan-your-trip/street-coffee-brammersgade-gdk754949", Icon = "place_food.png", IsFeatured = true, Description = "A real café in Frederiksbjerg for a coffee break.", Details = "Street Coffee's Brammersgade café. Location checked against VisitAarhus and streetcoffee.dk. Check the venue directly for current opening hours and availability. CrewHop has no partnership with this venue." },
        new Place { Id = "sample-barber", Name = "Aarhus Barber · Borggade", Category = "Barbershops", Area = "Latinerkvarteret, Aarhus", Address = "Borggade 9, 8000 Aarhus C", Latitude = 56.1599369, Longitude = 10.2087238, LocationSourceUrl = "https://aarhusbarber.dk/", Icon = "place_cut.png", Description = "A real barbershop in central Aarhus.", Details = "Borggade branch. Address and map destination checked against aarhusbarber.dk. Appointments, services and prices must be confirmed directly with the venue. No CrewHop partnership or offer is implied." },
        new Place { Id = "sample-clothing", Name = "Salling Aarhus", Category = "Clothing stores", Area = "Strøget, Aarhus", Address = "Søndergade 27, 8000 Aarhus C", Latitude = 56.15459084117, Longitude = 10.206955969334, LocationSourceUrl = "https://www.visitaarhus.dk/aarhusregionen/planlaeg-ferien/salling-aarhus-gdk604084", Icon = "place_shop.png", Description = "A real department store with clothing and retail departments.", Details = "Location checked against VisitAarhus and salling.dk. Check directly for stock, opening hours and current services. CrewHop has no commercial partnership with Salling." },
        new Place { Id = "aros", Name = "ARoS Aarhus Art Museum", Category = "Entertainment", Area = "City centre, Aarhus", Address = "Aros Allé 2, 8000 Aarhus C", Latitude = 56.153919, Longitude = 10.199548, LocationSourceUrl = "https://www.visitaarhus.com/aarhus-region/plan-your-trip/aros-aarhus-art-museum-gdk1077501", Icon = "place_shop.png", Description = "A real art museum in Aarhus city centre.", Details = "Address and location checked against VisitAarhus and aros.dk. Admission, exhibitions and opening hours must be confirmed with the museum. Sample CrewHop meetups are not museum events." },
        new Place { Id = "dokk1", Name = "Dokk1", Category = "Other local businesses", Area = "Harbour, Aarhus", Address = "Hack Kampmanns Plads 2, 8000 Aarhus C", Latitude = 56.153450116643, Longitude = 10.214152336121, LocationSourceUrl = "https://www.visitaarhus.dk/aarhusregionen/planlaeg-ferien/turistinformation-i-informationen-i-dokk1-gdk1077572", Icon = "place_shop.png", Description = "A real public library and culture centre on the harbour.", Details = "A public service location, included alongside local businesses. Address and map destination checked against VisitAarhus and dokk1.dk. No room has been reserved for CrewHop's fictional study activity." }
    };

    public IReadOnlyList<Activity> Created { get; private set; } = [];
    public IReadOnlyList<Activity> Activities => SampleActivities.Concat(Created).ToList();
    internal void SetCreatedActivities(IReadOnlyList<CreatedActivity> activities) =>
        Created = activities.OrderBy(a => a.StartsAt).Select(a => a.ToActivity(FindPlace(a.PlaceId))).ToList();
    public IReadOnlyList<Activity> SampleActivities { get; }
    public IReadOnlyList<Promotion> Promotions { get; }

    public SampleCatalog()
    {
        // One place record supplies the displayed venue and marker position for each fictional plan.
        Activity Sample(string id, string name, string category, string placeId, string schedule, int count, string description)
        {
            var place = FindPlace(placeId)!;
            return new Activity { Id = id, Name = name, Category = category, PlaceId = place.Id,
                Location = place.Name + (category is "Football" or "Bowling" ? " (meeting point only)" : ""), Latitude = place.Latitude, Longitude = place.Longitude,
                Schedule = schedule, ParticipantCount = count, Description = description };
        }
        SampleActivities = new[]
        {
            Sample("coffee-conversation", "Coffee & conversation", "Coffee meetup", "sample-kitchen", "Example Friday · 16:00", 4, "An imagined café meetup for newcomers in Aarhus. This is a fictional activity with no host, booking or scheduled gathering."),
            Sample("friendly-kickabout", "A friendly kickabout", "Football", "dokk1", "Example Saturday · 14:00", 8, "A fictional football plan: meet outside Dokk1 before travelling to a pitch to be agreed. The marker is only the meeting point, not a football pitch. No organiser, pitch or equipment has been booked."),
            Sample("bowling-together", "Bowling together", "Bowling", "dokk1", "Example Saturday · 18:00", 6, "An imagined bowling plan: meet outside Dokk1 before travelling to a bowling venue to be agreed. The marker is only the meeting point, not a bowling venue. No reservation, ticket price or organiser is provided."),
            Sample("study-company", "Study in good company", "Study group", "dokk1", "Example Monday · 10:00", 3, "An imagined study session with quiet coursework and a break to chat. No room or actual meeting has been arranged.")
        };
        Promotions = [new Promotion { Id = "student-coffee-break", Title = "Student coffee break", Description = "Fictional demonstration only: this is not a Street Coffee offer or partnership.", Place = FindPlace("sample-kitchen")!, RelatedActivity = SampleActivities.Single(a => a.Id == "coffee-conversation") }];
    }
    public Place? FindPlace(string? id) => Places.FirstOrDefault(p => p.Id == id);
    public Activity? FindActivity(string? id) => Activities.FirstOrDefault(a => a.Id == id);
    public IReadOnlyList<Promotion> PromotionsForPlace(string? id) => Promotions.Where(p => p.PlaceId == id).ToList();
    public IReadOnlyList<Promotion> PromotionsForActivity(string? id) => Promotions.Where(p => p.HasRelatedActivity && p.ActivityId == id).ToList();
}
