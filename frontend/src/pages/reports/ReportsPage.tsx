import React, { useCallback, useEffect, useState } from 'react';
import reportService from '../../services/reportService';
import { authService } from '../../services/authService';
import type { DashboardChartsData, ReportDataset, ReportExportFormat } from '../../types/Report';

const DATASET_OPTIONS: Array<{
  value: ReportDataset;
  label: string;
  description: string;
}> = [
  {
    value: 'ThongKe',
    label: 'Thống kê tổng hợp (Dashboard 11.3)',
    description: 'Số liệu theo tháng (tin báo, thi thể, xác minh), phân bổ trạng thái và công suất kho lưu trữ.',
  },
  {
    value: 'HoSoThiThe',
    label: 'Danh sách Hồ sơ thi thể (HoSoThiThe)',
    description: 'Thông tin tiếp nhận, thời gian phát hiện, địa điểm, trạng thái và đặc điểm cơ thể.',
  },
  {
    value: 'HoSoNguoiMatTich',
    label: 'Danh sách Hồ sơ người mất tích (HoSoNguoiMatTich)',
    description: 'Họ tên, ngày sinh, giới tính, thời gian & nơi mất tích, trạng thái tìm kiếm.',
  },
  {
    value: 'XacMinh',
    label: 'Danh sách Phiên xác minh & phê duyệt (XacMinh)',
    description: 'Mã xác minh, phương pháp, trạng thái duyệt, kết luận khớp/không khớp, mức độ chắc chắn.',
  },
  {
    value: 'NhatKyHeThong',
    label: 'Nhật ký hoạt động hệ thống (NhatKyHeThong)',
    description: 'Lịch sử thao tác, đối tượng tác động, tài khoản thực hiện và mốc thời gian.',
  },
];

