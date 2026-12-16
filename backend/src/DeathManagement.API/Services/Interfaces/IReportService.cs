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

    /// <summary>
    /// Kết xuất dữ liệu thống kê hoặc danh sách hồ sơ ra định dạng CSV (UTF-8 BOM) hoặc Excel (.xlsx) (Task 11.4).
    /// </summary>
    Task<ExportFileResultDto> ExportToExcelCsvAsync(
        string dataset,
        string format = "csv",
        int? year = null,
        DateTime? fromDate = null,
        DateTime? toDate = null);

    /// <summary>
    /// Kết xuất mẫu báo cáo tổng hợp chuẩn in ấn / PDF (Quốc hiệu, Tiêu ngữ, ngày xuất, bảng dữ liệu, chữ ký) (Task 11.4).
    /// </summary>
    Task<ExportFileResultDto> ExportSummaryReportAsync(
        string dataset = ReportDatasets.ThongKe,
        int? year = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? preparedBy = null);

    /// <summary>
    /// Lấy số liệu thống kê chuyên đề theo khoảng thời gian và địa bàn (Task 11.3 / QLTT-113).
    /// </summary>
    Task<ThematicStatisticsDto> GetThematicStatisticsAsync(ThematicStatisticsFilterRequest? filter = null);
}
