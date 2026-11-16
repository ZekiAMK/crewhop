using System.ComponentModel;
using System.Globalization;
using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public class CreateActivityViewModel(CreatedActivities activities) : INotifyPropertyChanged
{
    // Reuse one ID if this form has to retry saving the same draft.
    private string draftId = "local-" + Guid.NewGuid().ToString("N");
    private CreatedActivity? original;
    private Promotion? promotion;
    private string? preservedPlaceId;
    private string? copiedCategory;
    private bool isSimilar;
    public string SimilarNotice { get; private set; } = "";
    public bool HasSimilarNotice => SimilarNotice.Length > 0;
    private string location = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "Casual meetup";
    public IReadOnlyList<string> Categories => (original?.Category ?? copiedCategory) is string legacy && !ActivityCategories.All.Contains(legacy)
        ? ActivityCategories.All.Append(legacy).ToArray() : ActivityCategories.All;
    public string CapacityText { get; set; } = "";
    public string Location
    {
        get => location;
        set
        {
            if (location == value) return;
            location = value;
            if (selectedPlace is null)
            {
                preservedPlaceId = null;
                LatitudeText = LongitudeText = "";
                RemovePromotion();
            }
        }
    }
    public IReadOnlyList<Place> KnownPlaces => activities.KnownPlaces;
    private Place? selectedPlace;
    public Place? SelectedPlace
    {
        get => selectedPlace;
        set
        {
            if (selectedPlace?.Id == value?.Id) return;
            selectedPlace = value;
            preservedPlaceId = null;
            // Only an explicit venue switch discards the old manual point and incompatible offer.
            LatitudeText = LongitudeText = "";
            if (value is not null) location = value.Name;
            if (PromotionId is not null && promotion?.PlaceId != value?.Id) RemovePromotion();
            Notify();
        }
    }
    public string LatitudeText { get; set; } = "";
    public string LongitudeText { get; set; } = "";
    public bool IsCustomLocation => SelectedPlace is null;
    private DateTime? date = DateTime.Today.AddDays(1);
    private TimeSpan? time = new(18, 0, 0);
    public DateTime? Date { get => date; set { if (date == value) return; date = value; Notify(); } }
    public TimeSpan? Time { get => time; set { if (time == value) return; time = value; Notify(); } }
    public bool IsEditing => original is not null;
    public string? PromotionId { get; private set; }
    public bool HasPromotion => PromotionId is not null;
    public string PromotionNotice
    {
        get
        {
            if (!HasPromotion) return "";
            if (promotion is null) return "Linked illustrative offer retained; details unavailable.";
            var date = Date is not null && Time is not null ? Date.Value.Date + Time.Value : (DateTime?)null;
            if (isSimilar && date is not null && !promotion.AppliesOn(date.Value))
                return "The original illustrative offer is outside the chosen date's validity and will not be retained. The venue is still copied.";
            return date is not null && !promotion.AppliesOn(date.Value)
                ? "Illustrative offer · the activity is outside the promotion period; the offer may not apply."
                : "Illustrative offer · not redeemable.";
        }
    }
    public bool IsBusy { get; private set; }
    public bool IsSaved { get; private set; }
    public bool CanEdit => !IsBusy && !IsSaved;
    public bool ShowForm => !IsSaved;
    public string TitleText => IsSaved ? "Activity saved" : IsEditing ? "Edit your activity" : "Make a plan";
    public string SavedSchedule => Date is not null && Time is not null
        ? CreatedActivity.FormatSchedule(Date.Value.Date + Time.Value) : "";
    public string SaveText => IsBusy ? "Saving…" : IsEditing ? "Save changes" : "Save activity";
    public string ErrorMessage { get; private set; } = "";
    public bool HasError => ErrorMessage.Length > 0;

    public async Task<bool> LoadForEditAsync(string id)
    {
        if (IsBusy) return false;
        IsBusy = true; Notify();
        try
        {
            ErrorMessage = await activities.LoadAsync() ?? "";
            if (HasError) return false;
            var record = await activities.FindAsync(id);
            if (record is null) { ErrorMessage = "Your activity is no longer available."; return false; }
            isSimilar = false;
            original = record; draftId = record.Id;
            Name = record.Name; Description = record.Description; Category = record.Category;
            Date = record.StartsAt.Date; Time = record.StartsAt.TimeOfDay;
            CapacityText = record.Capacity?.ToString(CultureInfo.InvariantCulture) ?? "";
            // Hydration bypasses the explicit location-change behavior to preserve unknown IDs.
            selectedPlace = KnownPlaces.FirstOrDefault(p => p.Id == record.PlaceId);
            preservedPlaceId = record.PlaceId; location = record.Location;
            LatitudeText = record.Latitude?.ToString("R", CultureInfo.InvariantCulture) ?? "";
            LongitudeText = record.Longitude?.ToString("R", CultureInfo.InvariantCulture) ?? "";
            PromotionId = record.PromotionId;
            promotion = activities.KnownPromotions.FirstOrDefault(p => p.Id == record.PromotionId);
            IsSaved = false;
            return true;
        }
        finally { IsBusy = false; Notify(); }
    }

    public Task<string?> LoadSourceAsync() => activities.LoadAsync();

    public void ReportMissingSource(string? error = null)
    {
        Date = null; Time = null;
        ErrorMessage = error ?? "This saved activity is no longer available to copy. Go back and choose another plan.";
        Notify();
    }

    public void ApplySimilar(Activity source, Promotion? relatedPromotion, DateTime now)
    {
        // A copy is a new draft, never an edit; the user must explicitly choose both schedule fields.
        original = null; isSimilar = true;
        draftId = "local-" + Guid.NewGuid().ToString("N");
        Name = source.Name; Description = source.Description; Category = copiedCategory = source.Category;
        CapacityText = source.Capacity?.ToString(CultureInfo.InvariantCulture) ?? "";
        selectedPlace = KnownPlaces.FirstOrDefault(p => p.Id == source.PlaceId);
        preservedPlaceId = source.PlaceId; location = source.Location;
        LatitudeText = source.Latitude?.ToString("R", CultureInfo.InvariantCulture) ?? "";
        LongitudeText = source.Longitude?.ToString("R", CultureInfo.InvariantCulture) ?? "";
        Date = null; Time = null;
        promotion = null; PromotionId = null;
        SimilarNotice = "New plan copied. Choose a new date and time before saving.";
        if (relatedPromotion is not null && relatedPromotion.ValidUntil >= DateOnly.FromDateTime(now) && relatedPromotion.PlaceId == source.PlaceId)
        {
            promotion = relatedPromotion; PromotionId = relatedPromotion.Id;
            SimilarNotice += " The illustrative offer is retained; check its period against your new date.";
        }
        else if (source.PromotionId is not null || relatedPromotion is not null)
            SimilarNotice += " The previous offer expired or is unavailable and has been removed.";
        IsSaved = false; ErrorMessage = "";
        Notify();
    }

    public void ApplyPlace(Place place)
    {
        // Venue association supplies its address and map point without attaching any offer.
        SelectedPlace = place;
        RemovePromotion();
        Category = place.Category switch
        {
            "Cafés" => "Coffee meetup", "Restaurants" => "Dinner group",
            "Fitness & Sports" => "Gym session", "Entertainment" => "Casual meetup",
            _ => "Casual meetup"
        };
        Notify();
    }

    public void ApplyPromotion(Promotion value)
    {
        isSimilar = false;
        SelectedPlace = KnownPlaces.FirstOrDefault(p => p.Id == value.PlaceId) ?? value.Place;
        promotion = value; PromotionId = value.Id;
        Category = string.IsNullOrWhiteSpace(value.SuggestedCategory) ? "Casual meetup" : value.SuggestedCategory;
        Name = value.Title;
        Notify();
    }

    public void RemovePromotion() { promotion = null; PromotionId = null; Notify(); }

    public async Task<bool> SaveAsync(DateTime now)
    {
        if (IsBusy || IsSaved) return false;
        ErrorMessage = Validate(now);
        if (HasError) { Notify(); return false; }
        IsBusy = true;
        Notify();
        try
        {
            // Preserve the clock time the user entered without applying a timezone conversion.
            var startsAt = DateTime.SpecifyKind(Date!.Value.Date + Time!.Value, DateTimeKind.Unspecified);
            // A known venue supplies its own position; free text never implies a guessed location.
            var lat = SelectedPlace is not null ? SelectedPlace.Latitude : ParseCoordinate(LatitudeText);
            var lon = SelectedPlace is not null ? SelectedPlace.Longitude : ParseCoordinate(LongitudeText);
            // An old offer must not become an active association on a newly scheduled copy.
            var savedPromotionId = isSimilar && (promotion is null || !promotion.AppliesOn(startsAt)) ? null : PromotionId;
            var record = new CreatedActivity(draftId, Name.Trim(), startsAt,
                SelectedPlace?.Name ?? Location.Trim(), SelectedPlace?.Id ?? preservedPlaceId, lat, lon,
                Description.Trim(), Category, ParseCapacity(), original?.IsCancelled ?? false, savedPromotionId);
            ErrorMessage = (IsEditing ? await activities.UpdateAsync(record) : await activities.SaveAsync(record)) ?? "";
            IsSaved = !HasError;
            return IsSaved;
        }
        finally { IsBusy = false; Notify(); }
    }

    private string Validate(DateTime now)
    {
        if (string.IsNullOrWhiteSpace(Name)) return "Enter an activity name.";
        if (Name.Trim().Length > 100) return "Keep the activity name to 100 characters or fewer.";
        if (Description.Trim().Length > 2000) return "Keep the description to 2000 characters or fewer.";
        if (!Categories.Contains(Category) && Category != original?.Category) return "Choose an activity category.";
        if (!string.IsNullOrWhiteSpace(CapacityText) && ParseCapacity() is not (>= 1 and <= 1000))
            return "Enter a capacity from 1 to 1000, or leave it blank.";
        if (Date is null || Time is null || Time < TimeSpan.Zero || Time >= TimeSpan.FromDays(1))
            return "Choose a date and time.";
        if (Date.Value.Date + Time.Value <= now && Date.Value.Date + Time.Value != original?.StartsAt)
            return "Choose a date and time in the future.";
        if (string.IsNullOrWhiteSpace(Location)) return "Enter a meeting location.";
        if (Location.Trim().Length > 200) return "Keep the location to 200 characters or fewer.";
        if (SelectedPlace is null && (!string.IsNullOrWhiteSpace(LatitudeText) || !string.IsNullOrWhiteSpace(LongitudeText)) &&
            !GeoCoordinates.IsValid(ParseCoordinate(LatitudeText), ParseCoordinate(LongitudeText)))
            return "Enter both coordinates: latitude -85.05112878 to 85.05112878 and longitude -180 to 180. Use a decimal point.";
        return "";
    }

    private int? ParseCapacity() => int.TryParse(CapacityText, NumberStyles.None, CultureInfo.InvariantCulture, out var count) ? count : null;
    private static double? ParseCoordinate(string text) => double.TryParse(text, NumberStyles.Float,
        CultureInfo.InvariantCulture, out var value) ? value : null;

    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    public event PropertyChangedEventHandler? PropertyChanged;
}
