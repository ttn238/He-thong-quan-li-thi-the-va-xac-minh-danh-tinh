using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/verifications")]
[Route("api/verifications")]
public class VerificationController : ControllerBase
{
    private readonly IVerificationService _service;

    public VerificationController(IVerificationService? service = null)
    {
        _service = service ?? new VerificationService();
    }

    /// <summary>
    /// Tra cứu lịch sử xác minh tổng hợp (Task 9.10).
    /// GET /api/v1/verifications/history?maHoSoThiThe={id}&amp;maHoSoMatTich={id}
    /// </summary>
    [HttpGet("history")]
    public async Task<ActionResult<VerificationHistoryDto>> GetHistory(
        [FromQuery] long? maHoSoThiThe = null,
        [FromQuery] long? maHoSoMatTich = null)
    {
        try
        {
            var result = await _service.GetVerificationHistoryAsync(maHoSoThiThe, maHoSoMatTich);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (UnauthenticatedException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Tra cứu lịch sử xác minh theo mã hồ sơ thi thể (Task 9.10).
    /// GET /api/v1/verifications/body/{maHoSoThiThe}/history
    /// </summary>
    [HttpGet("body/{maHoSoThiThe:long}/history")]
    public Task<ActionResult<VerificationHistoryDto>> GetHistoryByBody(long maHoSoThiThe)
        => GetHistory(maHoSoThiThe: maHoSoThiThe, maHoSoMatTich: null);

    /// <summary>
    /// Tra cứu lịch sử xác minh theo mã hồ sơ người mất tích (Task 9.10).
    /// GET /api/v1/verifications/missing-person/{maHoSoMatTich}/history
    /// </summary>
    [HttpGet("missing-person/{maHoSoMatTich:long}/history")]
    public Task<ActionResult<VerificationHistoryDto>> GetHistoryByMissingPerson(long maHoSoMatTich)
        => GetHistory(maHoSoThiThe: null, maHoSoMatTich: maHoSoMatTich);

    /// <summary>
    /// Cán bộ thẩm tra ra kết luận Khớp / Không khớp cho phiên xác minh (sp_KetLuanXacMinh - Task 9.8).
    /// POST /api/v1/verifications/{maXacMinh}/conclude
    /// </summary>
    [HttpPost("{maXacMinh:long}/conclude")]
    public async Task<IActionResult> Conclude(long maXacMinh, [FromBody] ConcludeVerificationRequest request)
    {
        AccessControl.Require(ResourceVerification, ActionConfirm);
        if (maXacMinh <= 0)
            return BadRequest(new { message = "Mã phiên xác minh không hợp lệ." });
        if (request.KetLuan is not ("Khop" or "KhongKhop"))
            return BadRequest(new { message = "Kết luận phải là 'Khop' hoặc 'KhongKhop'." });
        if (request.MucDoChacChan is < 0 or > 100)
            return BadRequest(new { message = "Mức độ chắc chắn phải nằm trong khoảng 0 - 100%." });

        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceVerification, ActionConfirm);

        await using var db = Program.NewDb();
        try
        {
            if (!string.IsNullOrWhiteSpace(request.PhuongPhap))
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE dbo.XacMinh
                       SET PhuongPhap = {request.PhuongPhap.Trim()}
                     WHERE MaXacMinh = {maXacMinh};
                    """);
            }

            await db.Database.ExecuteSqlInterpolatedAsync($"""
                EXEC dbo.sp_KetLuanXacMinh
                    @MaXacMinh = {maXacMinh},
                    @MaTaiKhoan = {userId},
                    @KetLuan = {request.KetLuan},
                    @NhanXet = {request.NhanXet?.Trim()},
                    @MucDoChacChan = {request.MucDoChacChan},
                    @BangChung = {request.BangChung?.Trim()};
                """);

            return Ok(new { message = "Đã ghi nhận kết luận xác minh và chuyển trình phê duyệt." });
        }
        catch (SqlException ex)
        {
            return ex.Number switch
            {
                50403 => StatusCode(403, new { message = ex.Message }),
                50404 => NotFound(new { message = ex.Message }),
                _ => BadRequest(new { message = ex.Message })
            };
        }
    }

    /// <summary>
    /// Cấp chỉ huy phê duyệt hoặc từ chối kết luận xác minh (sp_DuyetKetLuan - Task 9.8).
    /// POST /api/v1/verifications/{maXacMinh}/approve
    /// </summary>
    [HttpPost("{maXacMinh:long}/approve")]
    public async Task<IActionResult> Approve(long maXacMinh, [FromBody] ApproveVerificationRequest request)
    {
        AccessControl.Require(ResourceVerification, ActionApprove);
        if (maXacMinh <= 0)
            return BadRequest(new { message = "Mã phiên xác minh không hợp lệ." });
        if (request.QuyetDinh is not ("Duyet" or "TuChoi"))
            return BadRequest(new { message = "Quyết định phê duyệt phải là 'Duyet' hoặc 'TuChoi'." });

        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceVerification, ActionApprove);

        await using var db = Program.NewDb();
        try
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                EXEC dbo.sp_DuyetKetLuan
                    @MaXacMinh = {maXacMinh},
                    @MaNguoiDuyet = {userId},
                    @QuyetDinh = {request.QuyetDinh},
                    @YKien = {request.YKien?.Trim()};
                """);

            return Ok(new { message = request.QuyetDinh == "Duyet" ? "Đã phê duyệt kết luận xác minh." : "Đã từ chối kết luận xác minh." });
        }
        catch (SqlException ex)
        {
            return ex.Number switch
            {
                50403 => StatusCode(403, new { message = ex.Message }),
                50404 => NotFound(new { message = ex.Message }),
                _ => BadRequest(new { message = ex.Message })
            };
        }
    }
}

public sealed class ConcludeVerificationRequest
{
    public string KetLuan { get; set; } = string.Empty;
    public string? PhuongPhap { get; set; }
    public decimal? MucDoChacChan { get; set; }
    public string? NhanXet { get; set; }
    public string? BangChung { get; set; }
}

public sealed class ApproveVerificationRequest
{
    public string QuyetDinh { get; set; } = string.Empty;
    public string? YKien { get; set; }
}
