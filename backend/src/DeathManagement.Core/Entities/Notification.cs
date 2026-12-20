using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeathManagement.API.Entities;

/// <summary>
/// Ánh xạ bảng ThongBao — lưu thông báo gửi đến tài khoản người dùng.
/// </summary>
[Table("ThongBao")]
public class Notification
{
    [Key]
    public long MaThongBao { get; set; }

    [Required]
    [MaxLength(1000)]
    public string NoiDung { get; set; } = string.Empty;

    public DateTime ThoiGian { get; set; } = DateTime.Now;

    public bool TrangThaiDoc { get; set; }

    public long MaTaiKhoan { get; set; }
}
