using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class CreateActivityPage : ContentPage
{
    private readonly CreateActivityViewModel viewModel;
    private bool navigating;

    public CreateActivityPage(CreateActivityViewModel viewModel)
    {
        InitializeComponent();
        // MAUI formats picker dates with the current calendar, whose range can be narrower than 1900–2100.
        var calendar = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.Calendar;
        if (ActivityDatePicker.MinimumDate < calendar.MinSupportedDateTime.Date)
            ActivityDatePicker.MinimumDate = calendar.MinSupportedDateTime.Date;
        if (ActivityDatePicker.MaximumDate > calendar.MaxSupportedDateTime.Date)
            ActivityDatePicker.MaximumDate = calendar.MaxSupportedDateTime.Date;
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    private void OnNameCompleted(object? sender, EventArgs e) => LocationEntry.Focus();

    private void OnCustomLocation(object? sender, EventArgs e) => viewModel.SelectedPlace = null;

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
