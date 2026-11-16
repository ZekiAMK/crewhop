using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class CreateActivityPage : ContentPage, IQueryAttributable
{
    private readonly CreateActivityViewModel viewModel;
    private bool navigating;
    private readonly Services.SampleCatalog catalog;
    private bool initialized;
    private string? editId;
    private string? similarId;
    private string? promotionId;
    private string? placeId;

    public CreateActivityPage(CreateActivityViewModel viewModel, Services.SampleCatalog catalog)
    {
        InitializeComponent();
        // MAUI formats picker dates with the current calendar, whose range can be narrower than 1900–2100.
        var calendar = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.Calendar;
        if (ActivityDatePicker.MinimumDate < calendar.MinSupportedDateTime.Date)
            ActivityDatePicker.MinimumDate = calendar.MinSupportedDateTime.Date;
        if (ActivityDatePicker.MaximumDate > calendar.MaxSupportedDateTime.Date)
            ActivityDatePicker.MaximumDate = calendar.MaxSupportedDateTime.Date;
        this.viewModel = viewModel;
        this.catalog = catalog;
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (initialized) return;
        editId = query.TryGetValue("editId", out var edit) ? edit as string : null;
        similarId = query.TryGetValue("similarId", out var similar) ? similar as string : null;
        placeId = query.TryGetValue("placeId", out var venue) ? venue as string : null;
        promotionId = query.TryGetValue("promotionId", out var offer) ? offer as string : null;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (initialized) return;
        initialized = true;
        // A fresh route seeds the form once; returning from another page must retain the draft.
        if (editId is not null) await viewModel.LoadForEditAsync(editId);
        else if (similarId is not null)
        {
            // Resolve the saved source after stores load, including owned records after a restart.
            var error = await viewModel.LoadSourceAsync();
            if (error is not null) viewModel.ReportMissingSource(error);
            else if (catalog.FindActivity(similarId) is { } source && (source.IsCreatedByYou || source.IsJoined))
                viewModel.ApplySimilar(source, catalog.PromotionsForActivity(source.Id).FirstOrDefault(), DateTime.Now);
            else viewModel.ReportMissingSource();
        }
        else if (placeId is not null && catalog.FindPlace(placeId) is { } place) viewModel.ApplyPlace(place);
        else if (catalog.FindPromotion(promotionId) is { } promotion) viewModel.ApplyPromotion(promotion);
        Title = viewModel.IsEditing ? "Edit activity" : "Create activity";
    }

    private void OnNameCompleted(object? sender, EventArgs e) => LocationEntry.Focus();

    private void OnCustomLocation(object? sender, EventArgs e) => viewModel.SelectedPlace = null;
    private void OnRemovePromotion(object? sender, EventArgs e) => viewModel.RemovePromotion();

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
