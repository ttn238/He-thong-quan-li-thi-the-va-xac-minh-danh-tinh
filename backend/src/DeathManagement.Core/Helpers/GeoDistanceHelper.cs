namespace DeathManagement.API.Helpers;

/// <summary>
/// Tính khoảng cách địa lý giữa hai tọa độ GPS theo công thức Haversine (đơn vị: km).
/// </summary>
public static class GeoDistanceHelper
{
    public const double EarthRadiusKm = 6371.0;

    public static bool IsValidCoordinate(double latitude, double longitude)
        => !double.IsNaN(latitude) && !double.IsInfinity(latitude)
        && !double.IsNaN(longitude) && !double.IsInfinity(longitude)
        && latitude is >= -90.0 and <= 90.0
        && longitude is >= -180.0 and <= 180.0;

    public static double CalculateHaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        if (!IsValidCoordinate(lat1, lon1) || !IsValidCoordinate(lat2, lon2))
            throw new ArgumentOutOfRangeException(nameof(lat1), "Tọa độ GPS không hợp lệ.");

        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2.0) * Math.Sin(dLat / 2.0)
              + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2))
              * Math.Sin(dLon / 2.0) * Math.Sin(dLon / 2.0);

        var c = 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1.0 - a));
        return Math.Round(EarthRadiusKm * c, 3);
    }

    private static double ToRadians(double degrees) => degrees * (Math.PI / 180.0);
}
