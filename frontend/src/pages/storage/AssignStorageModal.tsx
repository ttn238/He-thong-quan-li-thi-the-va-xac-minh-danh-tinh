import React, { useEffect, useMemo, useState } from 'react';
import {
  AssignStorageLocationResult,
  AvailableStorageLocation,
} from '../../types/StorageLocation';
import storageService from '../../services/storageService';

interface AssignStorageModalProps {
  isOpen: boolean;
  defaultBodyId?: number;
  currentStatus?: string;
  currentSlotLabel?: string;
  onClose: () => void;
  onSuccess?: (result: AssignStorageLocationResult) => void;
}

export const AssignStorageModal: React.FC<AssignStorageModalProps> = ({
  isOpen,
  defaultBodyId,
  currentStatus,
  currentSlotLabel,
  onClose,
  onSuccess,
}) => {
  const [bodyIdInput, setBodyIdInput] = useState<string>(defaultBodyId ? String(defaultBodyId) : '');
  const [slots, setSlots] = useState<AvailableStorageLocation[]>([]);
  const [selectedKhu, setSelectedKhu] = useState<string>('');
  const [selectedTu, setSelectedTu] = useState<string>('');
  const [selectedSlotId, setSelectedSlotId] = useState<number | null>(null);
  const [loading, setLoading] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  useEffect(() => {
    if (!isOpen) return;
    setBodyIdInput(defaultBodyId ? String(defaultBodyId) : '');
    setSelectedKhu('');
    setSelectedTu('');
    setSelectedSlotId(null);
    setError(null);
    setSuccessMsg(null);

    const loadSlots = async () => {
      setLoading(true);
      try {
        const data = await storageService.getAvailableLocationsForAssignment();
        setSlots(data || []);
        if (data && data.length > 0) {
          setSelectedSlotId(data[0].maViTri);
        }
      } catch (err: any) {
        setError(err.message || 'Không thể tải danh sách ngăn lưu trữ còn trống.');
      } finally {
        setLoading(false);
      }
    };

    loadSlots();
  }, [isOpen, defaultBodyId]);

  const khuOptions = useMemo(
    () => Array.from(new Set(slots.map((s) => s.khu))).sort(),
    [slots]
  );

  const tuOptions = useMemo(() => {
    const filtered = selectedKhu ? slots.filter((s) => s.khu === selectedKhu) : slots;
    return Array.from(new Set(filtered.map((s) => s.tu))).sort();
  }, [slots, selectedKhu]);

  const visibleSlots = useMemo(() => {
    return slots.filter((s) => {
      if (selectedKhu && s.khu !== selectedKhu) return false;
      if (selectedTu && s.tu !== selectedTu) return false;
      return true;
    });
  }, [slots, selectedKhu, selectedTu]);

  if (!isOpen) return null;

  const isBlockedStatus = currentStatus === 'DaBanGiao' || currentStatus === 'DongHoSo';

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setSuccessMsg(null);

    const maHoSoThiThe = Number(bodyIdInput);
    if (!Number.isInteger(maHoSoThiThe) || maHoSoThiThe <= 0) {
      setError('Vui lòng nhập Mã hồ sơ thi thể hợp lệ (số nguyên dương).');
      return;
    }

    if (!selectedSlotId) {
      setError('Vui lòng chọn một ngăn lưu trữ còn chỗ trống.');
      return;
    }

    setSubmitting(true);
    try {
      const res = await storageService.assignStorageLocation({
        maHoSoThiThe,
        maViTri: selectedSlotId,
      });
      setSuccessMsg(res.thongBao);
      if (onSuccess) onSuccess(res);
      setTimeout(() => {
        onClose();
      }, 600);
    } catch (err: any) {
      setError(err.message || 'Không thể phân vị trí lưu trữ cho hồ sơ thi thể.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4">
      <div className="bg-white rounded-xl shadow-xl border border-slate-200 w-full max-w-2xl overflow-hidden">
        {/* Header */}
        <div className="bg-slate-900 text-white px-6 py-4 flex items-center justify-between">
          <div>
            <h2 className="text-lg font-bold tracking-tight">
              PHÂN VỊ TRÍ NGĂN LƯU TRỮ CHO THI THỂ
            </h2>
            <p className="text-xs text-amber-300 mt-0.5">
              Chọn ngăn lạnh còn trống • Tự động chuyển Mới tiếp nhận &rarr; Đang lưu giữ
            </p>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="text-slate-300 hover:text-white text-xl font-bold leading-none px-2"
            aria-label="Đóng"
          >
            &times;
          </button>
        </div>

        <form onSubmit={handleSubmit} className="p-6 space-y-4">
          {/* Body ID & Status Info */}
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 bg-slate-50 p-4 rounded-lg border border-slate-200">
            <div>
              <label className="block text-xs font-semibold text-slate-600 uppercase mb-1">
                Mã hồ sơ thi thể *
              </label>
              <input
                type="number"
                min={1}
                value={bodyIdInput}
                disabled={Boolean(defaultBodyId)}
                onChange={(e) => setBodyIdInput(e.target.value)}
                placeholder="Nhập mã hồ sơ (VD: 1, 2...)"
                className="w-full text-sm border border-slate-300 rounded-lg px-3 py-2 bg-white disabled:bg-slate-100 focus:ring-2 focus:ring-blue-500 outline-none"
                required
              />
            </div>

            <div className="flex flex-col justify-center text-xs text-slate-600 space-y-1">
              {currentSlotLabel && (
                <div>
                  <span className="font-semibold text-slate-700">Vị trí hiện tại:</span>{' '}
                  <span className="text-blue-700 font-semibold">{currentSlotLabel}</span>
                </div>
              )}
              <div className="text-slate-500">
                {isBlockedStatus
                  ? 'Hồ sơ đã bàn giao hoặc đã đóng, không thể phân vị trí.'
                  : 'Hệ thống sẽ gọi sp_XepViTri, kiểm tra sức chứa và tự động cập nhật trạng thái lưu giữ.'}
              </div>
            </div>
          </div>

          {/* Filter Khu & Tu */}
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-slate-600 mb-1">Lọc theo Khu</label>
              <select
                value={selectedKhu}
                onChange={(e) => {
                  setSelectedKhu(e.target.value);
                  setSelectedTu('');
                }}
                className="w-full text-sm border border-slate-300 rounded-lg px-3 py-2 bg-white"
              >
                <option value="">-- Tất cả Khu --</option>
                {khuOptions.map((k) => (
                  <option key={k} value={k}>
                    Khu {k}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-600 mb-1">Lọc theo Tủ</label>
              <select
                value={selectedTu}
                onChange={(e) => setSelectedTu(e.target.value)}
                className="w-full text-sm border border-slate-300 rounded-lg px-3 py-2 bg-white"
              >
                <option value="">-- Tất cả Tủ --</option>
                {tuOptions.map((t) => (
                  <option key={t} value={t}>
                    Tủ {t}
                  </option>
                ))}
              </select>
            </div>
          </div>

          {/* Available slots list */}
          <div>
            <div className="flex items-center justify-between mb-1.5">
              <label className="text-xs font-semibold text-slate-600 uppercase">
                Ngăn lưu trữ còn chỗ trống ({visibleSlots.length})
              </label>
            </div>

            <div className="border border-slate-200 rounded-lg max-h-56 overflow-y-auto">
              {loading ? (
                <div className="p-6 text-center text-sm text-slate-500">
                  Đang tải danh sách ngăn lưu trữ còn trống...
                </div>
              ) : visibleSlots.length === 0 ? (
                <div className="p-6 text-center text-sm text-red-600">
                  Hiện không có ngăn lưu trữ nào còn chỗ trống phù hợp bộ lọc.
                </div>
              ) : (
                <table className="w-full text-sm text-left">
                  <thead className="bg-slate-100 text-xs uppercase text-slate-600 sticky top-0">
                    <tr>
                      <th className="px-3 py-2 w-10">Chọn</th>
                      <th className="px-3 py-2">Khu - Tủ - Ngăn</th>
                      <th className="px-3 py-2 text-center">Đang chứa / Sức chứa</th>
                      <th className="px-3 py-2 text-center">Còn trống</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {visibleSlots.map((slot) => {
                      const isSelected = selectedSlotId === slot.maViTri;
                      return (
                        <tr
                          key={slot.maViTri}
                          onClick={() => setSelectedSlotId(slot.maViTri)}
                          className={`cursor-pointer transition ${
                            isSelected ? 'bg-blue-50' : 'hover:bg-slate-50'
                          }`}
                        >
                          <td className="px-3 py-2 text-center">
                            <input
                              type="radio"
                              name="selectedSlot"
                              checked={isSelected}
                              onChange={() => setSelectedSlotId(slot.maViTri)}
                            />
                          </td>
                          <td className="px-3 py-2 font-semibold text-slate-800">
                            {slot.khu} - {slot.tu} - {slot.ngan}{' '}
                            <span className="text-xs font-normal text-slate-400">#{slot.maViTri}</span>
                          </td>
                          <td className="px-3 py-2 text-center text-slate-600">
                            {slot.dangChua}/{slot.sucChua}
                          </td>
                          <td className="px-3 py-2 text-center">
                            <span className="inline-block px-2 py-0.5 text-xs font-semibold rounded-full bg-emerald-100 text-emerald-800">
                              Còn {slot.conTrong} chỗ
                            </span>
                          </td>
                        </tr>
                      );
                    })}
                  </tbody>
                </table>
              )}
            </div>
          </div>

          {error && (
            <div className="p-3 rounded-lg bg-red-50 border border-red-200 text-sm text-red-700">
              {error}
            </div>
          )}

          {successMsg && (
            <div className="p-3 rounded-lg bg-emerald-50 border border-emerald-200 text-sm text-emerald-800 font-medium">
              {successMsg}
            </div>
          )}

          {/* Actions */}
          <div className="flex items-center justify-end gap-3 pt-2 border-t border-slate-100">
            <button
              type="button"
              onClick={onClose}
              disabled={submitting}
              className="px-4 py-2 text-sm font-semibold text-slate-700 bg-white border border-slate-300 rounded-lg hover:bg-slate-50"
            >
              Hủy
            </button>
            <button
              type="submit"
              disabled={submitting || loading || isBlockedStatus || !selectedSlotId}
              className="px-5 py-2 text-sm font-semibold text-white bg-slate-900 hover:bg-slate-800 rounded-lg disabled:opacity-40 transition"
            >
              {submitting ? 'Đang xử lý...' : 'Xác nhận phân vị trí'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default AssignStorageModal;
