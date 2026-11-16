using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class PlaceDetailPage : ContentPage, IQueryAttributable
{
    private readonly PlaceDetailViewModel viewModel;
    private readonly Services.CreatedActivities created;
    private string? placeId;

    public PlaceDetailPage(PlaceDetailViewModel viewModel, Services.CreatedActivities created)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        this.created = created;
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        placeId = query.TryGetValue("id", out var id) ? id as string : null;
        viewModel.Load(placeId);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        // Home can open a venue before any discovery page has loaded saved plans.
        var error = await created.LoadAsync();
        SavedPlansError.Text = error;
        SavedPlansError.IsVisible = RetrySavedPlans.IsVisible = error is not null;
        // A saved activity may have been added or edited while this venue was below another page.
        viewModel.Load(placeId);
    }

    private async void OnRetrySavedPlans(object? sender, EventArgs e) => await RefreshAsync();

    private async void OnWebsite(object? sender, EventArgs e) => await OpenWebAsync(viewModel.Place.Website);
    private async void OnCreateActivity(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync($"create-activity?placeId={Uri.EscapeDataString(viewModel.Place.Id)}");
    private async void OnLicenses(object? sender, EventArgs e) => await Shell.Current.GoToAsync($"data-licenses?placeId={Uri.EscapeDataString(viewModel.Place.Id)}");
    private async void OnDataLicence(object? sender, EventArgs e) => await OpenWebAsync("https://www.openstreetmap.org/copyright");

    private async Task OpenWebAsync(string address)
    {
        LinkError.IsVisible = false;
        try
        {
            // External catalogue fields are links, never arbitrary Android intents.
            if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("https" or "http") || !await Launcher.Default.OpenAsync(uri))
                throw new InvalidOperationException();
        }
        catch (Exception) { LinkError.Text = "This link couldn't be opened. Please try again."; LinkError.IsVisible = true; }
    }

    private void OnPhone(object? sender, EventArgs e)
    {
        LinkError.IsVisible = false;
        try { PhoneDialer.Default.Open(viewModel.Place.Phone); }
        catch (Exception) { LinkError.Text = "The phone dialer isn't available on this device."; LinkError.IsVisible = true; }
    }
}
