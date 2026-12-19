using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    [RequirePermission(ResourceVerification, ActionView)]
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
    [RequirePermission(ResourceVerification, ActionView)]
    public Task<ActionResult<VerificationHistoryDto>> GetHistoryByBody(long maHoSoThiThe)
        => GetHistory(maHoSoThiThe: maHoSoThiThe, maHoSoMatTich: null);

    /// <summary>
    /// Tra cứu lịch sử xác minh theo mã hồ sơ người mất tích (Task 9.10).
    /// GET /api/v1/verifications/missing-person/{maHoSoMatTich}/history
    /// </summary>
    [HttpGet("missing-person/{maHoSoMatTich:long}/history")]
    [RequirePermission(ResourceVerification, ActionView)]
    public Task<ActionResult<VerificationHistoryDto>> GetHistoryByMissingPerson(long maHoSoMatTich)
        => GetHistory(maHoSoThiThe: null, maHoSoMatTich: maHoSoMatTich);

    /// <summary>
    /// Lấy chi tiết một phiên xác minh theo mã (Task 9.9).
    /// GET /api/v1/verifications/{id}
    /// </summary>
    [HttpGet("{id:long}")]
    [RequirePermission(ResourceVerification, ActionView)]
    public async Task<ActionResult<VerificationDto>> GetById(long id)
    {
        try
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null)
                return NotFound(new { message = $"Không tìm thấy phiên xác minh #{id}." });

            return Ok(item);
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
    /// Bước 1: Tạo phiên xác minh từ một cặp đối sánh qua sp_TaoXacMinh (Task 9.9).
    /// POST /api/v1/verifications
    /// </summary>
    [HttpPost]
    [RequirePermission(ResourceVerification, ActionCreate)]
    public async Task<ActionResult<VerificationDto>> Create([FromBody] CreateVerificationRequest request)
    {
        try
        {
            var created = await _service.CreateVerificationAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.MaXacMinh }, created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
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
    /// Bước 2: Cán bộ thực hiện ra kết luận Khop hoặc KhongKhop qua sp_KetLuanXacMinh (Task 9.9).
    /// POST /api/v1/verifications/{id}/conclude
    /// </summary>
    [HttpPost("{id:long}/conclude")]
    [RequirePermission(ResourceVerification, ActionConfirm)]
    public async Task<ActionResult<VerificationDto>> Conclude(long id, [FromBody] ConcludeVerificationRequest request)
    {
        try
        {
            var updated = await _service.ConcludeVerificationAsync(id, request);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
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
    /// Bước 3: Cấp chỉ huy có thẩm quyền duyệt hoặc từ chối kết luận qua sp_DuyetKetLuan (Task 9.9).
    /// POST /api/v1/verifications/{id}/approve
    /// </summary>
    [HttpPost("{id:long}/approve")]
    [RequirePermission(ResourceVerification, ActionApprove)]
    public async Task<ActionResult<VerificationDto>> Approve(long id, [FromBody] ApproveVerificationRequest request)
    {
        try
        {
            var updated = await _service.ApproveVerificationAsync(id, request);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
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
}
