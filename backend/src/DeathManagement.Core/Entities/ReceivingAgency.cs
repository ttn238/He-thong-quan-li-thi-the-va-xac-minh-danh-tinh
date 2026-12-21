using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeathManagement.API.Entities;

/// <summary>
/// Ánh xạ bảng CoQuanTiepNhan — danh mục đơn vị tiếp nhận có tọa độ GPS phục vụ định tuyến tin báo khẩn cấp.
/// </summary>
[Table("CoQuanTiepNhan")]
public class ReceivingAgency
{
    [Key]
    public int MaCoQuan { get; set; }

    [Required]
    [MaxLength(200)]
    public string TenDonVi { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string DiaBan { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string SoDienThoai { get; set; } = string.Empty;

    [Column(TypeName = "decimal(9,6)")]
    public decimal ViDo { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal KinhDo { get; set; }

    public bool TrangThai { get; set; } = true;

    public DateTime NgayTao { get; set; } = DateTime.Now;
}
