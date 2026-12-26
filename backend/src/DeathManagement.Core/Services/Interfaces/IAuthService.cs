using DeathManagement.API.DTOs.Auth;

namespace DeathManagement.API.Services.Interfaces;

public enum KetQuaDangNhap
{
    ThanhCong,
    SaiThongTin,
    TaiKhoanKhoa,
    TamKhoa
}

public interface IAuthService
{
    Task<(KetQuaDangNhap Ket, LoginResponse? TaiKhoan, string? ThongBao)> DangNhapAsync(
        string tenDangNhap,
        string matKhau,
        string? donVi = null);

    Task<(bool Success, string Message, LoginResponse? TaiKhoan)> DangKyCongDanAsync(
        RegisterCitizenRequest req);

    Task<(bool Success, int StatusCode, string Message, OtpRequestResultDto? Data)> RequestOtpAsync(
        OtpRequestDto req);

    Task<(bool Success, int StatusCode, string Message, OtpVerifyResultDto? Data)> VerifyOtpAsync(
        OtpVerifyDto req);

    Task<(bool Success, int StatusCode, string Message, LoginResponse? TaiKhoan)> SetPasswordWithTempTokenAsync(
        SetPasswordDto req);
}