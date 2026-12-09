using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Repositories.Interfaces;

namespace DeathManagement.API.Services.Interfaces;

/// <summary>
/// Dịch vụ nghiệp vụ đối sánh hồ sơ thi thể và người mất tích (Task 9.1 / QLTT-85).
/// </summary>
public interface IIdentificationService
{
    /// <summary>
    /// Chạy thuật toán đối sánh cho một hồ sơ thi thể thông qua sp_ChayDoiSanh.
    /// </summary>
    Task<IdentificationMatchResultDto> RunMatchingAsync(IdentificationMatchRequest request);

    /// <summary>
    /// Tính trực tiếp 3 điểm thành phần từ CSDL (fn_DiemCoBan, fn_DiemDiaDiem, fn_DiemThoiGian) cho một cặp hồ sơ.
    /// </summary>
    Task<ComponentMatchScores> EvaluateComponentScoresAsync(long maHoSoThiThe, long maHoSoMatTich);

    /// <summary>
    /// Tạo/cập nhật danh sách ứng viên đối sánh cho một hồ sơ thi thể trong bảng DoiSanh,
    /// lọc bỏ cặp LoaiBo, giữ các ứng viên đạt ngưỡng tối thiểu và truy vấn chi tiết từ v_DoiSanhChiTiet (Task 9.3).
    /// </summary>
    Task<List<CandidateDetailDto>> GenerateCandidatesAsync(long maHoSoThiThe, decimal diemToiThieu = 50);

    /// <summary>
    /// Lấy danh sách ứng viên đối sánh hiện có của một hồ sơ thi thể từ view v_DoiSanhChiTiet,
    /// tự động loại bỏ cặp TrangThai = 'LoaiBo' và sắp xếp giảm dần theo DiemDoiSanh (Task 9.3).
    /// </summary>
    Task<List<CandidateDetailDto>> GetCandidatesByBodyIdAsync(long maHoSoThiThe, decimal? diemToiThieu = null);
}
