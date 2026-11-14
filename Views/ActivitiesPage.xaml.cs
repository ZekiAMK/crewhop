using CrewHop.Services;
using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class ActivitiesPage : ContentPage
{
    private readonly ActivitiesViewModel viewModel;
    private readonly CreatedActivities created;
    private readonly ActivityParticipation participation;
    public ActivitiesPage(ActivitiesViewModel viewModel, CreatedActivities created, ActivityParticipation participation)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        this.created = created;
        this.participation = participation;
        BindingContext = viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshAsync();
    }
    private async Task RefreshAsync()
    {
        var createdError = await created.LoadAsync();
        var joinedError = await participation.LoadAsync();
        LoadError.Text = string.Join("\n", new[] { createdError, joinedError }.Where(error => error is not null));
        LoadError.IsVisible = RetryLoad.IsVisible = createdError is not null || joinedError is not null;
        viewModel.Refresh();
    }
    private async void OnRetryLoad(object? sender, EventArgs e) => await RefreshAsync();
    private async void OnSearchClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("search");
    private async void OnMyActivitiesClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("my-activities");
    private async void OnCreateClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("create-activity");
}
