namespace CrewHop.Services.Location;

public sealed class MauiLocationProvider : ILocationProvider
{
    public async Task<LocationResult> LocateAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Called from the foreground button only; never listen or read last-known history.
            var permission = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            // Android approximate-only permission is Restricted; MAUI geolocation accepts it.
            if (permission is not (PermissionStatus.Granted or PermissionStatus.Restricted)) return new(LocationStatus.Denied);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(20));
            var point = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(20)), timeout.Token);
            // Android may complete with null rather than throw when its request timer expires.
            if (point is null && timeout.IsCancellationRequested) return new(LocationStatus.Timeout);
            return point is null ? new(LocationStatus.Unavailable) : new(LocationStatus.Success, new GeoPoint(point.Latitude, point.Longitude, point.Accuracy));
        }
        catch (PermissionException) { return new(LocationStatus.Denied); }
        catch (FeatureNotEnabledException) { return new(LocationStatus.Disabled); }
        catch (OperationCanceledException) { return new(LocationStatus.Timeout); }
        catch (Exception) { return new(LocationStatus.Unavailable); }
    }
}
