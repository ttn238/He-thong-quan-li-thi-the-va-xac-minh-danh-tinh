using DeathManagement.API.DTOs.Report;

namespace DeathManagement.API.Services.Interfaces;

public interface IReportService
{
    /// <summary>
    /// Lấy dữ liệu thống kê thực tế từ CSDL phục vụ 3 biểu đồ Dashboard (Task 10.14).
    /// </summary>
    Task<DashboardChartsDto> GetDashboardChartsAsync(int? year = null);

    /// <summary>
    /// Lấy 7 chỉ số tổng quan từ view v_BangDieuKhien và danh sách công việc cần xử lý ngay (Task 10.5).
    /// </summary>
    Task<OfficerDashboardSummaryDto> GetOfficerDashboardAsync();
}
