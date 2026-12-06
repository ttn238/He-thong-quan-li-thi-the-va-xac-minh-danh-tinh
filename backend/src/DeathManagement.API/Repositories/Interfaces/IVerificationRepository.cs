using DeathManagement.API.DTOs.Verification;

namespace DeathManagement.API.Repositories.Interfaces;

public interface IVerificationRepository
{
    /// <summary>
    /// Truy vấn tổng hợp lịch sử xác minh từ XacMinh, PheDuyet, DoiSanh và NhatKyHeThong (Task 9.10).
    /// Hỗ trợ lọc theo MaHoSoThiThe, MaHoSoMatTich hoặc lấy toàn bộ lịch sử nếu cả hai đều null.
    /// </summary>
    Task<VerificationHistoryDto> GetVerificationHistoryAsync(long? maHoSoThiThe = null, long? maHoSoMatTich = null);
}
