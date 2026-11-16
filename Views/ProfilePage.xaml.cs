using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class ProfilePage : ContentPage
{
    private readonly ProfileViewModel viewModel;
    private bool loadingProfile = true;
    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
        DisplayNameEntry.Text = Preferences.Default.Get("profile.display-name", "Local explorer");
        InterestsEntry.Text = Preferences.Default.Get("profile.interests", "");
        DisplayNameLabel.Text = DisplayNameEntry.Text;
        loadingProfile = false;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.RefreshAsync();
    }
    private void OnProfileChanged(object? sender, TextChangedEventArgs e)
    {
        if (loadingProfile) return;
        DisplayNameLabel.Text = string.IsNullOrWhiteSpace(DisplayNameEntry.Text) ? "Local explorer" : DisplayNameEntry.Text.Trim();
        try
        {
            // These preferences are a local identity only, independent of activity storage.
            Preferences.Default.Set("profile.display-name", DisplayNameEntry.Text ?? "");
            Preferences.Default.Set("profile.interests", InterestsEntry.Text ?? "");
            ProfileSaveError.IsVisible = false;
        }
        catch (Exception) { ProfileSaveError.Text = "Your profile changes could not be saved. Try again."; ProfileSaveError.IsVisible = true; }
    }
    private async void OnMyActivitiesClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("my-activities");
    private async void OnCreated(object? sender, EventArgs e) => await Shell.Current.GoToAsync("my-activities?filter=Created");
    private async void OnJoined(object? sender, EventArgs e) => await Shell.Current.GoToAsync("my-activities?filter=Joined");
    private async void OnPast(object? sender, EventArgs e) => await Shell.Current.GoToAsync("my-activities?section=Past");
    private async void OnReminders(object? sender, EventArgs e) => await Shell.Current.GoToAsync("my-activities?reminders=true");
    private async void OnDiscover(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//discover");
    private async void OnCreate(object? sender, EventArgs e) => await Shell.Current.GoToAsync("create-activity");
    private async void OnLicenses(object? sender, EventArgs e) => await Shell.Current.GoToAsync("data-licenses");
    private async void OnRetry(object? sender, EventArgs e) => await viewModel.RefreshAsync();
}
