namespace CrewHop.Controls;

public partial class ActivityCard : ContentView
{
    private bool opening;
    public ActivityCard()
    {
        InitializeComponent();
    }

    private async void OnOpenDetails(object? sender, EventArgs e)
    {
        // The card tap and its details button share this navigation guard.
        if (opening || BindingContext is not Models.Activity activity)
            return;
        opening = true;
        try { await Shell.Current.GoToAsync($"activity-details?id={Uri.EscapeDataString(activity.Id)}"); }
        finally { opening = false; }
    }

    private async void OnShowMap(object? sender, EventArgs e)
    {
        if (opening || BindingContext is not Models.Activity activity) return;
        opening = true;
        try { await Shell.Current.GoToAsync($"city-map?focus={Uri.EscapeDataString("activity:" + activity.Id)}"); }
        finally { opening = false; }
    }
}
