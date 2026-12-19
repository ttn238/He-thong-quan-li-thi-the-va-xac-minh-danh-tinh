using DeathManagement.API.DTOs.Report;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Controllers;

/// <summary>
/// API thống kê & biểu đồ Dashboard phục vụ lãnh đạo chỉ đạo điều hành (Task 10.14).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/reports")]
[Route("api/reports")]
public class ReportController : ControllerBase
{
    private readonly IReportService _service;

    public ReportController(IReportService? service = null)
    {
        _service = service ?? new ReportService();
    }

    /// <summary>
    /// Lấy dữ liệu 3 biểu đồ Dashboard theo năm (mặc định năm hiện tại).
    /// GET /api/v1/reports/dashboard-charts?year=2026
    /// </summary>
    [HttpGet("dashboard-charts")]
    [RequireAnyPermission("REPORT:VIEW", "VERIFICATION:APPROVE")]
    public async Task<ActionResult<DashboardChartsDto>> GetDashboardCharts([FromQuery] int? year = null)
    {
        try
        {
            var data = await _service.GetDashboardChartsAsync(year);
            return Ok(data);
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
    /// Lấy 7 chỉ số tổng quan từ v_BangDieuKhien và danh sách công việc cần xử lý ngay (Task 10.5).
    /// GET /api/v1/reports/officer-dashboard
    /// </summary>
    [HttpGet("officer-dashboard")]
    [RequirePermission(ResourceReport, ActionView)]
    public async Task<ActionResult<OfficerDashboardSummaryDto>> GetOfficerDashboard()
    {
        try
        {
            var data = await _service.GetOfficerDashboardAsync();
            return Ok(data);
        }
        catch (UnauthenticatedException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Không thể tải dữ liệu bàn làm việc công an.", detail = ex.Message });
        }
    }

    /// <summary>
    /// Lấy thống kê chuyên đề theo khoảng thời gian và địa bàn (Task 11.3 / QLTT-113).
    /// GET /api/v1/reports/statistics?tuNgay=...&amp;denNgay=...&amp;diaBan=...
    /// </summary>
    [HttpGet("statistics")]
    [RequireAnyPermission("REPORT:VIEW", "VERIFICATION:APPROVE")]
    public async Task<ActionResult<ThematicStatisticsDto>> GetThematicStatistics(
        [FromQuery] ThematicStatisticsFilterRequest filter)
    {
        try
        {
            var data = await _service.GetThematicStatisticsAsync(filter);
            return Ok(data);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthenticatedException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Kết xuất dữ liệu thống kê hoặc danh sách hồ sơ ra CSV (UTF-8 BOM) hoặc Excel (.xlsx) (Task 11.4).
    /// GET /api/v1/reports/export/excel-csv?dataset=ThongKe&amp;format=xlsx&amp;year=2026
    /// </summary>
    [HttpGet("export/excel-csv")]
    public async Task<IActionResult> ExportExcelCsv(
        [FromQuery] string dataset = ReportDatasets.ThongKe,
        [FromQuery] string format = "csv",
        [FromQuery] int? year = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        try
        {
            var file = await _service.ExportToExcelCsvAsync(dataset, format, year, fromDate, toDate);
            return File(file.Content, file.ContentType, file.FileName);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthenticatedException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Không thể kết xuất tệp báo cáo.", detail = ex.Message });
        }
    }

    /// <summary>
    /// Kết xuất mẫu báo cáo tổng hợp chuẩn in ấn / PDF (Quốc hiệu, Tiêu ngữ, ngày xuất, bảng dữ liệu, chữ ký) (Task 11.4).
    /// GET /api/v1/reports/export/summary?dataset=ThongKe&amp;year=2026
    /// </summary>
    [HttpGet("export/summary")]
    public async Task<IActionResult> ExportSummaryReport(
        [FromQuery] string dataset = ReportDatasets.ThongKe,
        [FromQuery] int? year = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] string? preparedBy = null,
        [FromQuery] bool download = false)
    {
        try
        {
            var file = await _service.ExportSummaryReportAsync(dataset, year, fromDate, toDate, preparedBy);
            if (download)
                return File(file.Content, file.ContentType, file.FileName);

            Response.Headers["X-Export-Filename"] = file.FileName;
            return File(file.Content, file.ContentType);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthenticatedException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Không thể tạo mẫu báo cáo tổng hợp.", detail = ex.Message });
        }
    }
}
