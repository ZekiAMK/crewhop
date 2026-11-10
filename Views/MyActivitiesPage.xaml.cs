using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class MyActivitiesPage : ContentPage
{
    private readonly MyActivitiesViewModel viewModel;

    public MyActivitiesPage(MyActivitiesViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Rebuild the saved list when returning from a detail or creation page.
        await viewModel.RefreshAsync();
    }

    private async void OnRetryClicked(object? sender, EventArgs e) => await viewModel.RefreshAsync();
    private async void OnExploreClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//activities");
    private async void OnCreateClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("create-activity");
}
