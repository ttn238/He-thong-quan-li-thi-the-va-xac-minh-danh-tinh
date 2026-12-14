import { ApiClient } from './api';
import type {
  DashboardChartsData,
  OfficerDashboardSummary,
  ThematicStatisticsData,
  ThematicStatisticsFilter,
} from '../types/Report';

export const reportService = {
  /**
   * Lấy dữ liệu 3 biểu đồ Dashboard lãnh đạo theo năm (Task 10.14)
   * GET /api/v1/reports/dashboard-charts?year={year}
   */
  async getDashboardCharts(year?: number): Promise<DashboardChartsData> {
    const qs = year ? `?year=${year}` : '';
    return await ApiClient.request<DashboardChartsData>(`/reports/dashboard-charts${qs}`);
  },

  /**
   * Lấy 7 chỉ số tổng quan từ view v_BangDieuKhien & danh sách công việc cần xử lý ngay (Task 10.5)
   * GET /api/v1/reports/officer-dashboard
   */
  async getOfficerDashboard(): Promise<OfficerDashboardSummary> {
    return await ApiClient.request<OfficerDashboardSummary>('/reports/officer-dashboard');
  },

  /**
   * Lấy thống kê chuyên đề theo khoảng thời gian và địa bàn (Task 11.3 / QLTT-113)
   * GET /api/v1/reports/statistics
   */
  async getThematicStatistics(filter: ThematicStatisticsFilter = {}): Promise<ThematicStatisticsData> {
    const sp = new URLSearchParams();
    if (filter.tuNgay) sp.set('tuNgay', filter.tuNgay);
    if (filter.denNgay) sp.set('denNgay', filter.denNgay);
    if (filter.diaBan?.trim()) sp.set('diaBan', filter.diaBan.trim());
    const qs = sp.toString();
    return await ApiClient.request<ThematicStatisticsData>(`/reports/statistics${qs ? `?${qs}` : ''}`);
  },
};

export default reportService;
