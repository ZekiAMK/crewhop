using CityLink.Models;

namespace CityLink.Services;

// Keep fictional records in one place until the team chooses a real data source.
// The city is a demonstration setting, not the user's detected location.
public class SampleCatalog
{
    public string City => "Sønderborg, Denmark";
    public IReadOnlyList<string> Categories { get; } = new[] { "All", "Restaurants", "Barbershops", "Clothing stores" };

    public IReadOnlyList<Place> Places { get; } = new List<Place>
    {
        new Place { Name = "Sample kitchen", Category = "Restaurants", Area = "Demo city centre", Icon = "place_food.png", Description = "An imagined spot for a relaxed lunch after class." },
        new Place { Name = "Sample barber", Category = "Barbershops", Area = "Demo neighbourhood", Icon = "place_cut.png", Description = "A fictional local barbershop to illustrate city essentials." },
        new Place { Name = "Sample clothing shop", Category = "Clothing stores", Area = "Demo shopping street", Icon = "place_shop.png", Description = "An example of a clothing store in the discovery list." }
    };

    public IReadOnlyList<Activity> Activities { get; } = new List<Activity>
    {
        new Activity { Name = "Coffee & conversation", Category = "Coffee meetup", Location = "Sample café", Schedule = "Example Friday · 16:00", ParticipantCount = 4 },
        new Activity { Name = "A friendly kickabout", Category = "Football", Location = "Sample playing field", Schedule = "Example Saturday · 14:00", ParticipantCount = 8 },
        new Activity { Name = "Bowling together", Category = "Bowling", Location = "Sample bowling venue", Schedule = "Example Saturday · 18:00", ParticipantCount = 6 },
        new Activity { Name = "Study in good company", Category = "Study group", Location = "Sample study room", Schedule = "Example Monday · 10:00", ParticipantCount = 3 }
    };
}
