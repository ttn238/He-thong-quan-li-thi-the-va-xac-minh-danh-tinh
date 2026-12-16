using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.DTOs.User;

namespace DeathManagement.API.Services.Interfaces;

/// <summary>
/// Dịch vụ tra cứu Nhật ký hệ thống và Lịch sử đăng nhập cho Quản trị viên (Task 11.1 / QLTT-111).
/// </summary>
public interface IAuditLogService
{
    Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterRequest filter);

    Task<PagedResult<LoginHistoryDto>> GetLoginHistoryAsync(LoginHistoryFilterRequest filter);

    Task<AuditLogFilterOptionsDto> GetFilterOptionsAsync();

    Task<CaseTimelineResponseDto> GetCaseHistoryTimelineAsync(long? maHoSoThiThe, long? maTinBao);
}
