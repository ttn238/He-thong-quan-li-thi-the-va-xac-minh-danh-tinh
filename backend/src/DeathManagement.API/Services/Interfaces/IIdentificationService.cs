using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Repositories.Interfaces;

namespace DeathManagement.API.Services.Interfaces;

/// <summary>
/// Dịch vụ nghiệp vụ đối sánh hồ sơ thi thể và người mất tích (Task 9.1, 9.2, 9.3, 9.7).
/// </summary>
public interface IIdentificationService
{
    /// <summary>
    /// Đọc cấu hình trọng số (MATCH_W_*) và ngưỡng phân loại (MATCH_T_*) từ bảng ThamSoHeThong.
    /// </summary>
    Task<MatchingParametersDto> GetMatchingParametersAsync();

    /// <summary>
    /// Tính điểm tương đồng tổng hợp theo công thức fn_TongDiem (chuẩn hóa lại mẫu số khi có tiêu chí NULL)
    /// và phân loại ngưỡng bằng fn_MucDo.
    /// </summary>
    SimilarityBreakdownDto CalculateSimilarityScore(
        decimal? diemCoBan,
        decimal? diemDiaDiem,
        decimal? diemThoiGian,
        MatchingParametersDto? parameters = null);

    /// <summary>
    /// Phân rã chuỗi TieuChi ("CoBan=...; DiaDiem=...; ThoiGian=...") thành SimilarityBreakdownDto.
    /// </summary>
    SimilarityBreakdownDto BuildBreakdownFromTieuChi(
        string? tieuChi,
        decimal? dbScore = null,
        string? dbLevel = null,
        MatchingParametersDto? parameters = null);

    /// <summary>
    /// Tính điểm tương đồng cho một bộ điểm thành phần bằng cấu hình trọng số động hiện hành từ CSDL.
    /// </summary>
    Task<SimilarityBreakdownDto> CalculateSimilarityScoreAsync(
        decimal? diemCoBan,
        decimal? diemDiaDiem,
        decimal? diemThoiGian);

    /// <summary>
    /// Kết hợp điểm đối sánh dữ liệu từ SQL với điểm tương đồng hình ảnh từ AI Service (Task 9.7)
    /// theo tỷ trọng chuẩn: Thông tin cá nhân 30%, Hình ảnh 25%, Đặc điểm nhận dạng 20%, Địa điểm 15%, Thời gian 10%,
    /// và cập nhật vào bảng DoiSanh (DiemDoiSanh, TieuChi, MucDoPhuHop).
    /// </summary>
    Task<CombinedMatchScoreDto> CalculateCombinedMatchScoreAsync(CombinedMatchScoreRequest request);

    /// <summary>
    /// Chạy thuật toán đối sánh cho một hồ sơ thi thể thông qua sp_ChayDoiSanh (Task 9.1 / QLTT-85).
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
