using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DeathManagement.API.Helpers;

/// <summary>
/// Kết quả định vị GPS / GIS chuẩn hóa cho WinForms (hỗ trợ tọa độ WGS84 &amp; địa giới hành chính Việt Nam).
/// </summary>
public sealed class GpsLocationResult
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AccuracyMeters { get; set; }
    public string Source { get; set; } = "Manual"; // WindowsGps | IpGeolocation | Geocoding | Manual
    public string? TinhThanh { get; set; }
    public string? QuanHuyen { get; set; }
    public string? XaPhuong { get; set; }
    public string? DiaChiCuThe { get; set; }
    public string? DisplayName { get; set; }
    public bool IsInVietnam => GpsLocationHelper.IsInVietnamBounds(Latitude, Longitude);

    public string FormatCoordinates()
        => $"{Latitude.ToString("F6", CultureInfo.InvariantCulture)}, {Longitude.ToString("F6", CultureInfo.InvariantCulture)}";

    public string FormatGpsTag()
        => $"[GPS: {FormatCoordinates()}]";
}

/// <summary>
/// Trợ giúp bắt định vị GPS chính xác trên Windows Desktop:
/// 1) Windows.Devices.Geolocation.Geolocator (High Accuracy GPS / Wi-Fi / Sensor);
/// 2) Fallback IP Geolocation nếu thiết bị tắt dịch vụ vị trí;
/// 3) Reverse Geocoding (tọa độ -> Tỉnh/Thành, Quận/Huyện, Xã/Phường, Đường) và Forward Geocoding qua Nominatim/OpenStreetMap.
/// </summary>
public static class GpsLocationHelper
{
    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromSeconds(8)
    };

    static GpsLocationHelper()
    {
        Http.DefaultRequestHeaders.UserAgent.ParseAdd("DeathManagement-WinForms-GIS/1.0");
    }

    public static bool IsValidCoordinate(double lat, double lon)
        => !double.IsNaN(lat) && !double.IsInfinity(lat)
        && !double.IsNaN(lon) && !double.IsInfinity(lon)
        && lat is >= -90.0 and <= 90.0
        && lon is >= -180.0 and <= 180.0
        && !(Math.Abs(lat) < 1e-9 && Math.Abs(lon) < 1e-9);

    public static bool IsInVietnamBounds(double lat, double lon)
        => lat is >= 8.15 and <= 23.45 && lon is >= 102.10 and <= 109.55;

    /// <summary>Gắn hoặc cập nhật thẻ [GPS: lat, lon] vào chuỗi địa điểm mà không làm vượt quá giới hạn độ dài DB.</summary>
    public static string AppendOrReplaceGpsTag(string? address, double lat, double lon, int maxLength = 255)
    {
        var clean = Regex.Replace(address ?? string.Empty, @"\s*\[GPS:\s*-?\d+(?:\.\d+)?\s*,\s*-?\d+(?:\.\d+)?\s*\]", "", RegexOptions.IgnoreCase).Trim();
        var tag = $"[GPS: {lat.ToString("F6", CultureInfo.InvariantCulture)}, {lon.ToString("F6", CultureInfo.InvariantCulture)}]";
        if (string.IsNullOrEmpty(clean)) return tag;
        var combined = $"{clean} {tag}";
        if (combined.Length <= maxLength) return combined;
        var keep = Math.Max(0, maxLength - tag.Length - 1);
        return $"{clean[..keep].TrimEnd()} {tag}";
    }

    /// <summary>Tách tọa độ GPS từ chuỗi địa điểm nếu có thẻ [GPS: lat, lon].</summary>
    public static bool TryExtractGpsTag(string? text, out double lat, out double lon)
    {
        lat = lon = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var m = Regex.Match(text, @"\[GPS:\s*(-?\d+(?:\.\d+)?)\s*,\s*(-?\d+(?:\.\d+)?)\s*\]", RegexOptions.IgnoreCase);
        if (!m.Success) return false;
        return double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out lat)
            && double.TryParse(m.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out lon)
            && IsValidCoordinate(lat, lon);
    }

    /// <summary>
    /// Bắt định vị GPS hiện tại của thiết bị Windows (ưu tiên Windows Location API độ chính xác cao, fallback IP geolocation),
    /// sau đó Reverse Geocoding ra địa chỉ hành chính Việt Nam.
    /// </summary>
    public static async Task<GpsLocationResult> GetCurrentLocationAsync(CancellationToken ct = default)
    {
        var result = await TryWindowsGeolocatorAsync(ct) ?? await TryIpGeolocationAsync(ct);
        if (result == null)
            throw new InvalidOperationException("Không thể lấy tọa độ GPS từ thiết bị hoặc mạng. Vui lòng bật Dịch vụ vị trí Windows hoặc tìm theo địa chỉ.");

        await PopulateReverseAddressAsync(result, ct);
        return result;
    }

    private static async Task<GpsLocationResult?> TryWindowsGeolocatorAsync(CancellationToken ct)
    {
        try
        {
            const string script = """
                Add-Type -AssemblyName System.Runtime.WindowsRuntime
                $asTaskGeneric = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' })[0]
                Function Await($WinRtTask, $ResultType) {
                    $asTask = $asTaskGeneric.MakeGenericMethod($ResultType)
                    $netTask = $asTask.Invoke($null, @($WinRtTask))
                    $netTask.Wait(-1) | Out-Null
                    $netTask.Result
                }
                [Windows.Devices.Geolocation.Geolocator, Windows.Devices.Geolocation, ContentType = WindowsRuntime] | Out-Null
                $geo = New-Object Windows.Devices.Geolocation.Geolocator
                $geo.DesiredAccuracy = [Windows.Devices.Geolocation.PositionAccuracy]::High
                $pos = Await ($geo.GetGeopositionAsync([TimeSpan]::FromSeconds(5), [TimeSpan]::FromSeconds(10))) ([Windows.Devices.Geolocation.Geoposition])
                $c = $pos.Coordinate
                Write-Output ("{0}|{1}|{2}" -f $c.Point.Position.Latitude.ToString([System.Globalization.CultureInfo]::InvariantCulture), $c.Point.Position.Longitude.ToString([System.Globalization.CultureInfo]::InvariantCulture), $c.Accuracy.ToString([System.Globalization.CultureInfo]::InvariantCulture))
                """;

            var encoded = Convert.ToBase64String(System.Text.Encoding.Unicode.GetBytes(script));
            using var psi = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "powershell",
                    Arguments = $"-NoProfile -NonInteractive -EncodedCommand {encoded}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            psi.Start();
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(7));
            var output = await psi.StandardOutput.ReadToEndAsync(timeoutCts.Token);
            await psi.WaitForExitAsync(timeoutCts.Token);

            var line = output.Trim().Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
            if (string.IsNullOrWhiteSpace(line)) return null;
            var parts = line.Split('|');
            if (parts.Length >= 2
                && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var lat)
                && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var lon)
                && IsValidCoordinate(lat, lon))
            {
                double? acc = parts.Length >= 3 && double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var a) ? a : null;
                return new GpsLocationResult
                {
                    Latitude = lat,
                    Longitude = lon,
                    AccuracyMeters = acc,
                    Source = "WindowsGps"
                };
            }
        }
        catch
        {
            // Fallback sang IP geolocation nếu máy chưa bật Windows Location Service
        }
        return null;
    }

    private static async Task<GpsLocationResult?> TryIpGeolocationAsync(CancellationToken ct)
    {
        try
        {
            using var res = await Http.GetAsync("https://ipwho.is/", ct);
            if (!res.IsSuccessStatusCode) return null;
            var json = await res.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.TryGetProperty("success", out var ok) && ok.ValueKind == JsonValueKind.False)
                return null;

            if (root.TryGetProperty("latitude", out var latEl) && latEl.TryGetDouble(out var lat)
                && root.TryGetProperty("longitude", out var lonEl) && lonEl.TryGetDouble(out var lon)
                && IsValidCoordinate(lat, lon))
            {
                return new GpsLocationResult
                {
                    Latitude = lat,
                    Longitude = lon,
                    AccuracyMeters = 2500,
                    Source = "IpGeolocation",
                    TinhThanh = root.TryGetProperty("city", out var c) ? c.GetString() : null
                };
            }
        }
        catch
        {
            // Bỏ qua nếu offline
        }
        return null;
    }

    /// <summary>Reverse Geocoding tọa độ (Lat, Lon) -> Địa chỉ hành chính Việt Nam.</summary>
    public static async Task PopulateReverseAddressAsync(GpsLocationResult loc, CancellationToken ct = default)
    {
        try
        {
            var url = $"https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat={loc.Latitude.ToString(CultureInfo.InvariantCulture)}&lon={loc.Longitude.ToString(CultureInfo.InvariantCulture)}&accept-language=vi&addressdetails=1";
            using var res = await Http.GetAsync(url, ct);
            if (!res.IsSuccessStatusCode) return;

            var json = await res.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.TryGetProperty("display_name", out var dn))
                loc.DisplayName = dn.GetString();

            if (root.TryGetProperty("address", out var addr))
            {
                loc.TinhThanh = FirstString(addr, "city", "state", "province") ?? loc.TinhThanh;
                loc.QuanHuyen = FirstString(addr, "city_district", "county", "district", "town");
                loc.XaPhuong = FirstString(addr, "quarter", "suburb", "neighbourhood", "village", "hamlet");
                var house = FirstString(addr, "house_number");
                var road = FirstString(addr, "road", "pedestrian", "path");
                var street = string.Join(" ", new[] { house, road }.Where(x => !string.IsNullOrWhiteSpace(x)));
                if (!string.IsNullOrWhiteSpace(street))
                    loc.DiaChiCuThe = street;
            }
        }
        catch
        {
            // Không chặn nếu offline
        }
    }

    /// <summary>Forward Geocoding: Tìm tọa độ GPS từ chuỗi địa chỉ nhập tay.</summary>
    public static async Task<GpsLocationResult?> GeocodeAddressAsync(string address, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(address)) return null;
        var url = $"https://nominatim.openstreetmap.org/search?format=jsonv2&q={Uri.EscapeDataString(address.Trim())}&countrycodes=vn&limit=1&addressdetails=1&accept-language=vi";
        using var res = await Http.GetAsync(url, ct);
        if (!res.IsSuccessStatusCode) return null;

        var json = await res.Content.ReadAsStringAsync(ct);
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
            return null;

        var item = doc.RootElement[0];
        if (!double.TryParse(item.GetProperty("lat").GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var lat)
            || !double.TryParse(item.GetProperty("lon").GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var lon)
            || !IsValidCoordinate(lat, lon))
            return null;

        var result = new GpsLocationResult
        {
            Latitude = lat,
            Longitude = lon,
            Source = "Geocoding",
            DisplayName = item.TryGetProperty("display_name", out var dn) ? dn.GetString() : address
        };
        if (item.TryGetProperty("address", out var addr))
        {
            result.TinhThanh = FirstString(addr, "city", "state", "province");
            result.QuanHuyen = FirstString(addr, "city_district", "county", "district", "town");
            result.XaPhuong = FirstString(addr, "quarter", "suburb", "neighbourhood", "village");
            var house = FirstString(addr, "house_number");
            var road = FirstString(addr, "road");
            var street = string.Join(" ", new[] { house, road }.Where(x => !string.IsNullOrWhiteSpace(x)));
            if (!string.IsNullOrWhiteSpace(street)) result.DiaChiCuThe = street;
        }
        return result;
    }

    private static string? FirstString(JsonElement obj, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (obj.TryGetProperty(k, out var el) && el.ValueKind == JsonValueKind.String)
            {
                var v = el.GetString();
                if (!string.IsNullOrWhiteSpace(v)) return v;
            }
        }
        return null;
    }
}
