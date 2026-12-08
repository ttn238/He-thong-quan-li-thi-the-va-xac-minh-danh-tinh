import React, { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../../hooks/useAuth';
import authHelper from '../../features/auth/authHelper';
import reportService from '../../services/reportService';
import type { OfficerDashboardSummary } from '../../types/Report';
import MortuaryKpiPanel from '../../components/storage/MortuaryKpiPanel';
import DashboardChartsPanel from './DashboardChartsPanel';
import LogoutButton from '../../components/common/LogoutButton';

interface OfficerDashboardProps {
  adminSlot?: React.ReactNode;
}

interface KpiCardDef {
  key: keyof Pick<
    OfficerDashboardSummary,
    | 'tinBaoChoTiepNhan'
    | 'thiTheDangXuLy'
    | 'matTichDangTim'
    | 'thiTheDaXacDinh'
    | 'tongThiThe'
    | 'viTriTrong'
    | 'xacMinhChoDuyet'
  >;
  label: string;
  sub: string;
  to: string;
  accentClass: string;
  badgeClass: string;
}

const KPI_CARDS: KpiCardDef[] = [
  {
    key: 'tinBaoChoTiepNhan',
    label: 'Tin báo chờ tiếp nhận',
    sub: 'Mới tiếp nhận từ người dân / cán bộ',
    to: '/incidents?trangThai=MoiTiepNhan',
    accentClass: 'border-l-4 border-l-blue-600',
    badgeClass: 'text-blue-700 bg-blue-50',
  },
  {
    key: 'thiTheDangXuLy',
    label: 'Thi thể đang xử lý',
    sub: 'Chưa bàn giao hoặc đóng hồ sơ',
    to: '/bodies?trangThai=DangXacMinh',
    accentClass: 'border-l-4 border-l-amber-500',
    badgeClass: 'text-amber-700 bg-amber-50',
  },
  {
    key: 'matTichDangTim',
    label: 'Mất tích đang tìm kiếm',
    sub: 'Đang tìm kiếm / có hồ sơ nghi vấn',
    to: '/missing-persons?trangThai=DangTimKiem',
    accentClass: 'border-l-4 border-l-rose-600',
    badgeClass: 'text-rose-700 bg-rose-50',
  },
  {
    key: 'thiTheDaXacDinh',
    label: 'Thi thể đã xác định danh tính',
    sub: 'Đã xác định, bàn giao hoặc đóng',
    to: '/bodies?trangThai=DaXacDinh',
    accentClass: 'border-l-4 border-l-emerald-600',
    badgeClass: 'text-emerald-700 bg-emerald-50',
  },
  {
    key: 'tongThiThe',
    label: 'Tổng số hồ sơ thi thể',
    sub: 'Toàn bộ hồ sơ trên hệ thống',
    to: '/bodies',
    accentClass: 'border-l-4 border-l-slate-700',
    badgeClass: 'text-slate-700 bg-slate-100',
  },
  {
    key: 'viTriTrong',
    label: 'Vị trí kho còn trống',
    sub: 'Ngăn lạnh sẵn sàng tiếp nhận',
    to: '/storage?trangThai=Trong',
    accentClass: 'border-l-4 border-l-teal-600',
    badgeClass: 'text-teal-700 bg-teal-50',
  },
  {
    key: 'xacMinhChoDuyet',
    label: 'Phiên xác minh chờ phê duyệt',
    sub: 'Cần cấp có thẩm quyền duyệt kết luận',
    to: '/verifications/history?trangThai=ChoDuyet',
    accentClass: 'border-l-4 border-l-purple-600',
    badgeClass: 'text-purple-700 bg-purple-50',
  },
];

export default function OfficerDashboard({ adminSlot }: OfficerDashboardProps) {
  const { user, donVi } = useAuth();
  const [summary, setSummary] = useState<OfficerDashboardSummary | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const canViewStorage = authHelper.canViewStorage();

  const loadDashboard = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await reportService.getOfficerDashboard();
      setSummary(data);
    } catch (err: any) {
      setError(err?.message || 'Không thể tải số liệu bàn làm việc từ v_BangDieuKhien.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadDashboard();
  }, [loadDashboard]);

  if (!user) return null;

  return (
    <div className="p-6 sm:p-8 max-w-7xl mx-auto space-y-6">
      {/* Banner thông tin cán bộ đang trực */}
      <div className="bg-white rounded-xl shadow-xs border border-slate-200 p-5 sm:p-6 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <div className="text-xs font-bold uppercase tracking-wider text-blue-700 mb-1">
            Bàn làm việc trung tâm (v_BangDieuKhien)
          </div>
          <h1 className="text-xl font-bold text-slate-900">
            Xin chào, {user.hoTen}
          </h1>
          <div className="text-sm text-slate-600 mt-1 flex flex-wrap items-center gap-2">
            <span className="inline-block px-2.5 py-0.5 rounded-full text-xs font-semibold bg-blue-50 text-blue-700 border border-blue-100">
              {user.tenVaiTro}
            </span>
            {donVi && <span className="text-slate-500">• {donVi}</span>}
          </div>
        </div>
        <div className="flex flex-wrap items-center gap-2">
          <button
            type="button"
            onClick={loadDashboard}
            disabled={loading}
            className="px-3.5 py-2 rounded-lg border border-slate-300 bg-white hover:bg-slate-50 text-xs font-semibold text-slate-700 disabled:opacity-50"
          >
            {loading ? 'Đang cập nhật...' : '↻ Làm mới số liệu'}
          </button>
          <LogoutButton style={{ padding: '8px 18px' }} />
        </div>
      </div>

      {error && (
        <div className="bg-red-50 border border-red-200 text-red-700 text-sm px-4 py-3 rounded-xl flex items-center justify-between">
          <span>{error}</span>
          <button onClick={loadDashboard} className="text-xs font-semibold underline">
            Thử lại
          </button>
        </div>
      )}

      {/* 7 thẻ chỉ số thống kê từ v_BangDieuKhien (click chuyển hướng đến danh sách lọc tương ứng) */}
      <section>
        <div className="flex items-center justify-between mb-3">
          <h2 className="text-sm font-bold uppercase tracking-wider text-slate-700">
            7 Chỉ số nghiệp vụ thời gian thực
          </h2>
          {summary?.thoiGianCapNhat && (
            <span className="text-xs text-slate-400">
              Cập nhật: {new Date(summary.thoiGianCapNhat).toLocaleTimeString('vi-VN')}
            </span>
          )}
        </div>
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          {KPI_CARDS.map((card) => {
            const value = summary ? summary[card.key] : 0;
            return (
              <Link
                key={card.key}
                to={card.to}
                className={`bg-white rounded-xl border border-slate-200 ${card.accentClass} p-4 hover:shadow-md hover:border-blue-400 transition group block`}
              >
                <div className="flex items-start justify-between gap-2">
                  <div className="text-xs font-bold text-slate-600 group-hover:text-blue-700 transition">
                    {card.label}
                  </div>
                  <span className={`text-[11px] font-semibold px-2 py-0.5 rounded-full ${card.badgeClass}`}>
                    Xem →
                  </span>
                </div>
                <div className="mt-2 text-3xl font-extrabold text-slate-900">
                  {loading && !summary ? '—' : value}
                </div>
                <div className="mt-1 text-xs text-slate-500">{card.sub}</div>
              </Link>
            );
          })}
        </div>
      </section>

      {/* Lối tắt nhanh (Quick Actions) */}
      <section>
        <h2 className="text-sm font-bold uppercase tracking-wider text-slate-700 mb-3">
          Lối tắt thao tác nhanh (Quick Actions)
        </h2>
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
          <Link
            to="/bodies"
            className="flex items-center gap-3 p-4 rounded-xl bg-[#0f2b4d] text-white hover:bg-slate-800 transition shadow-xs"
          >
            <span className="text-xl" aria-hidden="true">🗂️</span>
            <div>
              <div className="text-sm font-bold">Lập hồ sơ thi thể</div>
              <div className="text-xs text-amber-300">Tiếp nhận &amp; quản lý hồ sơ</div>
            </div>
          </Link>
          <Link
            to="/incidents/report"
            className="flex items-center gap-3 p-4 rounded-xl bg-blue-600 text-white hover:bg-blue-700 transition shadow-xs"
          >
            <span className="text-xl" aria-hidden="true">📢</span>
            <div>
              <div className="text-sm font-bold">Tiếp nhận tin báo</div>
              <div className="text-xs text-blue-100">Ghi nhận tin báo mới</div>
            </div>
          </Link>
          <Link
            to="/identification/matching"
            className="flex items-center gap-3 p-4 rounded-xl bg-purple-600 text-white hover:bg-purple-700 transition shadow-xs"
          >
            <span className="text-xl" aria-hidden="true">🔍</span>
            <div>
              <div className="text-sm font-bold">Chạy đối sánh AI</div>
              <div className="text-xs text-purple-100">Tìm ứng viên trùng khớp</div>
            </div>
          </Link>
          <Link
            to="/storage"
            className="flex items-center gap-3 p-4 rounded-xl bg-emerald-600 text-white hover:bg-emerald-700 transition shadow-xs"
          >
            <span className="text-xl" aria-hidden="true">🧊</span>
            <div>
              <div className="text-sm font-bold">Xem kho lưu trữ</div>
              <div className="text-xs text-emerald-100">Sơ đồ ngăn lạnh &amp; điều phối</div>
            </div>
          </Link>
        </div>
      </section>

      {/* Danh sách công việc cần xử lý ngay (Task List / Pending Approvals) */}
      <section className="bg-white rounded-xl shadow-xs border border-slate-200 overflow-hidden">
        <div className="px-5 py-4 border-b border-slate-100 flex items-center justify-between">
          <div>
            <h2 className="text-sm font-bold uppercase tracking-wider text-slate-800">
              Công việc cần xử lý ngay ({summary?.congViecCanXuLy.length ?? 0})
            </h2>
            <p className="text-xs text-slate-500 mt-0.5">
              Phiên xác minh chờ duyệt, tin báo mới tiếp nhận và hồ sơ thi thể đang xử lý
            </p>
          </div>
          <Link to="/incidents?trangThai=MoiTiepNhan" className="text-xs font-semibold text-blue-600 hover:underline">
            Xem tất cả tin báo →
          </Link>
        </div>
        <div className="divide-y divide-slate-100">
          {loading && !summary ? (
            <div className="p-6 text-center text-sm text-slate-400">Đang tải danh sách công việc...</div>
          ) : !summary || summary.congViecCanXuLy.length === 0 ? (
            <div className="p-6 text-center text-sm text-slate-400">
              Hiện không có công việc tồn đọng nào cần xử lý gấp.
            </div>
          ) : (
            summary.congViecCanXuLy.map((task, idx) => (
              <Link
                key={`${task.loai}-${idx}`}
                to={task.targetRoute}
                className="flex flex-col sm:flex-row sm:items-center justify-between gap-2 px-5 py-3.5 hover:bg-slate-50 transition"
              >
                <div className="flex items-start gap-3">
                  <span
                    className={`mt-0.5 inline-flex px-2 py-0.5 rounded text-[11px] font-bold ${
                      task.loai === 'XAC_MINH'
                        ? 'bg-purple-100 text-purple-800'
                        : task.loai === 'TIN_BAO'
                        ? 'bg-blue-100 text-blue-800'
                        : 'bg-amber-100 text-amber-800'
                    }`}
                  >
                    {task.loai === 'XAC_MINH'
                      ? 'CHỜ DUYỆT'
                      : task.loai === 'TIN_BAO'
                      ? 'TIN BÁO'
                      : 'THI THỂ'}
                  </span>
                  <div>
                    <div className="text-sm font-semibold text-slate-900">{task.tieuDe}</div>
                    <div className="text-xs text-slate-500">{task.moTa}</div>
                  </div>
                </div>
                <div className="flex items-center gap-3 text-xs text-slate-500 shrink-0">
                  <span className="px-2 py-0.5 rounded-full bg-slate-100 text-slate-700 font-medium">
                    {task.trangThai}
                  </span>
                  <span>{new Date(task.thoiGian).toLocaleString('vi-VN')}</span>
                  <span className="text-blue-600 font-semibold">Xử lý →</span>
                </div>
              </Link>
            ))
          )}
        </div>
      </section>

      {adminSlot}

      {canViewStorage && (
        <section className="bg-white rounded-xl shadow-xs border border-slate-200 p-5 sm:p-6">
          <div className="flex flex-wrap items-center justify-between gap-2 pb-3 mb-4 border-b border-slate-100">
            <h3 className="text-sm font-bold uppercase tracking-wider text-slate-800">
              Tổng quan Nhà tang lễ &amp; Kho lưu trữ
            </h3>
            <Link
              to="/storage"
              className="inline-flex items-center gap-1 text-xs font-semibold text-blue-600 hover:text-blue-700 hover:underline"
            >
              <span>Mở quản lý kho →</span>
            </Link>
          </div>
          <MortuaryKpiPanel compact />
        </section>
      )}

      {/* Biểu đồ Dashboard thống kê lãnh đạo (Task 10.14) */}
      <DashboardChartsPanel />
    </div>
  );
}
