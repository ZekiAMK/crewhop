using CityLink.ViewModels;

namespace CityLink.Views;

public partial class PlaceDetailPage : ContentPage, IQueryAttributable
{
    private readonly PlaceDetailViewModel viewModel;

    public PlaceDetailPage(PlaceDetailViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query) =>
        viewModel.Load(query.TryGetValue("id", out var id) ? id as string : null);
}
