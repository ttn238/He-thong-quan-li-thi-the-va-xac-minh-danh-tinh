import { useCallback, useEffect, useState, type FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { ApiError } from '../../services/api';
import reportService from '../../services/reportService';
import type { CountBreakdownItem, ThematicStatisticsData } from '../../types/Report';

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

export default function ReportsPage() {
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
