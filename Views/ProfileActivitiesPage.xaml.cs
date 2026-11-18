using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class ProfileActivitiesPage : ContentPage, IQueryAttributable
{
    private readonly ProfileViewModel viewModel;
    private readonly IDispatcherTimer historyTimer;

    public ProfileActivitiesPage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
        historyTimer = Dispatcher.CreateTimer();
        historyTimer.Interval = TimeSpan.FromSeconds(15);
        historyTimer.Tick += (_, _) => viewModel.RefreshForTime(DateTime.Now);
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("group", out var value) && value is string group &&
            Enum.TryParse<ProfileActivityGroup>(group, out var selectedGroup) && Enum.IsDefined(selectedGroup))
            viewModel.SelectGroup(selectedGroup);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        historyTimer.Start();
        // Returning from a detail may reflect a changed relationship or deleted activity.
        await viewModel.RefreshAsync();
    }

    protected override void OnDisappearing()
    {
        historyTimer.Stop();
        base.OnDisappearing();
    }

    private async void OnRetry(object? sender, EventArgs e) => await viewModel.RefreshAsync();
}
