import React, { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import handoverService from '../../services/handoverService';
import bodyService from '../../services/bodyService';
import authHelper from '../../features/auth/authHelper';
import type {
  HandoverEligibleCase,
  HandoverItem,
  HandoverStepCode,
} from '../../types/Handover';

const STEP_LABELS: Record<HandoverStepCode, { label: string; btnClass: string }> = {
  KIEMTRA: {
    label: '1. Kiểm tra thực tế',
    btnClass: 'bg-blue-600 hover:bg-blue-700 text-white',
  },
  GIAO: {
    label: '2. Giao thi thể',
    btnClass: 'bg-amber-500 hover:bg-amber-600 text-slate-950',
  },
  XACNHAN: {
    label: '3. Xác nhận hoàn tất',
    btnClass: 'bg-emerald-600 hover:bg-emerald-700 text-white',
  },
  HUY: {
    label: 'Hủy biên bản',
    btnClass: 'border border-red-300 bg-red-50 hover:bg-red-100 text-red-700',
  },
};

export const HandoverPage: React.FC = () => {
  const [eligible, setEligible] = useState<HandoverEligibleCase[]>([]);
  const [handovers, setHandovers] = useState<HandoverItem[]>([]);
  const [statusFilter, setStatusFilter] = useState('');
  const [keyword, setKeyword] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  // Modal Lập biên bản bàn giao
  const [creatingCase, setCreatingCase] = useState<HandoverEligibleCase | null>(null);
  const [selectedRelativeId, setSelectedRelativeId] = useState<number>(0);
  const [diaDiemBanGiao, setDiaDiemBanGiao] = useState('Nhà tang lễ Bệnh viện / Cơ quan chức năng');
  const [submittingCreate, setSubmittingCreate] = useState(false);

  const [busyId, setBusyId] = useState<number | null>(null);

  const currentUser = authHelper.getCurrentUser();
  const canCreate = authHelper.isAdmin() || authHelper.isMorgue() || authHelper.isOfficer();
  const canExecuteStep = authHelper.isAdmin() || authHelper.isMorgue() || authHelper.isOfficer();

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [elig, paged] = await Promise.all([
        handoverService.getEligibleCases(),
        handoverService.getHandovers({
          keyword: keyword.trim() || undefined,
          trangThai: statusFilter || undefined,
          pageIndex: 1,
          pageSize: 50,
        }),
      ]);
      setEligible(elig || []);
      setHandovers(paged.items || []);
    } catch (err: any) {
      setError(err?.message || 'Không thể tải dữ liệu bàn giao thi thể.');
    } finally {
      setLoading(false);
    }
  }, [keyword, statusFilter]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const openCreateModal = (item: HandoverEligibleCase) => {
    setCreatingCase(item);
    setSelectedRelativeId(item.danhSachNguoiThan[0]?.maNguoiThan ?? 0);
    setDiaDiemBanGiao('Nhà tang lễ / Kho lưu trữ trung tâm');
    setError(null);
  };

  const handleCreateHandover = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!creatingCase) return;
    if (!selectedRelativeId) {
      setError('Vui lòng chọn thân nhân hợp pháp nhận bàn giao.');
      return;
    }

    setSubmittingCreate(true);
    setError(null);
    try {
      const created = await handoverService.createHandover({
        maXacMinh: creatingCase.maXacMinh,
        maNguoiThan: selectedRelativeId,
        maNguoiGiao: currentUser?.maTaiKhoan ?? 1,
        diaDiem: diaDiemBanGiao.trim() || undefined,
      });
      setNotice(`Đã lập biên bản bàn giao #${created.maBanGiao} cho hồ sơ thi thể #${created.maHoSoThiThe}.`);
      setCreatingCase(null);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Không thể lập biên bản bàn giao.');
    } finally {
      setSubmittingCreate(false);
    }
  };

  const handleStep = async (item: HandoverItem, buoc: HandoverStepCode) => {
    if (buoc === 'HUY' && !window.confirm(`Xác nhận hủy biên bản bàn giao #${item.maBanGiao}?`)) {
      return;
    }
    setBusyId(item.maBanGiao);
    setError(null);
    setNotice(null);
    try {
      const updated = await handoverService.executeStep(item.maBanGiao, buoc, item.diaDiem ?? undefined);
      setNotice(`Biên bản #${updated.maBanGiao} đã chuyển sang trạng thái: ${updated.nhanTrangThai}.`);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Không thể cập nhật bước bàn giao.');
    } finally {
      setBusyId(null);
    }
  };

  const handleCloseBody = async (item: HandoverItem) => {
    if (!item.maHoSoThiThe) return;
    if (!window.confirm(`Đóng hồ sơ thi thể #${item.maHoSoThiThe} sau khi đã hoàn tất bàn giao?`)) return;

    setBusyId(item.maBanGiao);
    setError(null);
    setNotice(null);
    try {
      await bodyService.closeBody(item.maHoSoThiThe, `Hoàn tất bàn giao theo biên bản #${item.maBanGiao}`);
      setNotice(`Đã đóng hồ sơ thi thể #${item.maHoSoThiThe} hoàn tất quy trình.`);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Không thể đóng hồ sơ thi thể.');
    } finally {
      setBusyId(null);
    }
  };

  const handlePrint = (item: HandoverItem) => {
    const w = window.open('', '_blank', 'width=800,height=700');
    if (!w) return;
    w.document.write(`
      <html><head><title>Biên bản bàn giao #${item.maBanGiao}</title>
      <style>body{font-family:Segoe UI,Arial,sans-serif;padding:32px;line-height:1.6}h2{text-align:center;text-transform:uppercase}.row{margin:6px 0}.sign{display:flex;justify-content:space-between;margin-top:48px;text-align:center}</style>
      </head><body>
      <div style="text-align:center"><strong>CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM</strong><br/>Độc lập - Tự do - Hạnh phúc</div>
      <h2>BIÊN BẢN BÀN GIAO THI THỂ (#${item.maBanGiao})</h2>
      <div class="row"><strong>Hồ sơ thi thể:</strong> #${item.maHoSoThiThe ?? '-'}</div>
      <div class="row"><strong>Danh tính đã xác minh:</strong> ${item.hoTenNguoiMatTich ?? '-'} (Hồ sơ mất tích #${item.maHoSoMatTich ?? '-'})</div>
      <div class="row"><strong>Thân nhân tiếp nhận:</strong> ${item.hoTenNguoiThan ?? '-'} (${item.quanHeNguoiThan ?? 'Thân nhân'}) - SĐT: ${item.soDienThoaiNguoiThan ?? '-'}</div>
      <div class="row"><strong>Cán bộ bàn giao:</strong> ${item.hoTenNguoiGiao ?? '-'} (${item.donViNguoiGiao ?? ''})</div>
      <div class="row"><strong>Địa điểm:</strong> ${item.diaDiem ?? '-'}</div>
      <div class="row"><strong>Thời gian:</strong> ${new Date(item.thoiGian).toLocaleString('vi-VN')}</div>
      <div class="row"><strong>Trạng thái hiện tại:</strong> ${item.nhanTrangThai}</div>
      <div class="sign"><div><strong>ĐẠI DIỆN BÊN GIAO</strong><br/><br/><br/>${item.hoTenNguoiGiao ?? ''}</div><div><strong>ĐẠI DIỆN THÂN NHÂN</strong><br/><br/><br/>${item.hoTenNguoiThan ?? ''}</div></div>
      <script>window.print();</script></body></html>
    `);
    w.document.close();
  };

  return (
    <div className="mx-auto max-w-7xl p-6 space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">🤝 Quản lý Bàn giao Thi thể</h1>
          <p className="mt-1 text-sm text-slate-500">
            Lập biên bản bàn giao cho các cặp đã duyệt xác minh (v_CapDaXacDinh) và điều phối 4 bước hoàn tất
          </p>
        </div>
        <button
          type="button"
          onClick={loadData}
          disabled={loading}
          className="rounded-lg border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50"
        >
          {loading ? 'Đang tải...' : '↻ Làm mới'}
        </button>
      </div>

      {error && (
        <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
          {error}
        </div>
      )}
      {notice && (
        <div className="rounded-xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-800">
          {notice}
        </div>
      )}

      {/* 1. Danh sách cặp đã duyệt xác minh đủ điều kiện bàn giao */}
      <section className="rounded-xl border border-slate-200 bg-white overflow-hidden shadow-xs">
        <div className="border-b border-slate-200 bg-slate-50 px-5 py-3.5 flex items-center justify-between">
          <div>
            <h2 className="text-sm font-bold uppercase tracking-wider text-slate-800">
              1. Cặp đã duyệt xác minh chờ lập bàn giao ({eligible.length})
            </h2>
            <p className="text-xs text-slate-500">Nguồn: view v_CapDaXacDinh (thi thể đang ở trạng thái Đã xác định)</p>
          </div>
          <Link to="/verifications" className="text-xs font-semibold text-blue-600 hover:underline">
            Xem phiên xác minh →
          </Link>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-left text-sm">
            <thead className="bg-slate-900 text-xs uppercase text-white">
              <tr>
                <th className="px-4 py-3">Xác minh</th>
                <th className="px-4 py-3">Thi thể</th>
                <th className="px-4 py-3">Người mất tích (Đã khớp)</th>
                <th className="px-4 py-3">Vị trí kho</th>
                <th className="px-4 py-3">Thân nhân hợp pháp</th>
                <th className="px-4 py-3 text-right">Thao tác</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {eligible.length === 0 ? (
                <tr>
                  <td colSpan={6} className="px-4 py-6 text-center text-xs text-slate-400">
                    Hiện chưa có cặp nào đã duyệt xác minh đang chờ lập biên bản bàn giao.
                  </td>
                </tr>
              ) : (
                eligible.map((item) => (
                  <tr key={item.maXacMinh} className="hover:bg-slate-50">
                    <td className="px-4 py-3 font-mono text-xs font-bold text-[#0f2b4d]">#{item.maXacMinh}</td>
                    <td className="px-4 py-3 font-semibold">
                      <Link to={`/bodies/${item.maHoSoThiThe}`} className="text-blue-700 hover:underline">
                        Hồ sơ #{item.maHoSoThiThe}
                      </Link>
                    </td>
                    <td className="px-4 py-3 font-semibold text-slate-900">
                      {item.hoTenNguoiMatTich} (#{item.maHoSoMatTich})
                    </td>
                    <td className="px-4 py-3 text-xs text-slate-600">{item.viTriLuuTruHienThi || 'Chưa xếp'}</td>
                    <td className="px-4 py-3 text-xs text-slate-600">
                      {item.danhSachNguoiThan.length > 0
                        ? `${item.danhSachNguoiThan[0].hoTen} (${item.danhSachNguoiThan.length} người)`
                        : 'Chưa có thông tin thân nhân'}
                    </td>
                    <td className="px-4 py-3 text-right">
                      {canCreate && (
                        <button
                          type="button"
                          onClick={() => openCreateModal(item)}
                          disabled={item.danhSachNguoiThan.length === 0}
                          className="rounded-lg bg-[#0f2b4d] px-3 py-1.5 text-xs font-semibold text-white hover:bg-slate-800 disabled:opacity-40"
                        >
                          Lập biên bản bàn giao
                        </button>
                      )}
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </section>

      {/* 2. Danh sách biên bản bàn giao & Chuyển bước */}
      <section className="rounded-xl border border-slate-200 bg-white overflow-hidden shadow-xs">
        <div className="border-b border-slate-200 bg-slate-50 px-5 py-3.5 flex flex-wrap items-center justify-between gap-3">
          <h2 className="text-sm font-bold uppercase tracking-wider text-slate-800">
            2. Danh sách Biên bản bàn giao &amp; Chuyển bước ({handovers.length})
          </h2>
          <div className="flex flex-wrap items-center gap-2">
            <input
              type="text"
              value={keyword}
              onChange={(e) => setKeyword(e.target.value)}
              placeholder="Tìm tên người mất tích / thân nhân..."
              className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs outline-none"
            />
            <select
              value={statusFilter}
              onChange={(e) => setStatusFilter(e.target.value)}
              className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs outline-none"
            >
              <option value="">-- Tất cả trạng thái --</option>
              <option value="ChoBanGiao">Chờ bàn giao</option>
              <option value="DangKiemTra">Đang kiểm tra</option>
              <option value="DaGiao">Đã giao thi thể</option>
              <option value="DaXacNhan">Đã xác nhận hoàn tất</option>
              <option value="DaHuy">Đã hủy</option>
            </select>
          </div>
        </div>

        <div className="divide-y divide-slate-100">
          {handovers.length === 0 ? (
            <div className="p-8 text-center text-sm text-slate-400">
              Chưa có biên bản bàn giao nào phù hợp.
            </div>
          ) : (
            handovers.map((item) => {
              const isConfirmed = item.trangThai === 'DaXacNhan';
              const canCloseBody = isConfirmed && item.trangThaiThiThe === 'DaBanGiao';
              return (
                <div key={item.maBanGiao} className="p-5 space-y-3">
                  <div className="flex flex-wrap items-start justify-between gap-3">
                    <div>
                      <div className="flex flex-wrap items-center gap-2">
                        <span className="font-mono text-sm font-bold text-[#0f2b4d]">
                          Biên bản #{item.maBanGiao}
                        </span>
                        <span
                          className="rounded-full px-2.5 py-0.5 text-xs font-semibold"
                          style={{ backgroundColor: item.mauTrangThai, color: item.mauChuTrangThai }}
                        >
                          {item.nhanTrangThai}
                        </span>
                        {item.nhanTrangThaiThiThe && (
                          <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-medium text-slate-700">
                            Thi thể #{item.maHoSoThiThe}: {item.nhanTrangThaiThiThe}
                          </span>
                        )}
                      </div>
                      <div className="mt-1 text-sm font-semibold text-slate-900">
                        {item.hoTenNguoiMatTich || `Hồ sơ mất tích #${item.maHoSoMatTich}`} ↔ Thân nhân:{' '}
                        {item.hoTenNguoiThan} ({item.quanHeNguoiThan || 'Thân nhân'} • {item.soDienThoaiNguoiThan || 'Chưa có SĐT'})
                      </div>
                      <div className="mt-0.5 text-xs text-slate-500">
                        Địa điểm: {item.diaDiem || 'Chưa ghi'} • Người giao: {item.hoTenNguoiGiao} • Thời gian:{' '}
                        {new Date(item.thoiGian).toLocaleString('vi-VN')}
                      </div>
                    </div>

                    <button
                      type="button"
                      onClick={() => handlePrint(item)}
                      className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                    >
                      🖨 In biên bản
                    </button>
                  </div>

                  {/* Stepper 4 bước */}
                  <div className="flex flex-wrap items-center gap-2 pt-1 text-xs">
                    {canExecuteStep &&
                      item.buocTiepTheoHopLe.map((step) => {
                        const code = step as HandoverStepCode;
                        const meta = STEP_LABELS[code];
                        if (!meta) return null;
                        return (
                          <button
                            key={code}
                            type="button"
                            disabled={busyId === item.maBanGiao}
                            onClick={() => handleStep(item, code)}
                            className={`rounded-lg px-3.5 py-1.5 font-semibold transition disabled:opacity-40 ${meta.btnClass}`}
                          >
                            {meta.label}
                          </button>
                        );
                      })}

                    {canExecuteStep && canCloseBody && (
                      <button
                        type="button"
                        disabled={busyId === item.maBanGiao}
                        onClick={() => handleCloseBody(item)}
                        className="rounded-lg bg-slate-900 px-3.5 py-1.5 font-semibold text-amber-300 hover:bg-slate-800 disabled:opacity-40"
                      >
                        4. Đóng hồ sơ thi thể
                      </button>
                    )}
                  </div>
                </div>
              );
            })
          )}
        </div>
      </section>

      {/* Modal Lập biên bản bàn giao */}
      {creatingCase && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/60 p-4"
          onClick={() => setCreatingCase(null)}
        >
          <div
            className="w-full max-w-lg rounded-xl bg-white shadow-2xl overflow-hidden border border-slate-200"
            onClick={(e) => e.stopPropagation()}
          >
            <div className="bg-[#0f2b4d] text-white px-5 py-3.5 flex items-center justify-between">
              <div>
                <h3 className="text-base font-bold">Lập biên bản bàn giao thi thể</h3>
                <p className="text-xs text-amber-300">
                  Thi thể #{creatingCase.maHoSoThiThe} ↔ {creatingCase.hoTenNguoiMatTich}
                </p>
              </div>
              <button onClick={() => setCreatingCase(null)} className="text-xl leading-none">
                &times;
              </button>
            </div>
            <form onSubmit={handleCreateHandover} className="p-5 space-y-4 text-sm">
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">
                  Thân nhân hợp pháp tiếp nhận <span className="text-red-500">*</span>
                </label>
                <select
                  value={selectedRelativeId}
                  onChange={(e) => setSelectedRelativeId(Number(e.target.value))}
                  className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm"
                >
                  {creatingCase.danhSachNguoiThan.map((rel) => (
                    <option key={rel.maNguoiThan} value={rel.maNguoiThan}>
                      {rel.hoTen} ({rel.quanHe || 'Thân nhân'}) — {rel.soDienThoai || 'Không SĐT'}
                    </option>
                  ))}
                </select>
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">
                  Địa điểm bàn giao
                </label>
                <input
                  type="text"
                  maxLength={255}
                  value={diaDiemBanGiao}
                  onChange={(e) => setDiaDiemBanGiao(e.target.value)}
                  className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div className="flex justify-end gap-2 pt-2 border-t border-slate-100">
                <button
                  type="button"
                  onClick={() => setCreatingCase(null)}
                  className="rounded-lg border border-slate-300 px-4 py-2 text-xs font-semibold text-slate-700"
                >
                  Hủy
                </button>
                <button
                  type="submit"
                  disabled={submittingCreate}
                  className="rounded-lg bg-[#0f2b4d] px-4 py-2 text-xs font-semibold text-white hover:bg-slate-800 disabled:opacity-50"
                >
                  {submittingCreate ? 'Đang lập...' : 'Xác nhận lập biên bản'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default HandoverPage;
