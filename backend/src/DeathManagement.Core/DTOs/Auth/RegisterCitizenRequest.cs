using System.ComponentModel.DataAnnotations;

namespace DeathManagement.API.DTOs.Auth;

public record RegisterCitizenRequest(
    [property: Required(ErrorMessage = "Vui lòng nhập số CCCD.")]
    [property: RegularExpression(@"^\d{12}$", ErrorMessage = "CCCD phải gồm đúng 12 chữ số.")]
    string CCCD,
    [property: Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [property: MaxLength(150)]
    string HoTen,
    [property: MaxLength(20)]
    string? SoDienThoai,
    [property: EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [property: MaxLength(150)]
    string? Email,
    [property: Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [property: MinLength(6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên.")]
    string MatKhau);
