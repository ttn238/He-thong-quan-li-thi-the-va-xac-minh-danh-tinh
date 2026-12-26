using System.ComponentModel.DataAnnotations;

namespace DeathManagement.API.DTOs.Citizen;

public record CitizenProfileDto(
    long MaCongDan,
    string CCCD,
    string HoTen,
    DateTime? NgaySinh,
    string? GioiTinh,
    string? QueQuan,
    string? NoiThuongTru,
    decimal? ChieuCao,
    string? NhomMau,
    string? DacDiemNhanDang,
    string? SoDienThoai,
    string? NguoiLienHeKhanCap,
    string? SDTLienHeKhanCap,
    string? AnhChanDung,
    string TrangThai,
    DateTime NgayTao);

public record CreateCitizenRequest(
    [property: Required(ErrorMessage = "Vui lòng nhập số CCCD.")]
    [property: RegularExpression(@"^\d{12}$", ErrorMessage = "CCCD phải gồm đúng 12 chữ số.")]
    string CCCD,
    [property: Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [property: MaxLength(150)]
    string HoTen,
    DateTime? NgaySinh,
    string? GioiTinh,
    string? QueQuan,
    string? NoiThuongTru,
    decimal? ChieuCao,
    string? NhomMau,
    string? DacDiemNhanDang,
    string? SoDienThoai,
    string? NguoiLienHeKhanCap,
    string? SDTLienHeKhanCap,
    string? AnhChanDung);

public record CitizenMatchResultDto(
    long MaCongDan,
    string CCCD,
    string HoTen,
    string? GioiTinh,
    int? Tuoi,
    decimal? ChieuCao,
    string? NoiThuongTru,
    string? DacDiemNhanDang,
    string? AnhChanDung,
    string? NguoiLienHeKhanCap,
    string? SDTLienHeKhanCap,
    decimal DiemPhuHop,
    string MucDoPhuHop,
    string LyDoKhop);

public record UpdateCitizenRequest(
    [property: Required(ErrorMessage = "Vui lòng nhập số CCCD.")]
    [property: RegularExpression(@"^\d{12}$", ErrorMessage = "CCCD phải gồm đúng 12 chữ số.")]
    string CCCD,
    [property: Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [property: MaxLength(150)]
    string HoTen,
    DateTime? NgaySinh,
    string? GioiTinh,
    string? QueQuan,
    string? NoiThuongTru,
    decimal? ChieuCao,
    string? NhomMau,
    string? DacDiemNhanDang,
    string? SoDienThoai,
    string? NguoiLienHeKhanCap,
    string? SDTLienHeKhanCap,
    string? AnhChanDung,
    string? TrangThai);

public record UpdateCitizenStatusRequest(
    [property: Required(ErrorMessage = "Vui lòng chọn trạng thái.")]
    string TrangThai);

