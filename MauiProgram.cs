using CrewHop.Services;
using CrewHop.ViewModels;
using CrewHop.Views;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using CrewHop.Services.Reminders;

namespace CrewHop;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().UseSkiaSharp().ConfigureFonts(fonts =>
        {
            // Static instances keep the approved weights predictable in Android native controls.
            fonts.AddFont("PlusJakartaSans-Regular.ttf", "JakartaRegular");
            fonts.AddFont("PlusJakartaSans-Medium.ttf", "JakartaMedium");
            fonts.AddFont("PlusJakartaSans-Semibold.ttf", "JakartaSemibold");
            fonts.AddFont("PlusJakartaSans-Bold.ttf", "JakartaBold");
        });

        // Shell resolves pages through DI. Shared models keep participation consistent across screens.
        builder.Services.AddSingleton<SampleCatalog>();
        builder.Services.AddSingleton<CrewHop.Services.Location.ILocationProvider, CrewHop.Services.Location.MauiLocationProvider>();
        builder.Services.AddSingleton<CrewHop.Services.Location.IDiscoveryPreferences, CrewHop.Services.Location.MauiDiscoveryPreferences>();
        builder.Services.AddSingleton<CrewHop.Services.Location.LocationDiscovery>();
        builder.Services.AddSingleton<IJoinedActivityStore>(_ => new FileJoinedActivityStore(FileSystem.Current.AppDataDirectory));
        builder.Services.AddSingleton<IProfileSeedStore>(_ => new FileProfileSeedStore(FileSystem.Current.AppDataDirectory));
        builder.Services.AddSingleton<ProfileSeedService>();
        builder.Services.AddSingleton(sp => new ActivityParticipation(sp.GetRequiredService<SampleCatalog>(),
            sp.GetRequiredService<IJoinedActivityStore>(), async () => { await ActivityReminders.ReconcileAsync(); },
            initializeProfile: sp.GetRequiredService<ProfileSeedService>().EnsureAsync,
            userChanged: id => EnableSeedRemindersAsync(sp.GetRequiredService<ProfileSeedService>(), id)));
        builder.Services.AddSingleton<ICreatedActivityStore>(_ => new FileCreatedActivityStore(FileSystem.Current.AppDataDirectory));
        builder.Services.AddSingleton(sp => new CreatedActivities(sp.GetRequiredService<SampleCatalog>(),
            sp.GetRequiredService<ICreatedActivityStore>(), async () => { await ActivityReminders.ReconcileAsync(); },
            initializeProfile: sp.GetRequiredService<ProfileSeedService>().EnsureAsync,
            userChanged: id => EnableSeedRemindersAsync(sp.GetRequiredService<ProfileSeedService>(), id)));
        // Pushed routes get fresh screen state; Shell itself retains tabs that are already open.
        builder.Services.AddTransient<CreateActivityViewModel>();
        builder.Services.AddTransient<CreateActivityPage>();
        builder.Services.AddTransient<MyActivitiesViewModel>();
        builder.Services.AddTransient<MyActivitiesPage>();
        builder.Services.AddSingleton<CatalogSearch>();
        builder.Services.AddTransient<MapPageViewModel>();
        builder.Services.AddTransient<MapPage>();
        builder.Services.AddTransient<SearchViewModel>();
        builder.Services.AddTransient<PlaceDetailViewModel>();
        builder.Services.AddTransient<ActivityDetailViewModel>();
        builder.Services.AddTransient<PromotionDetailViewModel>();
        builder.Services.AddTransient<SearchPage>();
        builder.Services.AddTransient<PlaceDetailPage>();
        builder.Services.AddTransient<ActivityDetailPage>();
        builder.Services.AddTransient<PromotionDetailPage>();
        builder.Services.AddTransient<DataLicensesPage>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<DiscoverViewModel>();
        builder.Services.AddTransient<ActivitiesViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<DiscoverPage>();
        builder.Services.AddTransient<ActivitiesPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<ProfileActivitiesPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        var app = builder.Build();
        ActivityReminders.Initialize(FileSystem.Current.AppDataDirectory,
            new AndroidReminderPlatform(global::Android.App.Application.Context),
            app.Services.GetRequiredService<ProfileSeedService>().RetryPendingActivationsAsync);
        return app;
    }

    private static async Task EnableSeedRemindersAsync(ProfileSeedService seed, string activityId)
    {
        try { await seed.EnableRemindersAsync(activityId); }
        catch (Exception)
        {
            // The activity change is already saved; the normal reminder Retry action can finish this write.
            ActivityReminders.ReportUpdateFailure();
            throw;
        }
    }
}
