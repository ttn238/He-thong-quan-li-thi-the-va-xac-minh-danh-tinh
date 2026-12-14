namespace DeathManagement.API.DTOs.Auth;

public record LoginRequest(string TenDangNhap, string MatKhau, string? DonVi = null);