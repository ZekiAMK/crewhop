using CityLink.Services;
using CityLink.ViewModels;
using CityLink.Views;
using Microsoft.Extensions.Logging;

namespace CityLink;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        });

        // Shell resolves pages through DI. Everyone reads the same immutable sample catalog.
        builder.Services.AddSingleton<SampleCatalog>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<DiscoverViewModel>();
        builder.Services.AddTransient<ActivitiesViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<DiscoverPage>();
        builder.Services.AddTransient<ActivitiesPage>();
        builder.Services.AddTransient<ProfilePage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
