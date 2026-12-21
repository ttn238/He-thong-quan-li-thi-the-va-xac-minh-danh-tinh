using DeathManagement.API.Data;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace DeathManagement.API;

/// <summary>
/// Cấu hình, DbContext factory và khởi tạo bảo mật dùng chung cho cả Web API và WinForms.
/// </summary>
public static class AppRuntime
{
    private static bool _initialized;

    public static readonly IConfigurationRoot Config = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true)
        .AddEnvironmentVariables()
        .Build();

    private static readonly Lazy<DbContextOptions<ApplicationDbContext>> LazyOptions = new(() =>
    {
        var conn = Config.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(conn))
        {
            throw new InvalidOperationException(
                "Chưa cấu hình chuỗi kết nối SQL Server (DefaultConnection). Nếu chạy máy trạm WinForms qua API, hãy đảm bảo cấu hình ApiBaseUrl hoặc thêm ConnectionStrings:DefaultConnection trong appsettings.local.json.");
        }

        return new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(conn)
            .AddInterceptors(new AuthorizationSaveChangesInterceptor())
            .Options;
    });

    public static ApplicationDbContext NewDb() => new(LazyOptions.Value);
    public static string ApiBaseUrl => Config["ApiBaseUrl"] ?? string.Empty;
    public static string AiBaseUrl => Config["AiService:BaseUrl"] ?? "http://localhost:8000";
    public static int AiTimeoutSeconds => int.TryParse(Config["AiService:TimeoutSeconds"], out var s) && s > 0 ? s : 30;

    public static void InitializeSecurityAndAudit()
    {
        if (_initialized) return;
        _initialized = true;

        JwtTokenService.Configure(new JwtOptions
        {
            Key = Config["Jwt:Key"] ?? string.Empty,
            Issuer = Config["Jwt:Issuer"] ?? "DeathManagement.API",
            Audience = Config["Jwt:Audience"] ?? "DeathManagement.Client",
            ExpireMinutes = int.TryParse(Config["Jwt:ExpireMinutes"], out var m) && m > 0 ? m : 480
        });

        AccessControl.Denied += (userId, resource, action, reason) =>
        {
            try
            {
                using var db = NewDb();
                var hanhDong = "TuChoiTruyCap";
                var doiTuong = $"{resource}:{action} - {reason}";
                if (doiTuong.Length > 255) doiTuong = doiTuong[..255];
                db.Database.ExecuteSqlInterpolated($"EXEC sp_GhiNhatKy {hanhDong}, {doiTuong}, {userId}");
            }
            catch { /* không để lỗi ghi log làm hỏng luồng chính */ }
        };
    }
}
