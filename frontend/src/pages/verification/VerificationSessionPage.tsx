import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import verificationService from '../../services/verificationService';
import authHelper from '../../features/auth/authHelper';
import type { VerificationHistoryItem } from '../../types/Verification';

const VERIFICATION_METHODS = [
  'Nhận dạng trực tiếp',
  'ADN',
  'Vân tay',
  'Răng',
  'Giấy tờ/Đồ vật',
];

const STATUS_BADGE: Record<string, string> = {
  DangXacMinh: 'bg-sky-100 text-sky-800 border-sky-200',
  ChoDuyet: 'bg-amber-100 text-amber-900 border-amber-200',
  DaDuyet: 'bg-emerald-100 text-emerald-800 border-emerald-200',
  TuChoiDuyet: 'bg-red-100 text-red-800 border-red-200',
};

export const VerificationSessionPage: React.FC = () => {
  const { maXacMinh: routeId } = useParams<{ maXacMinh?: string }>();
  const [items, setItems] = useState<VerificationHistoryItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [statusFilter, setStatusFilter] = useState('');
  const [selectedId, setSelectedId] = useState<number | null>(() => {
    const parsed = Number(routeId);
    return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
  });

  // Form thẩm tra (sp_KetLuanXacMinh)
  const [phuongPhap, setPhuongPhap] = useState(VERIFICATION_METHODS[0]);
  const [mucDoChacChan, setMucDoChacChan] = useState<number>(85);
  const [nhanXet, setNhanXet] = useState('');
  const [bangChung, setBangChung] = useState('');

  // Form phê duyệt (sp_DuyetKetLuan)
  const [yKienDuyet, setYKienDuyet] = useState('');

  const [busy, setBusy] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const canConfirm = authHelper.isAdmin() || authHelper.isOfficer() || authHelper.isApprover();
  const canApprove = authHelper.isAdmin() || authHelper.isApprover();

  const loadSessions = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const res = await verificationService.getHistory();
      const list = res.phienXacMinh ?? [];
      setItems(list);
      setSelectedId((prev) => {
        if (prev && list.some((x) => x.maXacMinh === prev)) return prev;
        return list[0]?.maXacMinh ?? null;
      });
    } catch (err: any) {
      setError(err?.message || 'Không thể tải danh sách phiên xác minh.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadSessions();
  }, [loadSessions]);

  const filteredItems = useMemo(() => {
    if (!statusFilter) return items;
    return items.filter((x) => x.trangThaiXacMinh === statusFilter);
  }, [items, statusFilter]);

  const selected = useMemo(
    () => items.find((x) => x.maXacMinh === selectedId) ?? null,
    [items, selectedId]
  );

  useEffect(() => {
    if (!selected) return;
    setPhuongPhap(
      VERIFICATION_METHODS.includes(selected.phuongPhap ?? '')
        ? (selected.phuongPhap as string)
        : VERIFICATION_METHODS[0]
    );
    setMucDoChacChan(selected.mucDoChacChan ?? 85);
    setNhanXet(selected.nhanXet ?? '');
    setBangChung(selected.bangChung ?? '');
    setYKienDuyet(selected.yKienPheDuyet ?? '');
    setActionError(null);
    setActionSuccess(null);
  }, [selected]);

  const handleEvidenceFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;
    const entry = `Tệp đính kèm: ${file.name} (${Math.round(file.size / 1024)} KB)`;
    setBangChung((prev) => (prev.trim() ? `${prev.trim()}\n${entry}` : entry));
    e.target.value = '';
  };

  const handleConclude = async (ketLuan: 'Khop' | 'KhongKhop') => {
    if (!selected) return;
    if (ketLuan === 'KhongKhop' && !nhanXet.trim()) {
      setActionError('Vui lòng nhập nhận xét chuyên môn / lý do khi kết luận Không khớp.');
      return;
    }
    setBusy(true);
    setActionError(null);
    setActionSuccess(null);
    try {
      const res = await verificationService.conclude(selected.maXacMinh, {
        ketLuan,
        phuongPhap,
        mucDoChacChan,
        nhanXet: nhanXet.trim() || undefined,
        bangChung: bangChung.trim() || undefined,
      });
      setActionSuccess(res.message);
      await loadSessions();
    } catch (err: any) {
      setActionError(err?.message || 'Không thể lưu kết luận xác minh.');
    } finally {
      setBusy(false);
    }
  };

  const handleApprove = async (quyetDinh: 'Duyet' | 'TuChoi') => {
    if (!selected) return;
    if (quyetDinh === 'TuChoi' && !yKienDuyet.trim()) {
      setActionError('Vui lòng nhập ý kiến chỉ đạo khi từ chối kết luận.');
      return;
    }
    setBusy(true);
    setActionError(null);
    setActionSuccess(null);
    try {
      const res = await verificationService.approve(selected.maXacMinh, {
        quyetDinh,
        yKien: yKienDuyet.trim() || undefined,
      });
      setActionSuccess(res.message);
      await loadSessions();
    } catch (err: any) {
      setActionError(err?.message || 'Không thể thực hiện phê duyệt.');
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="mx-auto max-w-7xl p-6 space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">
            ⚖️ Thẩm tra, Xác minh &amp; Phê duyệt danh tính
          </h1>
          <p className="mt-1 text-sm text-slate-500">
            Đánh giá cặp đối sánh, ghi nhận phương pháp xác minh, bằng chứng và phê duyệt kết luận 2 cấp
          </p>
        </div>
        <div className="flex items-center gap-2">
          <Link
            to="/identification/matching"
            className="rounded-lg border border-slate-300 bg-white px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
          >
            🔍 Đối sánh ứng viên
          </Link>
          <Link
            to="/verifications/history"
            className="rounded-lg bg-[#0f2b4d] px-3.5 py-2 text-xs font-semibold text-white hover:bg-slate-800"
          >
            📜 Lịch sử xác minh
          </Link>
        </div>
      </div>

      {error && (
        <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
          {error}
        </div>
      )}

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-12">
        {/* Cột trái: Danh sách phiên xác minh */}
        <aside className="lg:col-span-4 rounded-xl border border-slate-200 bg-white overflow-hidden shadow-xs">
          <div className="border-b border-slate-200 bg-slate-50 p-3 space-y-2">
            <div className="flex items-center justify-between">
              <span className="text-xs font-bold uppercase tracking-wider text-slate-700">
                Phiên xác minh ({filteredItems.length})
              </span>
              <button
                type="button"
                onClick={loadSessions}
                disabled={loading}
                className="text-xs font-semibold text-blue-600 hover:underline disabled:opacity-50"
              >
                ↻ Làm mới
              </button>
            </div>
            <select
              value={statusFilter}
              onChange={(e) => setStatusFilter(e.target.value)}
              className="w-full rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-xs outline-none"
            >
              <option value="">-- Tất cả trạng thái --</option>
              <option value="DangXacMinh">Đang xác minh</option>
              <option value="ChoDuyet">Chờ phê duyệt</option>
              <option value="DaDuyet">Đã duyệt</option>
              <option value="TuChoiDuyet">Từ chối duyệt</option>
            </select>
          </div>

          <div className="max-h-[620px] divide-y divide-slate-100 overflow-y-auto">
            {loading ? (
              <div className="p-6 text-center text-xs text-slate-400">Đang tải danh sách...</div>
            ) : filteredItems.length === 0 ? (
              <div className="p-6 text-center text-xs text-slate-400">
                Chưa có phiên xác minh nào phù hợp.
              </div>
            ) : (
              filteredItems.map((item) => (
                <button
                  key={item.maXacMinh}
                  type="button"
                  onClick={() => setSelectedId(item.maXacMinh)}
                  className={`w-full p-3.5 text-left transition hover:bg-slate-50 ${
                    selected?.maXacMinh === item.maXacMinh ? 'bg-blue-50/70 border-l-4 border-l-blue-600' : ''
                  }`}
                >
                  <div className="flex items-center justify-between gap-2">
                    <span className="font-mono text-xs font-bold text-[#0f2b4d]">
                      Phiên #{item.maXacMinh}
                    </span>
                    <span
                      className={`rounded-full border px-2 py-0.5 text-[11px] font-semibold ${
                        STATUS_BADGE[item.trangThaiXacMinh] ?? 'bg-slate-100 text-slate-700 border-slate-200'
                      }`}
                    >
                      {item.nhanTrangThaiXacMinh}
                    </span>
                  </div>
                  <div className="mt-1 text-xs font-semibold text-slate-800">
                    Thi thể #{item.maHoSoThiThe} ↔ {item.hoTenNguoiMatTich || `Mất tích #${item.maHoSoMatTich}`}
                  </div>
                  <div className="mt-1 flex items-center justify-between text-[11px] text-slate-500">
                    <span>Điểm: {item.diemDoiSanh ?? '-'}%</span>
                    <span>{new Date(item.thoiGianXacMinh).toLocaleDateString('vi-VN')}</span>
                  </div>
                </button>
              ))
            )}
          </div>
        </aside>

        {/* Cột phải: Chi tiết cặp đối sánh + Form Kết luận + Phê duyệt */}
        <section className="lg:col-span-8 space-y-5">
          {!selected ? (
            <div className="rounded-xl border border-slate-200 bg-white p-10 text-center text-sm text-slate-400">
              Chọn một phiên xác minh bên trái để thẩm tra và phê duyệt.
            </div>
          ) : (
            <>
              {/* Thông tin cặp đối sánh */}
              <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
                <div className="flex flex-wrap items-center justify-between gap-2 border-b border-slate-100 pb-3">
                  <div>
                    <h2 className="text-lg font-bold text-slate-900">
                      Cặp đối sánh: Hồ sơ thi thể #{selected.maHoSoThiThe} ↔{' '}
                      {selected.hoTenNguoiMatTich || `Người mất tích #${selected.maHoSoMatTich}`}
                    </h2>
                    <p className="text-xs text-slate-500 mt-0.5">
                      Mã đối sánh #{selected.maDoiSanh} • Cán bộ thực hiện: {selected.nguoiThucHien}
                    </p>
                  </div>
                  <span
                    className={`rounded-full border px-3 py-1 text-xs font-semibold ${
                      STATUS_BADGE[selected.trangThaiXacMinh] ?? 'bg-slate-100 text-slate-700'
                    }`}
                  >
                    {selected.nhanTrangThaiXacMinh}
                  </span>
                </div>

                <div className="grid grid-cols-1 gap-3 sm:grid-cols-3 text-xs">
                  <div className="rounded-lg bg-slate-50 p-3 border border-slate-100">
                    <div className="text-slate-500">Điểm tương đồng đối sánh</div>
                    <div className="text-lg font-bold text-[#0f2b4d] mt-0.5">
                      {selected.diemDoiSanh != null ? `${selected.diemDoiSanh}%` : 'Chưa có'}
                    </div>
                  </div>
                  <div className="rounded-lg bg-slate-50 p-3 border border-slate-100">
                    <div className="text-slate-500">Mức độ phù hợp</div>
                    <div className="text-sm font-bold text-slate-800 mt-1">
                      {selected.mucDoPhuHop || 'Chưa phân loại'}
                    </div>
                  </div>
                  <div className="rounded-lg bg-slate-50 p-3 border border-slate-100">
                    <div className="text-slate-500">Kết quả hiện tại</div>
                    <div className="text-sm font-bold text-slate-800 mt-1">
                      {selected.nhanKetQua || 'Chưa kết luận'}
                    </div>
                  </div>
                </div>
              </div>

              {actionError && (
                <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
                  {actionError}
                </div>
              )}
              {actionSuccess && (
                <div className="rounded-xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-800">
                  {actionSuccess}
                </div>
              )}

              {/* Form Thẩm tra & Kết luận */}
              <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
                <h3 className="text-sm font-bold uppercase tracking-wider text-slate-800 border-b border-slate-100 pb-2">
                  1. Thẩm tra chuyên môn &amp; Kết luận (sp_KetLuanXacMinh)
                </h3>

                <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                  <label className="block text-xs">
                    <span className="font-semibold text-slate-700">Phương pháp xác minh</span>
                    <select
                      value={phuongPhap}
                      onChange={(e) => setPhuongPhap(e.target.value)}
                      className="mt-1 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm outline-none"
                    >
                      {VERIFICATION_METHODS.map((m) => (
                        <option key={m} value={m}>
                          {m}
                        </option>
                      ))}
                    </select>
                  </label>

                  <label className="block text-xs">
                    <span className="font-semibold text-slate-700">
                      Mức độ chắc chắn ({mucDoChacChan}%)
                    </span>
                    <div className="mt-1 flex items-center gap-3">
                      <input
                        type="range"
                        min={0}
                        max={100}
                        value={mucDoChacChan}
                        onChange={(e) => setMucDoChacChan(Number(e.target.value))}
                        className="flex-1"
                      />
                      <input
                        type="number"
                        min={0}
                        max={100}
                        value={mucDoChacChan}
                        onChange={(e) => setMucDoChacChan(Math.min(100, Math.max(0, Number(e.target.value))))}
                        className="w-20 rounded-lg border border-slate-300 px-2 py-1.5 text-sm text-center"
                      />
                    </div>
                  </label>

                  <label className="block text-xs sm:col-span-2">
                    <span className="font-semibold text-slate-700">Nhận xét chuyên môn</span>
                    <textarea
                      rows={3}
                      maxLength={1000}
                      value={nhanXet}
                      onChange={(e) => setNhanXet(e.target.value)}
                      placeholder="Ghi nhận kết quả đối chiếu vết sẹo, ADN, vân tay, răng, giấy tờ/đồ vật..."
                      className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm outline-none"
                    />
                  </label>

                  <div className="sm:col-span-2 space-y-1.5 text-xs">
                    <div className="flex items-center justify-between">
                      <span className="font-semibold text-slate-700">Bằng chứng đính kèm</span>
                      <label className="cursor-pointer font-semibold text-blue-600 hover:underline">
                        + Chọn tệp bằng chứng
                        <input type="file" className="hidden" onChange={handleEvidenceFileChange} />
                      </label>
                    </div>
                    <textarea
                      rows={2}
                      value={bangChung}
                      onChange={(e) => setBangChung(e.target.value)}
                      placeholder="Đường dẫn ảnh, mã biên bản giám định ADN/vân tay hoặc mô tả bằng chứng..."
                      className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm outline-none"
                    />
                  </div>
                </div>

                {canConfirm && (
                  <div className="flex flex-wrap gap-3 pt-2">
                    <button
                      type="button"
                      disabled={busy || (selected.trangThaiXacMinh !== 'DangXacMinh' && selected.trangThaiXacMinh !== 'TuChoiDuyet')}
                      onClick={() => handleConclude('Khop')}
                      className="rounded-lg bg-emerald-600 px-4 py-2 text-xs font-semibold text-white hover:bg-emerald-700 disabled:opacity-40"
                    >
                      ✓ Kết luận: Khớp danh tính
                    </button>
                    <button
                      type="button"
                      disabled={busy || (selected.trangThaiXacMinh !== 'DangXacMinh' && selected.trangThaiXacMinh !== 'TuChoiDuyet')}
                      onClick={() => handleConclude('KhongKhop')}
                      className="rounded-lg bg-red-600 px-4 py-2 text-xs font-semibold text-white hover:bg-red-700 disabled:opacity-40"
                    >
                      ✕ Kết luận: Không khớp
                    </button>
                  </div>
                )}
              </div>

              {/* Phê duyệt 2 cấp */}
              <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
                <h3 className="text-sm font-bold uppercase tracking-wider text-slate-800 border-b border-slate-100 pb-2">
                  2. Phê duyệt kết luận — Cấp chỉ huy (sp_DuyetKetLuan)
                </h3>

                <label className="block text-xs">
                  <span className="font-semibold text-slate-700">Ý kiến phê duyệt / Từ chối</span>
                  <textarea
                    rows={2}
                    maxLength={1000}
                    value={yKienDuyet}
                    onChange={(e) => setYKienDuyet(e.target.value)}
                    placeholder="Nhập ý kiến phê duyệt hoặc yêu cầu thẩm tra lại..."
                    className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm outline-none"
                  />
                </label>

                {canApprove ? (
                  <div className="flex flex-wrap gap-3">
                    <button
                      type="button"
                      disabled={busy || selected.trangThaiXacMinh !== 'ChoDuyet'}
                      onClick={() => handleApprove('Duyet')}
                      className="rounded-lg bg-[#0f2b4d] px-4 py-2 text-xs font-semibold text-white hover:bg-slate-800 disabled:opacity-40"
                    >
                      ✔ Duyệt kết luận
                    </button>
                    <button
                      type="button"
                      disabled={busy || selected.trangThaiXacMinh !== 'ChoDuyet'}
                      onClick={() => handleApprove('TuChoi')}
                      className="rounded-lg border border-red-300 bg-red-50 px-4 py-2 text-xs font-semibold text-red-700 hover:bg-red-100 disabled:opacity-40"
                    >
                      ✖ Từ chối duyệt
                    </button>
                  </div>
                ) : (
                  <p className="text-xs italic text-slate-500">
                    Chỉ tài khoản cấp chỉ huy có quyền VERIFICATION:APPROVE (và khác người thẩm tra) mới được phê duyệt.
                  </p>
                )}
              </div>
            </>
          )}
        </section>
      </div>
    </div>
  );
};

export default VerificationSessionPage;
