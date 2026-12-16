import React, { useCallback, useEffect, useState, type FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { ApiError } from '../../services/api';
import reportService from '../../services/reportService';
import { authService } from '../../services/authService';
import type {
  CountBreakdownItem,
  DashboardChartsData,
  ReportDataset,
  ReportExportFormat,
  ThematicStatisticsData,
} from '../../types/Report';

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

const ReportExportSection: React.FC = () => {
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

function BreakdownCard({ title, items }: { title: string; items: CountBreakdownItem[] }) {
  return (
    <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
      <h3 className="font-bold text-slate-900">{title}</h3>
      <div className="mt-4 space-y-3">
        {items.map((item) => (
          <div key={item.key}>
            <div className="flex items-center justify-between text-xs">
              <span className="font-medium text-slate-700">{item.label}</span>
              <span className="font-bold text-slate-900">
                {item.count.toLocaleString('vi-VN')} ({item.percentage.toFixed(1)}%)
              </span>
            </div>
            <div className="mt-1 h-2 overflow-hidden rounded-full bg-slate-100">
              <div
                className="h-full rounded-full transition-all"
                style={{ width: `${Math.min(100, Math.max(0, item.percentage))}%`, backgroundColor: item.colorHex }}
              />
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

function ThematicStatisticsSection() {
  const [tuNgay, setTuNgay] = useState('');
  const [denNgay, setDenNgay] = useState('');
  const [diaBan, setDiaBan] = useState('');
  const [data, setData] = useState<ThematicStatisticsData | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const fetchStats = useCallback(async (f: { tuNgay?: string; denNgay?: string; diaBan?: string }) => {
    setLoading(true);
    setError('');
    try {
      const res = await reportService.getThematicStatistics(f);
      setData(res);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Không tải được số liệu thống kê chuyên đề.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void fetchStats({});
  }, [fetchStats]);

  function handleFilter(e: FormEvent) {
    e.preventDefault();
    void fetchStats({
      tuNgay: tuNgay || undefined,
      denNgay: denNgay || undefined,
      diaBan: diaBan.trim() || undefined,
    });
  }

  function handleReset() {
    setTuNgay('');
    setDenNgay('');
    setDiaBan('');
    void fetchStats({});
  }

  return (
    <main className="mx-auto max-w-7xl space-y-6 p-6">
      <header className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <p className="text-xs font-bold uppercase tracking-[0.18em] text-blue-700">Báo cáo &amp; Thống kê (Task 11.3)</p>
          <h1 className="mt-1 text-2xl font-bold text-slate-900">Thống kê tin báo, thi thể &amp; tỷ lệ xác minh</h1>
          <p className="mt-1 text-sm text-slate-600">
            Tổng hợp số liệu theo khoảng thời gian và địa bàn: tin báo, thi thể chưa xác định danh tính, người mất tích và tỷ lệ đối sánh – xác minh thành công.
          </p>
        </div>
        {data && (
          <span className="rounded-full bg-slate-100 px-3 py-1 text-xs font-medium text-slate-600">
            Cập nhật: {new Date(data.thoiGianTaoBaoCao).toLocaleString('vi-VN')}
          </span>
        )}
      </header>

      {/* Bộ lọc thời gian & địa bàn */}
      <form onSubmit={handleFilter} className="grid gap-3 rounded-2xl border border-slate-200 bg-white p-4 shadow-sm md:grid-cols-4 md:items-end">
        <label className="block text-sm font-medium text-slate-700">
          Từ ngày
          <input
            type="date"
            value={tuNgay}
            onChange={(e) => setTuNgay(e.target.value)}
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
        </label>
        <label className="block text-sm font-medium text-slate-700">
          Đến ngày
          <input
            type="date"
            value={denNgay}
            onChange={(e) => setDenNgay(e.target.value)}
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
        </label>
        <label className="block text-sm font-medium text-slate-700">
          Địa bàn (Tỉnh/TP, Quận/Huyện)
          <input
            type="text"
            value={diaBan}
            onChange={(e) => setDiaBan(e.target.value)}
            placeholder="VD: Hà Nội, Quận 1..."
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
        </label>
        <div className="flex gap-2">
          <button
            type="submit"
            disabled={loading}
            className="flex-1 rounded-lg bg-[#0f2b4d] px-4 py-2.5 text-sm font-semibold text-white hover:bg-[#173d6d] disabled:opacity-50"
          >
            {loading ? 'Đang thống kê…' : '📊 Lọc thống kê'}
          </button>
          <button
            type="button"
            onClick={handleReset}
            disabled={loading}
            className="rounded-lg border border-slate-300 px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
          >
            Đặt lại
          </button>
        </div>
      </form>

      {error && <div role="alert" className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800">{error}</div>}

      {data && (
        <>
          {/* 4 KPI Tổng quan */}
          <section className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">Tổng số tin báo</p>
              <p className="mt-2 text-3xl font-extrabold text-blue-700">{data.tongTinBao.toLocaleString('vi-VN')}</p>
              <p className="mt-1 text-xs text-slate-500">Theo trạng thái &amp; mức độ ưu tiên</p>
            </div>
            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">Thi thể chưa xác định / Tổng</p>
              <p className="mt-2 text-3xl font-extrabold text-amber-600">
                {data.thiTheChuaXacDinh.toLocaleString('vi-VN')} <span className="text-base font-normal text-slate-400">/ {data.tongThiThe}</span>
              </p>
              <p className="mt-1 text-xs text-emerald-700 font-medium">Đã xác định: {data.thiTheDaXacDinh} ({data.tyLeXacDinhDanhTinh.toFixed(1)}%)</p>
            </div>
            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">Người mất tích đang tìm / Tìm thấy</p>
              <p className="mt-2 text-3xl font-extrabold text-indigo-700">
                {data.matTichDangTimKiem.toLocaleString('vi-VN')} <span className="text-base font-normal text-slate-400">/ {data.matTichDaTimThay}</span>
              </p>
              <p className="mt-1 text-xs text-slate-500">Tổng hồ sơ: {data.tongNguoiMatTich} · Tỷ lệ tìm thấy {data.tyLeTimThay.toFixed(1)}%</p>
            </div>
            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">Tỷ lệ xác minh khớp</p>
              <p className="mt-2 text-3xl font-extrabold text-emerald-700">{data.tyLeXacMinhThanhCong.toFixed(1)}%</p>
              <p className="mt-1 text-xs text-slate-500">
                {data.xacMinhKhop}/{data.tongPhienXacMinh} phiên khớp · Đối sánh chuyển Xác minh: {data.tyLeDoiSanhThanhCong.toFixed(1)}%
              </p>
            </div>
          </section>

          {/* Breakdown 4 nhóm */}
          <section className="grid gap-4 lg:grid-cols-2">
            <BreakdownCard title="📢 Tin báo theo trạng thái" items={data.tinBaoTheoTrangThai} />
            <BreakdownCard title="🚨 Tin báo theo mức độ ưu tiên" items={data.tinBaoTheoMucDoUuTien} />
            <BreakdownCard title="🗂️ Hồ sơ thi thể (Đã xác định vs Chưa xác định)" items={data.thiTheTheoTrangThai} />
            <BreakdownCard title="👤 Hồ sơ người mất tích (Đang tìm vs Đã tìm thấy)" items={data.matTichTheoTrangThai} />
          </section>

          {/* Thống kê theo Địa bàn */}
          <section className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
            <div className="border-b border-slate-100 px-5 py-4">
              <h2 className="font-bold text-slate-900">📍 Số liệu tổng hợp theo Địa bàn</h2>
            </div>
            <div className="overflow-x-auto">
              <table className="w-full text-sm">
                <thead className="bg-slate-800 text-white">
                  <tr>
                    <th className="px-4 py-3 text-left">Địa bàn</th>
                    <th className="px-4 py-3 text-right">Tin báo</th>
                    <th className="px-4 py-3 text-right">Thi thể chưa xác định</th>
                    <th className="px-4 py-3 text-right">Thi thể đã xác định</th>
                    <th className="px-4 py-3 text-right">Mất tích đang tìm</th>
                    <th className="px-4 py-3 text-right">Mất tích đã tìm thấy</th>
                  </tr>
                </thead>
                <tbody>
                  {data.thongKeTheoDiaBan.length === 0 ? (
                    <tr><td colSpan={6} className="px-4 py-8 text-center text-slate-400">Không có dữ liệu địa bàn phù hợp.</td></tr>
                  ) : (
                    data.thongKeTheoDiaBan.map((row) => (
                      <tr key={row.diaBan} className="border-t border-slate-100 hover:bg-slate-50">
                        <td className="px-4 py-2.5 font-medium text-slate-900">{row.diaBan}</td>
                        <td className="px-4 py-2.5 text-right">{row.soTinBao}</td>
                        <td className="px-4 py-2.5 text-right font-semibold text-amber-700">{row.thiTheChuaXacDinh}</td>
                        <td className="px-4 py-2.5 text-right font-semibold text-emerald-700">{row.thiTheDaXacDinh}</td>
                        <td className="px-4 py-2.5 text-right text-blue-700">{row.nguoiMatTichDangTim}</td>
                        <td className="px-4 py-2.5 text-right text-emerald-700">{row.nguoiMatTichDaTimThay}</td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          </section>

          {/* Danh sách trường hợp thi thể chưa xác định danh tính */}
          <section className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
            <div className="border-b border-slate-100 px-5 py-4 flex items-center justify-between">
              <h2 className="font-bold text-slate-900">⏳ Các trường hợp thi thể chưa xác định danh tính</h2>
              <span className="text-xs text-slate-500">Hiển thị tối đa 20 hồ sơ gần nhất</span>
            </div>
            <div className="overflow-x-auto">
              <table className="w-full text-sm">
                <thead className="bg-slate-100 text-slate-700">
                  <tr>
                    <th className="px-4 py-2.5 text-left">Mã HS</th>
                    <th className="px-4 py-2.5 text-left">Thời gian phát hiện</th>
                    <th className="px-4 py-2.5 text-left">Địa điểm</th>
                    <th className="px-4 py-2.5 text-left">Giới tính / Tuổi</th>
                    <th className="px-4 py-2.5 text-left">Trạng thái</th>
                    <th className="px-4 py-2.5 text-right">Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {data.thiTheChuaXacDinhGanDay.length === 0 ? (
                    <tr><td colSpan={6} className="px-4 py-8 text-center text-slate-400">Không còn hồ sơ thi thể nào chưa xác định danh tính.</td></tr>
                  ) : (
                    data.thiTheChuaXacDinhGanDay.map((b) => (
                      <tr key={b.maHoSoThiThe} className="border-t border-slate-100 hover:bg-slate-50">
                        <td className="px-4 py-2.5 font-mono font-semibold text-slate-800">#{b.maHoSoThiThe}</td>
                        <td className="px-4 py-2.5 text-xs text-slate-600">{new Date(b.thoiGianPhatHien).toLocaleString('vi-VN')}</td>
                        <td className="px-4 py-2.5 text-slate-700">{b.diaDiem}</td>
                        <td className="px-4 py-2.5 text-slate-700">{b.gioiTinh}{b.tuoiUocLuong != null ? ` · ~${b.tuoiUocLuong} tuổi` : ''}</td>
                        <td className="px-4 py-2.5"><span className="rounded-full bg-amber-100 px-2.5 py-0.5 text-xs font-semibold text-amber-800">{b.trangThai}</span></td>
                        <td className="px-4 py-2.5 text-right space-x-2">
                          <Link to={`/bodies/${b.maHoSoThiThe}`} className="text-xs font-semibold text-blue-700 hover:underline">Chi tiết</Link>
                          <Link to={`/case-history?maHoSoThiThe=${b.maHoSoThiThe}`} className="text-xs font-semibold text-slate-600 hover:underline">Timeline</Link>
                        </td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          </section>
        </>
      )}
    </main>
  );
}

export default function ReportsPage() {
  const [activeTab, setActiveTab] = useState<'stats' | 'export'>('stats');

  return (
    <div className="space-y-4">
      <div className="mx-auto max-w-7xl px-5 pt-5 sm:px-7">
        <div className="inline-flex rounded-xl border border-slate-200 bg-white p-1 shadow-sm">
          <button
            type="button"
            onClick={() => setActiveTab('stats')}
            className={`rounded-lg px-4 py-2 text-sm font-semibold transition ${
              activeTab === 'stats' ? 'bg-[#0f2b4d] text-white' : 'text-slate-600 hover:text-slate-900'
            }`}
          >
            Thống kê chuyên đề (11.3)
          </button>
          <button
            type="button"
            onClick={() => setActiveTab('export')}
            className={`rounded-lg px-4 py-2 text-sm font-semibold transition ${
              activeTab === 'export' ? 'bg-[#0f2b4d] text-white' : 'text-slate-600 hover:text-slate-900'
            }`}
          >
            Kết xuất &amp; In báo cáo (11.4)
          </button>
        </div>
      </div>

      {activeTab === 'stats' ? <ThematicStatisticsSection /> : <div className="mx-auto max-w-7xl px-5 pb-7 sm:px-7"><ReportExportSection /></div>}
    </div>
  );
}
