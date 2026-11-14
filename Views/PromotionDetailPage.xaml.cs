using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class PromotionDetailPage : ContentPage, IQueryAttributable
{
    private readonly PromotionDetailViewModel viewModel;
    private string? promotionId;
    private bool navigating;

    public PromotionDetailPage(PromotionDetailViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        promotionId = query.TryGetValue("id", out var id) ? id as string : null;
        viewModel.Load(promotionId);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Refresh the period label when returning, while the creation page retains its own draft.
        viewModel.Load(promotionId);
        NavigationError.IsVisible = false;
    }

    private async void OnCreateActivity(object? sender, EventArgs e) => await NavigateAsync(viewModel.CreateActivityRoute);
    private async void OnVenue(object? sender, EventArgs e) => await NavigateAsync(viewModel.VenueRoute);

    private async Task NavigateAsync(string route)
    {
        if (navigating || !viewModel.IsAvailable || string.IsNullOrEmpty(route)) return;
        navigating = true;
        NavigationError.IsVisible = false;
        try { await Shell.Current.GoToAsync(route); }
        catch (Exception)
        {
            NavigationError.Text = "This page couldn't be opened. Please try again.";
            NavigationError.IsVisible = true;
        }
        finally { navigating = false; }
    }
}
