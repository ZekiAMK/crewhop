namespace CityLink.Controls;

public partial class ActivityCard : ContentView
{
    private bool opening;
    public ActivityCard()
    {
        InitializeComponent();
    }

    private async void OnOpenDetails(object? sender, EventArgs e)
    {
        if (opening || BindingContext is not Models.Activity activity)
            return;
        opening = true;
        try { await Shell.Current.GoToAsync($"activity-details?id={Uri.EscapeDataString(activity.Id)}"); }
        finally { opening = false; }
    }
}
