import { useCallback, useEffect, useState, type FormEvent } from 'react';
import { ApiError } from '../../services/api';
import auditLogService from '../../services/auditLogService';
import type {
  AuditActorOption,
  AuditLogFilterParams,
  AuditLogItem,
  LoginHistoryFilterParams,
  LoginHistoryItem,
} from '../../types/AuditLog';

type ActiveTab = 'audit' | 'login';

function formatDateTime(value?: string | null): string {
  if (!value) return '—';
  const d = new Date(value);
  return Number.isNaN(d.valueOf()) ? value : d.toLocaleString('vi-VN');
}

function actionBadgeClass(action: string): string {
  const upper = action.toUpperCase();
  if (upper === 'INSERT' || upper.startsWith('TAO_') || upper.startsWith('TAI_ANH') || upper === 'DANG_KY_TAI_KHOAN')
    return 'border-emerald-200 bg-emerald-50 text-emerald-800';
  if (upper === 'UPDATE' || upper.startsWith('DOI_') || upper === 'MO_LAI_HO_SO')
    return 'border-blue-200 bg-blue-50 text-blue-800';
  if (upper === 'DELETE' || upper.startsWith('XOA_') || upper === 'TUCHOITRUYCAP')
    return 'border-red-200 bg-red-50 text-red-800';
  if (upper.includes('DANG_NHAP') || upper === 'DANGNHAP')
    return 'border-amber-200 bg-amber-50 text-amber-800';
  return 'border-slate-200 bg-slate-100 text-slate-700';
}

