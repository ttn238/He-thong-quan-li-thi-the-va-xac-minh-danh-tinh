using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.DTOs.User;

namespace DeathManagement.API.Repositories.Interfaces;

/// <summary>
/// Kho dữ liệu truy vấn Nhật ký hệ thống (NhatKyHeThong) và Lịch sử đăng nhập (LichSuDangNhap) (Task 11.1 / QLTT-111).
/// </summary>
public interface IAuditLogRepository
{
    Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterRequest filter);

    Task<PagedResult<LoginHistoryDto>> GetLoginHistoryAsync(LoginHistoryFilterRequest filter);

    Task<AuditLogFilterOptionsDto> GetFilterOptionsAsync();

    Task<CaseTimelineResponseDto> GetCaseHistoryTimelineAsync(long? maHoSoThiThe, long? maTinBao);
}
