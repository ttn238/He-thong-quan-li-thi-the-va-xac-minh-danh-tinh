namespace DeathManagement.API.Entities;

/// <summary>
/// Đại diện cho Thông tin thân nhân khai báo người mất tích (Bảng NguoiThan)
/// </summary>
public class Relative
{
    public long MaNguoiThan { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string? QuanHe { get; set; }
    public string? SoDienThoai { get; set; }
    public string? DiaChi { get; set; }
    public long MaHoSoMatTich { get; set; }

    // Navigation property
    public virtual MissingPerson? HoSoMatTich { get; set; }
}
