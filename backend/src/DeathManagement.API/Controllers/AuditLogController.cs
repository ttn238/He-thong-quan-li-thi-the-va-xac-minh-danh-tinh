using DeathManagement.API.Common;
using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeathManagement.API.Controllers;

/// <summary>
/// API tra cứu Nhật ký hệ thống (NhatKyHeThong) và Lịch sử đăng nhập (LichSuDangNhap) cho Quản trị viên (Task 11.1 / QLTT-111).
/// </summary>
[ApiController]
[Authorize(Roles = RoleConstants.AdminRolesCsv)]
[Route("api/v1/audit-logs")]
[Route("api/audit-logs")]
public class AuditLogController : ControllerBase
{
    private readonly IAuditLogService _service;

    public AuditLogController(IAuditLogService? service = null)
    {
        _service = service ?? new AuditLogService();
    }

    /// <summary>
    /// Tra cứu nhật ký thao tác hệ thống có phân trang và lọc theo người thực hiện, loại hành động, đối tượng, khoảng thời gian.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<AuditLogDto>>> GetAuditLogs([FromQuery] AuditLogFilterRequest filter)
    {
        try
        {
            var result = await _service.GetAuditLogsAsync(filter);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Tra cứu lịch sử đăng nhập thành công / thất bại của các tài khoản.
    /// </summary>
    [HttpGet("login-history")]
    public async Task<ActionResult<PagedResult<LoginHistoryDto>>> GetLoginHistory([FromQuery] LoginHistoryFilterRequest filter)
    {
        try
        {
            var result = await _service.GetLoginHistoryAsync(filter);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lấy danh sách người thực hiện và loại hành động phục vụ bộ lọc giao diện Admin.
    /// </summary>
    [HttpGet("filters")]
    public async Task<ActionResult<AuditLogFilterOptionsDto>> GetFilterOptions()
    {
        var options = await _service.GetFilterOptionsAsync();
        return Ok(options);
    }
}
