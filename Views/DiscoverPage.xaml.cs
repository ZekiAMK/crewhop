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

    private async void OnMyLocation(object? sender, EventArgs e)
    {
        if (viewModel.Nearby is not null) await viewModel.Nearby.LocateAsync();
    }
    private void OnAarhusReference(object? sender, EventArgs e) => viewModel.Nearby?.UseAarhusCenter();

    private async void OnDataAttribution(object? sender, EventArgs e)
    {
        AttributionError.IsVisible = false;
        try
        {
            if (await Launcher.Default.OpenAsync("https://www.openstreetmap.org/copyright")) return;
        }
        catch (Exception) { }
        AttributionError.Text = "Could not open the data licence. Please try again later.";
        AttributionError.IsVisible = true;
    }

    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("search");
    }
}
