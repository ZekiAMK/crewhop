using System.ComponentModel;
using System.Globalization;

namespace CrewHop.Services.Location;

public enum LocationStatus { Success, Denied, Disabled, Unavailable, Timeout }
public sealed record GeoPoint(double Latitude, double Longitude, double? AccuracyMeters = null)
{
    public bool IsValid => double.IsFinite(Latitude) && Math.Abs(Latitude) <= 90 && double.IsFinite(Longitude) && Math.Abs(Longitude) <= 180;
}
public sealed record LocationResult(LocationStatus Status, GeoPoint? Point = null);
public interface ILocationProvider { Task<LocationResult> LocateAsync(CancellationToken cancellationToken = default); }

// Only an explicit request reads the device. References and fixes stay in memory for this session.
public sealed class LocationDiscovery(ILocationProvider provider) : INotifyPropertyChanged
{
    public static GeoPoint AarhusCenter { get; } = new(56.153919, 10.199548);
    public GeoPoint Reference { get; private set; } = AarhusCenter;
    public GeoPoint? UserLocation { get; private set; }
    public int Revision { get; private set; }
    public bool IsBusy { get; private set; }
    public bool CanLocate => !IsBusy;
    private LocationStatus? lastStatus;
    public string BriefNotice => IsBusy ? "Finding location…" : lastStatus is LocationStatus.Denied or LocationStatus.Disabled or LocationStatus.Timeout or LocationStatus.Unavailable
        ? "Location unavailable · tap for details" : (UserLocation is null ? "Aarhus reference" : "Your approximate location") + $" · {Radius} · straight-line";
    public string Notice { get; private set; } = "Reference: Aarhus centre (manual). Distances are approximate straight-line, not walking routes.";
    public IReadOnlyList<string> SortOptions { get; } = ["Catalog order", "Nearest first"];
    public IReadOnlyList<string> RadiusOptions { get; } = ["Any distance", "Within 1 km", "Within 3 km", "Within 10 km"];
    private string sort = "Catalog order", radius = "Any distance";
    public string Sort { get => sort; set { if (SortOptions.Contains(value) && sort != value) { sort = value; Revision++; Changed(); } } }
    public string Radius { get => radius; set { if (RadiusOptions.Contains(value) && radius != value) { radius = value; Revision++; Changed(); } } }
    public double? RadiusKm => Radius switch { "Within 1 km" => 1, "Within 3 km" => 3, "Within 10 km" => 10, _ => null };
    public void UseAarhusCenter()
    {
        Revision++;
        Reference = AarhusCenter;
        UserLocation = null;
        lastStatus = null;
        Notice = "Reference: Aarhus centre (manual). Distances are approximate straight-line, not walking routes.";
        Changed();
    }
    public async Task<bool> LocateAsync(CancellationToken cancellationToken = default)
    {
        if (IsBusy) return false;
        IsBusy = true;
        Changed();
        LocationResult result;
        try { result = await provider.LocateAsync(cancellationToken); }
        catch (OperationCanceledException) { result = new(LocationStatus.Timeout); }
        catch (Exception) { result = new(LocationStatus.Unavailable); }
        IsBusy = false;
        var success = result.Status == LocationStatus.Success && result.Point is { IsValid: true };
        lastStatus = success ? LocationStatus.Success : result.Status == LocationStatus.Success ? LocationStatus.Unavailable : result.Status;
        if (success)
        {
            Revision++;
            UserLocation = Reference = result.Point!;
            var accuracy = Reference.AccuracyMeters is > 0 ? $" · reported accuracy ±{Reference.AccuracyMeters:0} m" : " · accuracy unknown";
            var outside = DistanceKm(AarhusCenter, Reference.Latitude, Reference.Longitude) > 30 ? " You are outside Aarhus; discovery city stays Aarhus." : "";
            Notice = "Reference: your approximate location" + accuracy + ". Straight-line distances, not walking routes." + outside + (Math.Abs(Reference.Latitude) > 85.05112878 ? " This latitude is outside the street map range; your marker cannot be displayed." : "");
        }
        else
        {
            var reason = result.Status switch
            {
                LocationStatus.Denied => "Location permission denied. You can enable it in app settings or use Aarhus centre.",
                LocationStatus.Disabled => "Location services are off. Enable them and retry, or use Aarhus centre.",
                LocationStatus.Timeout => "Location timed out. Retry outdoors or use Aarhus centre.",
                _ => "Location unavailable. Retry later or use Aarhus centre."
            };
            Notice = reason + (UserLocation is null ? " Reference remains Aarhus centre (manual)." : " Previous session fix remains the reference.") + " Distances are approximate straight-line.";
        }
        Changed();
        return success;
    }
    public double? Distance(double? latitude, double? longitude) => latitude is double lat && longitude is double lon && new GeoPoint(lat, lon).IsValid ? DistanceKm(Reference, lat, lon) : null;
    public bool Includes(double? distance) => RadiusKm is null || distance is double km && km <= RadiusKm;
    public static double DistanceKm(GeoPoint origin, double latitude, double longitude)
    {
        var lat1 = origin.Latitude * Math.PI / 180;
        var lat2 = latitude * Math.PI / 180;
        var dlat = lat2 - lat1;
        var dlon = (longitude - origin.Longitude) * Math.PI / 180;
        var a = Math.Pow(Math.Sin(dlat / 2), 2) + Math.Cos(lat1) * Math.Cos(lat2) * Math.Pow(Math.Sin(dlon / 2), 2);
        return 6371.0088 * 2 * Math.Asin(Math.Sqrt(Math.Clamp(a, 0, 1)));
    }
    public static string FormatDistance(double? km) => km is double d ? "≈ " + d.ToString(d < 10 ? "0.0" : "0", CultureInfo.InvariantCulture) + " km · straight-line" : "Distance unavailable";
    private void Changed() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    public event PropertyChangedEventHandler? PropertyChanged;
}
