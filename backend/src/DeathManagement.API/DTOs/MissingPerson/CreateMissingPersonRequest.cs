using System.ComponentModel.DataAnnotations;

namespace DeathManagement.API.DTOs.MissingPerson;

public class CreateMissingPersonRequest
{
    [Required(ErrorMessage = "Họ tên người mất tích không được để trống.")]
    [MaxLength(150, ErrorMessage = "Họ tên không được vượt quá 150 ký tự.")]
    public string HoTen { get; set; } = string.Empty;

    public DateTime? NgaySinh { get; set; }

    [MaxLength(10, ErrorMessage = "Giới tính không hợp lệ.")]
    public string? GioiTinh { get; set; }

    public DateTime? ThoiGianMatTich { get; set; }

    [MaxLength(255, ErrorMessage = "Nơi mất tích không được vượt quá 255 ký tự.")]
    public string? NoiMatTich { get; set; }

    [Range(0.01, 300, ErrorMessage = "Chiều cao ước tính phải lớn hơn 0 và không vượt quá 300 cm.")]
    public decimal? ChieuCao { get; set; }

    public string? DacDiemNhanDang { get; set; }

    public MissingPersonCharacteristicsDto? DacDiemChiTiet { get; set; }

    public List<UpdateRelativeDto> NguoiThans { get; set; } = new();
}