const ReportsPage: React.FC = () => {
  const currentYear = new Date().getFullYear();
  const session = authService.getSession();

  const [dataset, setDataset] = useState<ReportDataset>('ThongKe');
  const [format, setFormat] = useState<'xlsx' | 'csv' | 'pdf'>('xlsx');
  const [year, setYear] = useState<string>(String(currentYear));
  const [fromDate, setFromDate] = useState<string>('');
  const [toDate, setToDate] = useState<string>('');
  const [preparedBy, setPreparedBy] = useState<string>(session?.user.hoTen || session?.user.tenDangNhap || '');

  const [chartsPreview, setChartsPreview] = useState<DashboardChartsData | null>(null);
  const [previewHtml, setPreviewHtml] = useState<string | null>(null);
  const [exporting, setExporting] = useState(false);
  const [loadingPreview, setLoadingPreview] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const parsedYear = year.trim() ? Number(year) : undefined;

  const loadSummaryPreview = useCallback(async () => {
    setLoadingPreview(true);
    setError(null);
    try {
      const [html, charts] = await Promise.all([
        reportService.getSummaryReportHtml({
          dataset,
          year: parsedYear,
          fromDate: fromDate || undefined,
          toDate: toDate || undefined,
          preparedBy: preparedBy || undefined,
        }),
        dataset === 'ThongKe'
          ? reportService.getDashboardCharts(parsedYear).catch(() => null)
          : Promise.resolve(null),
      ]);
      setPreviewHtml(html);
      setChartsPreview(charts);
    } catch (err: any) {
      setError(err?.message || 'Không thể tải bản xem trước báo cáo.');
    } finally {
      setLoadingPreview(false);
    }
  }, [dataset, parsedYear, fromDate, toDate, preparedBy]);

  useEffect(() => {
    loadSummaryPreview();
  }, [loadSummaryPreview]);

  const handleExport = async () => {
    setExporting(true);
    setError(null);
    setSuccessMsg(null);
    try {
      if (format === 'pdf') {
        await reportService.exportSummaryReport({
          dataset,
          year: parsedYear,
          fromDate: fromDate || undefined,
          toDate: toDate || undefined,
          preparedBy: preparedBy || undefined,
        });
        setSuccessMsg('Đã mở mẫu báo cáo chuẩn in ấn / PDF. Chọn "In" hoặc "Save as PDF" để lưu tệp.');
      } else {
        await reportService.exportExcelCsv({
          dataset,
          format: format as ReportExportFormat,
          year: parsedYear,
          fromDate: fromDate || undefined,
          toDate: toDate || undefined,
        });
        setSuccessMsg(
          format === 'xlsx'
            ? 'Đã kết xuất và tải xuống tệp Excel (.xlsx) thành công.'
            : 'Đã kết xuất và tải xuống tệp CSV (UTF-8 with BOM) thành công.',
        );
      }
    } catch (err: any) {
      setError(err?.message || 'Kết xuất báo cáo thất bại.');
    } finally {
      setExporting(false);
    }
  };

  const selectedMeta = DATASET_OPTIONS.find((d) => d.value === dataset) ?? DATASET_OPTIONS[0];

  return (
    <div className="space-y-6">
      <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-wrap items-start justify-between gap-4 border-b border-slate-100 pb-4">
          <div>
            <h2 className="text-lg font-bold text-slate-900">
              Kết xuất Báo cáo &amp; Dữ liệu Hệ thống
            </h2>
            <p className="mt-1 text-xs text-slate-500">
              Xuất dữ liệu thống kê Dashboard (Task 11.3) và danh sách hồ sơ ra Excel (.xlsx), CSV (UTF-8 with BOM) hoặc mẫu báo cáo chuẩn in ấn / PDF.
            </p>
          </div>
          <button
            type="button"
            onClick={handleExport}
            disabled={exporting}
            className="inline-flex items-center gap-2 rounded-lg bg-[#0f2b4d] px-4 py-2.5 text-sm font-semibold text-white shadow-sm hover:bg-[#173d6d] disabled:opacity-50 cursor-pointer"
          >
            {exporting ? 'Đang kết xuất...' : 'Xuất báo cáo'}
          </button>
        </div>

        <div className="mt-4 grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-4">
          <div className="lg:col-span-2">
            <label className="block text-xs font-semibold text-slate-700">Nguồn dữ liệu kết xuất</label>
            <select
              value={dataset}
              onChange={(e) => setDataset(e.target.value as ReportDataset)}
              className="mt-1.5 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800"
            >
              {DATASET_OPTIONS.map((opt) => (
                <option key={opt.value} value={opt.value}>
                  {opt.label}
                </option>
              ))}
            </select>
            <p className="mt-1 text-[11px] text-slate-500">{selectedMeta.description}</p>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700">Định dạng tệp</label>
            <select
              value={format}
              onChange={(e) => setFormat(e.target.value as 'xlsx' | 'csv' | 'pdf')}
              className="mt-1.5 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800"
            >
              <option value="xlsx">Excel (.xlsx)</option>
              <option value="csv">CSV chuẩn UTF-8 with BOM (.csv)</option>
              <option value="pdf">Mẫu in ấn / Lưu PDF</option>
            </select>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700">Năm thống kê</label>
            <select
              value={year}
              onChange={(e) => setYear(e.target.value)}
              className="mt-1.5 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800"
            >
              <option value="">Tất cả các năm</option>
              {[currentYear - 2, currentYear - 1, currentYear, currentYear + 1].map((y) => (
                <option key={y} value={String(y)}>
                  Năm {y}
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700">Từ ngày</label>
            <input
              type="date"
              value={fromDate}
              onChange={(e) => setFromDate(e.target.value)}
              className="mt-1.5 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700">Đến ngày</label>
            <input
              type="date"
              value={toDate}
              onChange={(e) => setToDate(e.target.value)}
              className="mt-1.5 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700">Người lập báo cáo (chữ ký)</label>
            <input
              type="text"
              value={preparedBy}
              onChange={(e) => setPreparedBy(e.target.value)}
              placeholder="Họ tên cán bộ lập"
              className="mt-1.5 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800"
            />
          </div>

          <div className="flex items-end gap-2">
            <button
              type="button"
              onClick={loadSummaryPreview}
              disabled={loadingPreview}
              className="w-full rounded-lg border border-slate-300 bg-slate-50 px-3 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-100 disabled:opacity-50 cursor-pointer"
            >
              {loadingPreview ? 'Đang tải...' : 'Cập nhật xem trước'}
            </button>
          </div>
        </div>

        {error && (
          <div className="mt-4 rounded-lg border border-red-200 bg-red-50 px-4 py-2.5 text-xs text-red-700">
            {error}
          </div>
        )}
        {successMsg && (
          <div className="mt-4 rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2.5 text-xs text-emerald-700">
            {successMsg}
          </div>
        )}
      </div>

      {dataset === 'ThongKe' && chartsPreview && (
        <div className="grid grid-cols-2 gap-3 sm:grid-cols-4">
          <div className="rounded-xl border border-slate-200 bg-white p-4">
            <div className="text-xs text-slate-500">Tổng tin báo ({chartsPreview.nam})</div>
            <div className="mt-1 text-xl font-bold text-[#0f2b4d]">{chartsPreview.tongTinBaoNam}</div>
          </div>
          <div className="rounded-xl border border-slate-200 bg-white p-4">
            <div className="text-xs text-slate-500">Thi thể tiếp nhận ({chartsPreview.nam})</div>
            <div className="mt-1 text-xl font-bold text-slate-900">{chartsPreview.tongThiTheNam}</div>
          </div>
          <div className="rounded-xl border border-slate-200 bg-white p-4">
            <div className="text-xs text-slate-500">Xác minh thành công ({chartsPreview.nam})</div>
            <div className="mt-1 text-xl font-bold text-emerald-700">{chartsPreview.tongXacMinhThanhCongNam}</div>
          </div>
          <div className="rounded-xl border border-slate-200 bg-white p-4">
            <div className="text-xs text-slate-500">Tổng hồ sơ thi thể</div>
            <div className="mt-1 text-xl font-bold text-slate-900">{chartsPreview.tongHoSoThiThe}</div>
          </div>
        </div>
      )}

      <div className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
        <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
          <h3 className="text-sm font-bold text-slate-800">
            Xem trước mẫu báo cáo chuẩn in ấn / PDF
          </h3>
          <div className="flex items-center gap-2">
            <button
              type="button"
              onClick={() =>
                reportService.exportExcelCsv({
                  dataset,
                  format: 'csv',
                  year: parsedYear,
                  fromDate: fromDate || undefined,
                  toDate: toDate || undefined,
                })
              }
              className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
            >
              Tải CSV (UTF-8 BOM)
            </button>
            <button
              type="button"
              onClick={() =>
                reportService.exportExcelCsv({
                  dataset,
                  format: 'xlsx',
                  year: parsedYear,
                  fromDate: fromDate || undefined,
                  toDate: toDate || undefined,
                })
              }
              className="rounded-lg border border-emerald-600 bg-emerald-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-emerald-700 cursor-pointer"
            >
              Tải Excel (.xlsx)
            </button>
            <button
              type="button"
              onClick={() =>
                reportService.exportSummaryReport({
                  dataset,
                  year: parsedYear,
                  fromDate: fromDate || undefined,
                  toDate: toDate || undefined,
                  preparedBy: preparedBy || undefined,
                })
              }
              className="rounded-lg bg-[#0f2b4d] px-3 py-1.5 text-xs font-semibold text-white hover:bg-[#173d6d] cursor-pointer"
            >
              In / Lưu PDF
            </button>
          </div>
        </div>

        {previewHtml ? (
          <iframe
            title="Xem trước báo cáo"
            srcDoc={previewHtml}
            className="h-[640px] w-full rounded-lg border border-slate-200 bg-slate-50"
          />
        ) : (
          <div className="flex h-48 items-center justify-center text-xs text-slate-400">
            {loadingPreview ? 'Đang tạo bản xem trước...' : 'Chưa có bản xem trước.'}
          </div>
        )}
      </div>
    </div>
  );
};

export default ReportsPage;
