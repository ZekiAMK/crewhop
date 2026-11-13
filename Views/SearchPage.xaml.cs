using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class SearchPage : ContentPage
{
    private readonly SearchViewModel viewModel;
    private readonly Services.CreatedActivities created;

    public SearchPage(SearchViewModel viewModel, Services.CreatedActivities created)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        this.created = created;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCreatedAsync();
    }

    private async Task LoadCreatedAsync()
    {
        RetryLoad.IsEnabled = false;
        var error = await created.LoadAsync();
        LoadError.Text = error;
        LoadError.IsVisible = RetryLoad.IsVisible = error is not null;
        RetryLoad.IsEnabled = true;
        // The current query can now include personal plans loaded into the shared catalog.
        viewModel.Refresh();
    }

    private async void OnRetryLoad(object? sender, EventArgs e) => await LoadCreatedAsync();

    private async void OnMapResults(object? sender, EventArgs e)
    {
        await CatalogSearchBar.HideSoftInputAsync(CancellationToken.None);
        await Shell.Current.GoToAsync($"city-map?query={Uri.EscapeDataString(viewModel.Query)}");
    }

    private async void OnSearchSubmitted(object? sender, EventArgs e)
    {
        // Keep focus in the search field: moving it during Enter can activate a result.
        await CatalogSearchBar.HideSoftInputAsync(CancellationToken.None);
    }

    private async void OnClearSearch(object? sender, EventArgs e)
    {
        viewModel.Query = "";
        await CatalogSearchBar.HideSoftInputAsync(CancellationToken.None);
    }
}
