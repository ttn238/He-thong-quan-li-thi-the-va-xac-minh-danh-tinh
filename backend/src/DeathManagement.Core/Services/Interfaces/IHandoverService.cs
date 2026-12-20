using DeathManagement.API.DTOs.Handover;
using DeathManagement.API.DTOs.User;

namespace DeathManagement.API.Services.Interfaces;

/// <summary>
/// Giao diện dịch vụ nghiệp vụ bàn giao thi thể nhiều bước (Task 7.10 — QLTT-76)
/// </summary>
public interface IHandoverService
{
    Task<PagedResult<HandoverDto>> GetPagedListAsync(HandoverFilterRequest filter);
    Task<HandoverDto?> GetByIdAsync(long maBanGiao);
    Task<List<HandoverDto>> GetByBodyIdAsync(long maHoSoThiThe);
    Task<List<HandoverEligibleCaseDto>> GetEligibleCasesAsync();

    /// <summary>
    /// Lập phiếu bàn giao thi thể mới (gọi sp_LapBanGiao, yêu cầu HANDOVER:CREATE)
    /// </summary>
    Task<HandoverDto> CreateAsync(CreateHandoverRequest request);

    /// <summary>
    /// Thực hiện một bước bàn giao: KIEMTRA -> GIAO -> XACNHAN hoặc HUY (gọi sp_BuocBanGiao)
    /// </summary>
    Task<HandoverDto> ExecuteStepAsync(long maBanGiao, HandoverStepRequest request);

    Task<HandoverDto> InspectAsync(long maBanGiao);
    Task<HandoverDto> DeliverAsync(long maBanGiao, string? diaDiem = null);
    Task<HandoverDto> ConfirmAsync(long maBanGiao);
    Task<HandoverDto> CancelAsync(long maBanGiao);
}
