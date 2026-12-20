namespace DeathManagement.API.Entities;

/// <summary>
/// Ánh xạ bảng NhatKyHeThong — lưu nhật ký thao tác và lịch sử thay đổi trạng thái hồ sơ (Task 11.1 / QLTT-111).
/// Bảng này là Append-Only (trigger trg_NhatKy_ChiThem cấm UPDATE/DELETE).
/// </summary>
public class AuditLog
{
    // ─────────────── Nhóm hành động phổ biến trong NhatKyHeThong ───────────────
    public const string ActionInsert       = "INSERT";
    public const string ActionUpdate       = "UPDATE";
    public const string ActionDelete       = "DELETE";
    public const string ActionLoginSuccess = "DANG_NHAP_THANH_CONG";
    public const string ActionLogin        = "DangNhap";
    public const string ActionAccessDenied = "TuChoiTruyCap";
    public const string ActionRegister     = "DANG_KY_TAI_KHOAN";
    public const string ActionChangePass   = "DOI_MAT_KHAU";
    public const string ActionReopenCase   = "MO_LAI_HO_SO";

    public static readonly IReadOnlyList<string> StandardActions =
    [
        ActionInsert,
        ActionUpdate,
        ActionDelete,
        ActionLoginSuccess,
        ActionLogin,
        ActionAccessDenied,
        ActionRegister,
        ActionChangePass,
        ActionReopenCase
    ];

    public long MaNhatKy { get; set; }
    public string HanhDong { get; set; } = string.Empty;
    public DateTime ThoiGian { get; set; } = DateTime.Now;
    public string? DoiTuongTacDong { get; set; }
    public long? MaTaiKhoan { get; set; }
    public User? TaiKhoan { get; set; }

    public static string GetActionLabel(string? action)
    {
        if (string.IsNullOrWhiteSpace(action)) return "Không xác định";
        var a = action.Trim();
        if (a.Equals(ActionInsert, StringComparison.OrdinalIgnoreCase)) return "Thêm mới";
        if (a.Equals(ActionUpdate, StringComparison.OrdinalIgnoreCase)) return "Cập nhật";
        if (a.Equals(ActionDelete, StringComparison.OrdinalIgnoreCase)) return "Xóa dữ liệu";
        if (a.Equals(ActionLoginSuccess, StringComparison.OrdinalIgnoreCase)) return "Đăng nhập thành công";
        if (a.Equals(ActionLogin, StringComparison.OrdinalIgnoreCase)) return "Đăng nhập";
        if (a.Equals(ActionAccessDenied, StringComparison.OrdinalIgnoreCase)) return "Từ chối truy cập";
        if (a.Equals(ActionRegister, StringComparison.OrdinalIgnoreCase)) return "Đăng ký tài khoản";
        if (a.Equals(ActionChangePass, StringComparison.OrdinalIgnoreCase)) return "Đổi mật khẩu";
        if (a.Equals(ActionReopenCase, StringComparison.OrdinalIgnoreCase)) return "Mở lại hồ sơ";
        if (a.StartsWith("TAI_ANH#", StringComparison.OrdinalIgnoreCase)) return "Tải ảnh lên";
        if (a.StartsWith("XOA_HINH_ANH#", StringComparison.OrdinalIgnoreCase)) return "Xóa hình ảnh";
        if (a.StartsWith("TAO_TIN_BAO#", StringComparison.OrdinalIgnoreCase)) return "Tạo tin báo";
        if (a.StartsWith("DOI_TRANG_THAI_", StringComparison.OrdinalIgnoreCase)) return "Đổi trạng thái tài khoản";
        return a;
    }
}
