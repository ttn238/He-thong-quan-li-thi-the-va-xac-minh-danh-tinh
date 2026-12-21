namespace DeathManagement.API.Services.Interfaces;

public sealed record NotificationItemDto(long MaThongBao, string NoiDung, DateTime ThoiGian, bool TrangThaiDoc);

public sealed record NotificationFeedDto(IReadOnlyList<NotificationItemDto> Items, int UnreadCount);

public interface INotificationService
{
    Task<NotificationFeedDto> GetMyNotificationsAsync(long userId, bool unreadOnly = false, int limit = 30, CancellationToken ct = default);
    Task<bool> MarkAsReadAsync(long userId, long notificationId, CancellationToken ct = default);
    Task<int> MarkAllAsReadAsync(long userId, CancellationToken ct = default);
    Task<long> CreateAsync(long userId, string content, CancellationToken ct = default);
    Task<int> NotifyRolesAsync(IEnumerable<string> roleCodes, string content, CancellationToken ct = default);
}
