namespace DeathManagement.API.Entities;

/// <summary>
/// Đại diện cho Hồ sơ người mất tích (Bảng HoSoNguoiMatTich trong CSDL QL_XACMINHTHITHE)
/// </summary>
public class MissingPerson
{
    public const string StatusDangTimKiem = "DangTimKiem";
    public const string StatusCoHoSoNghiVan = "CoHoSoNghiVan";
    public const string StatusDaTimThay = "DaTimThay";
    public const string StatusDaDong = "DaDong";

    public long MaHoSoMatTich { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public DateTime? NgaySinh { get; set; }
    public string? GioiTinh { get; set; } // Nam, Nu, Khac
    public DateTime? ThoiGianMatTich { get; set; }
    public string? NoiMatTich { get; set; }
    public string TrangThai { get; set; } = StatusDangTimKiem;
    public decimal? ChieuCao { get; set; } // Đơn vị: cm (Task 8.6)
    public string? DacDiemNhanDang { get; set; }
    public long? MaNguoiTao { get; set; }

    // Navigation properties
    public virtual User? NguoiTao { get; set; }
    public virtual ICollection<Relative> NguoiThans { get; set; } = new List<Relative>();
    public virtual ICollection<Image> HinhAnhs { get; set; } = new List<Image>();

    public static string GetStatusLabel(string? status) => status switch
    {
        StatusDangTimKiem   => "Đang tìm kiếm",
        StatusCoHoSoNghiVan => "Có hồ sơ nghi vấn",
        StatusDaTimThay     => "Đã tìm thấy",
        StatusDaDong        => "Đã đóng hồ sơ",
        _                   => status ?? "Chưa xác định"
    };

    public static string GetStatusColorHex(string? status) => status switch
    {
        StatusDangTimKiem   => "#3b82f6", // Blue
        StatusCoHoSoNghiVan => "#f59e0b", // Amber
        StatusDaTimThay     => "#10b981", // Emerald
        StatusDaDong        => "#6b7280", // Gray
        _                   => "#9ca3af"
    };

    /// <summary>
    /// Kiểm tra quy tắc chuyển trạng thái hợp lệ của HoSoNguoiMatTich theo fn_ChuyenTrangThaiHopLe
    /// </summary>
    public static bool IsValidStatusTransition(string currentStatus, string newStatus)
    {
        if (string.Equals(currentStatus, newStatus, StringComparison.OrdinalIgnoreCase))
            return true;

        return (currentStatus, newStatus) switch
        {
            (StatusDangTimKiem, StatusCoHoSoNghiVan) => true,
            (StatusDangTimKiem, StatusDaDong)        => true,
            (StatusCoHoSoNghiVan, StatusDangTimKiem) => true,
            (StatusCoHoSoNghiVan, StatusDaTimThay)   => true,
            (StatusDaTimThay, StatusDaDong)          => true,
            (StatusDaDong, StatusDangTimKiem)        => true,
            _                                        => false
        };
    }
    public const string StatusDaXacDinh = "DaXacDinh";
    public static readonly IReadOnlyList<string> ValidStatuses = [StatusDangTimKiem, StatusCoHoSoNghiVan, StatusDaTimThay, StatusDaXacDinh, StatusDaDong];
    public static string GetStatusTextColorHex(string? status) => status switch
    {
        StatusDangTimKiem   => "#FFFFFF",
        StatusCoHoSoNghiVan => "#1E293B",
        StatusDaTimThay     => "#FFFFFF",
        StatusDaXacDinh     => "#FFFFFF",
        StatusDaDong        => "#FFFFFF",
        _                   => "#FFFFFF"
    };

    public static string GetGenderLabel(string? gender) => gender switch
    {
        "Nam"  => "Nam",
        "Nu"   => "Nữ",
        "Khac" => "Khác",
        _      => string.IsNullOrWhiteSpace(gender) ? "Không xác định" : gender
    };
}
