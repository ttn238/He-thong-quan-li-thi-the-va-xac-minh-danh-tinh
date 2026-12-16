import { ApiClient } from './api';
import type {
  DashboardChartsData,
  ExportReportParams,
  ExportSummaryParams,
  OfficerDashboardSummary,
  ThematicStatisticsData,
  ThematicStatisticsFilter,
} from '../types/Report';

function buildExportQuery(params: Record<string, string | number | boolean | undefined>): string {
  const sp = new URLSearchParams();
  Object.entries(params).forEach(([k, v]) => {
    if (v !== undefined && v !== null && v !== '') {
      sp.append(k, String(v));
    }
  });
  const qs = sp.toString();
  return qs ? `?${qs}` : '';
}

function triggerBlobDownload(blob: Blob, fileName: string): void {
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = fileName;
  document.body.appendChild(link);
  link.click();
  link.remove();
  window.setTimeout(() => URL.revokeObjectURL(url), 1000);
}

function datasetSlug(dataset: string): string {
  switch (dataset) {
    case 'HoSoThiThe':
      return 'ho-so-thi-the';
    case 'HoSoNguoiMatTich':
      return 'nguoi-mat-tich';
    case 'XacMinh':
      return 'xac-minh';
    case 'NhatKyHeThong':
      return 'nhat-ky-he-thong';
    default:
      return 'thong-ke';
  }
}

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
   * Tải tệp Excel (.xlsx) hoặc CSV (UTF-8 with BOM) từ backend (Task 11.4)
   * GET /api/v1/reports/export/excel-csv
   */
  async exportExcelCsv(params: ExportReportParams): Promise<void> {
    const qs = buildExportQuery({
      dataset: params.dataset,
      format: params.format,
      year: params.year,
      fromDate: params.fromDate,
      toDate: params.toDate,
    });
    const blob = await ApiClient.getBlob(`/reports/export/excel-csv${qs}`);
    const ext = params.format === 'xlsx' ? 'xlsx' : 'csv';
    const stamp = new Date().toISOString().slice(0, 10);
    triggerBlobDownload(blob, `bao-cao-${datasetSlug(params.dataset)}-${stamp}.${ext}`);
  },

  /**
   * Lấy nội dung HTML mẫu báo cáo chuẩn in ấn / PDF (Quốc hiệu, Tiêu ngữ, ngày xuất, bảng dữ liệu, chữ ký) (Task 11.4)
   * GET /api/v1/reports/export/summary
   */
  async getSummaryReportHtml(params: ExportSummaryParams = {}): Promise<string> {
    const qs = buildExportQuery({
      dataset: params.dataset ?? 'ThongKe',
      year: params.year,
      fromDate: params.fromDate,
      toDate: params.toDate,
      preparedBy: params.preparedBy,
      download: params.download,
    });
    const blob = await ApiClient.getBlob(`/reports/export/summary${qs}`);
    return await blob.text();
  },

  /**
   * Mở cửa sổ in / lưu PDF hoặc tải về mẫu báo cáo tổng hợp (Task 11.4)
   */
  async exportSummaryReport(params: ExportSummaryParams = {}): Promise<void> {
    const html = await this.getSummaryReportHtml(params);
    if (params.download) {
      const blob = new Blob([html], { type: 'text/html;charset=utf-8' });
      const stamp = new Date().toISOString().slice(0, 10);
      triggerBlobDownload(blob, `bao-cao-in-${datasetSlug(params.dataset ?? 'ThongKe')}-${stamp}.html`);
      return;
    }

    const printWin = window.open('', '_blank', 'width=980,height=760');
    if (!printWin) {
      const blob = new Blob([html], { type: 'text/html;charset=utf-8' });
      const stamp = new Date().toISOString().slice(0, 10);
      triggerBlobDownload(blob, `bao-cao-in-${datasetSlug(params.dataset ?? 'ThongKe')}-${stamp}.html`);
      return;
    }
    printWin.document.open();
    printWin.document.write(html);
    printWin.document.close();
    printWin.focus();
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
