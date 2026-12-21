using DeathManagement.API.Data;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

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
    private readonly INotificationService? _service;

    [ActivatorUtilitiesConstructor]
    public NotificationController(INotificationService? service = null, ApplicationDbContext? db = null)
    {
        _service = service;
        _db = db;
    }

    public NotificationController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetMyNotifications([FromQuery] bool unreadOnly = false, [FromQuery] int limit = 30)
    {
        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(AuthorizationPolicies.ResourceIncident, AuthorizationPolicies.ActionView);

        if (_service != null)
        {
            var feed = await _service.GetMyNotificationsAsync(userId, unreadOnly, limit);
            return Ok(new { items = feed.Items, unreadCount = feed.UnreadCount });
        }

        await using var ownedDb = _db == null ? AppRuntime.NewDb() : null;
        var svc = new NotificationService(_db ?? ownedDb!);
        var result = await svc.GetMyNotificationsAsync(userId, unreadOnly, limit);
        return Ok(new { items = result.Items, unreadCount = result.UnreadCount });
    }

    [HttpPatch("{id:long}/read")]
    public async Task<IActionResult> MarkAsRead(long id)
    {
        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(AuthorizationPolicies.ResourceIncident, AuthorizationPolicies.ActionView);
        if (id <= 0) return BadRequest(new { message = "Mã thông báo không hợp lệ." });

        bool ok;
        if (_service != null)
        {
            ok = await _service.MarkAsReadAsync(userId, id);
        }
        else
        {
            await using var ownedDb = _db == null ? AppRuntime.NewDb() : null;
            ok = await new NotificationService(_db ?? ownedDb!).MarkAsReadAsync(userId, id);
        }

        if (!ok)
            return NotFound(new { message = "Không tìm thấy thông báo thuộc tài khoản của bạn." });

        return Ok(new { message = "Đã đánh dấu đã đọc." });
    }

    [HttpPatch("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(AuthorizationPolicies.ResourceIncident, AuthorizationPolicies.ActionView);

        int affected;
        if (_service != null)
        {
            affected = await _service.MarkAllAsReadAsync(userId);
        }
        else
        {
            await using var ownedDb = _db == null ? AppRuntime.NewDb() : null;
            affected = await new NotificationService(_db ?? ownedDb!).MarkAllAsReadAsync(userId);
        }

        return Ok(new { updated = affected, message = $"Đã đánh dấu đã đọc {affected} thông báo." });
    }
}
