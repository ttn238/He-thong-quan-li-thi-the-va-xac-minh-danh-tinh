namespace DeathManagement.API.Entities;

/// <summary>
/// Đại diện cho Phiếu bàn giao thi thể (Bảng BanGiao trong CSDL QL_XACMINHTHITHE — Task 7.10 / QLTT-76).
/// Tuân thủ máy trạng thái trong fn_ChuyenTrangThaiHopLe('BAN_GIAO', ...):
///   ChoBanGiao -> DangKiemTra (KIEMTRA) | Huy (HUY)
///   DangKiemTra -> DaGiao (GIAO) | Huy (HUY)
///   DaGiao -> DaXacNhan (XACNHAN)  [Trigger trg_BanGiao_CapNhat tự động đổi HoSoThiThe sang DaBanGiao]
/// </summary>
public class Handover
{
    public const string StatusChoBanGiao  = "ChoBanGiao";
    public const string StatusDangKiemTra = "DangKiemTra";
    public const string StatusDaGiao      = "DaGiao";
    public const string StatusDaXacNhan   = "DaXacNhan";
    public const string StatusHuy         = "Huy";

    public const string StepKiemTra = "KIEMTRA";
    public const string StepGiao    = "GIAO";
    public const string StepXacNhan = "XACNHAN";
    public const string StepHuy     = "HUY";

    public static readonly string[] ValidStatuses =
    [
        StatusChoBanGiao,
        StatusDangKiemTra,
        StatusDaGiao,
        StatusDaXacNhan,
        StatusHuy
    ];

    public static readonly string[] ValidSteps =
    [
        StepKiemTra,
        StepGiao,
        StepXacNhan,
        StepHuy
    ];

    private static readonly IReadOnlyDictionary<string, string[]> AllowedTransitions =
        new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            [StatusChoBanGiao]  = [StatusDangKiemTra, StatusHuy],
            [StatusDangKiemTra] = [StatusDaGiao, StatusHuy],
            [StatusDaGiao]      = [StatusDaXacNhan],
            [StatusDaXacNhan]   = [],
            [StatusHuy]         = []
        };

    private static readonly IReadOnlyDictionary<string, string[]> AllowedStepsByStatus =
        new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            [StatusChoBanGiao]  = [StepKiemTra, StepHuy],
            [StatusDangKiemTra] = [StepGiao, StepHuy],
            [StatusDaGiao]      = [StepXacNhan],
            [StatusDaXacNhan]   = [],
            [StatusHuy]         = []
        };

    public long MaBanGiao { get; set; }
    public DateTime ThoiGian { get; set; } = DateTime.Now;
    public string? DiaDiem { get; set; }
    public string TrangThai { get; set; } = StatusChoBanGiao;
    public long MaXacMinh { get; set; }
    public long MaNguoiThan { get; set; }
    public long MaNguoiGiao { get; set; }

    public User? NguoiGiao { get; set; }

    public static bool IsValidStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) && ValidStatuses.Contains(status.Trim(), StringComparer.Ordinal);

    public static bool IsValidStep(string? step) =>
        !string.IsNullOrWhiteSpace(step) && ValidSteps.Contains(step.Trim().ToUpperInvariant(), StringComparer.Ordinal);

    public static string NormalizeStep(string step) => step.Trim().ToUpperInvariant();

    public static string? GetTargetStatusForStep(string? step) =>
        string.IsNullOrWhiteSpace(step)
            ? null
            : NormalizeStep(step) switch
            {
                StepKiemTra => StatusDangKiemTra,
                StepGiao    => StatusDaGiao,
                StepXacNhan => StatusDaXacNhan,
                StepHuy     => StatusHuy,
                _           => null
            };

    public static IReadOnlyList<string> GetAllowedNextStatuses(string? currentStatus) =>
        !string.IsNullOrWhiteSpace(currentStatus) && AllowedTransitions.TryGetValue(currentStatus.Trim(), out var next)
            ? next
            : [];

    public static IReadOnlyList<string> GetAllowedNextSteps(string? currentStatus) =>
        !string.IsNullOrWhiteSpace(currentStatus) && AllowedStepsByStatus.TryGetValue(currentStatus.Trim(), out var steps)
            ? steps
            : [];

    public static bool CanTransition(string? currentStatus, string? targetStatus) =>
        !string.IsNullOrWhiteSpace(currentStatus)
        && !string.IsNullOrWhiteSpace(targetStatus)
        && AllowedTransitions.TryGetValue(currentStatus.Trim(), out var allowed)
        && allowed.Contains(targetStatus.Trim(), StringComparer.Ordinal);

    public static bool CanExecuteStep(string? currentStatus, string? step)
    {
        var target = GetTargetStatusForStep(step);
        return target != null && CanTransition(currentStatus, target);
    }

    public static string GetStatusLabel(string? status) => status switch
    {
        StatusChoBanGiao  => "Chờ bàn giao",
        StatusDangKiemTra => "Đang kiểm tra hồ sơ",
        StatusDaGiao      => "Đã giao thi thể",
        StatusDaXacNhan   => "Đã xác nhận hoàn tất",
        StatusHuy         => "Đã hủy",
        _                 => status ?? "Không xác định"
    };

    public static string GetStepLabel(string? step) =>
        string.IsNullOrWhiteSpace(step)
            ? "Không xác định"
            : NormalizeStep(step) switch
            {
                StepKiemTra => "Kiểm tra hồ sơ bàn giao",
                StepGiao    => "Thực hiện giao thi thể",
                StepXacNhan => "Xác nhận hoàn tất bàn giao",
                StepHuy     => "Hủy phiếu bàn giao",
                _           => step
            };

    public static string GetStatusColorHex(string? status) => status switch
    {
        StatusChoBanGiao  => "#D6EAF8",
        StatusDangKiemTra => "#FCF3CF",
        StatusDaGiao      => "#E8DAEF",
        StatusDaXacNhan   => "#D4EFDF",
        StatusHuy         => "#FADBD8",
        _                 => "#EAECEE"
    };

    public static string GetStatusTextColorHex(string? status) => status switch
    {
        StatusChoBanGiao  => "#1B4F72",
        StatusDangKiemTra => "#7D6608",
        StatusDaGiao      => "#4A235A",
        StatusDaXacNhan   => "#145A32",
        StatusHuy         => "#922B21",
        _                 => "#2C3E50"
    };
}
