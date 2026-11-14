using System.ComponentModel;
using CrewHop.Models;
using CrewHop.Services;

namespace CrewHop.ViewModels;

public sealed class PromotionDetailViewModel(SampleCatalog catalog) : INotifyPropertyChanged
{
    public Promotion? Promotion { get; private set; }
    public bool IsAvailable => Promotion is not null;
    public bool IsMissing => !IsAvailable;
    public string Availability { get; private set; } = "";
    public string PeriodLabel => Promotion is null ? "" : $"{Promotion.ValidFrom:dd MMM yyyy} – {Promotion.ValidUntil:dd MMM yyyy}";
    public string PeriodNotice { get; private set; } = "";
    public string CreateActivityRoute => Promotion is null ? "" : "create-activity?promotionId=" + Uri.EscapeDataString(Promotion.Id);
    public string VenueRoute => Promotion is null ? "" : "place-details?id=" + Uri.EscapeDataString(Promotion.PlaceId);

    public void Load(string? id, DateOnly? today = null)
    {
        Promotion = catalog.FindPromotion(id);
        var date = today ?? DateOnly.FromDateTime(DateTime.Today);
        Availability = Promotion?.AvailabilityOn(date) ?? "";
        PeriodNotice = Promotion is null ? "" : date > Promotion.ValidUntil
            ? "This demonstration period has ended. You can still make a plan, but the example offer may not apply."
            : date < Promotion.ValidFrom
                ? "This demonstration period has not started. Check your activity date when making a plan."
                : "Your activity date must fall within the demonstration period. This offer is fictional and cannot be redeemed.";
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
