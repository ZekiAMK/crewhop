namespace CityLink.ViewModels;

public class ProfileViewModel
{
    // Read the display name from the installed app's metadata, not a second constant.
    public string AppName => AppInfo.Current.Name;
}
