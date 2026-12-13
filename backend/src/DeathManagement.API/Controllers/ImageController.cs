using DeathManagement.API.DTOs.Image;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DeathManagement.API.Controllers;

/// <summary>
/// API tập trung quản lý tải lên, xem và xóa hình ảnh (hỗ trợ nhiều máy WinForms client + Web).
/// </summary>
[ApiController]
[Route("api/v1/images")]
[Authorize]
public class ImageController(IImageService imageService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ImageDto>>> GetList([FromQuery] ImageFilterRequest filter)
    {
        var canSensitive = AccessControl.CanPolicy(AuthorizationPolicies.RequireSensitiveDataViewer);
        var list = await imageService.LayDanhSachHinhAnhAsync(filter, canSensitive);
        return Ok(list);
    }

    [HttpPost("upload")]
    [RequestSizeLimit(10 * 1024 * 1024 + 65536)]
    public async Task<ActionResult<ImageDto>> Upload(
        [FromForm] IFormFile file,
        [FromForm] string? loaiHinhAnh,
        [FromForm] string? moTa,
        [FromForm] bool laNhayCam = false,
        [FromForm] long? maHoSoThiThe = null,
        [FromForm] long? maHoSoMatTich = null,
        [FromForm] int? maTinBao = null,
        [FromForm] long? maXacMinh = null)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "Vui lòng chọn tệp ảnh hợp lệ." });

        var req = new UploadImageRequest
        {
            LoaiHinhAnh = string.IsNullOrWhiteSpace(loaiHinhAnh) ? "ThiThe_KhamNghiem" : loaiHinhAnh,
            MoTa = moTa,
            LaNhayCam = laNhayCam,
            MaHoSoThiThe = maHoSoThiThe,
            MaHoSoMatTich = maHoSoMatTich,
            MaTinBao = maTinBao,
            MaXacMinh = maXacMinh
        };

        await using var stream = file.OpenReadStream();
        var created = await imageService.TaiLenHinhAnhTuStreamAsync(stream, file.FileName, req);
        return Ok(created);
    }

    [HttpGet("{id:long}/content")]
    public async Task<IActionResult> GetContent(long id)
    {
        var canSensitive = AccessControl.CanPolicy(AuthorizationPolicies.RequireSensitiveDataViewer);
        var bytes = await imageService.DocDuLieuHinhAnhAsync(id, canSensitive);
        if (bytes == null)
            return NotFound(new { message = $"Không tìm thấy ảnh #{id} hoặc bạn không có quyền xem." });

        return File(bytes, "application/octet-stream");
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var ok = await imageService.XoaHinhAnhAsync(id, AccessControl.UserId ?? 0);
        if (!ok)
            return NotFound(new { message = $"Không tìm thấy ảnh #{id}." });

        return Ok(new { message = $"Đã xóa ảnh #{id}." });
    }
}

