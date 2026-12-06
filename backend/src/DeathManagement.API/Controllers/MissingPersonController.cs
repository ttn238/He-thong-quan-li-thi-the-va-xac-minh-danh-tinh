using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace DeathManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/missing-persons")]
[Route("api/missing-persons")]
public class MissingPersonController : ControllerBase
{
    private readonly IMissingPersonService _service;

    public MissingPersonController(IMissingPersonService? service = null)
    {
        _service = service ?? new MissingPersonService();
    }

    /// <summary>
    /// Lấy danh sách hồ sơ người mất tích có phân trang và bộ lọc động nhiều tiêu chí (Task 8.8)
    /// GET /api/v1/missing-persons
    /// </summary>
    [HttpGet]
    public async Task<ActionResult> GetPaged([FromQuery] MissingPersonFilterRequest request)
    {
        try
        {
            var (items, total) = await _service.FilterAsync(request);
            var pageSize = request.PageSize > 0 ? request.PageSize : 20;
            return Ok(new
            {
                items,
                totalCount = total,
                pageIndex = request.Page > 0 ? request.Page : 1,
                pageSize,
                totalPages = (int)Math.Ceiling((double)total / pageSize)
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lọc hồ sơ người mất tích bằng JSON body (Task 8.8)
    /// POST /api/v1/missing-persons/filter
    /// </summary>
    [HttpPost("filter")]
    public async Task<ActionResult> Filter([FromBody] MissingPersonFilterRequest request)
    {
        try
        {
            var (items, total) = await _service.FilterAsync(request);
            var pageSize = request.PageSize > 0 ? request.PageSize : 20;
            return Ok(new
            {
                items,
                totalCount = total,
                pageIndex = request.Page > 0 ? request.Page : 1,
                pageSize,
                totalPages = (int)Math.Ceiling((double)total / pageSize)
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lấy chi tiết một hồ sơ người mất tích theo mã định danh
    /// GET /api/v1/missing-persons/{id}
    /// </summary>
    [HttpGet("{id:long}")]
    public async Task<ActionResult<MissingPersonDetailDto>> GetById(long id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Mã hồ sơ người mất tích không hợp lệ." });
        try
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound(new { message = $"Không tìm thấy hồ sơ người mất tích #{id}." });

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (DeathManagement.API.Security.ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Khai báo tạo mới hồ sơ người mất tích
    /// POST /api/v1/missing-persons
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<MissingPersonDto>> Create([FromBody] CreateMissingPersonRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.MaHoSoMatTich }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Cập nhật thông tin hồ sơ người mất tích và danh sách người thân (Task 8.2)
    /// PUT /api/v1/missing-persons/{id}
    /// </summary>
    [HttpPut("{id:long}")]
    public async Task<ActionResult<MissingPersonDto>> Update(long id, [FromBody] UpdateMissingPersonRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var updated = await _service.UpdateAsync(id, request);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (DeathManagement.API.Security.ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Danh mục giá trị chuẩn hóa cho đặc điểm nhận dạng người mất tích (Task 8.6)
    /// GET /api/v1/missing-persons/characteristics/catalog
    /// </summary>
    [HttpGet("characteristics/catalog")]
    [AllowAnonymous]
    public ActionResult<MissingPersonCharacteristicsCatalogDto> GetCharacteristicsCatalog()
    {
        return Ok(new MissingPersonCharacteristicsCatalogDto());
    }

    /// <summary>
    /// Cập nhật chuẩn hóa đặc điểm nhận dạng &amp; chiều cao của hồ sơ người mất tích (Task 8.6)
    /// PUT /api/v1/missing-persons/{id}/characteristics
    /// </summary>
    [HttpPut("{id:long}/characteristics")]
    public async Task<ActionResult<MissingPersonDto>> UpdateCharacteristics(long id, [FromBody] UpdateMissingPersonCharacteristicsRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var updated = await _service.UpdateCharacteristicsAsync(id, request);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (DeathManagement.API.Security.ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Chuyển đổi trạng thái hồ sơ người mất tích (Task 8.2)
    /// PATCH /api/v1/missing-persons/{id}/status
    /// </summary>
    [HttpPatch("{id:long}/status")]
    public async Task<ActionResult<MissingPersonDto>> ChangeStatus(long id, [FromBody] ChangeMissingPersonStatusRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var updated = await _service.ChangeStatusAsync(id, request.TrangThaiMoi, request.LyDo);
            return Ok(new
            {
                message = $"Chuyển trạng thái hồ sơ #{id} sang '{request.TrangThaiMoi}' thành công.",
                data = updated
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (DeathManagement.API.Security.ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
