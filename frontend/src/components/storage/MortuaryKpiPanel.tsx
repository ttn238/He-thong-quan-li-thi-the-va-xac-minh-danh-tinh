import React, { useCallback, useEffect, useState } from 'react';
import storageService from '../../services/storageService';
import type { MortuarySummary } from '../../types/StorageLocation';

interface MortuaryKpiPanelProps {
  /** Dữ liệu truyền từ component cha (nếu muốn đồng bộ với CRUD). Nếu bỏ trống, component tự tải. */
  summary?: MortuarySummary | null;
  loading?: boolean;
  error?: string | null;
  onRefresh?: () => void;
  selectedZone?: string;
  onSelectZone?: (khu: string) => void;
  compact?: boolean;
}

function getStatusStyles(mucDo: MortuarySummary['mucDoCanhBao']) {
  if (mucDo === 'DaDay') {
    return {
      badgeBg: 'bg-red-50 text-red-700 border-red-200',
      barColor: 'bg-red-600',
      textColor: 'text-red-700',
      label: 'Đã đầy 100%',
    };
  }
  if (mucDo === 'CanhBao') {
    return {
      badgeBg: 'bg-amber-50 text-amber-700 border-amber-200',
      barColor: 'bg-amber-500',
      textColor: 'text-amber-700',
      label: 'Sắp đầy (>= 80%)',
    };
  }
  return {
    badgeBg: 'bg-emerald-50 text-emerald-700 border-emerald-200',
    barColor: 'bg-emerald-500',
    textColor: 'text-emerald-700',
    label: 'Công suất ổn định',
  };
}

