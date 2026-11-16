using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class MyActivitiesPage : ContentPage, IQueryAttributable
{
    private readonly MyActivitiesViewModel viewModel;
    private IDispatcherTimer? historyTimer;
    private bool appearing;

    public MyActivitiesPage(MyActivitiesViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    private bool showReminders;
    private bool routeApplied;
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // Shell may replay query attributes on Back; keep subsequent user-selected filters.
        if (routeApplied) return;
        routeApplied = true;
        if (query.TryGetValue("section", out var section)) viewModel.Section = section as string ?? "Upcoming";
        if (query.TryGetValue("filter", out var filter)) viewModel.Filter = filter as string ?? "All";
        showReminders = query.TryGetValue("reminders", out var reminders) && reminders as string == "true";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        appearing = true;
        // Rebuild the saved list when returning from a detail or creation page.
        await viewModel.RefreshAsync();
        await ReminderSettings.RefreshAsync();
        if (showReminders && Content is ScrollView scroll)
        {
            showReminders = false;
            await scroll.ScrollToAsync(ReminderSettings, ScrollToPosition.Start, false);
        }
        if (!appearing) return;
        historyTimer ??= Dispatcher.CreateTimer();
        historyTimer.Interval = TimeSpan.FromSeconds(15);
        historyTimer.Tick -= OnHistoryTick;
        historyTimer.Tick += OnHistoryTick;
        historyTimer.Start();
    }

    protected override void OnDisappearing()
    {
        appearing = false;
        historyTimer?.Stop();
        base.OnDisappearing();
    }

    private void OnHistoryTick(object? sender, EventArgs e) => viewModel.Reclassify(DateTime.Now);
    private async void OnRetryClicked(object? sender, EventArgs e) => await viewModel.RefreshAsync();
    private async void OnExploreClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//activities");
    private async void OnCreateClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("create-activity");
}
