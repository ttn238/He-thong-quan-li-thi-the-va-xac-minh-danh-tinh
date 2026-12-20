using DeathManagement.API.DTOs.Verification;

namespace DeathManagement.API.Repositories.Interfaces;

public interface IVerificationRepository
{
    /// <summary>
    /// Truy vấn tổng hợp lịch sử xác minh từ XacMinh, PheDuyet, DoiSanh và NhatKyHeThong (Task 9.10).
    /// Hỗ trợ lọc theo MaHoSoThiThe, MaHoSoMatTich hoặc lấy toàn bộ lịch sử nếu cả hai đều null.
    /// </summary>
    Task<VerificationHistoryDto> GetVerificationHistoryAsync(long? maHoSoThiThe = null, long? maHoSoMatTich = null);

    /// <summary>Lấy chi tiết một phiên xác minh theo mã (Task 9.9).</summary>
    Task<VerificationDto?> GetByIdAsync(long maXacMinh);

    /// <summary>Kiểm tra cặp đối sánh và lấy trạng thái hiện tại trước khi tạo phiên xác minh (Task 9.9).</summary>
    Task<(long MaHoSoThiThe, long MaHoSoMatTich, string TrangThai)?> GetMatchPairAsync(long maDoiSanh);

    /// <summary>Bước 1: Gọi sp_TaoXacMinh tạo phiên xác minh từ cặp đối sánh (Task 9.9).</summary>
    Task<long> CreateVerificationAsync(long maDoiSanh, long maTaiKhoan, string? phuongPhap);

    /// <summary>Bước 2: Gọi sp_KetLuanXacMinh ghi nhận kết luận Khop hoặc KhongKhop (Task 9.9).</summary>
    Task ConcludeVerificationAsync(
        long maXacMinh,
        long maTaiKhoan,
        string ketLuan,
        string? nhanXet,
        decimal? mucDoChacChan,
        string? bangChung);

    /// <summary>Bước 3: Gọi sp_DuyetKetLuan duyệt hoặc từ chối kết luận (Task 9.9).</summary>
    Task ApproveVerificationAsync(long maXacMinh, long maNguoiDuyet, string quyetDinh, string? yKien);
}
