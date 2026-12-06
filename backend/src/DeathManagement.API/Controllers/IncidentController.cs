using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Image;
using DeathManagement.API.DTOs.TinBao;
using DeathManagement.API.Helpers;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Controllers;

/// <summary>
/// API tiếp nhận & gửi tin báo sự việc/hiện trường (Task 10.3).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/incidents")]
[Route("api/incidents")]
public class IncidentController : ControllerBase
{
    private readonly ApplicationDbContext? _db;
    private readonly Func<GuiTinBaoRequest, Task<int>>? _submitHandler;

    [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
    public IncidentController(ApplicationDbContext? db = null)
    {
        _db = db;
    }

    public IncidentController(Func<GuiTinBaoRequest, Task<int>> submitHandler)
    {
        _submitHandler = submitHandler;
    }

    /// <summary>
    /// Lấy danh sách loại tin báo đang hoạt động (bảng LoaiTinBao).
    /// GET /api/v1/incidents/types
    /// </summary>
    [HttpGet("types")]
    public async Task<ActionResult<List<LoaiTinBaoDto>>> GetIncidentTypes()
    {
        try
        {
            AccessControl.RequireAny((ResourceIncident, ActionCreate), (ResourceIncident, ActionView));

            if (_db != null)
            {
                var list = await _db.Database.SqlQuery<LoaiTinBaoDto>(
                    $"SELECT MaLoaiTinBao, TenLoaiTinBao FROM dbo.LoaiTinBao WHERE TrangThai = 1 ORDER BY MaLoaiTinBao")
                    .ToListAsync();
                return Ok(list);
            }

            await using var db = Program.NewDb();
            var items = await db.Database.SqlQuery<LoaiTinBaoDto>(
                $"SELECT MaLoaiTinBao, TenLoaiTinBao FROM dbo.LoaiTinBao WHERE TrangThai = 1 ORDER BY MaLoaiTinBao")
                .ToListAsync();
            return Ok(items);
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
    /// Gửi tin báo sự việc/hiện trường dạng JSON (Task 10.3).
    /// POST /api/v1/incidents
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<GuiTinBaoResultDto>> Submit([FromBody] GuiTinBaoRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "Dữ liệu tin báo không hợp lệ." });

        try
        {
            AccessControl.Require(ResourceIncident, ActionCreate);

            var errors = request.Validate();
            if (errors.Count > 0)
                return BadRequest(new { message = errors[0], errors });

            var normalized = NormalizeRequest(request);
            var maTinBao = await CreateTinBaoInternalAsync(normalized);
            var maTin = GuiTinBaoRequest.FormatMaTin(maTinBao);

            return StatusCode(201, new GuiTinBaoResultDto
            {
                MaTinBao = maTinBao,
                MaTin = maTin,
                TieuDe = normalized.TieuDe,
                DiaDiem = normalized.DiaDiem,
                ThoiGianXayRa = normalized.ThoiGianXayRa,
                MucDoUuTien = normalized.MucDoUuTien,
                SoAnhDaTaiLen = 0,
                ThongBao = $"Gửi tin báo thành công! Mã tra cứu tin báo của bạn là {maTin}."
            });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (UnauthenticatedException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Gửi tin báo kèm nhiều tệp hình ảnh/tài liệu đính kèm (multipart/form-data - Task 10.3).
    /// POST /api/v1/incidents/with-images
    /// </summary>
    [HttpPost("with-images")]
    [RequestSizeLimit(50 * 1024 * 1024)]
    public async Task<ActionResult<GuiTinBaoResultDto>> SubmitWithImages(
        [FromForm] GuiTinBaoRequest request,
        [FromForm] List<IFormFile>? files)
    {
        if (request == null)
            return BadRequest(new { message = "Dữ liệu tin báo không hợp lệ." });

        try
        {
            AccessControl.Require(ResourceIncident, ActionCreate);

            var errors = request.Validate();
            if (errors.Count > 0)
                return BadRequest(new { message = errors[0], errors });

            var normalized = NormalizeRequest(request);
            var maTinBao = await CreateTinBaoInternalAsync(normalized);
            var maTin = GuiTinBaoRequest.FormatMaTin(maTinBao);

            int uploadedCount = 0;
            if (files is { Count: > 0 } && _submitHandler == null)
            {
                var dbToUse = _db ?? Program.NewDb();
                var disposeDb = _db == null;
                try
                {
                    var imgSvc = new ImageService(dbToUse);
                    var tempDir = Path.Combine(Path.GetTempPath(), "qltt_incident_uploads");
                    Directory.CreateDirectory(tempDir);

                    foreach (var file in files.Take(ImageHelper.MaxAnhMoiTinBao))
                    {
                        if (file.Length <= 0 || !FileHelper.IsValidImageExtension(file.FileName))
                            continue;

                        var tempPath = Path.Combine(tempDir, $"{Guid.NewGuid():N}_{Path.GetFileName(file.FileName)}");
                        try
                        {
                            await using (var fs = System.IO.File.Create(tempPath))
                                await file.CopyToAsync(fs);

                            await imgSvc.TaiLenHinhAnhAsync(new UploadImageRequest
                            {
                                FilePath = tempPath,
                                LoaiHinhAnh = ImageHelper.TypeIncidentItem,
                                MaTinBao = maTinBao
                            });
                            uploadedCount++;
                        }
                        finally
                        {
                            if (System.IO.File.Exists(tempPath))
                                try { System.IO.File.Delete(tempPath); } catch { }
                        }
                    }
                }
                finally
                {
                    if (disposeDb) await dbToUse.DisposeAsync();
                }
            }

            return StatusCode(201, new GuiTinBaoResultDto
            {
                MaTinBao = maTinBao,
                MaTin = maTin,
                TieuDe = normalized.TieuDe,
                DiaDiem = normalized.DiaDiem,
                ThoiGianXayRa = normalized.ThoiGianXayRa,
                MucDoUuTien = normalized.MucDoUuTien,
                SoAnhDaTaiLen = uploadedCount,
                ThongBao = uploadedCount > 0
                    ? $"Gửi tin báo thành công! Mã tra cứu: {maTin} (đã đính kèm {uploadedCount} hình ảnh)."
                    : $"Gửi tin báo thành công! Mã tra cứu tin báo của bạn là {maTin}."
            });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (UnauthenticatedException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private static GuiTinBaoRequest NormalizeRequest(GuiTinBaoRequest req) => new()
    {
        MaLoaiTinBao = req.MaLoaiTinBao,
        TieuDe = req.TieuDe.Trim(),
        NoiDung = req.NoiDung.Trim(),
        ThoiGianXayRa = req.ThoiGianXayRa,
        DiaDiem = req.BuildFullAddress(),
        HoTenNguoiBao = req.AnDanh || string.IsNullOrWhiteSpace(req.HoTenNguoiBao) ? null : req.HoTenNguoiBao.Trim(),
        SoDienThoaiNguoiBao = req.AnDanh || string.IsNullOrWhiteSpace(req.SoDienThoaiNguoiBao) ? null : req.SoDienThoaiNguoiBao.Trim(),
        MucDoUuTien = req.MucDoUuTien.Trim(),
        AnDanh = req.AnDanh
    };

    private async Task<int> CreateTinBaoInternalAsync(GuiTinBaoRequest normalized)
    {
        if (_submitHandler != null)
            return await _submitHandler(normalized);

        if (_db != null)
            return await new TinBaoService(_db).GuiTinBaoAsync(normalized);

        await using var db = Program.NewDb();
        return await new TinBaoService(db).GuiTinBaoAsync(normalized);
    }
}
