import React, { useState, useEffect, useCallback, useRef } from 'react';
import { useSearchParams } from 'react-router-dom';
import { MissingPerson, MissingPersonFilterParams, STATUS_OPTIONS, PagedMissingPersonResult } from '../../types/MissingPerson';
import { missingPersonService } from '../../services/missingPersonService';
import authHelper from '../../features/auth/authHelper';
import MissingPersonFilterDrawer from './MissingPersonFilterDrawer';
import MissingPersonDetailModal from './MissingPersonDetailModal';
import MissingPersonFormModal from './MissingPersonFormModal';

const PAGE_SIZE = 20;

function StatusBadge({ status, label }: { status: string; label: string }) {
  const opt = STATUS_OPTIONS.find(o => o.value === status);
  const color = opt?.color ?? '#6b7280';
  return (
    <span
      className="inline-block px-2.5 py-0.5 rounded-full text-xs font-semibold"
      style={{ backgroundColor: `${color}18`, color }}
    >
      {label}
    </span>
  );
}

function formatDate(dateStr?: string): string {
  if (!dateStr) return '-';
  try {
    return new Date(dateStr).toLocaleDateString('vi-VN');
  } catch {
    return dateStr;
  }
}

function formatDateTime(dateStr?: string): string {
  if (!dateStr) return '-';
  try {
    return new Date(dateStr).toLocaleString('vi-VN', { dateStyle: 'short', timeStyle: 'short' });
  } catch {
    return dateStr;
  }
}

function calcAge(ngaySinh?: string): string {
  if (!ngaySinh) return '-';
  const birth = new Date(ngaySinh);
  const now = new Date();
  const age = Math.floor((now.getTime() - birth.getTime()) / (365.25 * 24 * 3600 * 1000));
  return `${age} tuổi`;
}

function genderLabel(gioiTinh?: string): string {
  if (gioiTinh === 'Nam') return 'Nam';
  if (gioiTinh === 'Nu') return 'Nữ';
  if (gioiTinh === 'Khac') return 'Khác';
  return '-';
}

