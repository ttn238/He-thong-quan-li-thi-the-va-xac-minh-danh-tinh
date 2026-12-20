namespace DeathManagement.API.DTOs.MissingPerson;

/// <summary>
/// DTO chứa các tham số lọc hồ sơ người mất tích (Task 8.8)
/// Hỗ trợ kết hợp đồng thời nhiều tiêu chí lọc
/// </summary>
public class MissingPersonFilterRequest
{
    /// <summary>
    /// Từ khóa tìm kiếm tự do theo họ tên, nơi mất tích, hoặc đặc điểm nhận dạng
    /// </summary>
    public string? Keyword { get; set; }

    /// <summary>
    /// Lọc theo giới tính: Nam / Nu / Khac / TatCa
    /// </summary>
    public string? GioiTinh { get; set; }

    /// <summary>
    /// Lọc theo trạng thái hồ sơ: DangTimKiem / CoHoSoNghiVan / DaTimThay / DaDong / TatCa
    /// </summary>
    public string? TrangThai { get; set; }

    /// <summary>
    /// Lọc độ tuổi tối thiểu (tính từ NgaySinh đến hiện tại)
    /// </summary>
    public int? TuTuoi { get; set; }

    /// <summary>
    /// Lọc độ tuổi tối đa (tính từ NgaySinh đến hiện tại)
    /// </summary>
    public int? DenTuoi { get; set; }

    /// <summary>
    /// Lọc theo khoảng thời gian xảy ra mất tích - Từ ngày
    /// </summary>
    public DateTime? TuNgay { get; set; }

    /// <summary>
    /// Lọc theo khoảng thời gian xảy ra mất tích - Đến ngày
    /// </summary>
    public DateTime? DenNgay { get; set; }

    /// <summary>
    /// Lọc theo địa điểm xảy ra mất tích (Tỉnh/Thành phố hoặc Quận/Huyện)
    /// </summary>
    public string? NoiMatTich { get; set; }

    /// <summary>
    /// Số thứ tự trang (mặc định trang 1)
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Kích thước trang (mặc định 20, tối đa 100)
    /// </summary>
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// Cột sắp xếp: "ThoiGianMatTich", "HoTen", "NgaySinh", "MaHoSoMatTich"
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// Sắp xếp giảm dần (mặc định true)
    /// </summary>
    public bool SortDescending { get; set; } = true;
}
