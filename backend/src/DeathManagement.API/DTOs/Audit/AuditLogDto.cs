using DeathManagement.API.Entities;

namespace DeathManagement.API.DTOs.Audit;

public sealed class AuditLogDto
{
    public long MaNhatKy { get; set; }
    public string HanhDong { get; set; } = string.Empty;
    public string NhanHanhDong => AuditLog.GetActionLabel(HanhDong);
    public DateTime ThoiGian { get; set; }
    public string? DoiTuongTacDong { get; set; }
    public long? MaTaiKhoan { get; set; }
    public string? TenDangNhap { get; set; }
    public string? HoTenNguoiThucHien { get; set; }
    public string? VaiTro { get; set; }
}

public sealed class LoginHistoryDto
{
    public long MaLichSu { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public long? MaTaiKhoan { get; set; }
    public string? HoTen { get; set; }
    public DateTime ThoiGian { get; set; }
    public string? DiaChiIP { get; set; }
    public string? UserAgent { get; set; }
    public bool ThanhCong { get; set; }
    public string? LyDoThatBai { get; set; }
}

public sealed class AuditActorOptionDto
{
    public long MaTaiKhoan { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string? VaiTro { get; set; }
}

public sealed class AuditLogFilterOptionsDto
{
    public List<AuditActorOptionDto> Actors { get; set; } = [];
    public List<string> Actions { get; set; } = [];
}
