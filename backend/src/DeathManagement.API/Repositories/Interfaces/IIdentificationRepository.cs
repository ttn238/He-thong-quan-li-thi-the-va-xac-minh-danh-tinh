using DeathManagement.API.DTOs.Identification;

namespace DeathManagement.API.Repositories.Interfaces;

/// <summary>
/// Điểm thành phần đối sánh trả về trực tiếp từ các hàm SQL:
/// fn_DiemCoBan (Giới tính 60% + Tuổi 40%), fn_DiemDiaDiem (Vietnamese_CI_AI), fn_DiemThoiGian (khoảng cách ngày).
/// </summary>
public sealed class ComponentMatchScores
{
    public decimal? DiemCoBan { get; set; }
    public decimal? DiemDiaDiem { get; set; }
    public decimal? DiemThoiGian { get; set; }
}

/// <summary>
/// Kho dữ liệu đối sánh hồ sơ thi thể &amp; người mất tích (Task 9.1 / QLTT-85).
/// </summary>
public interface IIdentificationRepository
{
    Task<string?> GetBodyStatusAsync(long maHoSoThiThe);

    Task<bool> MissingPersonExistsAsync(long maHoSoMatTich);

    /// <summary>
    /// Gọi stored procedure dbo.sp_ChayDoiSanh để tính điểm thành phần, tổng hợp điểm và lưu/cập nhật vào bảng DoiSanh.
    /// </summary>
    Task<List<MatchProcedureRow>> RunMatchingProcedureAsync(
        long maHoSoThiThe,
        long maTaiKhoan,
        decimal diemToiThieu = 0);

    /// <summary>
    /// Gọi trực tiếp 3 hàm tính điểm thành phần trong CSDL cho một cặp hồ sơ:
    /// dbo.fn_DiemCoBan, dbo.fn_DiemDiaDiem và dbo.fn_DiemThoiGian.
    /// </summary>
    Task<ComponentMatchScores> GetComponentScoresAsync(long maHoSoThiThe, long maHoSoMatTich);

    /// <summary>
    /// Truy vấn danh sách ứng viên từ view dbo.v_DoiSanhChiTiet theo mã hồ sơ thi thể,
    /// bỏ qua các cặp đã loại bỏ (TrangThai = 'LoaiBo') và sắp xếp giảm dần theo DiemDoiSanh (Task 9.3).
    /// </summary>
    Task<List<CandidateDetailDto>> GetCandidatesByBodyIdAsync(
        long maHoSoThiThe,
        decimal? diemToiThieu = null);
}
