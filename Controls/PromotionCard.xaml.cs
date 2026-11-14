using CrewHop.Models;

namespace CrewHop.Controls;

public partial class PromotionCard : ContentView
{
    public static readonly BindableProperty ShowPlaceActionProperty =
        BindableProperty.Create(nameof(ShowPlaceAction), typeof(bool), typeof(PromotionCard), true);

    public static readonly BindableProperty ShowActivityActionProperty =
        BindableProperty.Create(nameof(ShowActivityAction), typeof(bool), typeof(PromotionCard), true);

    private bool opening;

    public PromotionCard()
    {
        InitializeComponent();
    }

    public bool ShowPlaceAction
    {
        get => (bool)GetValue(ShowPlaceActionProperty);
        set => SetValue(ShowPlaceActionProperty, value);
    }

    public bool ShowActivityAction
    {
        get => (bool)GetValue(ShowActivityActionProperty);
        set => SetValue(ShowActivityActionProperty, value);
    }

    private async void OnCreateActivityClicked(object? sender, EventArgs e)
    {
        if (BindingContext is Promotion promotion)
            await OpenDetailsAsync("create-activity", promotion.Id, "promotionId");
    }

    private async void OnOfferClicked(object? sender, EventArgs e)
    {
        if (BindingContext is Promotion promotion)
            await OpenDetailsAsync("promotion-details", promotion.Id);
    }

    private async void OnPlaceClicked(object? sender, EventArgs e)
    {
        if (BindingContext is Promotion promotion)
            await OpenDetailsAsync("place-details", promotion.PlaceId);
    }

    private async void OnActivityClicked(object? sender, EventArgs e)
    {
        if (BindingContext is Promotion promotion)
            await OpenDetailsAsync("activity-details", promotion.ActivityId);
    }

    private async Task OpenDetailsAsync(string route, string? id, string queryKey = "id")
    {
        // A rapid double tap must only push one page.
        if (opening || string.IsNullOrEmpty(id))
            return;

        opening = true;
        NavigationError.IsVisible = false;
        try
        {
            await Shell.Current.GoToAsync($"{route}?{queryKey}={Uri.EscapeDataString(id)}");
        }
        catch (Exception)
        {
            NavigationError.Text = "This page couldn't be opened. Please try again.";
            NavigationError.IsVisible = true;
        }
        finally
        {
            opening = false;
        }
    }
}
