namespace GeoInsight.Api.Services;

/// <summary>Geospatial helpers.</summary>
public static class GeoSpatial
{
    private const double EarthRadiusKm = 6371.0;

    /// <summary>
    /// Great-circle distance between two points, in kilometres (Haversine formula).
    /// </summary>
    public static class GeoSpatial
{
    private const double EarthRadiusKm = 6371.0;

    private static double ToRadians(double degrees) => degrees * (Math.PI / 180.0);

    /// <summary>
    /// Great-circle distance between two points, in kilometres (Haversine formula).
    /// </summary>
    public static double DistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);

        var rLat1 = ToRadians(lat1);
        var rLat2 = ToRadians(lat2);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(rLat1) * Math.Cos(rLat2) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EarthRadiusKm * c;
    }
}
}
