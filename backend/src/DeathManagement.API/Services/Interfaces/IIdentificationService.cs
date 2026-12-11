using DeathManagement.API.DTOs.Identification;

namespace DeathManagement.API.Services.Interfaces;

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
}
