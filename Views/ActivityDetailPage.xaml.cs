using CityLink.ViewModels;

namespace CityLink.Views;

public partial class ActivityDetailPage : ContentPage, IQueryAttributable
{
    private readonly ActivityDetailViewModel viewModel;

    public ActivityDetailPage(ActivityDetailViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query) =>
        viewModel.Load(query.TryGetValue("id", out var id) ? id as string : null);

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.RefreshParticipationAsync();
    }

    private async void OnParticipationClicked(object? sender, EventArgs e) => await viewModel.ToggleParticipationAsync();
    private async void OnRetryClicked(object? sender, EventArgs e) => await viewModel.RefreshParticipationAsync();
}
