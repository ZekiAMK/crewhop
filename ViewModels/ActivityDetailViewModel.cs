using System.ComponentModel;
using CrewHop.Services;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.ViewModels;

public class ActivityDetailViewModel(SampleCatalog catalog, ActivityParticipation participation, CreatedActivities? created = null, Func<DateTime>? localNow = null) : INotifyPropertyChanged
{
    private DateTime LocalNow => localNow?.Invoke() ?? DateTime.Now;
    private string? activityId;
    public Activity Activity { get; private set; } = new();
    public bool IsAvailable { get; private set; }
    public bool IsMissing => !IsAvailable;
    public IReadOnlyList<CrewHop.Models.Promotion> Promotions => catalog.PromotionsForActivity(Activity.Id);
    public bool HasPromotions => Promotions.Count > 0;
    public bool HasVenue => catalog.FindPlace(Activity.PlaceId) is not null;
    public bool IsBusy { get; private set; }
    public string ErrorMessage { get; private set; } = "";
    public bool HasError => ErrorMessage.Length > 0;
    public bool NeedsLoadRetry => HasError && !participation.IsLoaded;
    public bool CanManage => IsAvailable && Activity.IsCreatedByYou && created is not null && !IsBusy;
    public bool CanCreateSimilar => IsAvailable && !IsBusy && (Activity.IsCreatedByYou || Activity.IsJoined);
    public bool CanCancel => CanManage && !Activity.IsCancelled;
    // Leaving remains possible when a sample is full or cancelled.
    public bool CanChangeParticipation => IsAvailable && Activity.IsSample && participation.IsLoaded && !IsBusy && (Activity.IsJoined || Activity.CanJoinAt(LocalNow));
    public string ActionText => IsBusy ? "Please wait…" : Activity.IsJoined ? "Leave activity" : Activity.IsCancelled ? "Cancelled" : Activity.StartsAt <= LocalNow ? "Past activity" : !Activity.CanJoinAt(LocalNow) ? "Activity full" : "Join activity";
    public bool HasParticipationMessage => Activity.IsSample && Activity.ParticipationLoaded;
    public string ParticipationMessage => !HasParticipationMessage ? "" : Activity.IsJoined
        ? "You're in. Your choice is saved on this device."
        : "Joining saves a demo choice here; it does not contact anyone.";
    public string PromotionScheduleNotice => Activity.StartsAt is DateTime start && Promotions.Any(p => !p.AppliesOn(start))
        ? "This activity is outside the related demo offer period. The offer may not apply. All offers remain fictional and not redeemable." : "";
    public bool HasPromotionScheduleNotice => PromotionScheduleNotice.Length > 0;

    public void Load(string? id)
    {
        activityId = id;
        Activity = catalog.FindActivity(id) ?? new Activity();
        IsAvailable = Activity.Id.Length > 0;
        ErrorMessage = "";
        Notify();
    }

    public async Task RefreshParticipationAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        Notify();
        try
        {
            var error = created is null ? null : await created.LoadAsync();
            // Edits replace catalog objects only after persistence succeeds. Resolve the ID again on Back.
            Load(activityId);
            ErrorMessage = error ?? (Activity.IsSample ? await participation.LoadAsync() : null) ?? "";
        }
        finally { IsBusy = false; Notify(); }
    }

    public async Task ToggleParticipationAsync()
    {
        if (!CanChangeParticipation) return;
        IsBusy = true;
        ErrorMessage = "";
        Notify();
        try { ErrorMessage = await participation.SetJoinedAsync(Activity.Id, !Activity.IsJoined) ?? ""; }
        finally { IsBusy = false; Notify(); }
    }

    public async Task<bool> DeleteAsync()
    {
        if (!CanManage) return false;
        IsBusy = true;
        Notify();
        try
        {
            ErrorMessage = await created!.DeleteAsync(Activity.Id) ?? "";
            return !HasError;
        }
        finally { IsBusy = false; Notify(); }
    }

    public async Task CancelAsync()
    {
        if (!CanCancel) return;
        IsBusy = true;
        Notify();
        try
        {
            var error = await created!.SetCancelledAsync(Activity.Id, true);
            if (error is null) Load(activityId);
            else ErrorMessage = error;
        }
        finally { IsBusy = false; Notify(); }
    }

    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    public event PropertyChangedEventHandler? PropertyChanged;
}
