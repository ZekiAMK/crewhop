using CrewHop.ViewModels;

namespace CrewHop.Views;

public partial class DiscoverPage : ContentPage, IQueryAttributable
{
    private readonly DiscoverViewModel viewModel;
    private readonly Services.CreatedActivities created;

    public DiscoverPage(DiscoverViewModel viewModel, Services.CreatedActivities created)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        this.created = created;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var error = await created.LoadAsync();
        LoadError.Text = error;
        LoadError.IsVisible = error is not null;
        viewModel.Refresh();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // Home shortcuts open this tab with a category; the view model validates it.
        if (query.TryGetValue("category", out var value) && value is string category)
            viewModel.SelectedCategory = Uri.UnescapeDataString(category);
    }

    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("search");
    }
}
