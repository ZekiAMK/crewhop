using CrewHop.Models;
using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class DiscoverPage : ContentPage, IQueryAttributable
{
    private readonly DiscoverViewModel viewModel;
    private readonly Services.CreatedActivities created;
    private int locationFeedbackVersion;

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
        locationFeedbackVersion++;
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
        if (viewModel.Nearby is not { } nearby) return;

        const string currentLocation = "Use My Current Location";
        const string chooseOnMap = "Choose Location on Map";
        var cities = CityConfiguration.Supported;
        string[] options = [currentLocation, chooseOnMap, .. cities.Select(city => city.Name)];
        var choice = await DisplayActionSheetAsync("Discovery city", "Cancel", null, options);

        if (choice == currentLocation && nearby.CanLocate)
        {
            var feedbackVersion = ++locationFeedbackVersion;
            var located = await nearby.LocateAsync();
            // The selector shows progress in place. Explain failures and fixes outside the supported cities.
            // A newer choice or page departure also makes an older request's alert obsolete.
            if (feedbackVersion == locationFeedbackVersion && Shell.Current.CurrentPage == this &&
                (nearby.HasLocationError || (located && nearby.SelectedCity is null)))
                await DisplayAlertAsync(located ? "Current location" : "Location unavailable", nearby.Notice, "OK");
        }
        else if (choice == chooseOnMap)
        {
            locationFeedbackVersion++;
            nearby.CancelPendingLocationRequest();
            await Shell.Current.GoToAsync("city-map?chooseLocation=true");
        }
        else if (cities.FirstOrDefault(city => city.Name == choice) is { } city)
        {
            locationFeedbackVersion++;
            nearby.SelectCity(city.Id);
        }
    }
    private async void OnExploreMap(object? sender, EventArgs e) => await Shell.Current.GoToAsync("city-map?category=" + Uri.EscapeDataString(viewModel.SelectedCategory));

    private async void OnDataAttribution(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("data-licenses");
    }

    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("search");
    }
}
