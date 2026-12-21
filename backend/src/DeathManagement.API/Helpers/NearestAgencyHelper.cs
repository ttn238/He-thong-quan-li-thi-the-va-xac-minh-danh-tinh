using System.Globalization;
using System.Text.RegularExpressions;

namespace DeathManagement.API.Helpers;

public sealed record NearestAgencyInfo(
    string TenCoQuan,
    string DiaChi,
    string SoDienThoai,
    double KhoangCachKm);

/// <summary>
/// Định tuyến tin báo khẩn cấp / GPS tới cơ quan công an / cấp cứu gần nhất theo khoảng cách Haversine.
/// </summary>
public static partial class NearestAgencyHelper
{
    private sealed record AgencyPoint(string TenCoQuan, string DiaChi, string SoDienThoai, double Lat, double Lng);

    private static readonly AgencyPoint[] Agencies =
    [
        new("Công an Quận 1 - TP.HCM", "73 Yersin, P. Cầu Ông Lãnh, Q.1, TP.HCM", "02838299999", 10.7689, 106.6951),
        new("Phòng PC02 - Công an TP.HCM", "459 Trần Hưng Đạo, P. Cầu Kho, Q.1, TP.HCM", "0693187200", 10.7586, 106.6873),
        new("Công an TP. Thủ Đức", "371 Đoàn Kết, P. Bình Thọ, TP. Thủ Đức, TP.HCM", "02838966666", 10.8492, 106.7623),
        new("Công an Quận Hoàn Kiếm - Hà Nội", "2 Tràng Thi, P. Hàng Trống, Q. Hoàn Kiếm, Hà Nội", "02438252222", 21.0265, 105.8494),
        new("Phòng PC02 - Công an TP. Hà Nội", "7 Thiền Quang, P. Nguyễn Du, Q. Hai Bà Trưng, Hà Nội", "0692196242", 21.0185, 105.8453),
        new("Công an Quận Hải Châu - Đà Nẵng", "16 Phan Đình Phùng, P. Hải Châu I, Đà Nẵng", "02363821321", 16.0713, 108.2225),
        new("Công an Quận Ninh Kiều - Cần Thơ", "71 Trần Phú, P. Cái Khế, Q. Ninh Kiều, Cần Thơ", "02923820113", 10.0442, 105.7833),
        new("Công an Quận Hồng Bàng - Hải Phòng", "16 Phan Bội Châu, Q. Hồng Bàng, Hải Phòng", "02253842311", 20.8588, 106.6788),
        new("Công an TP. Biên Hòa - Đồng Nai", "306 Võ Thị Sáu, P. Thống Nhất, Biên Hòa, Đồng Nai", "02513822113", 10.9499, 106.8350),
        new("Công an TP. Thủ Dầu Một - Bình Dương", "615 Đại lộ Bình Dương, P. Hiệp Thành, Thủ Dầu Một", "02743822113", 10.9901, 106.6540),
        new("Công an TP. Nha Trang - Khánh Hòa", "66 Lý Tự Trọng, P. Lộc Thọ, Nha Trang", "02583521113", 12.2449, 109.1912),
        new("Công an TP. Huế - Thừa Thiên Huế", "52 Hùng Vương, P. Phú Nhuận, TP. Huế", "02343822113", 16.4637, 107.5909),
    ];

    [GeneratedRegex(@"\[GPS:\s*(-?\d+(?:\.\d+)?)\s*,\s*(-?\d+(?:\.\d+)?)\]", RegexOptions.IgnoreCase)]
    private static partial Regex GpsTagRegex();

    public static (double? Lat, double? Lng) TryExtractCoordinates(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return (null, null);

        var match = GpsTagRegex().Match(text);
        if (!match.Success)
            return (null, null);

        if (double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var lat)
            && double.TryParse(match.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var lng)
            && lat is >= -90 and <= 90
            && lng is >= -180 and <= 180)
        {
            return (lat, lng);
        }

        return (null, null);
    }

    public static NearestAgencyInfo Resolve(double? lat, double? lng)
    {
        if (lat is null or < -90 or > 90 || lng is null or < -180 or > 180)
        {
            var fallback = Agencies[0];
            return new NearestAgencyInfo(fallback.TenCoQuan, fallback.DiaChi, fallback.SoDienThoai, 0);
        }

        AgencyPoint best = Agencies[0];
        double bestDist = double.MaxValue;
        foreach (var agency in Agencies)
        {
            var dist = HaversineKm(lat.Value, lng.Value, agency.Lat, agency.Lng);
            if (dist < bestDist)
            {
                bestDist = dist;
                best = agency;
            }
        }

        return new NearestAgencyInfo(best.TenCoQuan, best.DiaChi, best.SoDienThoai, Math.Round(bestDist, 2));
    }

    private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371.0;
        var dLat = ToRad(lat2 - lat1);
        var dLon = ToRad(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                + Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2))
                * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return 2 * R * Math.Asin(Math.Min(1.0, Math.Sqrt(a)));
    }

    private static double ToRad(double deg) => deg * (Math.PI / 180.0);
}
