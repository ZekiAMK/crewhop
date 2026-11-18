using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class ProfilePage : ContentPage
{
    private readonly ProfileViewModel viewModel;
    private readonly IDispatcherTimer historyTimer;
    private bool loadingProfile = true;
    private bool openingGroup;
    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
        historyTimer = Dispatcher.CreateTimer();
        historyTimer.Interval = TimeSpan.FromSeconds(15);
        historyTimer.Tick += (_, _) => viewModel.RefreshForTime(DateTime.Now);
        DisplayNameEntry.Text = Preferences.Default.Get("profile.display-name", "Local explorer");
        InterestsEntry.Text = Preferences.Default.Get("profile.interests", "");
        DisplayNameLabel.Text = DisplayNameEntry.Text;
        loadingProfile = false;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        historyTimer.Start();
        await viewModel.RefreshAsync();
    }
    protected override void OnDisappearing()
    {
        historyTimer.Stop();
        base.OnDisappearing();
    }
    private void OnActivityGroupsSizeChanged(object? sender, EventArgs e)
    {
        if (ActivityGroups.Width <= 0) return;
        var fontScale = 1.0;
#if ANDROID
        fontScale = Android.App.Application.Context.Resources?.Configuration?.FontScale ?? 1.0;
#endif
        // The longest label gets enough room for scaled text and shared button padding.
        var stacked = ActivityGroups.Width < 3 * (28 + 60 * fontScale) + 2 * ActivityGroups.ColumnSpacing;
        ActivityGroups.RowSpacing = stacked ? 8 : 0;
        Grid.SetColumnSpan(CreatedButton, stacked ? 3 : 1);
        Grid.SetColumn(JoinedButton, stacked ? 0 : 1);
        Grid.SetColumnSpan(JoinedButton, stacked ? 3 : 1);
        Grid.SetRow(JoinedButton, stacked ? 1 : 0);
        Grid.SetColumn(PastButton, stacked ? 0 : 2);
        Grid.SetColumnSpan(PastButton, stacked ? 3 : 1);
        Grid.SetRow(PastButton, stacked ? 2 : 0);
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
    private async void OnOpenGroup(object? sender, EventArgs e)
    {
        if (openingGroup || sender is not Button { CommandParameter: string group }) return;
        openingGroup = true;
        try { await Shell.Current.GoToAsync($"profile-activities?group={group}"); }
        finally { openingGroup = false; }
    }
    private async void OnReminders(object? sender, EventArgs e) => await Shell.Current.GoToAsync("my-activities?reminders=true");
    private async void OnDiscover(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//discover");
    private async void OnCreate(object? sender, EventArgs e) => await Shell.Current.GoToAsync("create-activity");
    private async void OnLicenses(object? sender, EventArgs e) => await Shell.Current.GoToAsync("data-licenses");
    private async void OnRetry(object? sender, EventArgs e) => await viewModel.RefreshAsync();
}
