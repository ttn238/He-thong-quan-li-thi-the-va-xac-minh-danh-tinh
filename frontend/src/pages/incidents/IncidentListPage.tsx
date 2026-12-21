import React, { useCallback, useEffect, useRef, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import incidentService from '../../services/incidentService';
import {
  INCIDENT_FILTER_STATUS_OPTIONS,
  INCIDENT_SOURCE_OPTIONS,
  PRIORITY_OPTIONS,
  type IncidentListFilterParams,
  type IncidentType,
  type PagedIncidentResult,
} from '../../types/Incident';

const PAGE_SIZE = 20;
const DEBOUNCE_MS = 300;

export const IncidentListPage: React.FC = () => {
  const [types, setTypes] = useState<IncidentType[]>([]);
  const [result, setResult] = useState<PagedIncidentResult | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [searchParams] = useSearchParams();
  const [keywordInput, setKeywordInput] = useState('');
  const [filters, setFilters] = useState<IncidentListFilterParams>(() => ({
    trangThai: searchParams.get('trangThai') || undefined,
    page: 1,
    pageSize: PAGE_SIZE,
  }));

  const requestSeqRef = useRef(0);
  const lastEmittedKeywordRef = useRef('');

  useEffect(() => {
    incidentService.getTypes().then(setTypes).catch(() => setTypes([]));
  }, []);

  useEffect(() => {
    const trimmed = keywordInput.trim();
    if (trimmed === lastEmittedKeywordRef.current) return;

    const timer = setTimeout(() => {
      lastEmittedKeywordRef.current = trimmed;
      setFilters((prev) => ({
        ...prev,
        keyword: trimmed || undefined,
        page: 1,
      }));
    }, DEBOUNCE_MS);

    return () => clearTimeout(timer);
  }, [keywordInput]);

  const fetchList = useCallback(async (f: IncidentListFilterParams) => {
    const reqId = ++requestSeqRef.current;
    setLoading(true);
    setError(null);
    try {
      const data = await incidentService.getIncidents({ ...f, pageSize: PAGE_SIZE });
      if (reqId === requestSeqRef.current) {
        setResult(data);
      }
    } catch (err: any) {
      if (reqId === requestSeqRef.current) {
        setError(err?.message || 'Không thể tải danh sách tin báo.');
      }
    } finally {
      if (reqId === requestSeqRef.current) {
        setLoading(false);
      }
    }
  }, []);

  useEffect(() => {
    void fetchList(filters);
  }, [filters, fetchList]);

  const handleReset = () => {
    lastEmittedKeywordRef.current = '';
    setKeywordInput('');
    setFilters({ page: 1, pageSize: PAGE_SIZE });
  };

  const items = result?.items ?? [];
  const totalCount = result?.totalCount ?? 0;
  const currentPage = result?.pageIndex ?? 1;
  const totalPages = result?.totalPages ?? 1;

  return (
    <div className="p-6 max-w-7xl mx-auto space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-[#0f2b4d]">Danh sách tin báo sự việc</h1>
          <p className="text-sm text-slate-500 mt-0.5">
            Tìm kiếm theo mã tin (TB...) hoặc tiêu đề; lọc theo loại tin, nguồn tin, mức độ ưu tiên và trạng thái xử lý
          </p>
        </div>
        <Link
          to="/incidents/report"
          className="rounded-lg bg-[#0f2b4d] px-4 py-2.5 text-sm font-semibold text-white hover:bg-[#173b66] transition"
        >
          + Gửi tin báo mới
        </Link>
      </div>

      {/* Bộ lọc */}
      <div className="rounded-xl border border-slate-200 bg-white p-4 shadow-xs">
        <div className="flex flex-wrap items-center gap-3">
          <input
            type="text"
            aria-label="Tìm kiếm tin báo"
            value={keywordInput}
            onChange={(e) => setKeywordInput(e.target.value)}
            placeholder="Tìm mã tin (TB000001) hoặc tiêu đề..."
            className="w-full sm:w-auto sm:min-w-[220px] sm:flex-1 rounded-lg border border-slate-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          />

          <select
            aria-label="Lọc loại tin báo"
            value={filters.maLoaiTinBao ?? ''}
            onChange={(e) =>
              setFilters((p) => ({
                ...p,
                maLoaiTinBao: e.target.value ? Number(e.target.value) : undefined,
                page: 1,
              }))
            }
            className="w-full sm:w-auto sm:min-w-[165px] rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm"
          >
            <option value="">Tất cả loại tin báo</option>
            {types.map((t) => (
              <option key={t.maLoaiTinBao} value={t.maLoaiTinBao}>
                {t.tenLoaiTinBao}
              </option>
            ))}
          </select>

          <select
            aria-label="Lọc nguồn tin"
            value={filters.nguonTin ?? ''}
            onChange={(e) =>
              setFilters((p) => ({
                ...p,
                nguonTin: e.target.value || undefined,
                page: 1,
              }))
            }
            className="w-full sm:w-auto sm:min-w-[145px] rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm"
          >
            <option value="">Tất cả nguồn tin</option>
            {INCIDENT_SOURCE_OPTIONS.map((s) => (
              <option key={s.value} value={s.value}>
                {s.label}
              </option>
            ))}
          </select>

          <select
            aria-label="Lọc mức độ ưu tiên"
            value={filters.mucDoUuTien ?? ''}
            onChange={(e) =>
              setFilters((p) => ({
                ...p,
                mucDoUuTien: e.target.value || undefined,
                page: 1,
              }))
            }
            className="w-full sm:w-auto sm:min-w-[180px] rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm"
          >
            <option value="">Tất cả mức độ ưu tiên</option>
            {PRIORITY_OPTIONS.map((p) => (
              <option key={p.value} value={p.value}>
                {p.label}
              </option>
            ))}
          </select>

          <select
            aria-label="Lọc trạng thái xử lý"
            value={filters.trangThai ?? ''}
            onChange={(e) =>
              setFilters((p) => ({
                ...p,
                trangThai: e.target.value || undefined,
                page: 1,
              }))
            }
            className="w-full sm:w-auto sm:min-w-[165px] rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm"
          >
            <option value="">Tất cả trạng thái</option>
            {INCIDENT_FILTER_STATUS_OPTIONS.map((st) => (
              <option key={st.value} value={st.value}>
                {st.label}
              </option>
            ))}
          </select>

          <button
            type="button"
            onClick={handleReset}
            className="shrink-0 rounded-lg border border-slate-300 bg-slate-50 px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-100"
          >
            Đặt lại
          </button>
        </div>
      </div>

      {error && (
        <div role="alert" className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
          {error}
        </div>
      )}

      <div className="flex items-center justify-between text-sm text-slate-600">
        <span>
          {loading ? 'Đang tải...' : `Tìm thấy ${totalCount.toLocaleString('vi-VN')} tin báo`}
        </span>
        {totalPages > 1 && (
          <span className="tabular-nums">
            Trang {currentPage} / {totalPages}
          </span>
        )}
      </div>

      {/* Bảng danh sách */}
      <div className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-xs">
        <div className="overflow-x-auto">
          <table className="min-w-full divide-y divide-slate-200 text-sm">
            <thead className="bg-slate-800 text-left text-xs font-semibold uppercase text-white">
              <tr>
                <th className="px-4 py-3">Mã tin</th>
                <th className="px-4 py-3">Loại tin</th>
                <th className="px-4 py-3">Tiêu đề &amp; Địa điểm</th>
                <th className="px-4 py-3 whitespace-nowrap">Nguồn tin</th>
                <th className="px-4 py-3 whitespace-nowrap">Người báo</th>
                <th className="px-4 py-3 whitespace-nowrap">Thời gian xảy ra</th>
                <th className="px-4 py-3 whitespace-nowrap">Ưu tiên</th>
                <th className="px-4 py-3 whitespace-nowrap">Trạng thái</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {loading ? (
                <tr>
                  <td colSpan={8} className="px-4 py-10 text-center text-slate-500">
                    Đang tải danh sách tin báo...
                  </td>
                </tr>
              ) : items.length === 0 ? (
                <tr>
                  <td colSpan={8} className="px-4 py-12 text-center text-slate-500">
                    Không có tin báo nào phù hợp với điều kiện lọc.
                  </td>
                </tr>
              ) : (
                items.map((item) => {
                  const prioMeta = PRIORITY_OPTIONS.find((p) => p.value === item.mucDoUuTien);
                  const statusMeta = INCIDENT_FILTER_STATUS_OPTIONS.find((s) => s.value === item.trangThai);
                  return (
                    <tr key={item.maTinBao} className="hover:bg-slate-50">
                      <td className="px-4 py-3 font-mono text-xs font-bold text-[#0f2b4d]">
                        <Link to={`/incidents/${item.maTinBao}`} className="hover:text-blue-600 hover:underline">
                          {item.maTin}
                        </Link>
                      </td>
                      <td className="px-4 py-3 text-slate-700">{item.tenLoaiTinBao}</td>
                      <td className="px-4 py-3">
                        <Link
                          to={`/incidents/${item.maTinBao}`}
                          className="font-semibold text-slate-900 hover:text-blue-600 hover:underline block"
                        >
                          {item.tieuDe}
                        </Link>
                        <div className="text-xs text-slate-500 truncate max-w-xs" title={item.diaDiem}>
                          {item.diaDiem}
                        </div>
                      </td>
                      <td className="px-4 py-3 text-xs font-medium text-slate-700">
                        {item.nhanNguonTin}
                      </td>
                      <td className="px-4 py-3 text-xs text-slate-700">
                        <div>{item.hoTenNguoiBao || 'Ẩn danh'}</div>
                        {item.soDienThoaiNguoiBao && (
                          <div className="text-slate-500 tabular-nums">{item.soDienThoaiNguoiBao}</div>
                        )}
                      </td>
                      <td className="px-4 py-3 text-xs text-slate-600 tabular-nums">
                        {new Date(item.thoiGianXayRa).toLocaleString('vi-VN', {
                          dateStyle: 'short',
                          timeStyle: 'short',
                        })}
                      </td>
                      <td className="px-4 py-3 whitespace-nowrap">
                        <span
                          className={`inline-flex items-center whitespace-nowrap rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                            prioMeta?.badgeClass ?? 'bg-slate-100 text-slate-700'
                          }`}
                        >
                          {item.nhanMucDoUuTien}
                        </span>
                      </td>
                      <td className="px-4 py-3 whitespace-nowrap">
                        <span
                          className={`inline-flex items-center whitespace-nowrap rounded-full border px-2.5 py-0.5 text-xs font-semibold ${
                            statusMeta?.badgeClass ?? 'bg-slate-100 text-slate-700 border-slate-200'
                          }`}
                        >
                          {item.nhanTrangThai}
                        </span>
                      </td>
                    </tr>
                  );
                })
              )}
            </tbody>
          </table>
        </div>

        {totalPages > 1 && (
          <div className="flex items-center justify-between border-t border-slate-200 px-4 py-3 text-xs text-slate-600">
            <span className="tabular-nums">
              Trang {currentPage} / {totalPages}
            </span>
            <div className="flex gap-2">
              <button
                type="button"
                disabled={currentPage <= 1 || loading}
                onClick={() => setFilters((p) => ({ ...p, page: (p.page || 1) - 1 }))}
                className="rounded border border-slate-300 bg-white px-3 py-1.5 disabled:opacity-50"
              >
                ◀ Trang trước
              </button>
              <button
                type="button"
                disabled={currentPage >= totalPages || loading}
                onClick={() => setFilters((p) => ({ ...p, page: (p.page || 1) + 1 }))}
                className="rounded border border-slate-300 bg-white px-3 py-1.5 disabled:opacity-50"
              >
                Trang sau ▶
              </button>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default IncidentListPage;
