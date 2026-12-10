import React, { useCallback, useEffect, useMemo, useState } from 'react';
import storageService from '../../services/storageService';
import authHelper from '../../features/auth/authHelper';
import type { StorageMap, StorageMapCompartment } from '../../types/StorageLocation';
import StorageHistoryModal from './StorageHistoryModal';

const LEVEL_STYLE: Record<StorageMapCompartment['mucDo'], { bg: string; border: string; text: string; label: string }> = {
  Trong: { bg: 'bg-emerald-50', border: 'border-emerald-500', text: 'text-emerald-700', label: 'Trống' },
  MotPhan: { bg: 'bg-amber-50', border: 'border-amber-500', text: 'text-amber-700', label: 'Đang chứa một phần' },
  DaDay: { bg: 'bg-red-50', border: 'border-red-600', text: 'text-red-700', label: 'Đã đầy' },
};

type ActionMode = 'assign' | 'move' | null;

interface StorageGridMapProps {
  onChanged?: () => void;
  /** Tăng giá trị này để buộc sơ đồ tải lại (vd. sau khi phân vị trí từ hộp thoại khác). */
  refreshSignal?: number;
}

export const StorageGridMap: React.FC<StorageGridMapProps> = ({ onChanged, refreshSignal = 0 }) => {
  const [khu, setKhu] = useState('');
  const [tu, setTu] = useState('');
  const [map, setMap] = useState<StorageMap | null>(null);
  const [allCells, setAllCells] = useState<StorageMapCompartment[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [selectedId, setSelectedId] = useState<number | null>(null);
  const [mode, setMode] = useState<ActionMode>(null);
  const [bodyId, setBodyId] = useState('');
  const [reason, setReason] = useState('');
  const [targetId, setTargetId] = useState('');
  const [busy, setBusy] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);
  const [historyBodyId, setHistoryBodyId] = useState<number | null>(null);

  const canModify = authHelper.isAdmin() || authHelper.isMorgue() || authHelper.isOfficer() || authHelper.isApprover();

  const load = useCallback(async (k: string, t: string) => {
    setLoading(true);
    setError(null);
    try {
      const [data, all] = await Promise.all([
        storageService.getMap(k || undefined, t || undefined),
        Promise.resolve(null),
      ]);
      setMap(data);
      // Ngăn đích có thể ở bất kỳ khu/tủ nào -> tải toàn bộ các khu (API chỉ trả ngăn khi đã chọn khu).
      const maps = await Promise.all((data.danhSachKhu ?? []).map((kh) => storageService.getMap(kh)));
      setAllCells(all ?? maps.flatMap((m) => m.danhSachNgan ?? []));
    } catch (e: any) {
      setError(e?.message || 'Không thể tải sơ đồ ngăn lạnh.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load(khu, tu);
  }, [khu, tu, load, refreshSignal]);

  const cells = map?.danhSachNgan ?? [];
  const selected = useMemo(() => cells.find((c) => c.maViTri === selectedId) ?? null, [cells, selectedId]);
  const freeTargets = useMemo(
    () => allCells.filter((c) => c.conTrong > 0 && c.maViTri !== selectedId),
    [allCells, selectedId],
  );

  const grouped = useMemo(() => {
    const g = new Map<string, StorageMapCompartment[]>();
    cells.forEach((c) => g.set(c.tu, [...(g.get(c.tu) ?? []), c]));
    return Array.from(g.entries());
  }, [cells]);

  const closePopup = () => {
    setSelectedId(null);
    setMode(null);
    setBodyId('');
    setReason('');
    setTargetId('');
    setActionError(null);
  };

  const openCell = (c: StorageMapCompartment) => {
    setSelectedId(c.maViTri);
    setMode(null);
    setActionError(null);
  };

  const startMode = (m: ActionMode, occupantId?: number) => {
    setMode(m);
    setActionError(null);
    setReason(m === 'assign' ? 'Xếp thi thể vào ngăn lưu trữ' : '');
    setBodyId(occupantId ? String(occupantId) : '');
    setTargetId('');
  };

  const submit = async () => {
    if (!selected) return;
    const body = Number(bodyId);
    if (!Number.isInteger(body) || body <= 0) return setActionError('Vui lòng nhập mã hồ sơ thi thể hợp lệ.');
    if (!reason.trim()) return setActionError('Vui lòng nhập lý do.');
    const destination = mode === 'assign' ? selected.maViTri : Number(targetId);
    if (!destination) return setActionError('Vui lòng chọn ngăn đích.');

    setBusy(true);
    setActionError(null);
    try {
      // Xếp mới (7.4) dùng /storage/assign; điều chuyển giữa các ngăn (7.6) dùng /storage/move
      const res = mode === 'assign'
        ? await storageService.assignStorageLocation({ maHoSoThiThe: body, maViTri: destination })
        : await storageService.moveBody({
            maHoSoThiThe: body,
            maViTriMoi: destination,
            lyDoDiChuyen: reason.trim(),
          });
      setNotice(
        'viTriDayDu' in res
          ? `Đã xếp thi thể #${res.maHoSoThiThe} vào ngăn [${res.viTriDayDu}].`
          : res.message,
      );
      closePopup();
      await load(khu, tu); // cập nhật ngay, không tải lại trang
      onChanged?.();
    } catch (e: any) {
      setActionError(e?.message || 'Thao tác không thành công.');
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="bg-white rounded-xl border border-slate-200 p-4 space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h2 className="text-xs font-bold uppercase tracking-wider text-slate-600">Sơ đồ ngăn lạnh (Grid Map)</h2>
        <div className="flex flex-wrap items-center gap-2 text-sm">
          <select
            value={khu}
            onChange={(e) => { setKhu(e.target.value); setTu(''); closePopup(); }}
            className="border border-slate-300 rounded-lg px-3 py-1.5 bg-white"
          >
            <option value="">-- Chọn Khu --</option>
            {(map?.danhSachKhu ?? []).map((k) => <option key={k} value={k}>Khu {k}</option>)}
          </select>
          <select
            value={tu}
            disabled={!khu}
            onChange={(e) => { setTu(e.target.value); closePopup(); }}
            className="border border-slate-300 rounded-lg px-3 py-1.5 bg-white disabled:opacity-50"
          >
            <option value="">-- Tất cả Tủ --</option>
            {(map?.danhSachTu ?? []).map((t) => <option key={t} value={t}>Tủ {t}</option>)}
          </select>
          <button
            type="button"
            onClick={() => load(khu, tu)}
            disabled={loading}
            className="px-3 py-1.5 rounded-lg border border-slate-300 hover:bg-slate-50 text-xs font-medium disabled:opacity-50"
          >
            {loading ? 'Đang tải...' : '↻ Làm mới'}
          </button>
        </div>
      </div>

      <div className="flex flex-wrap gap-4 text-xs text-slate-600">
        {(['Trong', 'MotPhan', 'DaDay'] as const).map((k) => (
          <span key={k} className="inline-flex items-center gap-1.5">
            <span className={`w-3 h-3 rounded-sm border-2 ${LEVEL_STYLE[k].bg} ${LEVEL_STYLE[k].border}`} />
            {LEVEL_STYLE[k].label}
          </span>
        ))}
      </div>

      {notice && (
        <div className="bg-emerald-50 border border-emerald-200 text-emerald-800 text-sm px-3 py-2 rounded-lg flex justify-between">
          <span>{notice}</span>
          <button onClick={() => setNotice(null)} className="font-bold">✕</button>
        </div>
      )}
      {error && <div className="bg-red-50 border border-red-200 text-red-700 text-sm px-3 py-2 rounded-lg">{error}</div>}

      {!khu ? (
        <p className="text-sm text-slate-400 py-6 text-center">Chọn một Khu để xem sơ đồ các ngăn lạnh.</p>
      ) : grouped.length === 0 && !loading ? (
        <p className="text-sm text-slate-400 py-6 text-center">Không có ngăn nào trong khu này.</p>
      ) : (
        grouped.map(([tuName, items]) => (
          <div key={tuName}>
            <h3 className="text-xs font-semibold text-slate-500 uppercase mb-2">Tủ {tuName} ({items.length} ngăn)</h3>
            <div className="grid grid-cols-3 sm:grid-cols-4 md:grid-cols-6 lg:grid-cols-8 gap-2">
              {items.map((c) => {
                const s = LEVEL_STYLE[c.mucDo];
                const first = c.thiTheDangLuuGiu[0];
                return (
                  <button
                    key={c.maViTri}
                    type="button"
                    onClick={() => openCell(c)}
                    title={`Ngăn ${c.ngan} • Sức chứa ${c.sucChua} • Đang chứa ${c.dangChua}${
                      first ? ` • Hồ sơ #${first.maHoSoThiThe}` : ''
                    }`}
                    className={`p-2 rounded-lg border-2 text-left transition hover:shadow-md ${s.bg} ${s.border} ${
                      selectedId === c.maViTri ? 'ring-2 ring-blue-500' : ''
                    }`}
                  >
                    <div className="text-sm font-bold text-slate-900">{c.ngan}</div>
                    <div className={`text-xs font-semibold ${s.text}`}>{c.dangChua}/{c.sucChua}</div>
                  </button>
                );
              })}
            </div>
          </div>
        ))
      )}

      {selected && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4" onClick={closePopup}>
          <div className="bg-white rounded-xl shadow-2xl w-full max-w-md overflow-hidden" onClick={(e) => e.stopPropagation()}>
            <div className="bg-slate-900 text-white px-5 py-3 flex items-center justify-between">
              <div>
                <div className="font-bold">Ngăn {selected.ngan} (#{selected.maViTri})</div>
                <div className="text-xs text-amber-300">Khu {selected.khu} • Tủ {selected.tu}</div>
              </div>
              <button onClick={closePopup} className="text-xl">✕</button>
            </div>

            <div className="p-5 space-y-3 text-sm">
              <div className="flex items-center justify-between">
                <span className="text-slate-500">Trạng thái</span>
                <span className={`font-semibold ${LEVEL_STYLE[selected.mucDo].text}`}>{LEVEL_STYLE[selected.mucDo].label}</span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-slate-500">Sức chứa</span>
                <span className="font-semibold">{selected.dangChua}/{selected.sucChua} (còn trống {selected.conTrong})</span>
              </div>

              <div>
                <div className="text-slate-500 mb-1">Thi thể đang lưu giữ</div>
                {selected.thiTheDangLuuGiu.length === 0 ? (
                  <div className="text-slate-400 italic">Ngăn đang trống</div>
                ) : (
                  <ul className="space-y-1.5">
                    {selected.thiTheDangLuuGiu.map((o) => (
                      <li key={o.maHoSoThiThe} className="flex items-center justify-between gap-2 bg-slate-50 border border-slate-200 rounded-lg px-3 py-2">
                        <div>
                          <div className="font-semibold">Hồ sơ #{o.maHoSoThiThe}</div>
                          <div className="text-xs text-slate-500">Tiếp nhận: {new Date(o.thoiGianTiepNhan).toLocaleString('vi-VN')}</div>
                        </div>
                        <div className="flex items-center gap-1.5">
                          <button
                            type="button"
                            onClick={() => setHistoryBodyId(o.maHoSoThiThe)}
                            className="px-2.5 py-1 text-xs font-medium text-slate-700 bg-white border border-slate-300 hover:bg-slate-100 rounded-md"
                          >
                            Lịch sử
                          </button>
                          {canModify && (
                            <button
                              type="button"
                              onClick={() => startMode('move', o.maHoSoThiThe)}
                              className="px-2.5 py-1 text-xs font-medium text-blue-700 bg-blue-50 hover:bg-blue-100 rounded-md"
                            >
                              Chuyển ngăn
                            </button>
                          )}
                        </div>
                      </li>
                    ))}
                  </ul>
                )}
              </div>

              {selected.conTrong <= 0 && (
                <div className="bg-red-50 border border-red-200 text-red-700 text-xs px-3 py-2 rounded-lg font-medium">
                  Cảnh báo: Ngăn này đã đầy sức chứa ({selected.dangChua}/{selected.sucChua}). Không thể xếp thêm thi thể mới — vui lòng chọn ngăn khác hoặc điều chuyển bớt thi thể.
                </div>
              )}

              {canModify && !mode && selected.conTrong > 0 && (
                <button
                  onClick={() => startMode('assign')}
                  className="w-full bg-slate-900 hover:bg-slate-800 text-white font-semibold py-2 rounded-lg"
                >
                  Xếp thi thể vào ngăn này
                </button>
              )}

              {mode && (
                <div className="border-t border-slate-200 pt-3 space-y-2">
                  <div className="font-semibold text-slate-700">
                    {mode === 'assign' ? 'Xếp thi thể vào ngăn này' : 'Chuyển sang ngăn khác'}
                  </div>
                  <input
                    type="number"
                    value={bodyId}
                    onChange={(e) => setBodyId(e.target.value)}
                    readOnly={mode === 'move'}
                    placeholder="Mã hồ sơ thi thể"
                    className="w-full border border-slate-300 rounded-lg px-3 py-2 read-only:bg-slate-100"
                  />
                  {mode === 'move' && (
                    <select
                      value={targetId}
                      onChange={(e) => setTargetId(e.target.value)}
                      className="w-full border border-slate-300 rounded-lg px-3 py-2 bg-white"
                    >
                      <option value="">-- Chọn ngăn đích (còn chỗ trống) --</option>
                      {freeTargets.map((c) => (
                        <option key={c.maViTri} value={c.maViTri}>
                          Khu {c.khu} - Tủ {c.tu} - Ngăn {c.ngan} (trống {c.conTrong})
                        </option>
                      ))}
                    </select>
                  )}
                  <textarea
                    value={reason}
                    onChange={(e) => setReason(e.target.value)}
                    rows={2}
                    maxLength={500}
                    placeholder="Lý do (VD: Bảo trì ngăn lạnh, Chuyển khu chuyên biệt...)"
                    className="w-full border border-slate-300 rounded-lg px-3 py-2"
                  />
                  {actionError && <div className="text-red-600 text-xs">{actionError}</div>}
                  <div className="flex justify-end gap-2">
                    <button onClick={() => setMode(null)} disabled={busy} className="px-3 py-1.5 rounded-lg bg-slate-100 hover:bg-slate-200">Hủy</button>
                    <button onClick={submit} disabled={busy} className="px-4 py-1.5 rounded-lg bg-blue-600 hover:bg-blue-700 text-white font-semibold disabled:opacity-50">
                      {busy ? 'Đang xử lý...' : 'Xác nhận'}
                    </button>
                  </div>
                </div>
              )}
            </div>
          </div>
        </div>
      )}

      <StorageHistoryModal bodyId={historyBodyId} onClose={() => setHistoryBodyId(null)} />
    </div>
  );
};

export default StorageGridMap;

