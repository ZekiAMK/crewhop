namespace CrewHop.Services.Location;

public sealed class MauiLocationProvider : ILocationProvider
{
    public async Task<LocationResult> LocateAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Called from the foreground button only; never listen or read last-known history.
            // MAUI requests foreground permission itself and accepts approximate access. Asking first
            // would show two Android dialogs. Its timeout starts after the permission decision.
            var point = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(20)), cancellationToken);
            // Android completes a timed request with null if no fix arrived.
            return point is null ? new(LocationStatus.Timeout) : new(LocationStatus.Success, new GeoPoint(point.Latitude, point.Longitude, point.Accuracy));
        }
        catch (PermissionException) { return new(LocationStatus.Denied); }
        catch (FeatureNotEnabledException) { return new(LocationStatus.Disabled); }
        catch (OperationCanceledException) { return new(LocationStatus.Timeout); }
        catch (Exception) { return new(LocationStatus.Unavailable); }
    }
}
