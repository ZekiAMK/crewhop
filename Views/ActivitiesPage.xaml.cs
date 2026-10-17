using CityLink.ViewModels;

namespace CityLink.Views;

public partial class ActivitiesPage : ContentPage
{
    public ActivitiesPage(ActivitiesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("search");
    }

    private async void OnMyActivitiesClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("my-activities");
    private async void OnCreateClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("create-activity");
}
