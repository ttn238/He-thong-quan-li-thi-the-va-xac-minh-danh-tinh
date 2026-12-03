using DeathManagement.API.DTOs.Handover;
using DeathManagement.API.DTOs.User;

namespace DeathManagement.API.Repositories.Interfaces;

/// <summary>
/// Giao diện kho dữ liệu bàn giao thi thể (Task 7.10 — QLTT-76)
/// </summary>
public interface IHandoverRepository
{
    Task<PagedResult<HandoverDto>> GetPagedListAsync(HandoverFilterRequest filter);
    Task<HandoverDto?> GetByIdAsync(long maBanGiao);
    Task<List<HandoverDto>> GetByBodyIdAsync(long maHoSoThiThe);
    Task<List<HandoverEligibleCaseDto>> GetEligibleCasesAsync();

    /// <summary>
    /// Lập phiếu bàn giao thi thể mới bằng thủ tục sp_LapBanGiao
    /// </summary>
    Task<long> CreateAsync(CreateHandoverRequest request, long maTaiKhoan);

    /// <summary>
    /// Thực hiện một bước bàn giao bằng thủ tục sp_BuocBanGiao (KIEMTRA / GIAO / XACNHAN / HUY)
    /// </summary>
    Task ExecuteStepAsync(long maBanGiao, string buoc, string? diaDiem, long maTaiKhoan);
}
