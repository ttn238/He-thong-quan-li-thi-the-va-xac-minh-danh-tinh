using System.ComponentModel.DataAnnotations;

namespace DeathManagement.API.DTOs.MissingPerson;

/// <summary>
/// DTO cập nhật thông tin người thân trong hồ sơ mất tích
/// </summary>
public class UpdateRelativeDto
{
    public long? MaNguoiThan { get; set; }

    [Required(ErrorMessage = "Họ tên người thân không được để trống.")]
    [MaxLength(150, ErrorMessage = "Họ tên người thân không được vượt quá 150 ký tự.")]
    public string HoTen { get; set; } = string.Empty;

    [MaxLength(50, ErrorMessage = "Mối quan hệ không được vượt quá 50 ký tự.")]
    public string? QuanHe { get; set; }

    [MaxLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự.")]
    public string? SoDienThoai { get; set; }

    [MaxLength(255, ErrorMessage = "Địa chỉ không được vượt quá 255 ký tự.")]
    public string? DiaChi { get; set; }
}

/// <summary>
/// DTO yêu cầu cập nhật hồ sơ người mất tích (Task 8.2)
/// </summary>
public class UpdateMissingPersonRequest
{
    [Required(ErrorMessage = "Họ tên người mất tích không được để trống.")]
    [MaxLength(150, ErrorMessage = "Họ tên không được vượt quá 150 ký tự.")]
    public string HoTen { get; set; } = string.Empty;

    public DateTime? NgaySinh { get; set; }

    [MaxLength(10, ErrorMessage = "Giới tính không hợp lệ.")]
    public string? GioiTinh { get; set; } // Nam, Nu, Khac

    public DateTime? ThoiGianMatTich { get; set; }

    [MaxLength(255, ErrorMessage = "Nơi mất tích không được vượt quá 255 ký tự.")]
    public string? NoiMatTich { get; set; }

    [Range(0.01, 300, ErrorMessage = "Chiều cao ước tính phải lớn hơn 0 và không vượt quá 300 cm.")]
    public decimal? ChieuCao { get; set; }

    /// <summary>Đặc điểm nhận dạng (vết bớt, hình xăm, sẹo, v.v.)</summary>
    public string? DacDiemNhanDang { get; set; }

    /// <summary>Bộ trường đặc điểm nhận dạng chuẩn hóa (Task 8.6)</summary>
    public MissingPersonCharacteristicsDto? DacDiemChiTiet { get; set; }

    /// <summary>Danh sách người thân cập nhật</summary>
    public List<UpdateRelativeDto> NguoiThans { get; set; } = new();
}
