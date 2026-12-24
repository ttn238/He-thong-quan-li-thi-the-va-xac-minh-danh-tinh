using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Auth;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController(IAuthService auth, ApplicationDbContext db) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.TenDangNhap) || string.IsNullOrEmpty(req.MatKhau))
            return BadRequest(new { message = "Vui lòng nhập tên đăng nhập và mật khẩu." });

        var (ket, tk, thongBao) = await auth.DangNhapAsync(req.TenDangNhap, req.MatKhau, req.DonVi);
        return ket switch
        {
            KetQuaDangNhap.ThanhCong => Ok(tk),
            KetQuaDangNhap.TaiKhoanKhoa or KetQuaDangNhap.TamKhoa => StatusCode(StatusCodes.Status423Locked,
                new { message = thongBao ?? "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên để được mở khóa." }),
            _ => Unauthorized(new { message = thongBao ?? "Sai tên đăng nhập hoặc mật khẩu." })
        };
    }

    [HttpPost("register-citizen")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterCitizen([FromBody] RegisterCitizenRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var (success, message, tk) = await auth.DangKyCongDanAsync(req);
        if (!success) return BadRequest(new { message });
        return Ok(tk);
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var uid = AccessControl.UserId;
        if (uid == null) return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        var user = await db.Users.FirstOrDefaultAsync(x => x.MaTaiKhoan == uid.Value);
        if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản." });

        if (!PasswordHasher.Verify(req.MatKhauCu, user.MatKhauHash))
            return BadRequest(new { message = "Mật khẩu hiện tại không chính xác." });

        user.MatKhauHash = PasswordHasher.HashPassword(req.MatKhauMoi);
        user.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync();

        try
        {
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC sp_GhiNhatKy N'DoiMatKhau', {user.TenDangNhap}, {user.MaTaiKhoan}");
        }
        catch { }

        return Ok(new { message = "Đổi mật khẩu thành công." });
    }

    [HttpPost("otp/request")]
    [AllowAnonymous]
    public async Task<IActionResult> RequestOtp([FromBody] OtpRequestDto req)
    {
        var (success, status, message, data) = await auth.RequestOtpAsync(req);
        if (!success) return StatusCode(status, new { message });
        return Ok(data);
    }

    [HttpPost("otp/verify")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyOtp([FromBody] OtpVerifyDto req)
    {
        var (success, status, message, data) = await auth.VerifyOtpAsync(req);
        if (!success) return StatusCode(status, new { message });
        return Ok(data);
    }

    [HttpPost("set-password")]
    [AllowAnonymous]
    public async Task<IActionResult> SetPassword([FromBody] SetPasswordDto req)
    {
        var (success, status, message, tk) = await auth.SetPasswordWithTempTokenAsync(req);
        if (!success) return StatusCode(status, new { message });
        return Ok(tk);
    }
}