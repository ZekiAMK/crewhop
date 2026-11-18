using System.ComponentModel;
using System.Globalization;
using CrewHop.Models;

namespace CrewHop.Services.Location;

public enum LocationStatus { Success, Denied, Disabled, Unavailable, Timeout }
public sealed record GeoPoint(double Latitude, double Longitude, double? AccuracyMeters = null)
{
    public bool IsValid => double.IsFinite(Latitude) && Math.Abs(Latitude) <= 90 && double.IsFinite(Longitude) && Math.Abs(Longitude) <= 180;
}
public sealed record LocationResult(LocationStatus Status, GeoPoint? Point = null);
public interface ILocationProvider { Task<LocationResult> LocateAsync(CancellationToken cancellationToken = default); }

// Only explicit requests read GPS. The selected city/manual point persist; live fixes remain in memory.
public enum DiscoveryReferenceKind { City, Manual, Gps }
public sealed record DiscoveryPreference(string? CityId, double? Latitude = null, double? Longitude = null);
public interface IDiscoveryPreferences { DiscoveryPreference? Load(); void Save(DiscoveryPreference preference); }
public sealed class LocationDiscovery : INotifyPropertyChanged
{
    private readonly ILocationProvider provider;
    private readonly IDiscoveryPreferences? preferences;
    private int generation;
    public CityConfiguration? SelectedCity { get; private set; } = CityConfiguration.Default;
    public DiscoveryReferenceKind ReferenceKind { get; private set; }
    public string CityName => SelectedCity?.Name ?? (ReferenceKind == DiscoveryReferenceKind.Manual ? "Selected Location" : "Current Location");
    public string ReferenceLabel => ReferenceKind switch { DiscoveryReferenceKind.Gps => "Current Location", DiscoveryReferenceKind.Manual => "Selected Location", _ => CityName + " City Centre" };
    public string CitySelectorLabel => IsBusy ? "Locating… ▾" : CityName + " ▾";
    public LocationDiscovery(ILocationProvider provider, IDiscoveryPreferences? preferences = null)
    {
        this.provider = provider; this.preferences = preferences;
        try
        {
            var saved = preferences?.Load();
            // A live GPS fix is session-only. An unsupported fix has no saved city; without a manual point, restart at Aarhus.
            SelectedCity = CityConfiguration.Find(saved?.CityId);
            Reference = new(SelectedCity.Latitude, SelectedCity.Longitude);
            if (saved?.Latitude is double lat && saved.Longitude is double lon && new GeoPoint(lat, lon).IsValid && Math.Abs(lat) <= 85.05112878)
            {
                Reference = new(lat, lon); ReferenceKind = DiscoveryReferenceKind.Manual;
                // A deliberately chosen manual point may also have no discovery city.
                if (saved.CityId is null) SelectedCity = null;
            }
        }
        catch { /* Corrupt preferences do not prevent browsing. */ }
        Notice = ReferenceLabel + ". Distances are approximate straight-line, not walking routes.";
    }
    public void SelectCity(string id) { SelectedCity = CityConfiguration.Find(id); UseSelectedCityCenter(); }
    public void UseSelectedCityCenter()
    {
        SelectedCity ??= CityConfiguration.Default;
        SetReference(new(SelectedCity.Latitude, SelectedCity.Longitude), DiscoveryReferenceKind.City);
    }
    public bool SetManualReference(GeoPoint point)
    {
        if (!point.IsValid || Math.Abs(point.Latitude) > 85.05112878) return false;
        SetReference(new(point.Latitude, point.Longitude), DiscoveryReferenceKind.Manual); return true;
    }
    private void SetReference(GeoPoint point, DiscoveryReferenceKind kind)
    {
        // Invalidate an outstanding GPS result when the user makes a newer choice.
        generation++; IsBusy = false; Reference = point; ReferenceKind = kind; UserLocation = null; lastStatus = null;
        Notice = ReferenceLabel + ". Distances are approximate straight-line, not walking routes.";
        try { preferences?.Save(kind == DiscoveryReferenceKind.Manual ? new(SelectedCity?.Id, point.Latitude, point.Longitude) : new(SelectedCity?.Id)); }
        catch { Notice += " This choice could not be saved; it remains active for this session."; }
        Revision++; Changed();
    }
    public bool IncludesCity(double? latitude, double? longitude, bool unlocatedLocalPlan = false)
    {
        // Bundled places, offers and example activities belong only to Aarhus, even if
        // another city's broad browsing bounds overlap. Personal plans use geography.
        if (!unlocatedLocalPlan && SelectedCity?.Id != CityConfiguration.Default.Id) return false;
        return SelectedCity?.Contains(latitude, longitude) == true ||
            (unlocatedLocalPlan && latitude is null && longitude is null && SelectedCity?.Id == CityConfiguration.Default.Id);
    }
    public static GeoPoint AarhusCenter { get; } = new(CityConfiguration.Default.Latitude, CityConfiguration.Default.Longitude);
    public GeoPoint Reference { get; private set; } = AarhusCenter;
    public GeoPoint? UserLocation { get; private set; }
    public int Revision { get; private set; }
    public bool IsBusy { get; private set; }
    public bool CanLocate => !IsBusy;
    private LocationStatus? lastStatus;
    public bool HasLocationError => !IsBusy && lastStatus is LocationStatus.Denied or LocationStatus.Disabled or LocationStatus.Timeout or LocationStatus.Unavailable;
    public string BriefNotice => IsBusy ? "Finding location…" : HasLocationError ? "Location unavailable · tap for details" : ReferenceLabel;
    public string Notice { get; private set; } = "";
    public IReadOnlyList<string> SortOptions { get; } = ["Catalog order", "Nearest first"];
    public IReadOnlyList<string> RadiusOptions { get; } = ["Any distance", "Within 1 km", "Within 3 km", "Within 10 km"];
    private string sort = "Catalog order", radius = "Any distance";
    public string Sort { get => sort; set { if (SortOptions.Contains(value) && sort != value) { sort = value; Revision++; Changed(); } } }
    public string Radius { get => radius; set { if (RadiusOptions.Contains(value) && radius != value) { radius = value; Revision++; Changed(); } } }
    public double? RadiusKm => Radius switch { "Within 1 km" => 1, "Within 3 km" => 3, "Within 10 km" => 10, _ => null };
    public void UseAarhusCenter() => SelectCity(CityConfiguration.Default.Id);
    public void CancelPendingLocationRequest()
    {
        if (!IsBusy) return;
        // Opening the manual picker supersedes GPS without changing the saved reference.
        // The provider may finish later; its result must not change the picker’s city context.
        generation++;
        IsBusy = false;
        Changed();
    }
    public async Task<bool> LocateAsync(CancellationToken cancellationToken = default)
    {
        if (IsBusy) return false;
        var request = ++generation;
        IsBusy = true;
        Changed();
        LocationResult result;
        try { result = await provider.LocateAsync(cancellationToken); }
        catch (OperationCanceledException) { result = new(LocationStatus.Timeout); }
        catch (Exception) { result = new(LocationStatus.Unavailable); }
        if (request != generation) return false;
        IsBusy = false;
        var success = result.Status == LocationStatus.Success && result.Point is { IsValid: true };
        lastStatus = success ? LocationStatus.Success : result.Status == LocationStatus.Success ? LocationStatus.Unavailable : result.Status;
        if (success)
        {
            Revision++;
            UserLocation = Reference = result.Point!;
            ReferenceKind = DiscoveryReferenceKind.Gps;
            SelectedCity = CityConfiguration.Detect(Reference.Latitude, Reference.Longitude);
            var preferenceSaved = true;
            try { preferences?.Save(new(SelectedCity?.Id)); } catch { preferenceSaved = false; }
            var accuracy = Reference.AccuracyMeters is > 0 ? $" · reported accuracy ±{Reference.AccuracyMeters:0} m" : " · accuracy unknown";
            var outside = SelectedCity is null ? " No supported city nearby; no local catalogue is available." : $" Discovery city: {SelectedCity.Name}.";
            Notice = "Reference: your approximate location" + accuracy + ". Straight-line distances, not walking routes." + outside + (Math.Abs(Reference.Latitude) > 85.05112878 ? " This latitude is outside the street map range; your marker cannot be displayed." : "");
            if (!preferenceSaved) Notice += " This choice could not be saved; it remains active for this session.";
        }
        else
        {
            var reason = result.Status switch
            {
                LocationStatus.Denied => "Location permission denied. You can enable it in app settings.",
                LocationStatus.Disabled => "Location services are off. Enable them and try again.",
                LocationStatus.Timeout => "Location timed out. Try again outdoors.",
                _ => "Location unavailable. Try again later."
            };
            Notice = reason + (UserLocation is null ? $" Reference remains {ReferenceLabel}." : " Previous session fix remains the reference.") + " Distances are approximate straight-line.";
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
