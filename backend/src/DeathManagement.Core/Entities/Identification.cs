namespace DeathManagement.API.Entities;

/// <summary>
/// Ánh xạ bảng DoiSanh — lưu trữ kết quả đối sánh giữa Hồ sơ thi thể và Hồ sơ người mất tích (Task 9.1 / QLTT-85).
/// Tuân thủ máy trạng thái trong fn_ChuyenTrangThaiHopLe('DOI_SANH', ...):
///   ChoXuLy -> ChuyenXacMinh | LoaiBo
///   ChuyenXacMinh -> LoaiBo
/// </summary>
public class Identification
{
    // ─────────────── Danh mục trạng thái đối sánh (CK_DoiSanh_TrangThai) ───────────────
    public const string StatusChoXuLy       = "ChoXuLy";
    public const string StatusChuyenXacMinh = "ChuyenXacMinh";
    public const string StatusLoaiBo        = "LoaiBo";

    public static readonly IReadOnlyList<string> ValidStatuses =
    [
        StatusChoXuLy,
        StatusChuyenXacMinh,
        StatusLoaiBo
    ];

    // ─────────────── Mức độ phù hợp (CK_DoiSanh_MucDo) ───────────────
    public const string LevelUuTien     = "UuTien";
    public const string LevelCanXacMinh = "CanXacMinh";
    public const string LevelCoKhaNang  = "CoKhaNang";
    public const string LevelThap       = "Thap";

    public static readonly IReadOnlyList<string> ValidLevels =
    [
        LevelUuTien,
        LevelCanXacMinh,
        LevelCoKhaNang,
        LevelThap
    ];

    public static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> AllowedTransitions =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            [StatusChoXuLy]       = [StatusChuyenXacMinh, StatusLoaiBo],
            [StatusChuyenXacMinh] = [StatusLoaiBo],
            [StatusLoaiBo]        = []
        };

    // ─────────────── Thuộc tính bảng DoiSanh ───────────────
    public long MaDoiSanh { get; set; }

    /// <summary>Chuỗi phân rã điểm thành phần, VD: CoBan=80.00; DiaDiem=70.00; ThoiGian=100.00.</summary>
    public string? TieuChi { get; set; }

    public DateTime ThoiGianYeuCau { get; set; } = DateTime.Now;

    /// <summary>Tổng điểm đối sánh trên thang 0–100.</summary>
    public decimal? DiemDoiSanh { get; set; }

    /// <summary>Mức độ phù hợp: UuTien, CanXacMinh, CoKhaNang, Thap.</summary>
    public string? MucDoPhuHop { get; set; }

    /// <summary>Trạng thái cặp đối sánh: ChoXuLy, ChuyenXacMinh, LoaiBo.</summary>
    public string TrangThai { get; set; } = StatusChoXuLy;

    public long MaHoSoThiThe { get; set; }
    public long MaHoSoMatTich { get; set; }
    public long MaTaiKhoanYeuCau { get; set; }

    // ─────────────── Navigation properties ───────────────
    public Body? HoSoThiThe { get; set; }
    public MissingPerson? HoSoMatTich { get; set; }
    public User? TaiKhoanYeuCau { get; set; }

    // ─────────────── Helpers & State Machine ───────────────
    public static bool IsValidStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) && ValidStatuses.Contains(status.Trim(), StringComparer.Ordinal);

    public static bool CanTransition(string? currentStatus, string? targetStatus) =>
        !string.IsNullOrWhiteSpace(currentStatus)
        && !string.IsNullOrWhiteSpace(targetStatus)
        && AllowedTransitions.TryGetValue(currentStatus.Trim(), out var allowed)
        && allowed.Contains(targetStatus.Trim(), StringComparer.Ordinal);

    public static string GetStatusLabel(string? status) => status switch
    {
        StatusChoXuLy       => "Chờ xử lý",
        StatusChuyenXacMinh => "Đã chuyển xác minh",
        StatusLoaiBo        => "Đã loại bỏ",
        _                   => status ?? "Không xác định"
    };

    public static string GetLevelLabel(string? level) => level switch
    {
        LevelUuTien     => "Ưu tiên xác minh",
        LevelCanXacMinh => "Cần xác minh",
        LevelCoKhaNang  => "Có khả năng",
        LevelThap       => "Độ phù hợp thấp",
        _               => "Chưa có điểm"
    };
}
