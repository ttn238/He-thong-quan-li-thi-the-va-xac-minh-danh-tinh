using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DeathManagement.API.DTOs.Auth;
using DeathManagement.API.Entities;
using DeathManagement.API.Services.Interfaces;

namespace DeathManagement.API.Services;

/// <summary>
/// HTTP Client dùng chung cho DeathManagement.WinForms gọi qua DeathManagement.API kèm JWT Bearer.
/// </summary>
public static class WinFormsApiClient
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromSeconds(25)
    };

    public static string? BearerToken { get; private set; }

    public static bool HasApiConfigured => !string.IsNullOrWhiteSpace(AppRuntime.ApiBaseUrl);

    public static bool HasToken => !string.IsNullOrWhiteSpace(BearerToken);

    private static string BaseUrl =>
        (string.IsNullOrWhiteSpace(AppRuntime.ApiBaseUrl) ? "http://localhost:5000" : AppRuntime.ApiBaseUrl)
        .TrimEnd('/');

    public static void SetToken(string? token)
    {
        BearerToken = string.IsNullOrWhiteSpace(token) ? null : token.Trim();
    }

    public static void ClearToken()
    {
        BearerToken = null;
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method, string relativePath, object? body = null)
    {
        var req = new HttpRequestMessage(method, $"{BaseUrl}/{relativePath.TrimStart('/')}");
        if (!string.IsNullOrWhiteSpace(BearerToken))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", BearerToken);
        }

        if (body != null)
        {
            req.Content = JsonContent.Create(body);
        }

        return req;
    }

    private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage resp)
    {
        try
        {
            var raw = await resp.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(raw))
                return $"Lỗi API ({(int)resp.StatusCode} {resp.ReasonPhrase}).";

            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.TryGetProperty("message", out var msg) && msg.ValueKind == JsonValueKind.String)
                return msg.GetString() ?? raw;

            if (doc.RootElement.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                return title.GetString() ?? raw;

            return raw;
        }
        catch
        {
            return $"Lỗi API ({(int)resp.StatusCode} {resp.ReasonPhrase}).";
        }
    }

    public static async Task<(KetQuaDangNhap KetQua, LoginResponse? TaiKhoan, string? ThongBao)> LoginAsync(
        string tenDangNhap, string matKhau, string? donVi, CancellationToken ct = default)
    {
        using var req = CreateRequest(HttpMethod.Post, "api/v1/auth/login", new LoginRequest(tenDangNhap, matKhau, donVi));
        using var resp = await Http.SendAsync(req, ct);

        if (resp.StatusCode == HttpStatusCode.Locked)
        {
            return (KetQuaDangNhap.TaiKhoanKhoa, null, await ReadErrorMessageAsync(resp));
        }

        if (resp.StatusCode == HttpStatusCode.Unauthorized || resp.StatusCode == HttpStatusCode.BadRequest)
        {
            return (KetQuaDangNhap.SaiThongTin, null, await ReadErrorMessageAsync(resp));
        }

        if (!resp.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(resp));
        }

        var dto = await resp.Content.ReadFromJsonAsync<LoginResponse>(JsonOpts, ct)
            ?? throw new InvalidOperationException("API đăng nhập trả về dữ liệu rỗng.");

        SetToken(dto.Token);
        return (KetQuaDangNhap.ThanhCong, dto, null);
    }

    public static async Task<(bool Success, string Message, LoginResponse? TaiKhoan)> RegisterCitizenAsync(
        RegisterCitizenRequest request, CancellationToken ct = default)
    {
        using var req = CreateRequest(HttpMethod.Post, "api/v1/auth/register-citizen", request);
        using var resp = await Http.SendAsync(req, ct);

        if (!resp.IsSuccessStatusCode)
        {
            return (false, await ReadErrorMessageAsync(resp), null);
        }

        var dto = await resp.Content.ReadFromJsonAsync<LoginResponse>(JsonOpts, ct);
        if (dto == null)
        {
            return (false, "API đăng ký trả về dữ liệu rỗng.", null);
        }

        SetToken(dto.Token);
        return (true, "Đăng ký thành công.", dto);
    }

    public static async Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
    {
        using var req = CreateRequest(HttpMethod.Post, "api/v1/auth/change-password", request);
        using var resp = await Http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(resp));
        }
    }

    public static async Task<NotificationFeedDto> GetNotificationsAsync(
        bool unreadOnly = false, int limit = 30, CancellationToken ct = default)
    {
        using var req = CreateRequest(HttpMethod.Get, $"api/v1/notifications?unreadOnly={unreadOnly.ToString().ToLowerInvariant()}&limit={limit}");
        using var resp = await Http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(resp));
        }

        return await resp.Content.ReadFromJsonAsync<NotificationFeedDto>(JsonOpts, ct)
            ?? new NotificationFeedDto([], 0);
    }

    public static async Task MarkNotificationReadAsync(long notificationId, CancellationToken ct = default)
    {
        using var req = CreateRequest(HttpMethod.Patch, $"api/v1/notifications/{notificationId}/read");
        using var resp = await Http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(resp));
        }
    }

    public static async Task MarkAllNotificationsReadAsync(CancellationToken ct = default)
    {
        using var req = CreateRequest(HttpMethod.Patch, "api/v1/notifications/read-all");
        using var resp = await Http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(resp));
        }
    }

    public static async Task<DviRecordDto?> GetBodyDviAsync(long maHoSoThiThe, CancellationToken ct = default)
    {
        using var req = CreateRequest(HttpMethod.Get, $"api/v1/bodies/{maHoSoThiThe}/dvi");
        using var resp = await Http.SendAsync(req, ct);

        if (resp.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!resp.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(resp));
        }

        return await resp.Content.ReadFromJsonAsync<DviRecordDto>(JsonOpts, ct);
    }

    public static async Task<DviRecordDto> UpsertBodyDviAsync(
        long maHoSoThiThe, UpsertDviRequest request, CancellationToken ct = default)
    {
        using var req = CreateRequest(HttpMethod.Put, $"api/v1/bodies/{maHoSoThiThe}/dvi", request);
        using var resp = await Http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(resp));
        }

        var raw = await resp.Content.ReadAsStringAsync(ct);
        using var doc = JsonDocument.Parse(raw);
        if (doc.RootElement.TryGetProperty("data", out var dataEl))
        {
            var dto = JsonSerializer.Deserialize<DviRecordDto>(dataEl.GetRawText(), JsonOpts);
            if (dto != null) return dto;
        }

        return JsonSerializer.Deserialize<DviRecordDto>(raw, JsonOpts)
            ?? throw new InvalidOperationException("Không đọc được phản hồi DVI từ API.");
    }

    public static async Task ReopenBodyAsync(long maHoSoThiThe, string lyDo, CancellationToken ct = default)
    {
        using var req = CreateRequest(HttpMethod.Post, $"api/v1/bodies/{maHoSoThiThe}/reopen", new
        {
            TrangThaiMoi = Body.StatusTiepTucLuuGiu,
            LyDo = lyDo
        });
        using var resp = await Http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(resp));
        }
    }
}
