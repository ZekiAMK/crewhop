using CityLink.ViewModels;

namespace CityLink.Views;

public partial class SearchPage : ContentPage
{
    private readonly SearchViewModel viewModel;

    public SearchPage(SearchViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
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
