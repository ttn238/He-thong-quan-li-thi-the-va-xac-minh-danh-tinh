namespace DeathManagement.API.Entities;

/// <summary>
/// Ánh xạ bảng XacMinh — quản lý phiên thẩm tra, kết luận (Khop/KhongKhop) và trình duyệt danh tính (Task 9.9 / QLTT-93).
/// Tuân thủ máy trạng thái trong fn_ChuyenTrangThaiHopLe('XAC_MINH', ...):
///   DangXacMinh -> ChoDuyet | KhongPhuHop
///   ChoDuyet    -> DaDuyet | TuChoiDuyet
///   TuChoiDuyet -> ChoDuyet | KhongPhuHop
/// </summary>
public class Verification
{
    // ─────────────── Trạng thái phiên xác minh (CK_XacMinh_TrangThai) ───────────────
    public const string StatusDangXacMinh = "DangXacMinh";
    public const string StatusChoDuyet    = "ChoDuyet";
    public const string StatusDaDuyet     = "DaDuyet";
    public const string StatusTuChoiDuyet = "TuChoiDuyet";
    public const string StatusKhongPhuHop = "KhongPhuHop";

    public static readonly IReadOnlyList<string> ValidStatuses =
    [
        StatusDangXacMinh,
        StatusChoDuyet,
        StatusDaDuyet,
        StatusTuChoiDuyet,
        StatusKhongPhuHop
    ];

    // ─────────────── Kết luận xác minh (CK_XacMinh_KetQua) ───────────────
    public const string ResultKhop      = "Khop";
    public const string ResultKhongKhop = "KhongKhop";

    public static readonly IReadOnlyList<string> ValidResults =
    [
        ResultKhop,
        ResultKhongKhop
    ];

    // ─────────────── Quyết định phê duyệt (CK_PheDuyet_TrangThai) ───────────────
    public const string DecisionDuyet  = "Duyet";
    public const string DecisionTuChoi = "TuChoi";

    public static readonly IReadOnlyList<string> ValidDecisions =
    [
        DecisionDuyet,
        DecisionTuChoi
    ];

    public static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> AllowedTransitions =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            [StatusDangXacMinh] = [StatusChoDuyet, StatusKhongPhuHop],
            [StatusChoDuyet]    = [StatusDaDuyet, StatusTuChoiDuyet],
            [StatusTuChoiDuyet] = [StatusChoDuyet, StatusKhongPhuHop],
            [StatusDaDuyet]     = [],
            [StatusKhongPhuHop] = []
        };

    // ─────────────── Thuộc tính bảng XacMinh ───────────────
    public long MaXacMinh { get; set; }
    public string? PhuongPhap { get; set; }
    public DateTime ThoiGian { get; set; } = DateTime.Now;
    public string TrangThai { get; set; } = StatusDangXacMinh;
    public string? KetQua { get; set; }
    public string? NhanXet { get; set; }
    public decimal? MucDoChacChan { get; set; }
    public string? BangChung { get; set; }
    public long MaDoiSanh { get; set; }
    public long MaTaiKhoanThucHien { get; set; }

    // ─────────────── Navigation properties ───────────────
    public Identification? DoiSanh { get; set; }
    public User? TaiKhoanThucHien { get; set; }

    // ─────────────── Helpers & State Machine ───────────────
    public static bool IsValidStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) && ValidStatuses.Contains(status.Trim(), StringComparer.Ordinal);

    public static bool IsValidResult(string? result) =>
        !string.IsNullOrWhiteSpace(result) && ValidResults.Contains(result.Trim(), StringComparer.Ordinal);

    public static bool IsValidDecision(string? decision) =>
        !string.IsNullOrWhiteSpace(decision) && ValidDecisions.Contains(decision.Trim(), StringComparer.Ordinal);

    public static bool CanTransition(string? currentStatus, string? targetStatus) =>
        !string.IsNullOrWhiteSpace(currentStatus)
        && !string.IsNullOrWhiteSpace(targetStatus)
        && AllowedTransitions.TryGetValue(currentStatus.Trim(), out var allowed)
        && allowed.Contains(targetStatus.Trim(), StringComparer.Ordinal);

    public static bool CanConclude(string? currentStatus) =>
        currentStatus is StatusDangXacMinh or StatusTuChoiDuyet;

    public static string GetStatusLabel(string? status) => status switch
    {
        StatusDangXacMinh => "Đang xác minh",
        StatusChoDuyet    => "Chờ phê duyệt",
        StatusDaDuyet     => "Đã phê duyệt",
        StatusTuChoiDuyet => "Bị từ chối duyệt",
        StatusKhongPhuHop => "Không phù hợp",
        _                 => status ?? "Không xác định"
    };

    public static string GetResultLabel(string? result) => result switch
    {
        ResultKhop      => "Khớp danh tính",
        ResultKhongKhop => "Không khớp",
        _               => "Chưa kết luận"
    };

    public static string GetDecisionLabel(string? decision) => decision switch
    {
        DecisionDuyet  => "Đồng ý duyệt",
        DecisionTuChoi => "Từ chối duyệt",
        _              => "Chờ duyệt"
    };
}
