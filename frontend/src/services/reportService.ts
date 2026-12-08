import { ApiClient } from './api';
import type { DashboardChartsData, OfficerDashboardSummary } from '../types/Report';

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
};

export default reportService;
