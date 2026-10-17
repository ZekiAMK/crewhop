using CityLink.ViewModels;

namespace CityLink.Views;

public partial class DiscoverPage : ContentPage, IQueryAttributable
{
    private readonly DiscoverViewModel viewModel;

    public DiscoverPage(DiscoverViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // Home shortcuts open this tab with a category; the view model validates it.
        if (query.TryGetValue("category", out var value) && value is string category)
            viewModel.SelectedCategory = Uri.UnescapeDataString(category);
    }

    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("search");
    }
}
