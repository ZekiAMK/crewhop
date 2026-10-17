using CityLink.ViewModels;

namespace CityLink.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnMyActivitiesClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("my-activities");
}
