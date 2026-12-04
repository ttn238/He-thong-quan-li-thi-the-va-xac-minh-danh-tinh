using DeathManagement.API.DTOs.Report;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
}
