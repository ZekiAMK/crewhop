using CrewHop.Models;

namespace CrewHop.Services;

// Keep fictional records in one place until the team chooses a real data source.
// The city is a demonstration setting, not the user's detected location.
public class SampleCatalog
{
    public string City => "Sønderborg, Denmark";
    public IReadOnlyList<string> Categories { get; } = new[] { "All", "Restaurants", "Barbershops", "Clothing stores" };

    public IReadOnlyList<Place> Places { get; } = new List<Place>
    {
        new Place { Id = "sample-kitchen", Name = "Sample kitchen", Category = "Restaurants", Area = "Demo city centre", Icon = "place_food.png", IsFeatured = true, Description = "An imagined spot for a relaxed lunch after class.", Details = "A casual neighbourhood kitchen for lunch with classmates. This fictional listing illustrates the kind of place CrewHop could help you discover. Address, opening hours and menu are not verified." },
        new Place { Id = "sample-barber", Name = "Sample barber", Category = "Barbershops", Area = "Demo neighbourhood", Icon = "place_cut.png", Description = "A fictional local barbershop to illustrate city essentials.", Details = "Finding everyday services can help a new city feel familiar. This example represents a barbershop you might discover near home. No services, prices, appointments or opening hours are available for this fictional place." },
        new Place { Id = "sample-clothing", Name = "Sample clothing shop", Category = "Clothing stores", Area = "Demo shopping street", Icon = "place_shop.png", Description = "An example of a clothing store in the discovery list.", Details = "An imagined shop for browsing everyday clothes while exploring the city. This is a sample listing, with no real products, stock information, prices or student offers." }
    };

    public IReadOnlyList<Activity> Created { get; private set; } = [];
    // Search and detail lookup can see personal plans alongside the same shared sample objects.
    public IReadOnlyList<Activity> Activities => SampleActivities.Concat(Created).ToList();

    internal void SetCreatedActivities(IReadOnlyList<CreatedActivity> activities) =>
        Created = activities.OrderBy(a => a.StartsAt).Select(a => a.ToActivity()).ToList();

    public IReadOnlyList<Activity> SampleActivities { get; } = new List<Activity>
    {
        new Activity { Id = "coffee-conversation", Name = "Coffee & conversation", Category = "Coffee meetup", Location = "Sample café", Schedule = "Example Friday · 16:00", ParticipantCount = 4, Description = "An imagined coffee meetup for newcomers to swap stories about life in the city. Come with a topic or simply listen. This is an activity idea, with no real host or scheduled gathering." },
        new Activity { Id = "friendly-kickabout", Name = "A friendly kickabout", Category = "Football", Location = "Sample playing field", Schedule = "Example Saturday · 14:00", ParticipantCount = 8, Description = "A fictional, informal football session focused on meeting people and having a friendly game. The sample plan welcomes different experience levels. No pitch or equipment has been booked." },
        new Activity { Id = "bowling-together", Name = "Bowling together", Category = "Bowling", Location = "Sample bowling venue", Schedule = "Example Saturday · 18:00", ParticipantCount = 6, Description = "An example of a small group getting to know each other over bowling. This activity has no real reservation, ticket price or organiser. It illustrates a possible shared plan." },
        new Activity { Id = "study-company", Name = "Study in good company", Category = "Study group", Location = "Sample study room", Schedule = "Example Monday · 10:00", ParticipantCount = 3, Description = "An imagined study session with quiet work and a break to chat with other students. Bring your own coursework in this sample scenario. No room or actual meeting has been arranged." }
    };

    public Place? FindPlace(string? id) => Places.FirstOrDefault(place => place.Id == id);
    public Activity? FindActivity(string? id) => Activities.FirstOrDefault(activity => activity.Id == id);

    public IReadOnlyList<Promotion> Promotions { get; }

    public SampleCatalog()
    {
        // Reuse the catalog objects so offer labels and navigation cannot name different records.
        Promotions = [new Promotion
        {
            Id = "student-coffee-break", Title = "Student coffee break",
            Description = "An example student coffee offer for a meetup break.",
            Place = Places.Single(place => place.Id == "sample-kitchen"),
            RelatedActivity = SampleActivities.Single(activity => activity.Id == "coffee-conversation")
        }];
    }

    public IReadOnlyList<Promotion> PromotionsForPlace(string? id) =>
        Promotions.Where(promotion => promotion.PlaceId == id).ToList();

    public IReadOnlyList<Promotion> PromotionsForActivity(string? id) =>
        Promotions.Where(promotion => promotion.HasRelatedActivity && promotion.ActivityId == id).ToList();
}
