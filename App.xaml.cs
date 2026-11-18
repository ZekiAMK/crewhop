using CrewHop.Services;
using CrewHop.Services.Reminders;
using CrewHop.ViewModels;

namespace CrewHop;

public partial class App : Application
{
    private readonly ActivityParticipation participation;
    private AppShell? shell;
    private bool shellReady;
    private bool openingReminder;

    public App(ActivityParticipation participation)
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
        this.participation = participation;
        ReminderNavigation.Requested += _ => MainThread.BeginInvokeOnMainThread(async () => await OpenReminderAsync());
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        shell = new AppShell(participation);
        shell.Loaded += async (_, _) =>
        {
            shellReady = true;
            await ResumeAsync();
        };
        var window = new Window(shell);
        window.Activated += async (_, _) => await ResumeAsync();
        return window;
    }

    private async Task ResumeAsync()
    {
        await ActivityReminders.ReconcileAsync();
        // A clock boundary may have passed while the app was in the background.
        if (shell?.CurrentPage?.BindingContext is MyActivitiesViewModel history)
            await history.RefreshAsync();
        else if (shell?.CurrentPage?.BindingContext is ProfileViewModel profile)
            await profile.RefreshAsync();
        await OpenReminderAsync();
    }

    private async Task OpenReminderAsync()
    {
        if (!shellReady || shell is null || openingReminder || ReminderNavigation.PendingActivityId is null) return;
        openingReminder = true;
        var id = ReminderNavigation.Consume();
        try
        {
            // The intent supplies only an ID; the existing detail page loads the current saved record.
            await shell.GoToAsync("//activities");
            await shell.GoToAsync("activity-details?id=" + Uri.EscapeDataString(id!));
        }
        catch (Exception)
        {
            await shell.DisplayAlertAsync("Activity reminder", "This activity couldn't be opened. You can find saved plans in My activities.", "OK");
        }
        finally { openingReminder = false; }
        // A second tap can arrive while Shell is animating the first destination.
        if (ReminderNavigation.PendingActivityId is not null) await OpenReminderAsync();
    }
}
