using CrewHop.Services.Reminders;

namespace CrewHop.Controls;

public partial class ReminderSettingsView : ContentView
{
    private static readonly string[] Labels = ["No reminders", "24 hours before", "1 hour before", "Both"];
    private bool busy;

    public ReminderSettingsView()
    {
        InitializeComponent();
        ChoicePicker.ItemsSource = Labels;
        Loaded += OnLoaded;
        Unloaded += (_, _) => ActivityReminders.Changed -= OnChanged;
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        ActivityReminders.Changed -= OnChanged;
        ActivityReminders.Changed += OnChanged;
        await RefreshAsync();
    }

    private void OnChanged(object? sender, EventArgs e) => Dispatcher.Dispatch(async () => await RefreshAsync());

    public async Task RefreshAsync()
    {
        if (busy) return;
        var choice = await ActivityReminders.GetChoiceAsync();
        // Loading preferences never requests permission; only the explicit Save button does.
        ChoicePicker.SelectedIndex = (int)choice;
        ToggleButton.Text = "Reminders: " + Labels[(int)choice];
        PermissionLabel.Text = await ActivityReminders.IsPermissionGrantedAsync()
            ? "Notifications are allowed. Only reminder times still in the future are scheduled."
            : "Notifications are currently disabled. You can still use every activity feature.";
        ShowError(ActivityReminders.LastError);
    }

    private void OnToggle(object? sender, EventArgs e) => Options.IsVisible = !Options.IsVisible;

    private async void OnApply(object? sender, EventArgs e)
    {
        if (busy || ChoicePicker.SelectedIndex < 0) return;
        busy = true;
        ApplyButton.IsEnabled = ChoicePicker.IsEnabled = RetryButton.IsEnabled = false;
        string? error;
        try { error = await ActivityReminders.SetChoiceAsync((ReminderChoice)ChoicePicker.SelectedIndex); }
        catch (Exception) { error = "Reminder settings couldn't be updated. Please try again."; }
        finally { busy = false; ApplyButton.IsEnabled = ChoicePicker.IsEnabled = RetryButton.IsEnabled = true; }
        await RefreshAsync();
        ShowError(error);
    }

    private async void OnRetry(object? sender, EventArgs e)
    {
        if (busy) return;
        var error = await ActivityReminders.ReconcileAsync();
        await RefreshAsync();
        ShowError(error);
    }

    private void OnSystemSettings(object? sender, EventArgs e) => AppInfo.Current.ShowSettingsUI();
    private void ShowError(string? error)
    {
        ErrorLabel.Text = error;
        ErrorLabel.IsVisible = RetryButton.IsVisible = !string.IsNullOrEmpty(error);
    }
}
