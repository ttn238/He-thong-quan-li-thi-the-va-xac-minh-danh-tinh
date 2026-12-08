import React, { useEffect, useMemo, useState } from 'react';
import storageService from '../../services/storageService';
import type { StorageMapCompartment } from '../../types/StorageLocation';

interface MoveStorageModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSuccess: () => void;
  initialBodyId?: number | null;
  initialSourceLocationId?: number | null;
}

export const MoveStorageModal: React.FC<MoveStorageModalProps> = ({
  isOpen,
  onClose,
  onSuccess,
  initialBodyId = null,
  initialSourceLocationId = null,
}) => {
  const [allCells, setAllCells] = useState<StorageMapCompartment[]>([]);
  const [loadingCells, setLoadingCells] = useState(false);

  const [bodyId, setBodyId] = useState('');
  const [targetId, setTargetId] = useState('');
  const [reason, setReason] = useState('');
  const [capacityWarning, setCapacityWarning] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!isOpen) return;
    setBodyId(initialBodyId ? String(initialBodyId) : '');
    setTargetId('');
    setReason('');
    setCapacityWarning(null);
    setError(null);

    const loadAllCompartments = async () => {
      setLoadingCells(true);
      try {
        const root = await storageService.getMap();
        const zones = root.danhSachKhu ?? [];
        const zoneMaps = await Promise.all(zones.map((k) => storageService.getMap(k)));
        setAllCells(zoneMaps.flatMap((m) => m.danhSachNgan ?? []));
      } catch (err: any) {
        setError(err?.message || 'Không thể tải danh sách ngăn lưu trữ.');
      } finally {
        setLoadingCells(false);
      }
    };

    loadAllCompartments();
  }, [isOpen, initialBodyId]);

  const occupiedBodies = useMemo(() => {
    const list: { maHoSoThiThe: number; maViTri: number; label: string }[] = [];
    for (const c of allCells) {
      for (const o of c.thiTheDangLuuGiu) {
        list.push({
          maHoSoThiThe: o.maHoSoThiThe,
          maViTri: c.maViTri,
          label: `Hồ sơ #${o.maHoSoThiThe} (Đang ở Khu ${c.khu} - Tủ ${c.tu} - Ngăn ${c.ngan})`,
        });
      }
    }
    return list;
  }, [allCells]);

  const selectedTarget = useMemo(
    () => allCells.find((c) => c.maViTri === Number(targetId)) ?? null,
    [allCells, targetId]
  );

  const handleSelectTarget = async (value: string) => {
    setTargetId(value);
    setCapacityWarning(null);
    setError(null);
    const id = Number(value);
    if (!id) return;

    const localCell = allCells.find((c) => c.maViTri === id);
    if (localCell && localCell.conTrong <= 0) {
      setCapacityWarning(
        `CẢNH BÁO: Ngăn [Khu ${localCell.khu} - Tủ ${localCell.tu} - Ngăn ${localCell.ngan}] đã đầy sức chứa (${localCell.dangChua}/${localCell.sucChua}). Vui lòng chọn ngăn khác.`
      );
      return;
    }

    try {
      const check = await storageService.checkCapacity(id);
      if (!check.conCho) {
        setCapacityWarning(`CẢNH BÁO: ${check.thongBao}`);
      }
    } catch {
      // Nếu lỗi kiểm tra phụ, backend vẫn kiểm tra chặt qua sp_XepViTri khi submit
    }
  };

  if (!isOpen) return null;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    const parsedBody = Number(bodyId);
    const parsedTarget = Number(targetId);

    if (!Number.isInteger(parsedBody) || parsedBody <= 0) {
      setError('Vui lòng chọn hoặc nhập mã hồ sơ thi thể hợp lệ.');
      return;
    }
    if (!Number.isInteger(parsedTarget) || parsedTarget <= 0) {
      setError('Vui lòng chọn ngăn lưu trữ đích.');
      return;
    }
    if (selectedTarget && selectedTarget.conTrong <= 0) {
      setError(
        `Ngăn [${selectedTarget.khu} - ${selectedTarget.tu} - ${selectedTarget.ngan}] đã đầy sức chứa (${selectedTarget.dangChua}/${selectedTarget.sucChua}), không thể điều chuyển vào đây.`
      );
      return;
    }
    if (!reason.trim()) {
      setError('Vui lòng nhập lý do điều chuyển vị trí.');
      return;
    }

    setSubmitting(true);
    try {
      await storageService.moveBody({
        maHoSoThiThe: parsedBody,
        maViTriMoi: parsedTarget,
        lyDoDiChuyen: reason.trim(),
      });
      onSuccess();
      onClose();
    } catch (err: any) {
      setError(err?.message || 'Điều chuyển vị trí thi thể thất bại.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/60 backdrop-blur-xs p-4"
      onClick={onClose}
    >
      <div
        className="bg-white rounded-xl shadow-2xl w-full max-w-lg overflow-hidden border border-slate-200"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="bg-[#0f2b4d] text-white px-5 py-4 flex items-center justify-between">
          <div>
            <h3 className="text-base font-bold">Điều chuyển vị trí thi thể</h3>
            <p className="text-xs text-amber-300 mt-0.5">
              Chuyển thi thể sang ngăn lạnh mới và tự động giải phóng ngăn cũ
            </p>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="text-slate-300 hover:text-white text-xl leading-none"
          >
            &times;
          </button>
        </div>

        <form onSubmit={handleSubmit} className="p-5 space-y-4 text-sm">
          {error && (
            <div className="bg-red-50 border border-red-200 text-red-700 text-xs px-3 py-2.5 rounded-lg">
              {error}
            </div>
          )}

          {capacityWarning && (
            <div className="bg-amber-50 border border-amber-300 text-amber-900 text-xs px-3 py-2.5 rounded-lg font-medium">
              {capacityWarning}
            </div>
          )}

          <div>
            <label className="block text-xs font-semibold text-slate-700 mb-1">
              Hồ sơ thi thể cần điều chuyển <span className="text-red-500">*</span>
            </label>
            {occupiedBodies.length > 0 && !initialBodyId && (
              <select
                value={bodyId}
                onChange={(e) => setBodyId(e.target.value)}
                disabled={loadingCells}
                className="w-full border border-slate-300 rounded-lg px-3 py-2 bg-white mb-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"
              >
                <option value="">-- Chọn nhanh thi thể đang lưu giữ --</option>
                {occupiedBodies.map((b) => (
                  <option key={`${b.maViTri}-${b.maHoSoThiThe}`} value={b.maHoSoThiThe}>
                    {b.label}
                  </option>
                ))}
              </select>
            )}
            <input
              type="number"
              min={1}
              value={bodyId}
              onChange={(e) => setBodyId(e.target.value)}
              readOnly={Boolean(initialBodyId)}
              placeholder="Nhập mã hồ sơ thi thể (VD: 1)"
              className="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm read-only:bg-slate-100 focus:ring-2 focus:ring-blue-500 outline-none"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700 mb-1">
              Ngăn lưu trữ đích <span className="text-red-500">*</span>
            </label>
            <select
              value={targetId}
              onChange={(e) => handleSelectTarget(e.target.value)}
              disabled={loadingCells}
              className="w-full border border-slate-300 rounded-lg px-3 py-2 bg-white text-sm focus:ring-2 focus:ring-blue-500 outline-none"
            >
              <option value="">
                {loadingCells ? 'Đang tải danh sách ngăn...' : '-- Chọn ngăn lưu trữ đích --'}
              </option>
              {allCells
                .filter((c) => c.maViTri !== initialSourceLocationId)
                .map((c) => {
                  const isFull = c.conTrong <= 0;
                  return (
                    <option key={c.maViTri} value={c.maViTri}>
                      Khu {c.khu} - Tủ {c.tu} - Ngăn {c.ngan}{' '}
                      {isFull
                        ? `(ĐÃ ĐẦY ${c.dangChua}/${c.sucChua})`
                        : `(còn trống ${c.conTrong}/${c.sucChua})`}
                    </option>
                  );
                })}
            </select>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700 mb-1">
              Lý do điều chuyển <span className="text-red-500">*</span>
            </label>
            <textarea
              value={reason}
              onChange={(e) => setReason(e.target.value)}
              rows={3}
              maxLength={500}
              placeholder="VD: Bảo trì ngăn lạnh định kỳ, chuyển khu chuyên biệt..."
              className="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-slate-100">
            <button
              type="button"
              onClick={onClose}
              disabled={submitting}
              className="px-4 py-2 rounded-lg border border-slate-300 text-slate-700 hover:bg-slate-50 font-medium"
            >
              Hủy bỏ
            </button>
            <button
              type="submit"
              disabled={submitting || Boolean(selectedTarget && selectedTarget.conTrong <= 0)}
              className="px-4 py-2 rounded-lg bg-[#0f2b4d] hover:bg-slate-800 text-white font-semibold disabled:opacity-50"
            >
              {submitting ? 'Đang điều chuyển...' : 'Xác nhận điều chuyển'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default MoveStorageModal;