const MissingPersonManagement: React.FC = () => {
  const [searchParams] = useSearchParams();
  const [result, setResult] = useState<PagedMissingPersonResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [filters, setFilters] = useState<MissingPersonFilterParams>(() => ({
    trangThai: searchParams.get('trangThai') || undefined,
    page: 1,
    pageSize: PAGE_SIZE,
  }));
  const [selectedId, setSelectedId] = useState<number | null>(null);
  const [detailModalId, setDetailModalId] = useState<number | null>(null);
  const [formOpen, setFormOpen] = useState(false);
  const [editingPerson, setEditingPerson] = useState<MissingPerson | null>(null);
  const requestSeqRef = useRef(0);

  const currentUser = authHelper.getCurrentUser();
  const canCreate = authHelper.isOfficer() || authHelper.isApprover() || authHelper.isCitizen();
  const canEditRow = (p: MissingPerson) =>
    p.trangThai !== 'DaDong' &&
    (authHelper.isOfficer() ||
      authHelper.isApprover() ||
      (authHelper.isCitizen() && (!p.maNguoiTao || p.maNguoiTao === currentUser?.maTaiKhoan)));

  const fetchData = useCallback(async (f: MissingPersonFilterParams) => {
    const requestId = ++requestSeqRef.current;
    setLoading(true);
    setError(null);
    try {
      const data = await missingPersonService.getMissingPersons({ ...f, pageSize: PAGE_SIZE });
      if (requestId === requestSeqRef.current) {
        setResult(data);
      }
    } catch (err: any) {
      if (requestId === requestSeqRef.current) {
        setError(err.message ?? 'Không thể tải danh sách hồ sơ người mất tích.');
      }
    } finally {
      if (requestId === requestSeqRef.current) {
        setLoading(false);
      }
    }
  }, []);

  useEffect(() => {
    fetchData(filters);
  }, [filters, fetchData]);

  const handleFilterChange = (newFilters: MissingPersonFilterParams) => {
    setFilters({ ...newFilters, pageSize: PAGE_SIZE });
  };

  const handlePageChange = (newPage: number) => {
    setFilters(prev => ({ ...prev, page: newPage }));
  };

  const persons = result?.items ?? [];
  const totalCount = result?.totalCount ?? 0;
  const currentPage = result?.pageIndex ?? 1;
  const totalPages = result?.totalPages ?? 1;

  return (
    <div className="p-6 max-w-7xl mx-auto">
      {/* Header */}
      <div className="mb-6 flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 mb-1">👤 Quản lý Hồ sơ Người mất tích</h1>
          <p className="text-sm text-slate-500">
            Lọc đa tiêu chí: giới tính, trạng thái, khoảng độ tuổi, thời gian và địa bàn mất tích
          </p>
        </div>
        {canCreate && (
          <button
            type="button"
            onClick={() => {
              setEditingPerson(null);
              setFormOpen(true);
            }}
            className="rounded-lg bg-[#0f2b4d] px-4 py-2.5 text-sm font-semibold text-white hover:bg-slate-800 shadow-xs transition"
          >
            + Lập hồ sơ mất tích
          </button>
        )}
      </div>

      {/* Filter Drawer */}
      <MissingPersonFilterDrawer onFilterChange={handleFilterChange} isLoading={loading} />

      {/* Error */}
      {error && (
        <div className="bg-red-50 border border-red-200 text-red-700 rounded-lg px-4 py-3 mb-4 text-sm">
          ⚠️ {error}
        </div>
      )}

      {/* Summary bar */}
      <div className="flex items-center justify-between mb-3">
        <div className="text-sm text-slate-600">
          {loading ? 'Đang tải...' : (
            <>
              Tìm thấy <span className="font-semibold text-slate-900">{totalCount.toLocaleString('vi-VN')}</span> hồ sơ
              {totalPages > 1 && ` · Trang ${currentPage} / ${totalPages}`}
            </>
          )}
        </div>
        <div className="flex gap-2">
          {/* Thống kê nhanh theo trạng thái */}
          {STATUS_OPTIONS.filter(o => o.value).map(opt => {
            const count = persons.filter(p => p.trangThai === opt.value).length;
            if (count === 0) return null;
            return (
              <span
                key={opt.value}
                className="text-xs px-2 py-1 rounded-full font-medium"
                style={{ backgroundColor: `${opt.color}18`, color: opt.color }}
              >
                {opt.label}: {count}
              </span>
            );
          })}
        </div>
      </div>

      {/* Table */}
      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden shadow-sm">
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="bg-slate-800 text-white">
                <th className="px-4 py-3 text-left font-semibold w-16">Mã HS</th>
                <th className="px-4 py-3 text-left font-semibold">Họ và tên</th>
                <th className="px-4 py-3 text-left font-semibold w-20">Giới tính</th>
                <th className="px-4 py-3 text-left font-semibold w-28">Ngày sinh</th>
                <th className="px-4 py-3 text-left font-semibold w-20">Độ tuổi</th>
                <th className="px-4 py-3 text-left font-semibold w-36">Thời gian mất tích</th>
                <th className="px-4 py-3 text-left font-semibold">Nơi mất tích</th>
                <th className="px-4 py-3 text-left font-semibold w-36">Trạng thái</th>
                <th className="px-4 py-3 text-center font-semibold w-20">Thân nhân</th>
                <th className="px-4 py-3 text-center font-semibold w-28">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {loading && (
                <tr>
                  <td colSpan={10} className="px-4 py-10 text-center text-slate-400">
                    <div className="flex items-center justify-center gap-2">
                      <div className="w-5 h-5 border-2 border-blue-500 border-t-transparent rounded-full animate-spin" />
                      Đang tải dữ liệu...
                    </div>
                  </td>
                </tr>
              )}
              {!loading && persons.length === 0 && (
                <tr>
                  <td colSpan={10} className="px-4 py-14 text-center text-slate-400">
                    <div className="text-4xl mb-2">🔍</div>
                    <div className="font-medium">Không tìm thấy hồ sơ nào phù hợp với bộ lọc</div>
                    <div className="text-xs mt-1">Thử thay đổi tiêu chí tìm kiếm hoặc đặt lại bộ lọc</div>
                  </td>
                </tr>
              )}
              {!loading && persons.map((person, idx) => (
                <tr
                  key={person.maHoSoMatTich}
                  onClick={() => setSelectedId(selectedId === person.maHoSoMatTich ? null : person.maHoSoMatTich)}
                  className={`border-t border-slate-100 cursor-pointer transition-colors ${
                    selectedId === person.maHoSoMatTich
                      ? 'bg-blue-50 border-blue-100'
                      : idx % 2 === 0 ? 'bg-white hover:bg-slate-50' : 'bg-slate-50/40 hover:bg-slate-100'
                  }`}
                >
                  <td className="px-4 py-3 text-slate-500 font-mono text-xs">{person.maHoSoMatTich}</td>
                  <td className="px-4 py-3">
                    <div className="font-semibold text-slate-900">{person.hoTen}</div>
                    {person.dacDiemNhanDang && (
                      <div className="text-xs text-slate-400 truncate max-w-[200px]" title={person.dacDiemNhanDang}>
                        {person.dacDiemNhanDang}
                      </div>
                    )}
                  </td>
                  <td className="px-4 py-3 text-slate-700">{genderLabel(person.gioiTinh)}</td>
                  <td className="px-4 py-3 text-slate-700 text-xs">{formatDate(person.ngaySinh)}</td>
                  <td className="px-4 py-3 text-slate-700 text-xs">{calcAge(person.ngaySinh)}</td>
                  <td className="px-4 py-3 text-slate-700 text-xs">{formatDateTime(person.thoiGianMatTich)}</td>
                  <td className="px-4 py-3 text-slate-700">
                    <div className="truncate max-w-[180px]" title={person.noiMatTich ?? ''}>
                      {person.noiMatTich ?? '-'}
                    </div>
                  </td>
                  <td className="px-4 py-3">
                    <StatusBadge status={person.trangThai} label={person.nhanTrangThai} />
                  </td>
                  <td className="px-4 py-3 text-center text-slate-600 text-xs">
                    {person.nguoiThans.length > 0 ? (
                      <span className="bg-slate-100 px-2 py-0.5 rounded-full font-medium">
                        {person.nguoiThans.length} người
                      </span>
                    ) : '-'}
                  </td>
                  <td className="px-4 py-3 text-center">
                    <div className="flex items-center justify-center gap-1.5">
                      <button
                        type="button"
                        onClick={(e) => {
                          e.stopPropagation();
                          setDetailModalId(person.maHoSoMatTich);
                        }}
                        className="rounded-lg bg-teal-600 px-2.5 py-1 text-xs font-semibold text-white hover:bg-teal-700 transition"
                      >
                        Chi tiết
                      </button>
                      {canEditRow(person) && (
                        <button
                          type="button"
                          onClick={(e) => {
                            e.stopPropagation();
                            setEditingPerson(person);
                            setFormOpen(true);
                          }}
                          className="rounded-lg bg-amber-600 px-2.5 py-1 text-xs font-semibold text-white hover:bg-amber-700 transition"
                        >
                          Sửa
                        </button>
                      )}
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {/* Expanded detail row */}
        {selectedId !== null && (() => {
          const p = persons.find(x => x.maHoSoMatTich === selectedId);
          if (!p) return null;
          return (
            <div className="border-t border-blue-200 bg-blue-50 px-6 py-4">
              <div className="flex items-start justify-between">
                <div>
                  <h3 className="font-bold text-blue-900 mb-2">Chi tiết hồ sơ #{p.maHoSoMatTich} — {p.hoTen}</h3>
                  {p.dacDiemNhanDang && (
                    <p className="text-sm text-slate-700 mb-2">
                      <span className="font-medium">Đặc điểm nhận dạng:</span> {p.dacDiemNhanDang}
                    </p>
                  )}
                  {p.nguoiThans.length > 0 && (
                    <div>
                      <p className="text-xs font-semibold text-slate-600 mb-1">Danh sách người thân:</p>
                      <div className="flex flex-wrap gap-2">
                        {p.nguoiThans.map(nt => (
                          <div key={nt.maNguoiThan} className="bg-white border border-slate-200 rounded-lg px-3 py-1.5 text-xs">
                            <span className="font-medium">{nt.hoTen}</span>
                            {nt.quanHe && <span className="text-slate-500"> ({nt.quanHe})</span>}
                            {nt.soDienThoai && <span className="text-blue-600 ml-1">📞 {nt.soDienThoai}</span>}
                          </div>
                        ))}
                      </div>
                    </div>
                  )}
                </div>
                <button
                  onClick={() => setSelectedId(null)}
                  className="text-slate-400 hover:text-slate-700 text-xl leading-none ml-4"
                  aria-label="Đóng"
                >✕</button>
              </div>
            </div>
          );
        })()}
      </div>

      {/* Pagination */}
      {totalPages > 1 && (
        <div className="mt-4 flex items-center justify-between">
          <div className="text-sm text-slate-500">
            Hiển thị {(currentPage - 1) * PAGE_SIZE + 1}–{Math.min(currentPage * PAGE_SIZE, totalCount)} trong {totalCount.toLocaleString('vi-VN')} hồ sơ
          </div>
          <div className="flex items-center gap-2">
            <button
              onClick={() => handlePageChange(currentPage - 1)}
              disabled={currentPage <= 1 || loading}
              className="px-3 py-1.5 border border-slate-200 rounded-lg text-sm disabled:opacity-40 hover:bg-slate-50 transition"
            >
              ◀ Trang trước
            </button>
            <div className="flex gap-1">
              {Array.from({ length: Math.min(totalPages, 7) }, (_, i) => {
                const page = currentPage <= 4
                  ? i + 1
                  : currentPage >= totalPages - 3
                    ? totalPages - 6 + i
                    : currentPage - 3 + i;
                if (page < 1 || page > totalPages) return null;
                return (
                  <button
                    key={page}
                    onClick={() => handlePageChange(page)}
                    className={`w-8 h-8 rounded-lg text-sm font-medium transition ${
                      page === currentPage
                        ? 'bg-blue-600 text-white'
                        : 'border border-slate-200 hover:bg-slate-50 text-slate-700'
                    }`}
                  >
                    {page}
                  </button>
                );
              })}
            </div>
            <button
              onClick={() => handlePageChange(currentPage + 1)}
              disabled={currentPage >= totalPages || loading}
              className="px-3 py-1.5 border border-slate-200 rounded-lg text-sm disabled:opacity-40 hover:bg-slate-50 transition"
            >
              Trang sau ▶
            </button>
          </div>
        </div>
      )}
      {/* Modal Xem chi tiết hồ sơ người mất tích (Task 8.4) */}
      <MissingPersonDetailModal
        open={detailModalId !== null}
        missingPersonId={detailModalId}
        onClose={() => setDetailModalId(null)}
        onUpdated={() => fetchData(filters)}
      />

      {/* Modal Tạo / Sửa hồ sơ & đặc điểm nhận dạng (Task 8.6) */}
      <MissingPersonFormModal
        open={formOpen}
        initialData={editingPerson}
        onClose={() => setFormOpen(false)}
        onSaved={() => fetchData(filters)}
      />
    </div>
  );
};

export default MissingPersonManagement;
