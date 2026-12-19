using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeathManagement.API.Controllers;

/// <summary>
/// API truy vết Lịch sử Case (Case Timeline) cho hồ sơ vụ việc (Task 11.2 / QLTT-112).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/case-history")]
[Route("api/case-history")]
public class CaseHistoryController : ControllerBase
{
    private readonly IAuditLogService _service;

    public CaseHistoryController(IAuditLogService? service = null)
    {
        _service = service ?? new AuditLogService();
    }

    /// <summary>
    /// Lấy dòng thời gian xử lý vụ việc từ lúc tiếp nhận tin báo / phát hiện đến lúc bàn giao.
    /// GET /api/v1/case-history/timeline?maHoSoThiThe=...&amp;maTinBao=...
    /// </summary>
    [HttpGet("timeline")]
    [RequireAnyPermission("BODY:VIEW", "INCIDENT:VIEW", "AUDIT:VIEW")]
    public async Task<ActionResult<CaseTimelineResponseDto>> GetTimeline(
        [FromQuery] long? maHoSoThiThe = null,
        [FromQuery] long? maTinBao = null)
    {
        try
        {
            var result = await _service.GetCaseHistoryTimelineAsync(maHoSoThiThe, maTinBao);
            return Ok(result);
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
