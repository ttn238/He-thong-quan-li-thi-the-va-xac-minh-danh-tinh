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
using System.Text.RegularExpressions;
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
    /// Lấy danh sách tin báo cho cán bộ có lọc theo loại, nguồn tin, mức độ ưu tiên, trạng thái và từ khóa (Task 10.6).
    /// GET /api/v1/incidents
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IncidentPagedResultDto>> GetList([FromQuery] IncidentFilterRequest request)
    {
        try
        {
            var db = _db ?? AppRuntime.NewDb();
            try
            {
                var result = await new TinBaoService(db).LayDanhSachTinBaoAsync(request);
                return Ok(result);
            }
            finally
            {
                if (_db == null) await db.DisposeAsync();
            }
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

    /// <summary>Tra cứu tiến trình tin báo bằng mã tra cứu hoặc số điện thoại người gửi (hỗ trợ công khai).</summary>
    [AllowAnonymous]
    [HttpPost("track")]
    public async Task<IActionResult> Track([FromBody] TrackIncidentRequest request)
    {
        var isAuthenticated = User?.Identity?.IsAuthenticated == true && AccessControl.UserId != null;
        string? scope = null;
        if (isAuthenticated)
        {
            AccessControl.RequireAny((ResourceIncident, ActionView), (ResourceIncident, ActionCreate));
            scope = AccessControl.ScopeOf(ResourceIncident, ActionView)
                ?? AccessControl.ScopeOf(ResourceIncident, ActionCreate);
            if (scope is not ScopeOwn and not ScopeAll)
                return StatusCode(403, new { message = "Phạm vi quyền hiện tại không cho phép tra cứu tiến trình tin báo." });
        }

        var code = request.MaTin?.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(request.SoDienThoai)
            && !Regex.IsMatch(request.SoDienThoai.Trim(), @"^[+\d\s().-]+$"))
            return BadRequest(new { message = "Số điện thoại chỉ được chứa chữ số và ký tự định dạng thông thường." });
        var phone = NormalizePhone(request.SoDienThoai);
        if (string.IsNullOrWhiteSpace(code) == string.IsNullOrWhiteSpace(phone))
            return BadRequest(new { message = "Nhập mã tra cứu hoặc số điện thoại người gửi." });
        if (code != null && !Regex.IsMatch(code, @"^TB\d{6,10}$"))
            return BadRequest(new { message = "Mã tra cứu cần có dạng TB000001." });
        if (phone != null && !Regex.IsMatch(phone, @"^\d{9,12}$"))
            return BadRequest(new { message = "Số điện thoại cần có từ 9 đến 12 chữ số." });

        var accountId = AccessControl.UserId;
        var db = _db ?? AppRuntime.NewDb();
        try
        {
            var rows = isAuthenticated && scope == ScopeOwn
                ? await QueryOwnIncidentsAsync(db, code, phone, accountId ?? 0)
                : await QueryIncidentsAsync(db, code, phone);

            if (rows.Count == 0)
                return NotFound(new { message = "Không tìm thấy tin báo phù hợp với thông tin tra cứu." });

            var results = new List<IncidentTrackingDto>(rows.Count);
            foreach (var row in rows)
            {
                var history = await LoadPublicHistoryAsync(db, row.MaTin, row.NgayTiepNhan, row.NgayCapNhat, row.TrangThai);
                results.Add(new IncidentTrackingDto
                {
                    MaTin = row.MaTin,
                    TieuDe = row.TieuDe,
                    TenLoaiTinBao = row.TenLoaiTinBao,
                    NgayTiepNhan = row.NgayTiepNhan,
                    NgayCapNhat = row.NgayCapNhat,
                    TrangThai = row.TrangThai,
                    NhanTrangThai = GetStatusLabel(row.TrangThai),
                    PhanHoiNguoiBao = row.PhanHoiNguoiBao,
                    LichSu = history
                });
            }

            return Ok(results);
        }
        finally
        {
            if (_db == null) await db.DisposeAsync();
        }
    }

    private static async Task<List<IncidentTrackingRow>> QueryIncidentsAsync(
        ApplicationDbContext db, string? code, string? phone)
    {
        return await db.Database.SqlQuery<IncidentTrackingRow>($"""
            SELECT TOP (20) t.MaTin, t.TieuDe, l.TenLoaiTinBao, t.NgayTiepNhan, t.NgayCapNhat,
                   t.TrangThai, t.PhanHoiNguoiBao
            FROM dbo.TinBao t
            INNER JOIN dbo.LoaiTinBao l ON l.MaLoaiTinBao = t.MaLoaiTinBao
            WHERE ({code} IS NOT NULL AND t.MaTin = {code})
               OR ({phone} IS NOT NULL AND
                   REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(ISNULL(t.SoDienThoaiNguoiBao, ''), ' ', ''), '-', ''), '(', ''), ')', ''), '+', '') = {phone})
            ORDER BY t.NgayTiepNhan DESC
            """).ToListAsync();
    }

    /// <summary>Cán bộ xem chi tiết toàn văn tin báo, ảnh đính kèm và lịch sử xử lý (Task 10.7).</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<IncidentDetailDto>> GetById(int id)
    {
        AccessControl.Require(ResourceIncident, ActionView);
        var scope = AccessControl.ScopeOf(ResourceIncident, ActionView);

        var db = _db ?? AppRuntime.NewDb();
        try
        {
            var row = await db.Database.SqlQuery<IncidentDetailRow>($"""
                SELECT TOP (1)
                    t.MaTinBao,
                    ISNULL(t.MaTin, CONCAT('TB', RIGHT('000000' + CAST(t.MaTinBao AS VARCHAR(10)), 6))) AS MaTin,
                    t.MaLoaiTinBao,
                    l.TenLoaiTinBao,
                    t.TieuDe,
                    t.NoiDung,
                    t.ThoiGianXayRa,
                    t.DiaDiem,
                    t.NguonTin,
                    t.HoTenNguoiBao,
                    t.SoDienThoaiNguoiBao,
                    t.EmailNguoiBao,
                    t.MaTaiKhoanTiepNhan,
                    t.MucDoUuTien,
                    t.TrangThai,
                    t.GhiChuXuLy,
                    t.PhanHoiNguoiBao,
                    t.NgayTiepNhan,
                    t.NgayCapNhat
                FROM dbo.TinBao t
                INNER JOIN dbo.LoaiTinBao l ON l.MaLoaiTinBao = t.MaLoaiTinBao
                WHERE t.MaTinBao = {id}
                """).FirstOrDefaultAsync();

            if (row == null)
                return NotFound(new { message = $"Không tìm thấy tin báo #{id}." });

            if (string.Equals(scope, ScopeOwn, StringComparison.OrdinalIgnoreCase) &&
                row.MaTaiKhoanTiepNhan != AccessControl.UserId)
            {
                return StatusCode(403, new { message = "Bạn không có quyền xem tin báo của người khác." });
            }

            var images = await db.Database.SqlQuery<IncidentImageRow>($"""
                SELECT MaHinhAnh, TenGoc, TenFile, DuongDan, DinhDang, KichThuoc, MoTa, NgayTaiLen
                FROM dbo.HinhAnh
                WHERE MaTinBao = {id}
                ORDER BY NgayTaiLen DESC
                """).ToListAsync();

            var files = await db.Database.SqlQuery<IncidentFileRow>($"""
                SELECT MaTep, TenTep, DuongDan, LoaiTep, KichThuoc, ThoiGianTaiLen
                FROM dbo.TepTinBao
                WHERE MaTinBao = {id}
                ORDER BY ThoiGianTaiLen DESC
                """).ToListAsync();

            var attachments = new List<IncidentAttachmentDto>();
            foreach (var img in images)
            {
                attachments.Add(new IncidentAttachmentDto
                {
                    MaHinhAnh = img.MaHinhAnh,
                    TenFile = string.IsNullOrWhiteSpace(img.TenGoc) ? img.TenFile : img.TenGoc,
                    DuongDan = $"/api/v1/images/{img.MaHinhAnh}/content",
                    LoaiTep = "IMAGE",
                    KichThuoc = img.KichThuoc,
                    MoTa = img.MoTa,
                    ThoiGianTaiLen = img.NgayTaiLen
                });
            }
            foreach (var f in files)
            {
                attachments.Add(new IncidentAttachmentDto
                {
                    MaTep = f.MaTep,
                    TenFile = f.TenTep,
                    DuongDan = f.DuongDan,
                    LoaiTep = f.LoaiTep,
                    KichThuoc = f.KichThuoc,
                    ThoiGianTaiLen = f.ThoiGianTaiLen
                });
            }

            var history = await LoadPublicHistoryAsync(db, row.MaTin, row.NgayTiepNhan, row.NgayCapNhat, row.TrangThai);

            return Ok(new IncidentDetailDto
            {
                MaTinBao = row.MaTinBao,
                MaTin = row.MaTin,
                MaLoaiTinBao = row.MaLoaiTinBao,
                TenLoaiTinBao = row.TenLoaiTinBao,
                TieuDe = row.TieuDe,
                NoiDung = row.NoiDung,
                ThoiGianXayRa = row.ThoiGianXayRa,
                DiaDiem = row.DiaDiem,
                NguonTin = row.NguonTin,
                HoTenNguoiBao = row.HoTenNguoiBao,
                SoDienThoaiNguoiBao = row.SoDienThoaiNguoiBao,
                EmailNguoiBao = row.EmailNguoiBao,
                MaTaiKhoanTiepNhan = row.MaTaiKhoanTiepNhan,
                MucDoUuTien = row.MucDoUuTien,
                TrangThai = row.TrangThai,
                GhiChuXuLy = row.GhiChuXuLy,
                PhanHoiNguoiBao = row.PhanHoiNguoiBao,
                NgayTiepNhan = row.NgayTiepNhan,
                NgayCapNhat = row.NgayCapNhat,
                TepDinhKem = attachments,
                LichSu = history
            });
        }
        finally
        {
            if (_db == null) await db.DisposeAsync();
        }
    }

    /// <summary>Cán bộ cập nhật trạng thái và/hoặc phản hồi công khai cho người gửi.</summary>
    [HttpPost("{id:int}/process")]
    public async Task<IActionResult> Process(int id, [FromBody] ProcessIncidentRequest request)
    {
        AccessControl.Require(ResourceIncident, ActionConfirm);
        var status = string.IsNullOrWhiteSpace(request.TrangThai) ? null : request.TrangThai.Trim();
        var feedback = string.IsNullOrWhiteSpace(request.PhanHoiNguoiBao) ? null : request.PhanHoiNguoiBao.Trim();
        var validStatuses = new[] { "MoiTiepNhan", "DaTiepNhan", "TuChoi", "YeuCauBoSung", "DangXacMinh", "DaXuLy" };
        if (status != null && !validStatuses.Contains(status))
            return BadRequest(new { message = "Trạng thái xử lý không hợp lệ." });
        if (feedback?.Length > 1000)
            return BadRequest(new { message = "Phản hồi không được vượt quá 1000 ký tự." });
        if (status == null && feedback == null)
            return BadRequest(new { message = "Hãy chọn trạng thái hoặc nhập phản hồi cho người báo." });

        var db = _db ?? AppRuntime.NewDb();
        try
        {
            await new TinBaoService(db).XuLyTinBaoAsync(id, status, feedback);
            return NoContent();
        }
        finally
        {
            if (_db == null) await db.DisposeAsync();
        }
    }

    private static async Task<List<IncidentTrackingRow>> QueryOwnIncidentsAsync(
        ApplicationDbContext db, string? code, string? phone, long accountId)
    {
        return await db.Database.SqlQuery<IncidentTrackingRow>($"""
            SELECT TOP (20) t.MaTin, t.TieuDe, l.TenLoaiTinBao, t.NgayTiepNhan, t.NgayCapNhat,
                   t.TrangThai, t.PhanHoiNguoiBao
            FROM dbo.TinBao t
            INNER JOIN dbo.LoaiTinBao l ON l.MaLoaiTinBao = t.MaLoaiTinBao
            WHERE t.MaTaiKhoanTiepNhan = {accountId}
              AND (({code} IS NOT NULL AND t.MaTin = {code})
                OR ({phone} IS NOT NULL AND
                    REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(ISNULL(t.SoDienThoaiNguoiBao, ''), ' ', ''), '-', ''), '(', ''), ')', ''), '+', '') = {phone}))
            ORDER BY t.NgayTiepNhan DESC
            """).ToListAsync();
    }

    private static async Task<List<IncidentTrackingHistoryDto>> LoadPublicHistoryAsync(
        ApplicationDbContext db, string maTin, DateTime ngayTiepNhan, DateTime ngayCapNhat, string currentStatus)
    {
        var rows = await db.Database.SqlQuery<AuditHistoryRow>($"""
            SELECT ThoiGian, HanhDong, DoiTuongTacDong
            FROM dbo.NhatKyHeThong
            WHERE DoiTuongTacDong = {"TinBao#" + maTin}
               OR (HanhDong = N'UPDATE' AND DoiTuongTacDong LIKE {"TinBao#" + maTin + " % -> %"})
            ORDER BY ThoiGian
            """).ToListAsync();

        var events = new List<IncidentTrackingHistoryDto>();
        foreach (var row in rows)
        {
            if (row.HanhDong == "INSERT")
                events.Add(new(row.ThoiGian, "MoiTiepNhan", GetStatusLabel("MoiTiepNhan"), null));
            var arrow = row.DoiTuongTacDong?.LastIndexOf(" -> ", StringComparison.Ordinal) ?? -1;
            if (arrow < 0) continue;
            var prefixLength = ("TinBao#" + maTin).Length;
            var start = row.DoiTuongTacDong!.LastIndexOf(' ', arrow);
            var from = start >= prefixLength ? row.DoiTuongTacDong[(start + 1)..arrow] : null;
            var to = row.DoiTuongTacDong[(arrow + 4)..].Trim();
            if (from != null && IsKnownStatus(to))
                events.Add(new(row.ThoiGian, to, GetStatusLabel(to), GetStatusLabel(from)));
        }

        if (events.Count == 0)
            events.Add(new(ngayTiepNhan, "MoiTiepNhan", GetStatusLabel("MoiTiepNhan"), null));
        if (!string.Equals(events[^1].TrangThai, currentStatus, StringComparison.Ordinal))
            events.Add(new(ngayCapNhat, currentStatus, GetStatusLabel(currentStatus), GetStatusLabel(events[^1].TrangThai)));
        return events;
    }

    private static bool IsKnownStatus(string value) => value is "MoiTiepNhan" or "DaTiepNhan" or "YeuCauBoSung" or "TuChoi" or "DangXacMinh" or "DaXuLy";
    private static string GetStatusLabel(string value) => value switch
    {
        "MoiTiepNhan" => "Tiếp nhận",
        "DaTiepNhan" => "Đã tiếp nhận",
        "YeuCauBoSung" => "Cần bổ sung thông tin",
        "TuChoi" => "Không tiếp nhận",
        "DangXacMinh" => "Đang xác minh",
        "DaXuLy" => "Đã xử lý",
        _ => "Đang cập nhật"
    };

    private static string? NormalizePhone(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var digits = new string(value.Where(char.IsDigit).ToArray());
        return digits.Length == 0 ? null : digits;
    }

    /// <summary>
    /// Lấy danh sách loại tin báo đang hoạt động (bảng LoaiTinBao).
    /// GET /api/v1/incidents/types
    /// </summary>
    /// <summary>Lấy danh sách loại tin báo đang hoạt động (công khai).</summary>
    [AllowAnonymous]
    [HttpGet("types")]
    public async Task<ActionResult<List<LoaiTinBaoDto>>> GetIncidentTypes()
    {
        try
        {
            if (_db != null)
            {
                var list = await _db.Database.SqlQuery<LoaiTinBaoDto>(
                    $"SELECT MaLoaiTinBao, TenLoaiTinBao FROM dbo.LoaiTinBao WHERE TrangThai = 1 ORDER BY MaLoaiTinBao")
                    .ToListAsync();
                return Ok(list);
            }

            await using var db = AppRuntime.NewDb();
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
            var (lat, lng) = NearestAgencyHelper.TryExtractCoordinates(normalized.DiaDiem);
            var agency = lat.HasValue && lng.HasValue ? NearestAgencyHelper.Resolve(lat, lng) : null;
            var routingNote = agency != null
                ? $"Định tuyến tự động tới: {agency.TenCoQuan} (~{agency.KhoangCachKm} km, ĐT: {agency.SoDienThoai})"
                : null;

            var maTinBao = await CreateTinBaoInternalAsync(normalized, true, routingNote);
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
                CoQuanGanNhat = agency?.TenCoQuan,
                KhoangCachKm = agency?.KhoangCachKm,
                ThongBao = agency != null
                    ? $"Gửi tin báo thành công! Mã tra cứu: {maTin}. Đã chuyển tới {agency.TenCoQuan} (~{agency.KhoangCachKm} km)."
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

    /// <summary>
    /// Gửi tin báo công khai cho khách vãng lai (không cần đăng nhập).
    /// POST /api/v1/incidents/public
    /// </summary>
    [AllowAnonymous]
    [HttpPost("public")]
    public async Task<ActionResult<GuiTinBaoResultDto>> SubmitPublic([FromBody] GuiTinBaoRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "Dữ liệu tin báo không hợp lệ." });

        try
        {
            var errors = request.Validate();
            if (errors.Count > 0)
                return BadRequest(new { message = errors[0], errors });

            var normalized = NormalizeRequest(request);
            var (lat, lng) = NearestAgencyHelper.TryExtractCoordinates(normalized.DiaDiem);
            var agency = lat.HasValue && lng.HasValue ? NearestAgencyHelper.Resolve(lat, lng) : null;
            var routingNote = agency != null
                ? $"Định tuyến tự động tới: {agency.TenCoQuan} (~{agency.KhoangCachKm} km, ĐT: {agency.SoDienThoai})"
                : null;

            var maTinBao = await CreateTinBaoInternalAsync(normalized, false, routingNote);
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
                CoQuanGanNhat = agency?.TenCoQuan,
                KhoangCachKm = agency?.KhoangCachKm,
                ThongBao = agency != null
                    ? $"Gửi tin báo thành công! Mã tra cứu: {maTin}. Đã chuyển tới {agency.TenCoQuan} (~{agency.KhoangCachKm} km)."
                    : $"Gửi tin báo thành công! Mã tra cứu tin báo của bạn là {maTin}."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Gửi tin báo công khai kèm nhiều tệp hình ảnh cho khách vãng lai (không cần đăng nhập).
    /// POST /api/v1/incidents/public/with-images
    /// </summary>
    [AllowAnonymous]
    [HttpPost("public/with-images")]
    [RequestSizeLimit(50 * 1024 * 1024)]
    public async Task<ActionResult<GuiTinBaoResultDto>> SubmitPublicWithImages(
        [FromForm] GuiTinBaoRequest request,
        [FromForm] List<IFormFile>? files)
    {
        if (request == null)
            return BadRequest(new { message = "Dữ liệu tin báo không hợp lệ." });

        try
        {
            var errors = request.Validate();
            if (errors.Count > 0)
                return BadRequest(new { message = errors[0], errors });

            var normalized = NormalizeRequest(request);
            var (lat, lng) = NearestAgencyHelper.TryExtractCoordinates(normalized.DiaDiem);
            var agency = lat.HasValue && lng.HasValue ? NearestAgencyHelper.Resolve(lat, lng) : null;
            var routingNote = agency != null
                ? $"Định tuyến tự động tới: {agency.TenCoQuan} (~{agency.KhoangCachKm} km, ĐT: {agency.SoDienThoai})"
                : null;

            var maTinBao = await CreateTinBaoInternalAsync(normalized, false, routingNote);
            var maTin = GuiTinBaoRequest.FormatMaTin(maTinBao);
            int uploadedCount = await SaveIncidentImagesAsync(maTinBao, files, false);

            return StatusCode(201, new GuiTinBaoResultDto
            {
                MaTinBao = maTinBao,
                MaTin = maTin,
                TieuDe = normalized.TieuDe,
                DiaDiem = normalized.DiaDiem,
                ThoiGianXayRa = normalized.ThoiGianXayRa,
                MucDoUuTien = normalized.MucDoUuTien,
                SoAnhDaTaiLen = uploadedCount,
                CoQuanGanNhat = agency?.TenCoQuan,
                KhoangCachKm = agency?.KhoangCachKm,
                ThongBao = uploadedCount > 0
                    ? $"Gửi tin báo thành công! Mã tra cứu: {maTin} (đã đính kèm {uploadedCount} hình ảnh)."
                    : $"Gửi tin báo thành công! Mã tra cứu tin báo của bạn là {maTin}."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Gửi tin báo kèm nhiều tệp hình ảnh/tài liệu đính kèm (hỗ trợ cả khách vãng lai).
    /// POST /api/v1/incidents/with-images
    /// </summary>
    [AllowAnonymous]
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
            var isAuthenticated = User?.Identity?.IsAuthenticated == true && AccessControl.UserId != null;
            if (isAuthenticated)
                AccessControl.Require(ResourceIncident, ActionCreate);

            var errors = request.Validate();
            if (errors.Count > 0)
                return BadRequest(new { message = errors[0], errors });

            var normalized = NormalizeRequest(request);
            var (lat, lng) = NearestAgencyHelper.TryExtractCoordinates(normalized.DiaDiem);
            var agency = lat.HasValue && lng.HasValue ? NearestAgencyHelper.Resolve(lat, lng) : null;
            var routingNote = agency != null
                ? $"Định tuyến tự động tới: {agency.TenCoQuan} (~{agency.KhoangCachKm} km, ĐT: {agency.SoDienThoai})"
                : null;

            var maTinBao = await CreateTinBaoInternalAsync(normalized, isAuthenticated, routingNote);
            var maTin = GuiTinBaoRequest.FormatMaTin(maTinBao);

            int uploadedCount = await SaveIncidentImagesAsync(maTinBao, files, isAuthenticated);

            return StatusCode(201, new GuiTinBaoResultDto
            {
                MaTinBao = maTinBao,
                MaTin = maTin,
                TieuDe = normalized.TieuDe,
                DiaDiem = normalized.DiaDiem,
                ThoiGianXayRa = normalized.ThoiGianXayRa,
                MucDoUuTien = normalized.MucDoUuTien,
                SoAnhDaTaiLen = uploadedCount,
                CoQuanGanNhat = agency?.TenCoQuan,
                KhoangCachKm = agency?.KhoangCachKm,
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

    /// <summary>
    /// Tiếp nhận tin báo KHẨN CẤP 1-chạm kèm GPS và ảnh chụp tại chỗ (không cần đăng nhập).
    /// POST /api/v1/incidents/emergency
    /// </summary>
    [AllowAnonymous]
    [HttpPost("emergency")]
    [RequestSizeLimit(50 * 1024 * 1024)]
    public async Task<ActionResult<GuiTinBaoResultDto>> SubmitEmergency(
        [FromForm] double? lat,
        [FromForm] double? lng,
        [FromForm] string? diaDiem,
        [FromForm] string? noiDung,
        [FromForm] string? soDienThoaiNguoiBao,
        [FromForm] List<IFormFile>? files)
    {
        try
        {
            var isAuthenticated = User?.Identity?.IsAuthenticated == true && AccessControl.UserId != null;
            var hasCoords = lat is >= -90 and <= 90 && lng is >= -180 and <= 180;
            var agency = NearestAgencyHelper.Resolve(hasCoords ? lat : null, hasCoords ? lng : null);

            var gpsTag = hasCoords ? $"[GPS: {lat!.Value:F6}, {lng!.Value:F6}]" : "";
            var resolvedAddress = string.IsNullOrWhiteSpace(diaDiem)
                ? (hasCoords ? $"Vị trí khẩn cấp {gpsTag}" : "Vị trí khẩn cấp từ Cổng Công dân")
                : (string.IsNullOrEmpty(gpsTag) || diaDiem.Contains("[GPS:", StringComparison.OrdinalIgnoreCase)
                    ? diaDiem.Trim()
                    : $"{diaDiem.Trim()} {gpsTag}");

            var dbForType = _db ?? AppRuntime.NewDb();
            int loaiTinBaoId = 1;
            try
            {
                loaiTinBaoId = await dbForType.Database
                    .SqlQuery<int>($"SELECT TOP (1) MaLoaiTinBao AS [Value] FROM dbo.LoaiTinBao WHERE TrangThai = 1 ORDER BY CASE WHEN MaLoaiTinBao = 3 THEN 0 ELSE 1 END, MaLoaiTinBao")
                    .FirstOrDefaultAsync();
                if (loaiTinBaoId <= 0) loaiTinBaoId = 1;
            }
            finally
            {
                if (_db == null) await dbForType.DisposeAsync();
            }

            var req = new GuiTinBaoRequest
            {
                MaLoaiTinBao = loaiTinBaoId,
                TieuDe = $"[KHẨN CẤP 1-CHẠM] Yêu cầu hỗ trợ tại {agency.TenCoQuan}",
                NoiDung = string.IsNullOrWhiteSpace(noiDung)
                    ? $"Tín hiệu khẩn cấp 1-chạm gửi từ Cổng Công dân. Định tuyến tới {agency.TenCoQuan} ({agency.DiaChi})."
                    : noiDung.Trim(),
                ThoiGianXayRa = DateTime.Now,
                DiaDiem = resolvedAddress,
                SoDienThoaiNguoiBao = string.IsNullOrWhiteSpace(soDienThoaiNguoiBao) ? null : soDienThoaiNguoiBao.Trim(),
                MucDoUuTien = "KhanCap",
                AnDanh = string.IsNullOrWhiteSpace(soDienThoaiNguoiBao),
            };

            var routingNote = $"KHẨN CẤP 1-CHẠM -> Định tuyến tới: {agency.TenCoQuan} (~{agency.KhoangCachKm} km, ĐT: {agency.SoDienThoai})";
            var maTinBao = await CreateTinBaoInternalAsync(req, isAuthenticated, routingNote);
            var maTin = GuiTinBaoRequest.FormatMaTin(maTinBao);
            var uploadedCount = await SaveIncidentImagesAsync(maTinBao, files, isAuthenticated);

            return StatusCode(201, new GuiTinBaoResultDto
            {
                MaTinBao = maTinBao,
                MaTin = maTin,
                TieuDe = req.TieuDe,
                DiaDiem = req.DiaDiem,
                ThoiGianXayRa = req.ThoiGianXayRa,
                MucDoUuTien = req.MucDoUuTien,
                SoAnhDaTaiLen = uploadedCount,
                CoQuanGanNhat = agency.TenCoQuan,
                KhoangCachKm = agency.KhoangCachKm,
                ThongBao = $"Đã gửi tin KHẨN CẤP ({maTin}) tới {agency.TenCoQuan} (~{agency.KhoangCachKm} km). Có thể gọi ngay 113 / 115."
            });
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

    private async Task<int> CreateTinBaoInternalAsync(
        GuiTinBaoRequest normalized,
        bool isAuthenticated = true,
        string? routingNote = null)
    {
        if (_submitHandler != null)
            return await _submitHandler(normalized);

        if (_db != null)
        {
            var svc = new TinBaoService(_db);
            return isAuthenticated
                ? await svc.GuiTinBaoAsync(normalized)
                : await svc.GuiTinBaoCongKhaiAsync(normalized, routingNote);
        }

        await using var db = AppRuntime.NewDb();
        var service = new TinBaoService(db);
        return isAuthenticated
            ? await service.GuiTinBaoAsync(normalized)
            : await service.GuiTinBaoCongKhaiAsync(normalized, routingNote);
    }

    private async Task<int> SaveIncidentImagesAsync(int maTinBao, List<IFormFile>? files, bool isAuthenticated)
    {
        if (files is not { Count: > 0 } || _submitHandler != null)
            return 0;

        int uploadedCount = 0;
        var dbToUse = _db ?? AppRuntime.NewDb();
        var disposeDb = _db == null;
        try
        {
            if (isAuthenticated)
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
            else
            {
                var publicDir = Path.Combine(AppContext.BaseDirectory, "uploads", "incidents", maTinBao.ToString());
                Directory.CreateDirectory(publicDir);

                foreach (var file in files.Take(ImageHelper.MaxAnhMoiTinBao))
                {
                    if (file.Length <= 0 || !FileHelper.IsValidImageExtension(file.FileName))
                        continue;

                    var safeName = Path.GetFileName(file.FileName);
                    var destPath = Path.Combine(publicDir, $"{Guid.NewGuid():N}_{safeName}");
                    await using (var fs = System.IO.File.Create(destPath))
                        await file.CopyToAsync(fs);

                    await dbToUse.Database.ExecuteSqlInterpolatedAsync($"""
                        INSERT INTO dbo.TepTinBao (MaTinBao, TenTep, DuongDan, LoaiTep, KichThuoc, MaNguoiTaiLen)
                        VALUES ({maTinBao}, {safeName}, {destPath}, {"HinhAnh"}, {file.Length}, NULL)
                        """);
                    uploadedCount++;
                }
            }
        }
        finally
        {
            if (disposeDb) await dbToUse.DisposeAsync();
        }

        return uploadedCount;
    }

    private sealed class IncidentDetailRow
    {
        public int MaTinBao { get; set; }
        public string MaTin { get; set; } = string.Empty;
        public int MaLoaiTinBao { get; set; }
        public string TenLoaiTinBao { get; set; } = string.Empty;
        public string TieuDe { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public DateTime ThoiGianXayRa { get; set; }
        public string DiaDiem { get; set; } = string.Empty;
        public string NguonTin { get; set; } = string.Empty;
        public string? HoTenNguoiBao { get; set; }
        public string? SoDienThoaiNguoiBao { get; set; }
        public string? EmailNguoiBao { get; set; }
        public long? MaTaiKhoanTiepNhan { get; set; }
        public string MucDoUuTien { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string? GhiChuXuLy { get; set; }
        public string? PhanHoiNguoiBao { get; set; }
        public DateTime NgayTiepNhan { get; set; }
        public DateTime NgayCapNhat { get; set; }
    }

    private sealed class IncidentImageRow
    {
        public long MaHinhAnh { get; set; }
        public string TenGoc { get; set; } = string.Empty;
        public string TenFile { get; set; } = string.Empty;
        public string DuongDan { get; set; } = string.Empty;
        public string DinhDang { get; set; } = string.Empty;
        public long KichThuoc { get; set; }
        public string? MoTa { get; set; }
        public DateTime NgayTaiLen { get; set; }
    }

    private sealed class IncidentFileRow
    {
        public int MaTep { get; set; }
        public string TenTep { get; set; } = string.Empty;
        public string DuongDan { get; set; } = string.Empty;
        public string LoaiTep { get; set; } = string.Empty;
        public long? KichThuoc { get; set; }
        public DateTime ThoiGianTaiLen { get; set; }
    }
}
