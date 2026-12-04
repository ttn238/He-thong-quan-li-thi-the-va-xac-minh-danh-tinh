using DeathManagement.API.DTOs.Report;

namespace DeathManagement.API.Services.Interfaces;

public interface IReportService
{
    /// <summary>
    /// Lấy dữ liệu thống kê thực tế từ CSDL phục vụ 3 biểu đồ Dashboard (Task 10.14).
    /// </summary>
    Task<DashboardChartsDto> GetDashboardChartsAsync(int? year = null);
}
