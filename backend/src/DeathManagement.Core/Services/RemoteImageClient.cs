using System.Net.Http.Headers;
using System.Text.Json;
using DeathManagement.API.DTOs.Image;

namespace DeathManagement.API.Services;

/// <summary>
/// Hỗ trợ WinForms client (khi publish cài nhiều máy) tải lên / đọc / xóa ảnh qua API máy chủ tập trung
/// thay vì truy cập ổ đĩa cục bộ. Nếu ApiBaseUrl để trống, tự động dùng ImageService cục bộ.
/// </summary>
public static class RemoteImageClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);
    private static readonly Lazy<HttpClient> Http = new(() => new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(60)
    });

    public static string BaseUrl => AppRuntime.ApiBaseUrl.TrimEnd('/');
    public static bool IsRemoteEnabled => !string.IsNullOrWhiteSpace(BaseUrl);

    private static void AttachAuth(HttpRequestMessage msg)
    {
        if (!string.IsNullOrWhiteSpace(Session.Token))
            msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Session.Token);
    }

    public static async Task<ImageDto> UploadAsync(UploadImageRequest req, CancellationToken ct = default)
    {
        using var form = new MultipartFormDataContent();
        var bytes = await File.ReadAllBytesAsync(req.FilePath, ct);
        var fileContent = new ByteArrayContent(bytes);
        form.Add(fileContent, "file", Path.GetFileName(req.FilePath));
        form.Add(new StringContent(req.LoaiHinhAnh), "loaiHinhAnh");
        if (!string.IsNullOrWhiteSpace(req.MoTa)) form.Add(new StringContent(req.MoTa), "moTa");
        form.Add(new StringContent(req.LaNhayCam.ToString()), "laNhayCam");
        if (req.MaHoSoThiThe.HasValue) form.Add(new StringContent(req.MaHoSoThiThe.Value.ToString()), "maHoSoThiThe");
        if (req.MaHoSoMatTich.HasValue) form.Add(new StringContent(req.MaHoSoMatTich.Value.ToString()), "maHoSoMatTich");
        if (req.MaTinBao.HasValue) form.Add(new StringContent(req.MaTinBao.Value.ToString()), "maTinBao");
        if (req.MaXacMinh.HasValue) form.Add(new StringContent(req.MaXacMinh.Value.ToString()), "maXacMinh");

        using var msg = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}/api/v1/images/upload") { Content = form };
        AttachAuth(msg);
        using var res = await Http.Value.SendAsync(msg, ct);
        var json = await res.Content.ReadAsStringAsync(ct);
        if (!res.IsSuccessStatusCode)
            throw new InvalidOperationException($"Lỗi upload ảnh qua API ({(int)res.StatusCode}): {json}");

        return JsonSerializer.Deserialize<ImageDto>(json, JsonOpts)
               ?? throw new InvalidOperationException("Không đọc được phản hồi upload ảnh.");
    }

    public static async Task<byte[]?> DownloadBytesAsync(long maHinhAnh, CancellationToken ct = default)
    {
        using var msg = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/api/v1/images/{maHinhAnh}/content");
        AttachAuth(msg);
        using var res = await Http.Value.SendAsync(msg, ct);
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadAsByteArrayAsync(ct);
    }

    public static async Task<bool> DeleteAsync(long maHinhAnh, CancellationToken ct = default)
    {
        using var msg = new HttpRequestMessage(HttpMethod.Delete, $"{BaseUrl}/api/v1/images/{maHinhAnh}");
        AttachAuth(msg);
        using var res = await Http.Value.SendAsync(msg, ct);
        return res.IsSuccessStatusCode;
    }

    /// <summary>
    /// Đọc dữ liệu ảnh (tự động dùng API tập trung nếu có ApiBaseUrl, ngược lại dùng ImageService giải mã từ đĩa).
    /// </summary>
    public static async Task<byte[]?> ReadImageBytesAsync(long maHinhAnh, bool canSensitive)
    {
        if (IsRemoteEnabled)
            return await DownloadBytesAsync(maHinhAnh);

        using var db = AppRuntime.NewDb();
        return await new ImageService(db).DocDuLieuHinhAnhAsync(maHinhAnh, canSensitive);
    }
}

