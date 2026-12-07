import React, { useEffect, useMemo, useState } from 'react';
import storageService from '../../services/storageService';
import { AvailableStorageLocation, ReceiveBodyResult } from '../../types/StorageLocation';

interface ReceiveBodyModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSuccess: (result: ReceiveBodyResult) => void;
}

type ReceiveMode = 'existing' | 'new';

export const ReceiveBodyModal: React.FC<ReceiveBodyModalProps> = ({
  isOpen,
  onClose,
  onSuccess,
}) => {
  const [mode, setMode] = useState<ReceiveMode>('existing');
  const [availableLocations, setAvailableLocations] = useState<AvailableStorageLocation[]>([]);
  const [loadingLocations, setLoadingLocations] = useState(false);
  const [selectedKhu, setSelectedKhu] = useState('');
  const [selectedViTri, setSelectedViTri] = useState<number>(0);

  // Chế độ tiếp nhận hồ sơ đã có
  const [maHoSoThiThe, setMaHoSoThiThe] = useState('');

  // Chế độ lập mới hồ sơ khi tiếp nhận
  const [thoiGianPhatHien, setThoiGianPhatHien] = useState(() =>
    new Date().toISOString().slice(0, 16),
  );
  const [diaDiem, setDiaDiem] = useState('');
  const [gioiTinh, setGioiTinh] = useState<'Nam' | 'Nu' | 'Khac' | 'KhongXacDinh'>('KhongXacDinh');
  const [tuoiUocLuong, setTuoiUocLuong] = useState('');
  const [chieuCao, setChieuCao] = useState('');
  const [dacDiemCoThe, setDacDiemCoThe] = useState('');
  const [ghiChu, setGhiChu] = useState('');

  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!isOpen) return;
    setError(null);
    setLoadingLocations(true);
    storageService
      .getAvailableLocationsForAssignment()
      .then((items) => {
        setAvailableLocations(items || []);
        if (items && items.length > 0) {
          setSelectedViTri(items[0].maViTri);
        }
      })
      .catch((err: any) => {
        setError(err?.message || 'Không thể tải danh sách ngăn lưu trữ còn trống.');
      })
      .finally(() => setLoadingLocations(false));
  }, [isOpen]);

  const khuOptions = useMemo(
    () => Array.from(new Set(availableLocations.map((x) => x.khu))).sort(),
    [availableLocations],
  );

  const filteredLocations = useMemo(() => {
    if (!selectedKhu) return availableLocations;
    return availableLocations.filter((x) => x.khu === selectedKhu);
  }, [availableLocations, selectedKhu]);

  if (!isOpen) return null;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    if (!selectedViTri || selectedViTri <= 0) {
      setError('Vui lòng chọn ngăn lưu trữ tiếp nhận còn chỗ trống.');
      return;
    }

    if (mode === 'existing') {
      const parsedId = Number(maHoSoThiThe);
      if (!Number.isInteger(parsedId) || parsedId <= 0) {
        setError('Vui lòng nhập mã hồ sơ thi thể hợp lệ (> 0).');
        return;
      }

      setSubmitting(true);
      try {
        const res = await storageService.receiveBody({
          maHoSoThiThe: parsedId,
          maViTri: selectedViTri,
          ghiChu: ghiChu.trim() || undefined,
        });
        onSuccess(res);
        onClose();
      } catch (err: any) {
        setError(err?.message || 'Không thể tiếp nhận thi thể vào ngăn lưu trữ.');
      } finally {
        setSubmitting(false);
      }
      return;
    }

    if (!diaDiem.trim()) {
      setError('Vui lòng nhập địa điểm phát hiện khi lập hồ sơ tiếp nhận.');
      return;
    }

    setSubmitting(true);
    try {
      const res = await storageService.receiveBody({
        maViTri: selectedViTri,
        ghiChu: ghiChu.trim() || undefined,
        hoSoMoi: {
          thoiGianPhatHien: new Date(thoiGianPhatHien).toISOString(),
          diaDiem: diaDiem.trim(),
          gioiTinh,
          tuoiUocLuong: tuoiUocLuong ? Number(tuoiUocLuong) : null,
          chieuCao: chieuCao ? Number(chieuCao) : null,
          dacDiemCoThe: dacDiemCoThe.trim() || null,
        },
      });
      onSuccess(res);
      onClose();
    } catch (err: any) {
      setError(err?.message || 'Không thể lập hồ sơ và tiếp nhận thi thể.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4"
      role="dialog"
      aria-modal="true"
    >
      <div className="w-full max-w-2xl overflow-hidden rounded-2xl bg-white shadow-xl">
        <div className="flex items-center justify-between border-b border-slate-200 bg-slate-900 px-6 py-4 text-white">
          <div>
            <h2 className="text-lg font-bold">Tiếp nhận thi thể vào nhà tang lễ</h2>
            <p className="text-xs text-slate-300">
              Kiểm tra ngăn trống, tiếp nhận hồ sơ và xếp vị trí lưu trữ (Task 7.9)
            </p>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="rounded-lg bg-white/10 px-3 py-1.5 text-xs font-semibold text-white hover:bg-white/20"
          >
            Đóng
          </button>
        </div>

        <form onSubmit={handleSubmit} className="max-h-[80vh] space-y-4 overflow-y-auto p-6">
          {/* Chế độ tiếp nhận */}
          <div className="flex gap-2 rounded-lg bg-slate-100 p-1">
            <button
              type="button"
              onClick={() => setMode('existing')}
              className={`flex-1 rounded-md px-3 py-2 text-xs font-semibold transition ${
                mode === 'existing'
                  ? 'bg-white text-slate-900 shadow-xs'
                  : 'text-slate-600 hover:text-slate-900'
              }`}
            >
              Tiếp nhận hồ sơ thi thể đã có
            </button>
            <button
              type="button"
              onClick={() => setMode('new')}
              className={`flex-1 rounded-md px-3 py-2 text-xs font-semibold transition ${
                mode === 'new'
                  ? 'bg-white text-slate-900 shadow-xs'
                  : 'text-slate-600 hover:text-slate-900'
              }`}
            >
              Lập hồ sơ mới &amp; Tiếp nhận
            </button>
          </div>

          {error && (
            <div className="rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
              {error}
            </div>
          )}

          {mode === 'existing' ? (
            <div>
              <label className="mb-1 block text-xs font-semibold text-slate-700">
                Mã hồ sơ thi thể <span className="text-red-500">*</span>
              </label>
              <input
                type="number"
                min={1}
                value={maHoSoThiThe}
                onChange={(e) => setMaHoSoThiThe(e.target.value)}
                placeholder="Nhập mã hồ sơ thi thể (ví dụ: 12)"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-blue-500"
              />
            </div>
          ) : (
            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
              <div>
                <label className="mb-1 block text-xs font-semibold text-slate-700">
                  Thời gian phát hiện <span className="text-red-500">*</span>
                </label>
                <input
                  type="datetime-local"
                  value={thoiGianPhatHien}
                  onChange={(e) => setThoiGianPhatHien(e.target.value)}
                  className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-blue-500"
                />
              </div>
              <div>
                <label className="mb-1 block text-xs font-semibold text-slate-700">
                  Giới tính ước tính
                </label>
                <select
                  value={gioiTinh}
                  onChange={(e) => setGioiTinh(e.target.value as any)}
                  className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-blue-500"
                >
                  <option value="KhongXacDinh">Không xác định</option>
                  <option value="Nam">Nam</option>
                  <option value="Nu">Nữ</option>
                  <option value="Khac">Khác</option>
                </select>
              </div>
              <div className="sm:col-span-2">
                <label className="mb-1 block text-xs font-semibold text-slate-700">
                  Địa điểm phát hiện <span className="text-red-500">*</span>
                </label>
                <input
                  type="text"
                  value={diaDiem}
                  onChange={(e) => setDiaDiem(e.target.value)}
                  placeholder="Nhập địa điểm phát hiện..."
                  className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-blue-500"
                />
              </div>
              <div>
                <label className="mb-1 block text-xs font-semibold text-slate-700">
                  Tuổi ước lượng
                </label>
                <input
                  type="number"
                  min={0}
                  max={130}
                  value={tuoiUocLuong}
                  onChange={(e) => setTuoiUocLuong(e.target.value)}
                  placeholder="0 - 130"
                  className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-blue-500"
                />
              </div>
              <div>
                <label className="mb-1 block text-xs font-semibold text-slate-700">
                  Chiều cao (cm)
                </label>
                <input
                  type="number"
                  min={1}
                  max={300}
                  step="0.5"
                  value={chieuCao}
                  onChange={(e) => setChieuCao(e.target.value)}
                  placeholder="Ví dụ: 168"
                  className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-blue-500"
                />
              </div>
              <div className="sm:col-span-2">
                <label className="mb-1 block text-xs font-semibold text-slate-700">
                  Đặc điểm cơ thể ban đầu
                </label>
                <textarea
                  rows={2}
                  value={dacDiemCoThe}
                  onChange={(e) => setDacDiemCoThe(e.target.value)}
                  placeholder="Mô tả sẹo, hình xăm, trang phục..."
                  className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-blue-500"
                />
              </div>
            </div>
          )}

          {/* Chọn ngăn lưu trữ */}
          <div className="rounded-xl border border-slate-200 bg-slate-50 p-4 space-y-3">
            <div className="flex items-center justify-between">
              <span className="text-xs font-bold uppercase tracking-wider text-slate-600">
                Chọn ngăn lưu trữ còn chỗ trống
              </span>
              <select
                value={selectedKhu}
                onChange={(e) => {
                  const khu = e.target.value;
                  setSelectedKhu(khu);
                  const first = (khu
                    ? availableLocations.filter((x) => x.khu === khu)
                    : availableLocations)[0];
                  setSelectedViTri(first ? first.maViTri : 0);
                }}
                className="rounded-lg border border-slate-300 bg-white px-2.5 py-1 text-xs outline-none"
              >
                <option value="">Tất cả Khu</option>
                {khuOptions.map((k) => (
                  <option key={k} value={k}>
                    Khu {k}
                  </option>
                ))}
              </select>
            </div>

            {loadingLocations ? (
              <p className="text-xs text-slate-500">Đang tải ngăn lưu trữ còn trống...</p>
            ) : filteredLocations.length === 0 ? (
              <p className="text-xs font-medium text-red-600">
                Không còn ngăn lưu trữ nào trống trong khu vực đã chọn.
              </p>
            ) : (
              <select
                value={selectedViTri}
                onChange={(e) => setSelectedViTri(Number(e.target.value))}
                className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-blue-500"
              >
                {filteredLocations.map((loc) => (
                  <option key={loc.maViTri} value={loc.maViTri}>
                    {loc.khu} - {loc.tu} - {loc.ngan} (Còn trống: {loc.conTrong}/{loc.sucChua})
                  </option>
                ))}
              </select>
            )}
          </div>

          <div>
            <label className="mb-1 block text-xs font-semibold text-slate-700">
              Ghi chú tiếp nhận
            </label>
            <input
              type="text"
              value={ghiChu}
              onChange={(e) => setGhiChu(e.target.value)}
              placeholder="Ví dụ: Tiếp nhận từ hiện trường quận 1..."
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>

          <div className="flex justify-end gap-2 border-t border-slate-200 pt-4">
            <button
              type="button"
              onClick={onClose}
              disabled={submitting}
              className="rounded-lg border border-slate-300 bg-white px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50"
            >
              Hủy
            </button>
            <button
              type="submit"
              disabled={submitting || filteredLocations.length === 0}
              className="rounded-lg bg-emerald-600 px-5 py-2 text-sm font-semibold text-white hover:bg-emerald-700 disabled:opacity-50"
            >
              {submitting ? 'Đang tiếp nhận...' : 'Xác nhận tiếp nhận'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default ReceiveBodyModal;
