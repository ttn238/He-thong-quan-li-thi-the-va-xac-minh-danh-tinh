using DeathManagement.API.DTOs.Verification;

namespace DeathManagement.API.Services.Interfaces;

public interface IVerificationService
{
    /// <summary>
    /// Tra cứu lịch sử các lần thẩm tra, kết luận, trình duyệt, phê duyệt hoặc từ chối duyệt (Task 9.10).
    /// </summary>
    Task<VerificationHistoryDto> GetVerificationHistoryAsync(long? maHoSoThiThe = null, long? maHoSoMatTich = null);
}
