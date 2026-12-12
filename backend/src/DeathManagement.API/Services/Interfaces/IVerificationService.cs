using DeathManagement.API.DTOs.Verification;

namespace DeathManagement.API.Services.Interfaces;

public interface IVerificationService
{
    /// <summary>
    /// Tra cứu lịch sử các lần thẩm tra, kết luận, trình duyệt, phê duyệt hoặc từ chối duyệt (Task 9.10).
    /// </summary>
    Task<VerificationHistoryDto> GetVerificationHistoryAsync(long? maHoSoThiThe = null, long? maHoSoMatTich = null);

    /// <summary>Lấy chi tiết một phiên xác minh theo mã (Task 9.9).</summary>
    Task<VerificationDto?> GetByIdAsync(long maXacMinh);

    /// <summary>Bước 1: Tạo phiên xác minh từ một cặp đối sánh qua sp_TaoXacMinh (Task 9.9).</summary>
    Task<VerificationDto> CreateVerificationAsync(CreateVerificationRequest request);

    /// <summary>Bước 2: Cán bộ thực hiện ra kết luận Khop hoặc KhongKhop qua sp_KetLuanXacMinh (Task 9.9).</summary>
    Task<VerificationDto> ConcludeVerificationAsync(long maXacMinh, ConcludeVerificationRequest request);

    /// <summary>Bước 3: Cấp chỉ huy duyệt hoặc từ chối kết luận qua sp_DuyetKetLuan (Task 9.9).</summary>
    Task<VerificationDto> ApproveVerificationAsync(long maXacMinh, ApproveVerificationRequest request);
}
