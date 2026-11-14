using CrewHop.Models;

namespace CrewHop.Services;

// Fictional plans and offers are kept apart from the real geographical snapshot.
public static class DemoCatalog
{
    public static IReadOnlyList<Activity> Activities(IReadOnlyList<Place> places)
    {
        // Fixed fictional local dates deliberately do not advance when the app restarts.
        var dates = new Dictionary<string, DateTime> {
            ["coffee-conversation"] = new(2026, 11, 20, 16, 0, 0), ["friendly-kickabout"] = new(2026, 11, 21, 14, 0, 0),
            ["bowling-together"] = new(2026, 11, 21, 18, 0, 0), ["study-company"] = new(2026, 11, 16, 10, 0, 0),
            ["dinner-company"] = new(2026, 11, 19, 18, 30, 0), ["language-table"] = new(2026, 11, 17, 17, 0, 0),
            ["board-games"] = new(2026, 11, 8, 14, 0, 0), ["harbour-hello"] = new(2026, 11, 18, 16, 30, 0),
            ["basketball-plan"] = new(2026, 11, 15, 11, 0, 0), ["easy-run"] = new(2026, 11, 21, 9, 0, 0),
            ["gym-company"] = new(2026, 11, 16, 17, 30, 0), ["cinema-company"] = new(2026, 11, 20, 19, 0, 0),
            ["escape-team"] = new(2026, 11, 21, 16, 0, 0), ["gaming-evening"] = new(2026, 11, 19, 17, 0, 0),
            ["university-welcome"] = new(2026, 11, 11, 12, 0, 0), ["international-hello"] = new(2026, 11, 18, 15, 0, 0)
        };
        Activity Plan(string id, string name, string category, string venueId, string schedule, int count, int capacity, string description, bool cancelled = false)
        {
            var venue = places.Single(p => p.Id == venueId);
            return new Activity { Id = id, Name = name, Category = category, PlaceId = venue.Id,
                Location = venue.Name, Latitude = venue.Latitude, Longitude = venue.Longitude,
                StartsAt = dates[id], Schedule = "Demo · " + CreatedActivity.FormatSchedule(dates[id]), ParticipantCount = count, Capacity = capacity, IsCancelled = cancelled,
                Description = description + " Fictional demo only: no host, reservation or confirmed gathering. The venue has not organised this activity." };
        }
        return new[]
        {
            Plan("coffee-conversation", "Coffee & conversation", "Coffee meetup", "sample-kitchen", "Example Friday · 16:00", 4, 8, "An imagined café meetup for newcomers in Aarhus."),
            Plan("friendly-kickabout", "A friendly kickabout", "Football", "dokk1", "Example Saturday · 14:00", 8, 14, "Meet outside Dokk1 before travelling to a pitch to be agreed. This marker is a meeting point, not a football pitch."),
            Plan("bowling-together", "Bowling together", "Bowling", "osm-way-196531640", "Example Saturday · 18:00", 6, 10, "A fictional bowling evening at Aarhus Bowlinghal. No lane has been booked."),
            Plan("study-company", "Study in good company", "Study group", "dokk1", "Example Monday · 10:00", 3, 8, "An imagined study session with quiet coursework and a break to chat."),
            Plan("dinner-company", "Dinner with new faces", "Dinner group", "sample-kitchen", "Example Thursday · 18:30", 2, 6, "Meet outside the café and choose somewhere for dinner together; no restaurant is reserved."),
            Plan("language-table", "Language exchange table", "Language exchange", "dokk1", "Example Tuesday · 17:00", 3, 8, "Practise Danish and English with other newcomers in this demonstration plan."),
            Plan("board-games", "Board game afternoon", "Board games", "osm-node-3986677162", "Example Sunday · 14:00", 6, 6, "This fictional group is full, illustrating how capacity limits work."),
            Plan("harbour-hello", "Say hello by the harbour", "Casual meetup", "dokk1", "Example Wednesday · 16:30", 2, 10, "A relaxed meeting outside Dokk1 followed by a waterfront walk."),
            Plan("basketball-plan", "Find a basketball crew", "Basketball", "osm-way-269262855", "Example Sunday · 11:00", 3, 10, "Meet outside DGI-Huset before agreeing a suitable court. No court access is promised."),
            Plan("easy-run", "An easy city run", "Running", "dokk1", "Example Saturday · 09:00", 2, 12, "Meet outside Dokk1 and agree a comfortable running route together."),
            Plan("gym-company", "Try a gym session together", "Gym session", "osm-way-269262855", "Example Monday · 17:30", 1, 4, "An illustrative fitness plan; check access and membership conditions directly."),
            Plan("cinema-company", "Cinema with company", "Cinema", "osm-node-442498685", "Example Friday · 19:00", 2, 8, "Choose a screening together. No film, screening time or tickets are booked."),
            Plan("escape-team", "Build an escape-room team", "Escape room", "osm-node-13963405452", "Example Saturday · 16:00", 3, 6, "A fictional team idea at Escape Factory. No room or session has been reserved."),
            Plan("gaming-evening", "Plan a gaming evening", "Gaming", "dokk1", "Example Thursday · 17:00", 0, 1, "A one-place demonstration for trying the last available local join. Meeting point only; no equipment or room reserved."),
            Plan("university-welcome", "University welcome walk", "University meetup", "dokk1", "Cancelled example", 0, 8, "This example has been cancelled and cannot be joined.", true),
            Plan("international-hello", "International student hello", "International students", "sample-kitchen", "Example Wednesday · 15:00", 2, 8, "A café meetup idea for international students discovering Aarhus.")
        };
    }

    public static IReadOnlyList<Promotion> Promotions(IReadOnlyList<Place> places, IReadOnlyList<Activity> activities)
    {
        Promotion Offer(string id, string title, string venueId, string activityId, string category, string description, string conditions, DateOnly? from = null, DateOnly? until = null) => new()
        {
            Id = id, Title = title, Place = places.Single(p => p.Id == venueId), RelatedActivity = activities.Single(a => a.Id == activityId),
            SuggestedCategory = category, Description = description + " Fictional example; not offered or endorsed by the venue.", Conditions = conditions + " No redeemable entitlement.",
            ValidFrom = from ?? new DateOnly(2026, 11, 1), ValidUntil = until ?? new DateOnly(2027, 12, 31)
        };
        return new[]
        {
            Offer("student-coffee-break", "Student coffee break", "sample-kitchen", "coffee-conversation", "Coffee meetup", "Example student coffee discount.", "Illustrative condition: student identification."),
            Offer("student-bowling", "Student bowling night", "osm-way-196531640", "bowling-together", "Bowling", "Example 20% student bowling discount.", "Illustrative conditions: student identification and advance booking."),
            Offer("escape-group", "Escape together", "osm-node-13963405452", "escape-team", "Escape room", "Example group discount for an escape-room team.", "Illustrative condition: a group of four to six."),
            Offer("cinema-evening", "Winter cinema meetup", "osm-node-442498685", "cinema-company", "Cinema", "Example limited-period student cinema offer.", "Illustrative conditions: selected screenings only.", new DateOnly(2026, 12, 1), new DateOnly(2027, 2, 28)),
            Offer("meetup-coffee", "Coffee for a new crew", "sample-kitchen", "international-hello", "International students", "Example meetup-related coffee bundle.", "Illustrative condition: one group booking."),
            Offer("board-games-past", "Past board game offer", "osm-node-3986677162", "board-games", "Board games", "An expired example showing why offer dates matter.", "This demonstration period has ended.", new DateOnly(2026, 9, 1), new DateOnly(2026, 10, 31))
        };
    }
}
