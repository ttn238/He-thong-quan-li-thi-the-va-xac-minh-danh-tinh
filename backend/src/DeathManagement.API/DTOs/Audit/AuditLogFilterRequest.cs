namespace DeathManagement.API.DTOs.Audit;

/// <summary>
/// Bộ lọc tra cứu Nhật ký hệ thống (NhatKyHeThong) dành cho Admin (Task 11.1 / QLTT-111).
/// </summary>
public sealed class AuditLogFilterRequest
{
    public long? MaTaiKhoan { get; set; }
    public string? HanhDong { get; set; }
    public string? DoiTuongTacDong { get; set; }
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
    public string? Keyword { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public sealed class LoginHistoryFilterRequest
{
    public long? MaTaiKhoan { get; set; }
    public string? TenDangNhap { get; set; }
    public bool? ThanhCong { get; set; }
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
