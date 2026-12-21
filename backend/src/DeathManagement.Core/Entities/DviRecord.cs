using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeathManagement.API.Entities;

/// <summary>
/// Ánh xạ bảng HoSoDVI — dữ liệu định danh chính chuẩn DVI (ADN, vân tay, nha khoa - G1, G2).
/// </summary>
[Table("HoSoDVI")]
public class DviRecord
{
    public const string LevelChuaThuThap = "ChuaThuThap";
    public const string LevelMotPhan     = "MotPhan";
    public const string LevelDayDuG1     = "DayDuG1";
    public const string LevelDayDuG2     = "DayDuG2";

    public static readonly IReadOnlyList<string> ValidLevels =
    [
        LevelChuaThuThap,
        LevelMotPhan,
        LevelDayDuG1,
        LevelDayDuG2
    ];

    [Key]
    public long MaDVI { get; set; }

    public long MaHoSoThiThe { get; set; }

    [MaxLength(50)]
    public string? MaDviChuan { get; set; }

    // ADN (G1/G2)
    public bool AdnCoMau { get; set; }

    [MaxLength(100)]
    public string? AdnMaMau { get; set; }

    public string? AdnHoSoSTR { get; set; }

    [MaxLength(500)]
    public string? AdnKetLuan { get; set; }

    // Vân tay (G1/G2)
    public bool VanTayCoMau { get; set; }

    [MaxLength(100)]
    public string? VanTayMaMau { get; set; }

    public string? VanTayChiTiet { get; set; }

    [MaxLength(500)]
    public string? VanTayKetLuan { get; set; }

    // Nha khoa (G1/G2)
    public bool NhaKhoaCoMau { get; set; }

    [MaxLength(100)]
    public string? NhaKhoaMaHoSo { get; set; }

    public string? NhaKhoaSoDoRang { get; set; }

    [MaxLength(500)]
    public string? NhaKhoaKetLuan { get; set; }

    [Required]
    [MaxLength(30)]
    public string MucDoHoanThienDVI { get; set; } = LevelChuaThuThap;

    [MaxLength(1000)]
    public string? GhiChuChung { get; set; }

    public long? MaNguoiCapNhat { get; set; }

    public DateTime NgayTao { get; set; } = DateTime.Now;

    public DateTime NgayCapNhat { get; set; } = DateTime.Now;
}
