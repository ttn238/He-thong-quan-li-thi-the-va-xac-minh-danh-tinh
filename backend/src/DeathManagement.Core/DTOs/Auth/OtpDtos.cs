namespace DeathManagement.API.DTOs.Auth;

public sealed record OtpRequestDto(string? Cccd = null, string? TenDangNhap = null, string? Purpose = null);

public sealed record OtpRequestResultDto(
    string MaskedPhone,
    int ExpiresInSeconds,
    string Message,
    string? DevOtp = null);

public sealed record OtpVerifyDto(string? Cccd = null, string? TenDangNhap = null, string Otp = "", string? Purpose = null);

public sealed record OtpVerifyResultDto(
    string Purpose,
    string? TempToken,
    string? Token,
    LoginResponse? User);

public sealed record SetPasswordDto(string TempToken, string MatKhauMoi);
