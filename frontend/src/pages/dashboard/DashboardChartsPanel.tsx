import React, { useCallback, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import reportService from '../../services/reportService';
import type {
  BodyStatusSlice,
  DashboardChartsData,
  MonthlyTrendPoint,
  ZoneOccupancyBar,
} from '../../types/Report';

function polarToCartesian(cx: number, cy: number, r: number, angleDeg: number) {
  const rad = ((angleDeg - 90) * Math.PI) / 180;
  return { x: cx + r * Math.cos(rad), y: cy + r * Math.sin(rad) };
}

function describeArc(cx: number, cy: number, r: number, startAngle: number, endAngle: number): string {
  const sweep = endAngle - startAngle;
  if (sweep >= 359.99) {
    return `M ${cx} ${cy - r} A ${r} ${r} 0 1 1 ${cx - 0.01} ${cy - r} Z`;
  }
  const start = polarToCartesian(cx, cy, r, endAngle);
  const end = polarToCartesian(cx, cy, r, startAngle);
  const largeArcFlag = sweep <= 180 ? '0' : '1';
  return `M ${cx} ${cy} L ${start.x} ${start.y} A ${r} ${r} 0 ${largeArcFlag} 0 ${end.x} ${end.y} Z`;
}

const DashboardChartsPanel: React.FC = () => {
  const navigate = useNavigate();
  const currentYear = new Date().getFullYear();
  const [year, setYear] = useState<number>(currentYear);
  const [data, setData] = useState<DashboardChartsData | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Hover tooltip states
  const [hoveredMonth, setHoveredMonth] = useState<MonthlyTrendPoint | null>(null);
  const [hoveredSlice, setHoveredSlice] = useState<BodyStatusSlice | null>(null);
  const [hoveredZone, setHoveredZone] = useState<ZoneOccupancyBar | null>(null);

  const loadData = useCallback(async (targetYear: number) => {
    setLoading(true);
    setError(null);
    try {
      const res = await reportService.getDashboardCharts(targetYear);
      setData(res);
    } catch (err: any) {
      setData(null);
      setError(err?.message || 'Không thể tải dữ liệu biểu đồ Dashboard.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData(year);
  }, [year, loadData]);

  const yearOptions = [currentYear - 2, currentYear - 1, currentYear, currentYear + 1];

  return (
    <section className="mt-8 space-y-5">
      {/* Header + chọn năm */}
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h3 className="text-base font-bold text-slate-900">
            Biểu đồ Thống kê &amp; Chỉ đạo Điều hành
          </h3>
          <p className="text-xs text-slate-500">
            Số liệu truy vấn trực tiếp từ CSDL — rê chuột vào từng cột, lát tròn hoặc thanh ngang để xem chi tiết
          </p>
        </div>

        <div className="flex items-center gap-2">
          <label className="text-xs font-semibold text-slate-600">Năm:</label>
          <select
            value={year}
            onChange={(e) => setYear(Number(e.target.value))}
            className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-800"
          >
            {yearOptions.map((y) => (
              <option key={y} value={y}>
                {y}
              </option>
            ))}
          </select>
          <button
            type="button"
            onClick={() => loadData(year)}
            disabled={loading}
            className="rounded-lg bg-[#0f2b4d] px-3.5 py-1.5 text-xs font-semibold text-white hover:bg-[#173d6d] disabled:opacity-50 whitespace-nowrap"
          >
            Làm mới
          </button>
          <button
            type="button"
            onClick={() => navigate('/reports')}
            className="rounded-lg border border-[#0f2b4d] bg-white px-3.5 py-1.5 text-xs font-semibold text-[#0f2b4d] hover:bg-slate-50 whitespace-nowrap cursor-pointer"
          >
            Xuất báo cáo
          </button>
        </div>
      </div>

      {error && (
        <div className="rounded-xl border border-amber-200 bg-amber-50 px-4 py-3 text-xs text-amber-800">
          {error}
        </div>
      )}

      {loading && !data && (
        <div className="rounded-xl border border-slate-200 bg-white p-10 text-center text-sm text-slate-500">
          Đang tải dữ liệu biểu đồ thống kê...
        </div>
      )}

      {data && (
        <>
          {/* KPI Strip */}
          <div className="grid grid-cols-2 gap-3 sm:grid-cols-4">
            <div className="rounded-xl border border-slate-200 bg-white p-4 shadow-xs">
              <p className="text-xs font-medium text-slate-500">Tin báo năm {data.nam}</p>
              <p className="mt-1.5 text-2xl font-bold tabular-nums text-blue-600">{data.tongTinBaoNam}</p>
            </div>
            <div className="rounded-xl border border-slate-200 bg-white p-4 shadow-xs">
              <p className="text-xs font-medium text-slate-500">Thi thể tiếp nhận ({data.nam})</p>
              <p className="mt-1.5 text-2xl font-bold tabular-nums text-amber-600">{data.tongThiTheNam}</p>
            </div>
            <div className="rounded-xl border border-slate-200 bg-white p-4 shadow-xs">
              <p className="text-xs font-medium text-slate-500">Xác minh thành công ({data.nam})</p>
              <p className="mt-1.5 text-2xl font-bold tabular-nums text-emerald-600">
                {data.tongXacMinhThanhCongNam}
              </p>
            </div>
            <div className="rounded-xl border border-slate-200 bg-white p-4 shadow-xs">
              <p className="text-xs font-medium text-slate-500">Tổng hồ sơ thi thể</p>
              <p className="mt-1.5 text-2xl font-bold tabular-nums text-slate-900">{data.tongHoSoThiThe}</p>
            </div>
          </div>

          {/* Biểu đồ 1: Cột / Đường 12 tháng */}
          <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
            <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
              <h4 className="text-sm font-bold text-slate-900">
                1. Thống kê Tin báo, Thi thể tiếp nhận &amp; Xác minh thành công theo tháng ({data.nam})
              </h4>
              <div className="flex flex-wrap items-center gap-4 text-xs text-slate-600">
                <span className="flex items-center gap-1.5">
                  <span className="inline-block h-3 w-3 rounded-xs bg-blue-600" /> Tin báo
                </span>
                <span className="flex items-center gap-1.5">
                  <span className="inline-block h-3 w-3 rounded-xs bg-amber-500" /> Thi thể tiếp nhận
                </span>
                <span className="flex items-center gap-1.5">
                  <span className="inline-block h-3 w-3 rounded-full bg-emerald-500" /> Xác minh thành công
                </span>
              </div>
            </div>

            {/* Tooltip cố định mượt khi hover tháng */}
            <div className="mb-2 min-h-[26px]">
              {hoveredMonth ? (
                <div className="inline-flex flex-wrap items-center gap-3 rounded-lg bg-slate-900 px-3 py-1 text-xs text-white shadow">
                  <span className="font-bold">Tháng {hoveredMonth.thang}/{data.nam}:</span>
                  <span className="text-blue-300">Tin báo: {hoveredMonth.soTinBao}</span>
                  <span className="text-amber-300">Thi thể: {hoveredMonth.soThiTheTiepNhan}</span>
                  <span className="text-emerald-300">
                    Xác minh thành công: {hoveredMonth.soXacMinhThanhCong}
                  </span>
                </div>
              ) : (
                <span className="text-xs text-slate-400">
                  Rê chuột vào từng tháng để xem chi tiết số liệu.
                </span>
              )}
            </div>

            {(() => {
              const pts = data.thongKeTheoThang;
              const maxVal = Math.max(
                1,
                ...pts.map((p) => Math.max(p.soTinBao, p.soThiTheTiepNhan, p.soXacMinhThanhCong))
              );
              const w = 720;
              const h = 230;
              const padL = 36;
              const padR = 16;
              const padT = 16;
              const padB = 28;
              const plotW = w - padL - padR;
              const plotH = h - padT - padB;
              const slotW = plotW / 12;

              const linePoints = pts
                .map((p, i) => {
                  const cx = padL + i * slotW + slotW / 2;
                  const cy = padT + plotH - (p.soXacMinhThanhCong / maxVal) * plotH;
                  return `${cx},${cy}`;
                })
                .join(' ');

              return (
                <svg viewBox={`0 0 ${w} ${h}`} className="w-full h-auto overflow-visible">
                  {[0, 0.25, 0.5, 0.75, 1].map((ratio) => {
                    const y = padT + plotH * (1 - ratio);
                    const val = Math.round(maxVal * ratio);
                    return (
                      <g key={ratio}>
                        <line x1={padL} y1={y} x2={w - padR} y2={y} stroke="#e2e8f0" strokeWidth={1} />
                        <text x={padL - 6} y={y + 3} textAnchor="end" fontSize={10} fill="#64748b">
                          {val}
                        </text>
                      </g>
                    );
                  })}

                  {pts.map((p, i) => {
                    const x0 = padL + i * slotW;
                    const cx = x0 + slotW / 2;
                    const barW = Math.min(14, slotW * 0.28);
                    const h1 = (p.soTinBao / maxVal) * plotH;
                    const h2 = (p.soThiTheTiepNhan / maxVal) * plotH;
                    const isHover = hoveredMonth?.thang === p.thang;

                    return (
                      <g
                        key={p.thang}
                        onMouseEnter={() => setHoveredMonth(p)}
                        onMouseLeave={() => setHoveredMonth(null)}
                        className="cursor-pointer"
                      >
                        <rect
                          x={x0}
                          y={padT}
                          width={slotW}
                          height={plotH}
                          fill={isHover ? 'rgba(37, 99, 235, 0.08)' : 'transparent'}
                        />
                        <rect
                          x={cx - barW - 1.5}
                          y={padT + plotH - h1}
                          width={barW}
                          height={h1}
                          rx={2}
                          fill="#2563eb"
                        />
                        {p.soTinBao > 0 && (
                          <text
                            x={cx - barW / 2 - 1.5}
                            y={padT + plotH - h1 - 3}
                            textAnchor="middle"
                            fontSize={8.5}
                            fontWeight={600}
                            fill="#1d4ed8"
                          >
                            {p.soTinBao}
                          </text>
                        )}
                        <rect
                          x={cx + 1.5}
                          y={padT + plotH - h2}
                          width={barW}
                          height={h2}
                          rx={2}
                          fill="#f59e0b"
                        />
                        {p.soThiTheTiepNhan > 0 && (
                          <text
                            x={cx + barW / 2 + 1.5}
                            y={padT + plotH - h2 - 3}
                            textAnchor="middle"
                            fontSize={8.5}
                            fontWeight={600}
                            fill="#b45309"
                          >
                            {p.soThiTheTiepNhan}
                          </text>
                        )}
                        <text
                          x={cx}
                          y={h - 8}
                          textAnchor="middle"
                          fontSize={10}
                          fontWeight={isHover ? 700 : 500}
                          fill={isHover ? '#0f2b4d' : '#64748b'}
                        >
                          {p.nhanThang}
                        </text>
                      </g>
                    );
                  })}

                  <polyline
                    fill="none"
                    stroke="#10b981"
                    strokeWidth={2.4}
                    points={linePoints}
                    pointerEvents="none"
                  />
                  {pts.map((p, i) => {
                    const cx = padL + i * slotW + slotW / 2;
                    const cy = padT + plotH - (p.soXacMinhThanhCong / maxVal) * plotH;
                    return (
                      <circle
                        key={`dot-${p.thang}`}
                        cx={cx}
                        cy={cy}
                        r={hoveredMonth?.thang === p.thang ? 5 : 3.5}
                        fill="#10b981"
                        stroke="#ffffff"
                        strokeWidth={1.5}
                        pointerEvents="none"
                      />
                    );
                  })}
                </svg>
              );
            })()}
          </div>

          {/* Hàng dưới: Biểu đồ 2 (Tròn) + Biểu đồ 3 (Thanh ngang Khu vực) */}
          <div className="grid grid-cols-1 gap-5 lg:grid-cols-2">
            {/* Biểu đồ 2: Tròn phân bổ trạng thái hồ sơ thi thể */}
            <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
              <h4 className="mb-2 text-sm font-bold text-slate-900">
                2. Tỷ lệ phân bổ trạng thái hồ sơ thi thể
              </h4>
              <div className="mb-3 min-h-[24px]">
                {hoveredSlice ? (
                  <span className="inline-block rounded-lg bg-slate-900 px-3 py-1 text-xs text-white shadow">
                    {hoveredSlice.nhanTrangThai}: <strong>{hoveredSlice.soLuong}</strong> hồ sơ (
                    {hoveredSlice.tyLePhanTram}%)
                  </span>
                ) : (
                  <span className="text-xs text-slate-400">
                    Rê chuột vào từng lát biểu đồ tròn để xem chi tiết.
                  </span>
                )}
              </div>

              <div className="flex flex-col items-center gap-5 sm:flex-row">
                {(() => {
                  const total = data.tongHoSoThiThe;
                  let angle = 0;
                  return (
                    <svg viewBox="0 0 180 180" className="h-44 w-44 shrink-0">
                      {total === 0 ? (
                        <circle cx={90} cy={90} r={74} fill="#e2e8f0" />
                      ) : (
                        data.phanBoTrangThaiThiThe
                          .filter((s) => s.soLuong > 0)
                          .map((s) => {
                            const sweep = (s.soLuong / total) * 360;
                            const start = angle;
                            const end = angle + sweep;
                            angle = end;
                            const isHover = hoveredSlice?.trangThai === s.trangThai;
                            return (
                              <path
                                key={s.trangThai}
                                d={describeArc(90, 90, isHover ? 78 : 74, start, end)}
                                fill={s.mauHex}
                                className="cursor-pointer transition-all"
                                onMouseEnter={() => setHoveredSlice(s)}
                                onMouseLeave={() => setHoveredSlice(null)}
                              />
                            );
                          })
                      )}
                      <circle cx={90} cy={90} r={42} fill="#ffffff" />
                      <text x={90} y={88} textAnchor="middle" fontSize={20} fontWeight={700} fill="#0f2b4d">
                        {total}
                      </text>
                      <text x={90} y={106} textAnchor="middle" fontSize={10} fill="#64748b">
                        hồ sơ
                      </text>
                    </svg>
                  );
                })()}

                <ul className="flex-1 space-y-2 text-xs w-full">
                  {data.phanBoTrangThaiThiThe.map((s) => (
                    <li
                      key={s.trangThai}
                      onMouseEnter={() => setHoveredSlice(s)}
                      onMouseLeave={() => setHoveredSlice(null)}
                      className={`flex items-center justify-between rounded-lg px-2.5 py-1.5 cursor-pointer transition ${
                        hoveredSlice?.trangThai === s.trangThai ? 'bg-slate-100' : ''
                      }`}
                    >
                      <span className="flex items-center gap-2 font-medium text-slate-700">
                        <span
                          className="inline-block h-3 w-3 rounded-xs shrink-0"
                          style={{ backgroundColor: s.mauHex }}
                        />
                        {s.nhanTrangThai}
                      </span>
                      <span className="font-semibold text-slate-900">
                        {s.soLuong} ({s.tyLePhanTram}%)
                      </span>
                    </li>
                  ))}
                </ul>
              </div>
            </div>

            {/* Biểu đồ 3: Thanh ngang tỷ lệ lấp đầy kho theo Khu vực */}
            <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
              <h4 className="mb-2 text-sm font-bold text-slate-900">
                3. Tỷ lệ lấp đầy công suất kho lưu trữ theo Khu vực
              </h4>
              <div className="mb-3 min-h-[24px]">
                {hoveredZone ? (
                  <span className="inline-block rounded-lg bg-slate-900 px-3 py-1 text-xs text-white shadow">
                    Khu {hoveredZone.khu}: Đang chứa{' '}
                    <strong>
                      {hoveredZone.dangChua}/{hoveredZone.tongSucChua}
                    </strong>{' '}
                    — Còn trống <strong>{hoveredZone.conTrong}</strong> ({hoveredZone.tyLeLapDay}%)
                  </span>
                ) : (
                  <span className="text-xs text-slate-400">
                    Rê chuột vào từng khu vực để xem chi tiết công suất &amp; chỗ trống.
                  </span>
                )}
              </div>

              {data.congSuatTheoKhu.length === 0 ? (
                <p className="py-8 text-center text-xs text-slate-400">
                  Chưa có dữ liệu khu vực lưu trữ.
                </p>
              ) : (
                <div className="space-y-3.5">
                  {data.congSuatTheoKhu.map((z) => {
                    const pct = Math.min(100, Math.max(0, z.tyLeLapDay));
                    const barColor =
                      pct >= 85 ? 'bg-red-600' : pct >= 60 ? 'bg-amber-500' : 'bg-teal-600';
                    const isHover = hoveredZone?.khu === z.khu;
                    return (
                      <div
                        key={z.khu}
                        onMouseEnter={() => setHoveredZone(z)}
                        onMouseLeave={() => setHoveredZone(null)}
                        className={`rounded-lg p-2 transition cursor-pointer ${
                          isHover ? 'bg-slate-50 ring-1 ring-slate-200' : ''
                        }`}
                      >
                        <div className="mb-1 flex items-center justify-between text-xs">
                          <span className="font-bold text-slate-800">Khu {z.khu}</span>
                          <span className="text-slate-600">
                            {z.dangChua}/{z.tongSucChua} chỗ ({z.tyLeLapDay}%)
                          </span>
                        </div>
                        <div className="h-3.5 w-full overflow-hidden rounded-full bg-slate-100">
                          <div
                            className={`h-full rounded-full transition-all ${barColor}`}
                            style={{ width: `${pct}%` }}
                          />
                        </div>
                      </div>
                    );
                  })}
                </div>
              )}
            </div>
          </div>
        </>
      )}
    </section>
  );
};

export default DashboardChartsPanel;
