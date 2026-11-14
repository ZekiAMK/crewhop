using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class ActivityDetailPage : ContentPage, IQueryAttributable
{
    private readonly ActivityDetailViewModel viewModel;
    private bool navigating;

    public ActivityDetailPage(ActivityDetailViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query) =>
        viewModel.Load(query.TryGetValue("id", out var id) ? id as string : null);

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.RefreshParticipationAsync();
    }

    private async void OnParticipationClicked(object? sender, EventArgs e) => await viewModel.ToggleParticipationAsync();
    private async void OnRetryClicked(object? sender, EventArgs e) => await viewModel.RefreshParticipationAsync();

    private async void OnCreateSimilar(object? sender, EventArgs e) => await NavigateAsync($"create-activity?similarId={Uri.EscapeDataString(viewModel.Activity.Id)}");
    private async void OnEdit(object? sender, EventArgs e) => await NavigateAsync($"create-activity?editId={Uri.EscapeDataString(viewModel.Activity.Id)}");
    private async void OnVenue(object? sender, EventArgs e) => await NavigateAsync($"place-details?id={Uri.EscapeDataString(viewModel.Activity.PlaceId ?? "")}");
    private async void OnCancel(object? sender, EventArgs e)
    {
        if (await DisplayAlertAsync("Cancel this activity?", "The plan will stay in My activities, marked as cancelled.", "Cancel activity", "Keep plan"))
            await viewModel.CancelAsync();
    }
    private async void OnDelete(object? sender, EventArgs e)
    {
        if (await DisplayAlertAsync("Delete this activity?", $"Delete “{viewModel.Activity.Name}” from this device? This cannot be undone.", "Delete", "Keep plan") && await viewModel.DeleteAsync())
            await NavigateAsync("..");
    }
    private async Task NavigateAsync(string route)
    {
        if (navigating) return;
        navigating = true;
        try { await Shell.Current.GoToAsync(route); }
        finally { navigating = false; }
    }
}
