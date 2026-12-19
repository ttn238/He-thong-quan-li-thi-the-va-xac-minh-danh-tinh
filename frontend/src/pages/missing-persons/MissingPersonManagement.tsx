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

  const canCreate = authHelper.isOfficer() || authHelper.isApprover();
  const canEditRow = (p: MissingPerson) =>
    p.trangThai !== 'DaDong' &&
    (authHelper.isOfficer() || authHelper.isApprover());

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
    <div className="space-y-5">
      {/* Header */}
      <div className="flex flex-wrap items-center justify-between gap-4 border-b border-[var(--noir-border)] pb-4">
        <div>
          <p className="text-[11px] noir-mono font-bold uppercase tracking-widest text-[var(--noir-accent)]">
            02 / TRA CỨU CỘNG ĐỒNG
          </p>
          <h1 className="mt-1 text-2xl font-extrabold uppercase tracking-tight text-[var(--noir-text)]">
            Tra cứu Hồ sơ Người mất tích
          </h1>
          <p className="mt-1 text-xs noir-mono text-[var(--noir-muted)]">
            Tra cứu thông tin người mất tích theo họ tên, độ tuổi, thời gian và địa bàn; gửi tin báo ngay nếu bạn có manh mối.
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
        <div className="bg-red-50 border border-red-200 text-red-700 px-4 py-3 mb-4 text-sm">
          [ERR] {error}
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
        <div className="flex flex-wrap gap-2">
          {/* Thống kê nhanh theo trạng thái */}
          {STATUS_OPTIONS.filter(o => o.value).map(opt => {
            const count = persons.filter(p => p.trangThai === opt.value).length;
            if (count === 0) return null;
            return (
              <span
                key={opt.value}
                className="border border-[var(--noir-border)] bg-[var(--noir-raised)] px-2.5 py-1 text-[11px] noir-mono font-bold uppercase text-[var(--noir-text)]"
              >
                {opt.label}: {count}
              </span>
            );
          })}
        </div>
      </div>

      {/* Dossier List (Noir / Brutalist UI Kit) */}
      <div className="space-y-3">
        {loading && (
          <div className="dossier-panel p-8 text-center text-xs noir-mono text-[var(--noir-muted)]">
            &gt; ĐANG TẢI DỮ LIỆU HỒ SƠ...
          </div>
        )}

        {!loading && persons.length === 0 && (
          <div className="dossier-panel p-10 text-center">
            <div className="text-sm font-bold uppercase tracking-wider text-[var(--noir-text)]">
              KHÔNG TÌM THẤY HỒ SƠ NÀO PHÙ HỢP VỚI BỘ LỌC
            </div>
            <div className="mt-1 text-xs noir-mono text-[var(--noir-muted)]">
              Thử thay đổi tiêu chí tìm kiếm hoặc đặt lại bộ lọc.
            </div>
          </div>
        )}

        {!loading && persons.map((person) => {
          const isSelected = selectedId === person.maHoSoMatTich;
          return (
            <div
              key={person.maHoSoMatTich}
              onClick={() => setSelectedId(isSelected ? null : person.maHoSoMatTich)}
              className={`dossier-panel cursor-pointer p-4 sm:p-5 transition ${
                isSelected ? 'dossier-corners border-[var(--noir-accent)]' : 'hover:border-[var(--noir-border-hover)]'
              }`}
            >
              <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
                <div className="min-w-0 space-y-1.5">
                  <div className="flex flex-wrap items-center gap-2.5">
                    <span className="border border-[var(--noir-border)] bg-[var(--noir-raised)] px-2 py-0.5 text-[11px] noir-mono font-bold text-[var(--noir-brass)]">
                      HS #{person.maHoSoMatTich}
                    </span>
                    <span className="text-base font-extrabold uppercase tracking-tight text-[var(--noir-text)]">
                      {person.hoTen}
                    </span>
                    <span className="border border-[var(--noir-accent)] px-2 py-0.5 text-[10px] noir-mono font-bold uppercase text-[var(--noir-accent)] whitespace-nowrap">
                      {person.nhanTrangThai || person.trangThai}
                    </span>
                  </div>

                  <div className="flex flex-wrap items-center gap-x-4 gap-y-1 text-xs noir-mono text-[var(--noir-muted)]">
                    <span>{genderLabel(person.gioiTinh)} · {calcAge(person.ngaySinh)} ({formatDate(person.ngaySinh)})</span>
                    <span>Mất tích: {formatDateTime(person.thoiGianMatTich)}</span>
                    {person.nguoiThans.length > 0 && (
                      <span className="text-[var(--noir-green)]">{person.nguoiThans.length} thân nhân</span>
                    )}
                  </div>

                  <div className="text-xs text-[var(--noir-text)]">
                    <span className="noir-mono text-[var(--noir-muted)]">ĐỊA BÀN: </span>
                    {person.noiMatTich ?? 'Chưa cập nhật'}
                    {person.dacDiemNhanDang && (
                      <span className="text-[var(--noir-muted)]"> · {person.dacDiemNhanDang}</span>
                    )}
                  </div>
                </div>

                <div className="flex shrink-0 items-center gap-2 whitespace-nowrap">
                  <button
                    type="button"
                    onClick={(e) => {
                      e.stopPropagation();
                      setDetailModalId(person.maHoSoMatTich);
                    }}
                    className="border border-[var(--noir-border-hover)] bg-[var(--noir-raised)] px-3.5 py-2 text-xs noir-mono font-bold uppercase text-[var(--noir-text)] hover:border-[var(--noir-accent)] transition"
                  >
                    CHI TIẾT
                  </button>
                  {canEditRow(person) && (
                    <button
                      type="button"
                      onClick={(e) => {
                        e.stopPropagation();
                        setEditingPerson(person);
                        setFormOpen(true);
                      }}
                      className="border border-[var(--noir-brass)] bg-[var(--noir-surface)] px-3.5 py-2 text-xs noir-mono font-bold uppercase text-[var(--noir-brass)] hover:bg-[var(--noir-raised)] transition"
                    >
                      SỬA
                    </button>
                  )}
                </div>
              </div>
            </div>
          );
        })}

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