export const MortuaryKpiPanel: React.FC<MortuaryKpiPanelProps> = ({
  summary: externalSummary,
  loading: externalLoading,
  error: externalError,
  onRefresh,
  selectedZone,
  onSelectZone,
  compact = false,
}) => {
  const isControlled = externalSummary !== undefined;

  const [internalSummary, setInternalSummary] = useState<MortuarySummary | null>(null);
  const [internalLoading, setInternalLoading] = useState<boolean>(!isControlled);
  const [internalError, setInternalError] = useState<string | null>(null);

  const loadOverview = useCallback(async () => {
    setInternalLoading(true);
    setInternalError(null);
    try {
      const data = await storageService.getOverview();
      setInternalSummary(data);
    } catch (err: any) {
      setInternalError(err?.message || 'Không thể tải báo cáo công suất kho lưu trữ.');
    } finally {
      setInternalLoading(false);
    }
  }, []);

  useEffect(() => {
    if (!isControlled) {
      loadOverview();
    }
  }, [isControlled, loadOverview]);

  const summary = isControlled ? externalSummary ?? null : internalSummary;
  const loading = isControlled ? Boolean(externalLoading) : internalLoading;
  const error = isControlled ? externalError ?? null : internalError;
  const handleRefresh = onRefresh ?? loadOverview;

  const statusStyle = getStatusStyles(summary?.mucDoCanhBao ?? 'BinhThuong');
  const fullZones = summary?.chiTietTheoKhu.filter((z) => z.daDay) ?? [];
  const kpiCardClass = compact
    ? 'bg-slate-50/75 p-4 rounded-xl border border-slate-200/90 hover:border-slate-300 transition-colors flex flex-col justify-between'
    : 'bg-white p-4 rounded-xl shadow-xs border border-slate-200 hover:border-slate-300 transition-colors flex flex-col justify-between';

  return (
    <div className="space-y-4">
      {/* Header nhỏ + nút làm mới */}
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div className="flex flex-wrap items-center gap-2.5">
          <h2 className="text-xs font-bold uppercase tracking-wider text-slate-700">
            Bảng điều khiển công suất kho lưu trữ
          </h2>
          {summary && (
            <span className={`inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-xs font-semibold border ${statusStyle.badgeBg}`}>
              <span className={`w-1.5 h-1.5 rounded-full ${statusStyle.barColor}`} aria-hidden="true" />
              {statusStyle.label}
            </span>
          )}
        </div>

        <div className="flex items-center gap-3 text-xs text-slate-500">
          {summary?.thoiGianCapNhat && (
            <span className="tabular-nums">
              Cập nhật: {new Date(summary.thoiGianCapNhat).toLocaleTimeString('vi-VN')}
            </span>
          )}
          <button
            type="button"
            onClick={handleRefresh}
            disabled={loading}
            className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg border border-slate-200 bg-white hover:bg-slate-50 hover:border-slate-300 text-slate-700 font-medium transition cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed"
          >
            <svg
              className={`w-3.5 h-3.5 ${loading ? 'animate-spin' : ''}`}
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth={1.9}
              strokeLinecap="round"
              strokeLinejoin="round"
              aria-hidden="true"
            >
              <path d="M21 12a9 9 0 1 1-2.64-6.36" />
              <path d="M21 3v6h-6" />
            </svg>
            {loading ? 'Đang cập nhật...' : 'Làm mới'}
          </button>
        </div>
      </div>

      {error && (
        <div className="bg-red-50 border border-red-200 text-red-700 text-sm px-4 py-3 rounded-xl flex items-center justify-between">
          <span>{error}</span>
          <button
            type="button"
            onClick={handleRefresh}
            className="text-xs font-semibold underline hover:text-red-900"
          >
            Thử lại
          </button>
        </div>
      )}

      {/* 5 Thẻ KPI tổng quan */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-3.5">
        {/* KPI 1: Khu vực & Tủ */}
        <div className={kpiCardClass}>
          <div>
            <div className="flex items-center gap-2">
              <span className="w-2 h-2 rounded-full bg-slate-800 shrink-0" aria-hidden="true" />
              <p className="text-xs font-semibold text-slate-600 uppercase tracking-wider">Khu vực &amp; Tủ</p>
            </div>
            <p className="text-2xl font-bold text-slate-900 mt-2 tabular-nums">
              {loading && !summary ? '...' : `${summary?.tongSoKhuVuc ?? 0} khu / ${summary?.tongSoTu ?? 0} tủ`}
            </p>
          </div>
          <p className="text-xs text-slate-500 mt-2">Phân cấp vật lý nhà xác</p>
        </div>

        {/* KPI 2: Tổng số ngăn & sức chứa */}
        <div className={kpiCardClass}>
          <div>
            <div className="flex items-center gap-2">
              <span className="w-2 h-2 rounded-full bg-blue-600 shrink-0" aria-hidden="true" />
              <p className="text-xs font-semibold text-slate-600 uppercase tracking-wider">Tổng số ngăn</p>
            </div>
            <p className="text-2xl font-bold text-blue-700 mt-2 tabular-nums">
              {loading && !summary ? '...' : summary?.tongSoNgan ?? 0}
            </p>
          </div>
          <p className="text-xs text-slate-500 mt-2 tabular-nums">
            Tổng sức chứa: <span className="font-semibold text-slate-700">{summary?.tongSucChua ?? 0}</span> thi thể
          </p>
        </div>

        {/* KPI 3: Ngăn đang dùng & Thi thể đang lưu giữ */}
        <div className={kpiCardClass}>
          <div>
            <div className="flex items-center gap-2">
              <span className="w-2 h-2 rounded-full bg-amber-500 shrink-0" aria-hidden="true" />
              <p className="text-xs font-semibold text-slate-600 uppercase tracking-wider">Ngăn đang dùng</p>
            </div>
            <p className="text-2xl font-bold text-amber-600 mt-2 tabular-nums">
              {loading && !summary ? '...' : summary?.soNganDangDung ?? 0}
            </p>
          </div>
          <p className="text-xs text-slate-500 mt-2 tabular-nums">
            Đang lưu giữ: <span className="font-semibold text-slate-700">{summary?.soLuongThiTheDangLuuGiu ?? 0}</span> thi thể
          </p>
        </div>

        {/* KPI 4: Ngăn còn trống */}
        <div className={kpiCardClass}>
          <div>
            <div className="flex items-center gap-2">
              <span className="w-2 h-2 rounded-full bg-emerald-500 shrink-0" aria-hidden="true" />
              <p className="text-xs font-semibold text-slate-600 uppercase tracking-wider">Ngăn còn trống</p>
            </div>
            <p className="text-2xl font-bold text-emerald-600 mt-2 tabular-nums">
              {loading && !summary ? '...' : summary?.soNganConTrong ?? 0}
            </p>
          </div>
          <p className="text-xs text-slate-500 mt-2 tabular-nums">
            Khả dụng: <span className="font-semibold text-slate-700">{summary?.soChoConTrong ?? 0}</span> chỗ trống
          </p>
        </div>

        {/* KPI 5: Tỷ lệ lấp đầy (%) */}
        <div className={kpiCardClass}>
          <div>
            <div className="flex items-center justify-between gap-2">
              <div className="flex items-center gap-2">
                <span className={`w-2 h-2 rounded-full shrink-0 ${statusStyle.barColor}`} aria-hidden="true" />
                <p className="text-xs font-semibold text-slate-600 uppercase tracking-wider">Tỷ lệ lấp đầy</p>
              </div>
              <span className={`text-xs font-bold tabular-nums ${statusStyle.textColor}`}>
                {summary?.soLuongThiTheDangLuuGiu ?? 0}/{summary?.tongSucChua ?? 0}
              </span>
            </div>
            <p className={`text-2xl font-bold mt-2 tabular-nums ${statusStyle.textColor}`}>
              {loading && !summary ? '...' : `${summary?.tiLeLapDay ?? 0}%`}
            </p>
          </div>
          <div className="w-full h-2 bg-slate-200/80 rounded-full overflow-hidden mt-3">
            <div
              className={`h-full rounded-full transition-all duration-300 ${statusStyle.barColor}`}
              style={{ width: `${Math.min(100, Math.max(0, summary?.tiLeLapDay ?? 0))}%` }}
            />
          </div>
        </div>
      </div>

      {/* Banner cảnh báo nếu có khu vực đầy 100% hoặc kho >= 80% */}
      {summary && (fullZones.length > 0 || summary.tiLeLapDay >= 80) && (
        <div
          className={`px-4 py-2.5 rounded-xl border text-xs font-semibold flex items-center gap-2 ${
            fullZones.length > 0 || summary.daDay
              ? 'bg-red-50 border-red-200 text-red-700'
              : 'bg-amber-50 border-amber-200 text-amber-800'
          }`}
        >
          <span>
            {summary.daDay
              ? '⛔ CẢNH BÁO: Toàn bộ kho lưu trữ đã đầy 100% dung lượng! Không còn ngăn trống tiếp nhận.'
              : fullZones.length > 0
                ? `⛔ CẢNH BÁO: Có ${fullZones.length} khu vực đã đầy 100% (${fullZones.map((z) => z.khu).join(', ')}). Vui lòng điều phối sang khu vực còn trống.`
                : `⚠️ CẢNH BÁO: Tỷ lệ lấp đầy toàn kho đạt ${summary.tiLeLapDay}% (chỉ còn ${summary.soNganConTrong} ngăn trống).`}
          </span>
        </div>
      )}

      {/* Phân bố công suất theo từng khu vực */}
      {!compact && summary && summary.chiTietTheoKhu.length > 0 && (
        <div className="bg-white p-4 rounded-xl shadow-xs border border-slate-200">
          <div className="flex items-center justify-between mb-3">
            <h3 className="text-xs font-bold uppercase tracking-wider text-slate-600">
              Công suất theo khu vực ({summary.chiTietTheoKhu.length} khu)
            </h3>
            {onSelectZone && selectedZone && (
              <button
                type="button"
                onClick={() => onSelectZone('')}
                className="text-xs font-semibold text-blue-600 hover:underline"
              >
                Bỏ lọc khu ({selectedZone})
              </button>
            )}
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
            {summary.chiTietTheoKhu.map((z) => {
              const zStyle = getStatusStyles(z.mucDoCanhBao);
              const isSelected = selectedZone === z.khu;
              return (
                <button
                  key={z.khu}
                  type="button"
                  onClick={() => onSelectZone?.(isSelected ? '' : z.khu)}
                  className={`text-left p-3 rounded-lg border transition ${
                    onSelectZone ? 'cursor-pointer hover:shadow-xs' : 'cursor-default'
                  } ${
                    isSelected
                      ? 'border-blue-500 bg-blue-50/40 ring-1 ring-blue-500'
                      : 'border-slate-200 bg-slate-50/50 hover:bg-white'
                  }`}
                >
                  <div className="flex items-center justify-between gap-2">
                    <span className="font-bold text-sm text-slate-900 truncate">{z.khu}</span>
                    <span className={`text-xs font-bold ${zStyle.textColor}`}>{z.tiLeLapDay}%</span>
                  </div>
                  <div className="text-xs text-slate-500 mt-1 flex items-center justify-between">
                    <span>{z.tongSoTu} tủ • {z.tongSoNgan} ngăn</span>
                    <span>
                      <strong className="text-slate-700">{z.dangChua}</strong>/{z.tongSucChua} chỗ
                    </span>
                  </div>
                  <div className="w-full h-1.5 bg-slate-200 rounded-full overflow-hidden mt-2">
                    <div
                      className={`h-full ${zStyle.barColor}`}
                      style={{ width: `${Math.min(100, Math.max(0, z.tiLeLapDay))}%` }}
                    />
                  </div>
                </button>
              );
            })}
          </div>
        </div>
      )}
    </div>
  );
};

export default MortuaryKpiPanel;

