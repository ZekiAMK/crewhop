using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class DiscoverPage : ContentPage, IQueryAttributable
{
    private readonly DiscoverViewModel viewModel;
    private readonly Services.CreatedActivities created;

    public DiscoverPage(DiscoverViewModel viewModel, Services.CreatedActivities created)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        this.created = created;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Native picker text scales independently of MAUI's FontSize. Grow its wrapping
        // footprint as well, so larger Android text never keeps a cramped fixed-width row.
        var fontScale = 1d;
#if ANDROID
        fontScale = Android.App.Application.Context.Resources?.Configuration?.FontScale ?? 1;
#endif
        SortPicker.WidthRequest = DistancePicker.WidthRequest = 116 * Math.Max(1, fontScale);
        viewModel.AttachNearby();
        var error = await created.LoadAsync();
        LoadError.Text = error;
        LoadError.IsVisible = error is not null;
        viewModel.Refresh();
    }

    protected override void OnDisappearing()
    {
        viewModel.DetachNearby();
        base.OnDisappearing();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // Home shortcuts open this tab with a category; the view model validates it.
        if (query.TryGetValue("category", out var value) && value is string category)
        {
            viewModel.ShowingStudentDeals = false;
            viewModel.SelectedCategory = Uri.UnescapeDataString(category);
        }
    }

    private void OnPlacesClicked(object? sender, EventArgs e) => viewModel.ShowingStudentDeals = false;
    private void OnStudentDealsClicked(object? sender, EventArgs e) => viewModel.ShowingStudentDeals = true;

    private async void OnCitySelection(object? sender, EventArgs e)
    {
        var choices = Models.CityConfiguration.Supported;
        var choice = await DisplayActionSheetAsync("Discovery city", "Cancel", null, new[] { "Use My Current Location" }.Concat(choices.Select(c => c.Name)).ToArray());
        if (choice == "Use My Current Location") OnMyLocation(sender, e);
        else if (choices.FirstOrDefault(c => c.Name == choice) is { } city) viewModel.Nearby?.SelectCity(city.Id);
    }
    private async void OnReferenceOptions(object? sender, EventArgs e)
    {
        var choice = await DisplayActionSheetAsync("Discovery reference", "Cancel", null, "Use My Current Location", "Choose Location on Map", viewModel.Nearby?.ResetCityLabel ?? "Reset to Aarhus");
        if (choice == "Use My Current Location") OnMyLocation(sender, e);
        else if (choice == "Choose Location on Map") await Shell.Current.GoToAsync("city-map?chooseLocation=true");
        else if (choice == viewModel.Nearby?.ResetCityLabel) viewModel.Nearby?.UseSelectedCityCenter();
    }
    private async void OnExploreMap(object? sender, EventArgs e) => await Shell.Current.GoToAsync("city-map?category=" + Uri.EscapeDataString(viewModel.SelectedCategory));
    private async void OnLocationInfo(object? sender, EventArgs e)
    {
        if (viewModel.Nearby is { } nearby) await DisplayAlertAsync("Location & distances", nearby.Notice, "OK");
    }
    private async void OnMyLocation(object? sender, EventArgs e)
    {
        if (viewModel.Nearby is not null) await viewModel.Nearby.LocateAsync();
    }
    private void OnAarhusReference(object? sender, EventArgs e) => viewModel.Nearby?.UseAarhusCenter();

    private async void OnDataAttribution(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("data-licenses");
    }

    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("search");
    }
}
