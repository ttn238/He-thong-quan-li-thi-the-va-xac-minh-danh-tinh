using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
}
