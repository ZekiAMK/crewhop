using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class HomePage : ContentPage
{
    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // These handlers only navigate. Sample data and filtering live in view models.
    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("search");
    }

    private async void OnDiscoverClicked(object? sender, EventArgs e)
    {
        // A shortcut applies once; returning from offer details must retain the chosen browse mode.
        await Shell.Current.GoToAsync("//discover", new ShellNavigationQueryParameters { ["category"] = "All" });
    }

    private async void OnCategoryClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is string category)
            await Shell.Current.GoToAsync("//discover", new ShellNavigationQueryParameters { ["category"] = category });
    }

    private async void OnActivitiesClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//activities");
    }
}

