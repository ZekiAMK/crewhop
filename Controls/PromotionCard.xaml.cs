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

    private async Task OpenDetailsAsync(string route, string? id)
    {
        // These links open existing catalog entries, and a rapid double tap must only push one page.
        if (opening || string.IsNullOrEmpty(id))
            return;

        opening = true;
        try
        {
            await Shell.Current.GoToAsync($"{route}?id={Uri.EscapeDataString(id)}");
        }
        finally
        {
            opening = false;
        }
    }
}
