using System.Data;
using DeathManagement.API.Data;
using DeathManagement.API.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Controllers;

/// <summary>
/// API quản lý Thông báo của người dùng hiện tại (bảng ThongBao).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/notifications")]
[Route("api/notifications")]
public sealed class NotificationController : ControllerBase
{
    private readonly ApplicationDbContext? _db;

    public NotificationController(ApplicationDbContext? db = null)
    {
        _db = db;
    }

    public sealed record NotificationDto(long MaThongBao, string NoiDung, DateTime ThoiGian, bool TrangThaiDoc);

    [HttpGet]
    public async Task<ActionResult<object>> GetMyNotifications([FromQuery] bool unreadOnly = false, [FromQuery] int limit = 30)
    {
        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(AuthorizationPolicies.ResourceIncident, AuthorizationPolicies.ActionView);

        limit = Math.Clamp(limit, 1, 100);
        await using var ownedDb = _db == null ? AppRuntime.NewDb() : null;
        var db = _db ?? ownedDb!;

        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();

        var list = new List<NotificationDto>();
        await using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = $"""
                SELECT TOP ({limit}) MaThongBao, NoiDung, ThoiGian, TrangThaiDoc
                FROM dbo.ThongBao
                WHERE MaTaiKhoan = @uid
                  AND (@unreadOnly = 0 OR TrangThaiDoc = 0)
                ORDER BY ThoiGian DESC, MaThongBao DESC
                """;
            AddParam(cmd, "@uid", userId);
            AddParam(cmd, "@unreadOnly", unreadOnly ? 1 : 0);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                list.Add(new NotificationDto(
                    r.GetInt64(0),
                    r.GetString(1),
                    r.GetDateTime(2),
                    r.GetBoolean(3)));
            }
        }

        int unreadCount;
        await using (var cmdCnt = conn.CreateCommand())
        {
            cmdCnt.CommandText = "SELECT COUNT(*) FROM dbo.ThongBao WHERE MaTaiKhoan = @uid AND TrangThaiDoc = 0";
            AddParam(cmdCnt, "@uid", userId);
            unreadCount = Convert.ToInt32(await cmdCnt.ExecuteScalarAsync());
        }

        return Ok(new { items = list, unreadCount });
    }

    [HttpPatch("{id:long}/read")]
    public async Task<IActionResult> MarkAsRead(long id)
    {
        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(AuthorizationPolicies.ResourceIncident, AuthorizationPolicies.ActionView);
        if (id <= 0) return BadRequest(new { message = "Mã thông báo không hợp lệ." });

        await using var ownedDb = _db == null ? AppRuntime.NewDb() : null;
        var db = _db ?? ownedDb!;

        var affected = await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE dbo.ThongBao
            SET TrangThaiDoc = 1
            WHERE MaThongBao = {id} AND MaTaiKhoan = {userId}
            """);

        if (affected == 0)
            return NotFound(new { message = "Không tìm thấy thông báo thuộc tài khoản của bạn." });

        return Ok(new { message = "Đã đánh dấu đã đọc." });
    }

    [HttpPatch("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(AuthorizationPolicies.ResourceIncident, AuthorizationPolicies.ActionView);

        await using var ownedDb = _db == null ? AppRuntime.NewDb() : null;
        var db = _db ?? ownedDb!;

        var affected = await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE dbo.ThongBao
            SET TrangThaiDoc = 1
            WHERE MaTaiKhoan = {userId} AND TrangThaiDoc = 0
            """);

        return Ok(new { updated = affected, message = $"Đã đánh dấu đã đọc {affected} thông báo." });
    }

    private static void AddParam(System.Data.Common.DbCommand cmd, string name, object value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value;
        cmd.Parameters.Add(p);
    }
}
