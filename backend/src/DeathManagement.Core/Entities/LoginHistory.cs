namespace DeathManagement.API.Entities;

/// <summary>
/// Ánh xạ bảng LichSuDangNhap — ghi nhận chi tiết mọi lượt đăng nhập thành công / thất bại (Task 11.1 / QLTT-111).
/// </summary>
public class LoginHistory
{
    public long MaLichSu { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public long? MaTaiKhoan { get; set; }
    public DateTime ThoiGian { get; set; } = DateTime.Now;
    public string? DiaChiIP { get; set; }
    public string? UserAgent { get; set; }
    public bool ThanhCong { get; set; }
    public string? LyDoThatBai { get; set; }

    public User? TaiKhoan { get; set; }
}
