using DeathManagement.API.DTOs.Image;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Helpers;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/missing-persons")]
[Route("api/missing-persons")]
public class MissingPersonController : ControllerBase
{
    private readonly IMissingPersonService _service;
    private readonly IImageService? _images;

    public MissingPersonController(IMissingPersonService? service = null, IImageService? images = null)
    {
        _service = service ?? new MissingPersonService();
        _images = images;
    }

    /// <summary>
    /// Lấy danh sách hồ sơ người mất tích có phân trang và bộ lọc động nhiều tiêu chí (Task 8.8)
    /// GET /api/v1/missing-persons
    /// </summary>
    [HttpGet]
    [RequirePermission(ResourceMissingPerson, ActionView)]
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
    [RequirePermission(ResourceMissingPerson, ActionView)]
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
    [RequirePermission(ResourceMissingPerson, ActionView)]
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
    [RequirePermission(ResourceMissingPerson, ActionCreate)]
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
    [RequirePermission(ResourceMissingPerson, ActionUpdate)]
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
    [RequirePermission(ResourceMissingPerson, ActionUpdate)]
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
    [RequirePermission(ResourceMissingPerson, ActionUpdate)]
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

    /// <summary>
    /// Tải ảnh lên cho hồ sơ người mất tích (Task 8.5).
    /// POST /api/v1/missing-persons/{id}/images
    /// </summary>
    [HttpPost("{id:long}/images")]
    [RequirePermission(ResourceMissingPerson, ActionView)]
    [RequirePermission(ResourceFile, ActionCreate)]
    [RequestSizeLimit(FileHelper.MaxFileSizeInBytes * 2)]
    public async Task<IActionResult> UploadImage(
        long id,
        [FromForm] IFormFile? file,
        [FromForm] string? loaiHinhAnh,
        [FromForm] string? moTa)
    {
        if (_images is null)
            throw new InvalidOperationException("Dịch vụ hình ảnh chưa được cấu hình.");

        if (id <= 0)
            return BadRequest(new { message = "Mã hồ sơ người mất tích không hợp lệ." });

        if (file is null || file.Length == 0)
            return BadRequest(new { message = "Vui lòng chọn tệp ảnh." });

        if (file.Length > FileHelper.MaxFileSizeInBytes)
            return StatusCode(StatusCodes.Status413PayloadTooLarge,
                new { message = $"Ảnh phải lớn hơn 0 và không quá {FileHelper.MaxFileSizeInBytes / (1024 * 1024)} MB." });

        if (moTa is not null && moTa.Length > 500)
            return BadRequest(new { message = "Mô tả ảnh tối đa 500 ký tự." });

        try
        {
            var hoSo = await _service.GetByIdAsync(id);
            if (hoSo is null)
                return NotFound(new { message = $"Không tìm thấy hồ sơ người mất tích #{id}." });

            var normalizedType = string.IsNullOrWhiteSpace(loaiHinhAnh)
                ? ImageHelper.TypeMissingPortrait
                : loaiHinhAnh.Trim();

            if (!string.Equals(normalizedType, ImageHelper.TypeMissingPortrait, StringComparison.Ordinal) &&
                !string.Equals(normalizedType, ImageHelper.TypeMissingFeatures, StringComparison.Ordinal))
            {
                return BadRequest(new
                {
                    message = $"Loại hình ảnh không hợp lệ. Chỉ chấp nhận '{ImageHelper.TypeMissingPortrait}' hoặc '{ImageHelper.TypeMissingFeatures}'."
                });
            }

            var req = new UploadImageRequest
            {
                MaHoSoMatTich = id,
                LoaiHinhAnh = normalizedType,
                MoTa = string.IsNullOrWhiteSpace(moTa) ? null : moTa.Trim(),
                MaTaiKhoanTaiLen = AccessControl.UserId ?? 0
            };

            await using var stream = file.OpenReadStream();
            var created = await _images.TaiLenHinhAnhTuStreamAsync(stream, file.FileName, req);
            return CreatedAtAction(nameof(GetImage), new { id, imageId = created.MaHinhAnh }, created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenException ex)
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
    /// Đọc dữ liệu tệp ảnh của hồ sơ người mất tích (Task 8.5).
    /// GET /api/v1/missing-persons/{id}/images/{imageId}
    /// </summary>
    [HttpGet("{id:long}/images/{imageId:long}")]
    [RequirePermission(ResourceFile, ActionView)]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> GetImage(long id, long imageId)
    {
        if (_images is null)
            throw new InvalidOperationException("Dịch vụ hình ảnh chưa được cấu hình.");

        if (id <= 0 || imageId <= 0)
            return BadRequest(new { message = "Mã hồ sơ hoặc mã hình ảnh không hợp lệ." });

        try
        {
            var hoSo = await _service.GetByIdAsync(id);
            if (hoSo is null)
                return NotFound(new { message = $"Không tìm thấy hồ sơ người mất tích #{id}." });

            var imgMeta = hoSo.HinhAnh.FirstOrDefault(x => x.MaHinhAnh == imageId);
            if (imgMeta is null)
                return NotFound(new { message = $"Không tìm thấy ảnh #{imageId} thuộc hồ sơ #{id}." });

            var bytes = await _images.DocDuLieuHinhAnhAsync(imageId, hoSo.CoQuyenXemHinhAnh);
            if (bytes is null)
                return NotFound(new { message = "Không tìm thấy tệp ảnh hoặc bạn không có quyền xem ảnh này." });

            var contentType = imgMeta.TenGoc.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                ? "image/png"
                : imgMeta.TenGoc.EndsWith(".webp", StringComparison.OrdinalIgnoreCase)
                    ? "image/webp"
                    : "image/jpeg";

            return File(bytes, contentType);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Xóa mềm một hình ảnh khỏi hồ sơ người mất tích (Task 8.5).
    /// DELETE /api/v1/missing-persons/{id}/images/{imageId}
    /// </summary>
    [HttpDelete("{id:long}/images/{imageId:long}")]
    [RequirePermission(ResourceMissingPerson, ActionUpdate)]
    public async Task<IActionResult> DeleteImage(long id, long imageId)
    {
        if (_images is null)
            throw new InvalidOperationException("Dịch vụ hình ảnh chưa được cấu hình.");

        if (id <= 0 || imageId <= 0)
            return BadRequest(new { message = "Mã hồ sơ hoặc mã hình ảnh không hợp lệ." });

        try
        {
            var hoSo = await _service.GetByIdAsync(id);
            if (hoSo is null)
                return NotFound(new { message = $"Không tìm thấy hồ sơ người mất tích #{id}." });

            if (!hoSo.HinhAnh.Any(x => x.MaHinhAnh == imageId))
                return NotFound(new { message = $"Không tìm thấy ảnh #{imageId} thuộc hồ sơ #{id}." });

            var deleted = await _images.XoaHinhAnhAsync(imageId, AccessControl.UserId ?? 0);
            if (!deleted)
                return NotFound(new { message = $"Không thể xóa ảnh #{imageId}." });

            return Ok(new { message = $"Đã xóa ảnh #{imageId} khỏi hồ sơ #{id}." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }
}