export default function AuditLogPage() {
  const [activeTab, setActiveTab] = useState<ActiveTab>('audit');
  const [actors, setActors] = useState<AuditActorOption[]>([]);
  const [actions, setActions] = useState<string[]>([]);

  // Draft & applied filters for NhatKyHeThong
  const [auditActorId, setAuditActorId] = useState('');
  const [auditAction, setAuditAction] = useState('');
  const [auditTarget, setAuditTarget] = useState('');
  const [auditFrom, setAuditFrom] = useState('');
  const [auditTo, setAuditTo] = useState('');
  const [auditKeyword, setAuditKeyword] = useState('');
  const [appliedAuditFilter, setAppliedAuditFilter] = useState<AuditLogFilterParams>({
    pageIndex: 1,
    pageSize: 15,
  });

  // Draft & applied filters for LichSuDangNhap
  const [loginActorId, setLoginActorId] = useState('');
  const [loginUsername, setLoginUsername] = useState('');
  const [loginStatus, setLoginStatus] = useState('');
  const [loginFrom, setLoginFrom] = useState('');
  const [loginTo, setLoginTo] = useState('');
  const [appliedLoginFilter, setAppliedLoginFilter] = useState<LoginHistoryFilterParams>({
    pageIndex: 1,
    pageSize: 15,
  });

  // Results
  const [auditLogs, setAuditLogs] = useState<AuditLogItem[]>([]);
  const [auditTotal, setAuditTotal] = useState(0);
  const [auditTotalPages, setAuditTotalPages] = useState(1);

  const [loginItems, setLoginItems] = useState<LoginHistoryItem[]>([]);
  const [loginTotal, setLoginTotal] = useState(0);
  const [loginTotalPages, setLoginTotalPages] = useState(1);

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    auditLogService.getFilterOptions()
      .then((opts) => {
        setActors(opts.actors ?? []);
        setActions(opts.actions ?? []);
      })
      .catch(() => {
        /* giữ danh sách rỗng nếu chưa tải được bộ lọc */
      });
  }, []);

  const fetchAuditLogs = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const res = await auditLogService.getAuditLogs(appliedAuditFilter);
      setAuditLogs(res.items ?? []);
      setAuditTotal(res.totalCount ?? 0);
      setAuditTotalPages(Math.max(1, res.totalPages ?? 1));
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Không thể tải nhật ký hoạt động.');
    } finally {
      setLoading(false);
    }
  }, [appliedAuditFilter]);

  const fetchLoginHistory = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const res = await auditLogService.getLoginHistory(appliedLoginFilter);
      setLoginItems(res.items ?? []);
      setLoginTotal(res.totalCount ?? 0);
      setLoginTotalPages(Math.max(1, res.totalPages ?? 1));
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Không thể tải lịch sử đăng nhập.');
    } finally {
      setLoading(false);
    }
  }, [appliedLoginFilter]);

  useEffect(() => {
    if (activeTab === 'audit') {
      void fetchAuditLogs();
    } else {
      void fetchLoginHistory();
    }
  }, [activeTab, fetchAuditLogs, fetchLoginHistory]);

  function handleAuditSubmit(e: FormEvent) {
    e.preventDefault();
    setAppliedAuditFilter({
      maTaiKhoan: auditActorId ? Number(auditActorId) : undefined,
      hanhDong: auditAction.trim() || undefined,
      doiTuongTacDong: auditTarget.trim() || undefined,
      tuNgay: auditFrom || undefined,
      denNgay: auditTo || undefined,
      keyword: auditKeyword.trim() || undefined,
      pageIndex: 1,
      pageSize: 15,
    });
  }

  function handleAuditReset() {
    setAuditActorId('');
    setAuditAction('');
    setAuditTarget('');
    setAuditFrom('');
    setAuditTo('');
    setAuditKeyword('');
    setAppliedAuditFilter({ pageIndex: 1, pageSize: 15 });
  }

  function handleLoginSubmit(e: FormEvent) {
    e.preventDefault();
    setAppliedLoginFilter({
      maTaiKhoan: loginActorId ? Number(loginActorId) : undefined,
      tenDangNhap: loginUsername.trim() || undefined,
      thanhCong: loginStatus === '' ? undefined : loginStatus === 'true',
      tuNgay: loginFrom || undefined,
      denNgay: loginTo || undefined,
      pageIndex: 1,
      pageSize: 15,
    });
  }

  function handleLoginReset() {
    setLoginActorId('');
    setLoginUsername('');
    setLoginStatus('');
    setLoginFrom('');
    setLoginTo('');
    setAppliedLoginFilter({ pageIndex: 1, pageSize: 15 });
  }

  const currentPage = activeTab === 'audit'
    ? (appliedAuditFilter.pageIndex ?? 1)
    : (appliedLoginFilter.pageIndex ?? 1);
  const totalPages = activeTab === 'audit' ? auditTotalPages : loginTotalPages;
  const totalCount = activeTab === 'audit' ? auditTotal : loginTotal;

  function goToPage(nextPage: number) {
    if (nextPage < 1 || nextPage > totalPages) return;
    if (activeTab === 'audit') {
      setAppliedAuditFilter((prev) => ({ ...prev, pageIndex: nextPage }));
    } else {
      setAppliedLoginFilter((prev) => ({ ...prev, pageIndex: nextPage }));
    }
  }

  return (
    <main className="mx-auto max-w-7xl space-y-5 p-5 sm:p-7">
      <header className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <p className="text-xs font-bold uppercase tracking-[0.18em] text-blue-700">Giám sát &amp; Kiểm toán</p>
          <h1 className="mt-1 text-2xl font-bold text-slate-900">Nhật ký hoạt động hệ thống</h1>
          <p className="mt-1 text-sm text-slate-600">
            Tra cứu toàn bộ thao tác dữ liệu (NhatKyHeThong) và lịch sử đăng nhập (LichSuDangNhap) chỉ đọc dành cho Quản trị viên.
          </p>
        </div>

        <div className="inline-flex rounded-xl border border-slate-200 bg-white p-1 shadow-xs" role="tablist">
          <button
            type="button"
            role="tab"
            aria-selected={activeTab === 'audit'}
            onClick={() => setActiveTab('audit')}
            className={`rounded-lg px-4 py-2 text-sm font-semibold transition ${
              activeTab === 'audit'
                ? 'bg-[#0f2b4d] text-white'
                : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900'
            }`}
          >
            Nhật ký thao tác
          </button>
          <button
            type="button"
            role="tab"
            aria-selected={activeTab === 'login'}
            onClick={() => setActiveTab('login')}
            className={`rounded-lg px-4 py-2 text-sm font-semibold transition ${
              activeTab === 'login'
                ? 'bg-[#0f2b4d] text-white'
                : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900'
            }`}
          >
            Lịch sử đăng nhập
          </button>
        </div>
      </header>

      {activeTab === 'audit' ? (
        <form onSubmit={handleAuditSubmit} className="grid gap-3 rounded-2xl border border-slate-200 bg-white p-5 shadow-xs md:grid-cols-6">
          <label className="block text-xs font-semibold text-slate-700 md:col-span-2">
            Người thực hiện
            <select
              value={auditActorId}
              onChange={(e) => setAuditActorId(e.target.value)}
              className="mt-1 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm font-normal"
            >
              <option value="">Tất cả tài khoản</option>
              {actors.map((a) => (
                <option key={a.maTaiKhoan} value={a.maTaiKhoan}>
                  {a.hoTen} (@{a.tenDangNhap}){a.vaiTro ? ` · ${a.vaiTro}` : ''}
                </option>
              ))}
            </select>
          </label>

          <label className="block text-xs font-semibold text-slate-700 md:col-span-2">
            Loại hành động
            <input
              list="audit-action-suggestions"
              value={auditAction}
              onChange={(e) => setAuditAction(e.target.value)}
              placeholder="INSERT, UPDATE, DELETE, TuChoiTruyCap..."
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm font-normal"
            />
            <datalist id="audit-action-suggestions">
              {actions.map((act) => (
                <option key={act} value={act} />
              ))}
            </datalist>
          </label>

          <label className="block text-xs font-semibold text-slate-700 md:col-span-2">
            Đối tượng tác động
            <input
              value={auditTarget}
              onChange={(e) => setAuditTarget(e.target.value)}
              placeholder="VD: TinBao#, HoSoThiThe#, XacMinh#"
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm font-normal"
            />
          </label>

          <label className="block text-xs font-semibold text-slate-700">
            Từ ngày
            <input
              type="date"
              value={auditFrom}
              onChange={(e) => setAuditFrom(e.target.value)}
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm font-normal"
            />
          </label>

          <label className="block text-xs font-semibold text-slate-700">
            Đến ngày
            <input
              type="date"
              value={auditTo}
              onChange={(e) => setAuditTo(e.target.value)}
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm font-normal"
            />
          </label>

          <label className="block text-xs font-semibold text-slate-700 md:col-span-2">
            Từ khóa nhanh
            <input
              value={auditKeyword}
              onChange={(e) => setAuditKeyword(e.target.value)}
              placeholder="Tìm theo tên, hành động hoặc đối tượng"
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm font-normal"
            />
          </label>

          <div className="flex items-end gap-2 md:col-span-2">
            <button
              type="submit"
              disabled={loading}
              className="rounded-lg bg-[#0f2b4d] px-5 py-2 text-sm font-semibold text-white hover:bg-[#173d6d] disabled:opacity-50"
            >
              Tra cứu
            </button>
            <button
              type="button"
              onClick={handleAuditReset}
              disabled={loading}
              className="rounded-lg border border-slate-300 bg-white px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50"
            >
              Đặt lại
            </button>
          </div>
        </form>
      ) : (
        <form onSubmit={handleLoginSubmit} className="grid gap-3 rounded-2xl border border-slate-200 bg-white p-5 shadow-xs md:grid-cols-6">
          <label className="block text-xs font-semibold text-slate-700 md:col-span-2">
            Tài khoản
            <select
              value={loginActorId}
              onChange={(e) => setLoginActorId(e.target.value)}
              className="mt-1 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm font-normal"
            >
              <option value="">Tất cả tài khoản</option>
              {actors.map((a) => (
                <option key={a.maTaiKhoan} value={a.maTaiKhoan}>
                  {a.hoTen} (@{a.tenDangNhap})
                </option>
              ))}
            </select>
          </label>

          <label className="block text-xs font-semibold text-slate-700">
            Tên đăng nhập
            <input
              value={loginUsername}
              onChange={(e) => setLoginUsername(e.target.value)}
              placeholder="VD: admin, canbo01"
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm font-normal"
            />
          </label>

          <label className="block text-xs font-semibold text-slate-700">
            Trạng thái
            <select
              value={loginStatus}
              onChange={(e) => setLoginStatus(e.target.value)}
              className="mt-1 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm font-normal"
            >
              <option value="">Tất cả</option>
              <option value="true">Thành công</option>
              <option value="false">Thất bại</option>
            </select>
          </label>

          <label className="block text-xs font-semibold text-slate-700">
            Từ ngày
            <input
              type="date"
              value={loginFrom}
              onChange={(e) => setLoginFrom(e.target.value)}
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm font-normal"
            />
          </label>

          <label className="block text-xs font-semibold text-slate-700">
            Đến ngày
            <input
              type="date"
              value={loginTo}
              onChange={(e) => setLoginTo(e.target.value)}
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm font-normal"
            />
          </label>

          <div className="flex items-end gap-2 md:col-span-6">
            <button
              type="submit"
              disabled={loading}
              className="rounded-lg bg-[#0f2b4d] px-5 py-2 text-sm font-semibold text-white hover:bg-[#173d6d] disabled:opacity-50"
            >
              Tra cứu
            </button>
            <button
              type="button"
              onClick={handleLoginReset}
              disabled={loading}
              className="rounded-lg border border-slate-300 bg-white px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50"
            >
              Đặt lại
            </button>
          </div>
        </form>
      )}

      {error && (
        <div role="alert" className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800">
          {error}
        </div>
      )}

      <section className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-xs">
        <div className="flex items-center justify-between border-b border-slate-100 px-5 py-3.5">
          <h2 className="text-sm font-bold text-slate-800">
            {activeTab === 'audit' ? 'Bảng nhật ký thao tác hệ thống' : 'Bảng lịch sử đăng nhập'}
          </h2>
          <span className="rounded-full bg-slate-100 px-3 py-1 text-xs font-semibold text-slate-600">
            Tổng {totalCount} bản ghi
          </span>
        </div>

        {loading ? (
          <div className="p-10 text-center text-sm text-slate-500">Đang tải dữ liệu nhật ký…</div>
        ) : activeTab === 'audit' ? (
          auditLogs.length === 0 ? (
            <div className="p-10 text-center text-sm text-slate-500">Không có bản ghi nhật ký nào phù hợp với bộ lọc.</div>
          ) : (
            <div className="overflow-x-auto">
              <table className="min-w-full divide-y divide-slate-200 text-sm">
                <thead className="bg-slate-50 text-left text-xs font-semibold uppercase tracking-wider text-slate-600">
                  <tr>
                    <th className="px-4 py-3">Mã</th>
                    <th className="px-4 py-3">Thời gian</th>
                    <th className="px-4 py-3">Người thực hiện</th>
                    <th className="px-4 py-3">Hành động</th>
                    <th className="px-4 py-3">Đối tượng tác động</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100 bg-white">
                  {auditLogs.map((log) => (
                    <tr key={log.maNhatKy} className="hover:bg-slate-50/70">
                      <td className="whitespace-nowrap px-4 py-3 font-mono text-xs text-slate-500">#{log.maNhatKy}</td>
                      <td className="whitespace-nowrap px-4 py-3 text-slate-700">{formatDateTime(log.thoiGian)}</td>
                      <td className="px-4 py-3">
                        {log.maTaiKhoan ? (
                          <div>
                            <p className="font-semibold text-slate-900">
                              {log.hoTenNguoiThucHien || `Tài khoản #${log.maTaiKhoan}`}
                            </p>
                            <p className="text-xs text-slate-500">
                              {log.tenDangNhap ? `@${log.tenDangNhap}` : `#${log.maTaiKhoan}`}
                              {log.vaiTro ? ` · ${log.vaiTro}` : ''}
                            </p>
                          </div>
                        ) : (
                          <span className="text-xs italic text-slate-400">Hệ thống / Chưa xác định</span>
                        )}
                      </td>
                      <td className="px-4 py-3">
                        <span className={`inline-flex items-center rounded-full border px-2.5 py-0.5 text-xs font-semibold ${actionBadgeClass(log.hanhDong)}`}>
                          {log.hanhDong}
                        </span>
                        {log.nhanHanhDong && log.nhanHanhDong !== log.hanhDong && (
                          <p className="mt-0.5 text-xs text-slate-500">{log.nhanHanhDong}</p>
                        )}
                      </td>
                      <td className="px-4 py-3 font-mono text-xs text-slate-700">{log.doiTuongTacDong || '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )
        ) : loginItems.length === 0 ? (
          <div className="p-10 text-center text-sm text-slate-500">Không có lịch sử đăng nhập nào phù hợp với bộ lọc.</div>
        ) : (
          <div className="overflow-x-auto">
            <table className="min-w-full divide-y divide-slate-200 text-sm">
              <thead className="bg-slate-50 text-left text-xs font-semibold uppercase tracking-wider text-slate-600">
                <tr>
                  <th className="px-4 py-3">Mã</th>
                  <th className="px-4 py-3">Thời gian</th>
                  <th className="px-4 py-3">Tài khoản</th>
                  <th className="px-4 py-3">Trạng thái</th>
                  <th className="px-4 py-3">Địa chỉ IP</th>
                  <th className="px-4 py-3">Lý do thất bại / Thiết bị</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100 bg-white">
                {loginItems.map((item) => (
                  <tr key={item.maLichSu} className="hover:bg-slate-50/70">
                    <td className="whitespace-nowrap px-4 py-3 font-mono text-xs text-slate-500">#{item.maLichSu}</td>
                    <td className="whitespace-nowrap px-4 py-3 text-slate-700">{formatDateTime(item.thoiGian)}</td>
                    <td className="px-4 py-3">
                      <p className="font-semibold text-slate-900">@{item.tenDangNhap}</p>
                      <p className="text-xs text-slate-500">{item.hoTen || (item.maTaiKhoan ? `ID #${item.maTaiKhoan}` : 'Không gắn tài khoản')}</p>
                    </td>
                    <td className="whitespace-nowrap px-4 py-3">
                      <span className={`inline-flex rounded-full border px-2.5 py-0.5 text-xs font-semibold ${
                        item.thanhCong
                          ? 'border-emerald-200 bg-emerald-50 text-emerald-800'
                          : 'border-red-200 bg-red-50 text-red-800'
                      }`}>
                        {item.thanhCong ? 'Thành công' : 'Thất bại'}
                      </span>
                    </td>
                    <td className="whitespace-nowrap px-4 py-3 font-mono text-xs text-slate-700">{item.diaChiIP || '—'}</td>
                    <td className="px-4 py-3 text-xs text-slate-600">
                      {item.lyDoThatBai && <p className="font-semibold text-red-700">{item.lyDoThatBai}</p>}
                      <p className="max-w-xs truncate text-slate-400" title={item.userAgent || ''}>
                        {item.userAgent || '—'}
                      </p>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        <div className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-100 px-5 py-3 text-xs text-slate-600">
          <span>
            Trang <strong>{currentPage}</strong> / <strong>{totalPages}</strong>
          </span>
          <div className="flex items-center gap-2">
            <button
              type="button"
              onClick={() => goToPage(currentPage - 1)}
              disabled={loading || currentPage <= 1}
              className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-40"
            >
              Trang trước
            </button>
            <button
              type="button"
              onClick={() => goToPage(currentPage + 1)}
              disabled={loading || currentPage >= totalPages}
              className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-40"
            >
              Trang sau
            </button>
          </div>
        </div>
      </section>
    </main>
  );
}
