using System.ComponentModel;
using CrewHop.Services;
using Activity = CrewHop.Models.Activity;

namespace CrewHop.ViewModels;

public class ActivityDetailViewModel(SampleCatalog catalog, ActivityParticipation participation) : INotifyPropertyChanged
{
    public Activity Activity { get; private set; } = new();
    public bool IsAvailable { get; private set; }
    public bool IsMissing => !IsAvailable;
    public IReadOnlyList<CrewHop.Models.Promotion> Promotions => catalog.PromotionsForActivity(Activity.Id);
    public bool HasPromotions => Promotions.Count > 0;
    public bool IsBusy { get; private set; }
    public string ErrorMessage { get; private set; } = "";
    public bool HasError => ErrorMessage.Length > 0;
    public bool NeedsLoadRetry => HasError && !participation.IsLoaded;
    // Require a loaded choice before offering a toggle, so an unread file cannot look like an unjoined sample.
    public bool CanChangeParticipation => IsAvailable && Activity.IsSample && participation.IsLoaded && !IsBusy;
    public string ActionText => IsBusy ? "Please wait…" : Activity.IsJoined ? "Leave activity" : "Join activity";
    // The default unjoined flag only represents a saved choice after the store loads.
    public bool HasParticipationMessage => Activity.IsSample && Activity.ParticipationLoaded;
    public string ParticipationMessage => !HasParticipationMessage ? "" : Activity.IsJoined
        ? "You're in. Your choice is saved on this device."
        : "Join this demo activity to save it in My activities.";

    public void Load(string? id)
    {
        var activity = catalog.FindActivity(id);
        IsAvailable = activity is not null;
        Activity = activity ?? new Activity();
        ErrorMessage = "";
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public async Task RefreshParticipationAsync()
    {
        if (Activity.IsCreatedByYou) return;
        if (IsBusy) return;
        IsBusy = true;
        Notify();
        try { ErrorMessage = await participation.LoadAsync() ?? ""; }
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

    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));

    public event PropertyChangedEventHandler? PropertyChanged;
}
