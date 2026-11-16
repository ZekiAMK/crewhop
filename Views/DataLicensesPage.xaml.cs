using CrewHop.Services;

namespace CrewHop.Views;

public partial class DataLicensesPage : ContentPage, IQueryAttributable
{
    private readonly SampleCatalog catalog;
    private string sourceUrl = "";
    public DataLicensesPage(SampleCatalog catalog)
    {
        InitializeComponent();
        this.catalog = catalog;
    }
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var place = catalog.FindPlace(query.TryGetValue("placeId", out var id) ? id as string : null);
        PlaceSource.IsVisible = SourceButton.IsVisible = place is not null;
        PlaceSource.Text = place is null ? "" : $"{place.Name}: {place.DataSource}. Retrieved {place.SourceRetrievedAt}.";
        sourceUrl = place?.LocationSourceUrl ?? "";
    }
    private async void OnSource(object? sender, EventArgs e) => await OpenAsync(sourceUrl);
    private async void OnLink(object? sender, EventArgs e) => await OpenAsync((sender as Button)?.CommandParameter as string ?? "");
    private async Task OpenAsync(string address)
    {
        try
        {
            LinkError.IsVisible = false;
            if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || !await Launcher.Default.OpenAsync(uri))
                throw new InvalidOperationException();
        }
        catch (Exception) { LinkError.Text = "The link could not be opened. Try again."; LinkError.IsVisible = true; }
    }
}
