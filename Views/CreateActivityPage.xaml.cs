using CityLink.ViewModels;

namespace CityLink.Views;

public partial class CreateActivityPage : ContentPage
{
    private readonly CreateActivityViewModel viewModel;
    private bool navigating;

    public CreateActivityPage(CreateActivityViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    private void OnNameCompleted(object? sender, EventArgs e) => LocationEntry.Focus();

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        await NameEntry.HideSoftInputAsync(CancellationToken.None);
        await LocationEntry.HideSoftInputAsync(CancellationToken.None);
        if (await viewModel.SaveAsync(DateTime.Now))
            await FormScroll.ScrollToAsync(SavedNotice, ScrollToPosition.MakeVisible, true);
    }

    private async void OnViewActivitiesClicked(object? sender, EventArgs e)
    {
        if (navigating) return;
        navigating = true;
        try
        {
            await Shell.Current.GoToAsync("//activities");
            await Shell.Current.GoToAsync("my-activities");
        }
        finally { navigating = false; }
    }
}
