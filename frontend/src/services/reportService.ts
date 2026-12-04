import { ApiClient } from './api';
import type { DashboardChartsData } from '../types/Report';

export const reportService = {
  /**
   * Lấy dữ liệu 3 biểu đồ Dashboard lãnh đạo theo năm (Task 10.14)
   * GET /api/v1/reports/dashboard-charts?year={year}
   */
  async getDashboardCharts(year?: number): Promise<DashboardChartsData> {
    const qs = year ? `?year=${year}` : '';
    return await ApiClient.request<DashboardChartsData>(`/reports/dashboard-charts${qs}`);
  },
};

export default reportService;
