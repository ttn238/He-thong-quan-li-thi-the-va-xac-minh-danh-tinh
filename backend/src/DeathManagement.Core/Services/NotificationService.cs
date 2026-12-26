using DeathManagement.API.Common;
using DeathManagement.API.Data;
using DeathManagement.API.Entities;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Services;

/// <summary>
/// Quản lý thông báo cho người dùng và phát cảnh báo theo vai trò (bảng ThongBao).
/// </summary>
public sealed class NotificationService(ApplicationDbContext db) : INotificationService
{
    public async Task<NotificationFeedDto> GetMyNotificationsAsync(
        long userId,
        bool unreadOnly = false,
        int limit = 30,
        CancellationToken ct = default)
    {
        if (userId <= 0)
            throw new ArgumentException("Mã tài khoản không hợp lệ.", nameof(userId));

        limit = Math.Clamp(limit, 1, 100);

        var query = db.Notifications
            .AsNoTracking()
            .Where(n => n.MaTaiKhoan == userId);

        if (unreadOnly)
            query = query.Where(n => !n.TrangThaiDoc);

        var items = await query
            .OrderByDescending(n => n.ThoiGian)
            .ThenByDescending(n => n.MaThongBao)
            .Take(limit)
            .Select(n => new NotificationItemDto(n.MaThongBao, n.NoiDung, n.ThoiGian, n.TrangThaiDoc))
            .ToListAsync(ct);

        var unreadCount = await db.Notifications
            .AsNoTracking()
            .CountAsync(n => n.MaTaiKhoan == userId && !n.TrangThaiDoc, ct);

        return new NotificationFeedDto(items, unreadCount);
    }

    public async Task<bool> MarkAsReadAsync(long userId, long notificationId, CancellationToken ct = default)
    {
        if (userId <= 0 || notificationId <= 0) return false;

        var entity = await db.Notifications
            .FirstOrDefaultAsync(n => n.MaThongBao == notificationId && n.MaTaiKhoan == userId, ct);

        if (entity == null) return false;
        if (!entity.TrangThaiDoc)
        {
            entity.TrangThaiDoc = true;
            await db.SaveChangesAsync(ct);
        }
        return true;
    }

    public async Task<int> MarkAllAsReadAsync(long userId, CancellationToken ct = default)
    {
        if (userId <= 0) return 0;

        var unread = await db.Notifications
            .Where(n => n.MaTaiKhoan == userId && !n.TrangThaiDoc)
            .ToListAsync(ct);

        if (unread.Count == 0) return 0;

        foreach (var item in unread)
            item.TrangThaiDoc = true;

        await db.SaveChangesAsync(ct);
        return unread.Count;
    }

    public async Task<long> CreateAsync(long userId, string content, CancellationToken ct = default)
    {
        if (userId <= 0)
            throw new ArgumentException("Mã tài khoản nhận thông báo không hợp lệ.", nameof(userId));
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Nội dung thông báo không được để trống.", nameof(content));

        var text = content.Trim();
        if (text.Length > 1000) text = text[..1000];

        var entity = new Notification
        {
            MaTaiKhoan = userId,
            NoiDung = text,
            ThoiGian = DateTime.Now,
            TrangThaiDoc = false
        };

        db.Notifications.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity.MaThongBao;
    }

    public async Task<int> NotifyRolesAsync(IEnumerable<string> roleCodes, string content, CancellationToken ct = default)
    {
        var codes = roleCodes
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim().ToUpperInvariant())
            .SelectMany(code => code switch
            {
                RoleConstants.Admin => new[] { code, RoleConstants.AdminName.ToUpperInvariant() },
                RoleConstants.Officer => new[] { code, RoleConstants.OfficerName.ToUpperInvariant() },
                RoleConstants.Approver => new[] { code, RoleConstants.ApproverName.ToUpperInvariant() },
                RoleConstants.Morgue => new[] { code, RoleConstants.MorgueName.ToUpperInvariant() },
                RoleConstants.Citizen => new[] { code, RoleConstants.CitizenName.ToUpperInvariant() },
                _ => new[] { code }
            })
            .Distinct()
            .ToList();

        if (codes.Count == 0 || string.IsNullOrWhiteSpace(content))
            return 0;

        var text = content.Trim();
        if (text.Length > 1000) text = text[..1000];

        var userIds = await (
            from u in db.Users.AsNoTracking()
            join r in db.Roles.AsNoTracking() on u.MaVaiTro equals r.MaVaiTro
            where u.TrangThai == "HoatDong" && codes.Contains(r.TenVaiTro.ToUpper())
            select u.MaTaiKhoan)
            .Distinct()
            .ToListAsync(ct);

        if (userIds.Count == 0) return 0;

        var now = DateTime.Now;
        foreach (var uid in userIds)
        {
            db.Notifications.Add(new Notification
            {
                MaTaiKhoan = uid,
                NoiDung = text,
                ThoiGian = now,
                TrangThaiDoc = false
            });
        }

        await db.SaveChangesAsync(ct);
        return userIds.Count;
    }
}
