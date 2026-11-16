using Mapsui;
using Mapsui.Projections;

namespace CrewHop.Services.Mapping;

/// <summary>Frames catalog coordinates with room for symbols and the map controls.</summary>
public static class MapViewport
{
    public static bool Fit(Navigator navigator, IReadOnlyList<CityMapPin> pins, MPoint? fixedCenter = null)
    {
        if (pins.Count == 0) return true;
        var viewport = navigator.Viewport;
        // Navigator dimensions are the actual map canvas, excluding the attribution footer.
        if (viewport.Width <= 0 || viewport.Height <= 0) return false;
        var points = pins.Select(pin => SphericalMercator.FromLonLat(pin.Longitude, pin.Latitude)).ToArray();
        var minX = points.Min(p => p.x);
        var maxX = points.Max(p => p.x);
        var minY = points.Min(p => p.y);
        var maxY = points.Max(p => p.y);
        // A nonzero span also makes single and coincident markers valid ZoomToBox inputs.
        var centerX = fixedCenter?.X ?? (minX + maxX) / 2;
        var centerY = fixedCenter?.Y ?? (minY + maxY) / 2;
        // A city anchor keeps the named centre exact while fitting even asymmetric outliers.
        var width = Math.Max(2 * Math.Max(Math.Abs(maxX - centerX), Math.Abs(minX - centerX)), 900);
        var height = Math.Max(2 * Math.Max(Math.Abs(maxY - centerY), Math.Abs(minY - centerY)), 900);
        // Reserve the zoom buttons' width plus a full symbol radius and a visible gap.
        // Each axis uses its own dimension so a short canvas cannot reduce side clearance.
        var horizontalMargin = Math.Min(80, viewport.Width / 4);
        var verticalMargin = Math.Min(32, viewport.Height / 4);
        var resolution = Math.Max(width / (viewport.Width - 2 * horizontalMargin),
            height / (viewport.Height - 2 * verticalMargin));
        var paddedWidth = resolution * viewport.Width;
        var paddedHeight = resolution * viewport.Height;
        navigator.ZoomToBox(new MRect(centerX - paddedWidth / 2, centerY - paddedHeight / 2,
            centerX + paddedWidth / 2, centerY + paddedHeight / 2), MBoxFit.Fit, duration: 0);
        return true;
    }
}
