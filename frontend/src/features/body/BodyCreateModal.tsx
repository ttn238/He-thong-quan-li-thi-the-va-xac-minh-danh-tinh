import React, { useEffect, useState } from 'react';
import bodyService from '../../services/bodyService';
import { BODY_GENDER_OPTIONS, type BodyGender, type BodyRecord } from '../../types/Body';

export interface BodyCreatePrefill {
  maTinBao?: number;
  thoiGianPhatHien?: string;
  diaDiem?: string;
  dacDiemCoThe?: string;
  inheritedImageCount?: number;
}

interface BodyCreateModalProps {
  open: boolean;
  onClose: () => void;
  onCreated: (created: BodyRecord) => void;
  initialData?: BodyCreatePrefill | null;
}

function toLocalDateTimeInput(isoOrDate?: string): string {
  if (!isoOrDate) return getDefaultLocalDateTime();
  const d = new Date(isoOrDate);
  if (Number.isNaN(d.getTime())) return getDefaultLocalDateTime();
  const pad = (n: number) => String(n).padStart(2, '0');
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
}

function getDefaultLocalDateTime(): string {
  const now = new Date();
  const pad = (n: number) => String(n).padStart(2, '0');
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}T${pad(now.getHours())}:${pad(now.getMinutes())}`;
}

export const BodyCreateModal: React.FC<BodyCreateModalProps> = ({
  open,
  onClose,
  onCreated,
  initialData = null,
}) => {
  const [thoiGianPhatHien, setThoiGianPhatHien] = useState(getDefaultLocalDateTime);
  const [diaDiem, setDiaDiem] = useState('');
  const [gioiTinh, setGioiTinh] = useState<BodyGender>('KhongXacDinh');
  const [tuoiUocLuong, setTuoiUocLuong] = useState('');
  const [chieuCao, setChieuCao] = useState('');
  const [maTinBao, setMaTinBao] = useState('');
  const [dacDiemCoThe, setDacDiemCoThe] = useState('');
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!open) return;
    setThoiGianPhatHien(toLocalDateTimeInput(initialData?.thoiGianPhatHien));
    setDiaDiem(initialData?.diaDiem ?? '');
    setGioiTinh('KhongXacDinh');
    setTuoiUocLuong('');
    setChieuCao('');
    setMaTinBao(initialData?.maTinBao ? String(initialData.maTinBao) : '');
    setDacDiemCoThe(initialData?.dacDiemCoThe ?? '');
    setError(null);
  }, [open, initialData]);

  if (!open) return null;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    if (!thoiGianPhatHien) {
      setError('Vui lòng nhập thời gian phát hiện.');
      return;
    }

    const parsedDate = new Date(thoiGianPhatHien);
    if (Number.isNaN(parsedDate.getTime())) {
      setError('Thời gian phát hiện không hợp lệ.');
      return;
    }
    if (parsedDate.getTime() > Date.now() + 5 * 60 * 1000) {
      setError('Thời gian phát hiện không được nằm ở tương lai.');
      return;
    }

    const trimmedAddress = diaDiem.trim();
    if (!trimmedAddress) {
      setError('Vui lòng nhập địa điểm phát hiện.');
      return;
    }

    let ageVal: number | null = null;
    if (tuoiUocLuong.trim()) {
      const n = Number(tuoiUocLuong.trim());
      if (!Number.isInteger(n) || n < 0 || n > 130) {
        setError('Tuổi ước lượng phải là số nguyên từ 0 đến 130.');
        return;
      }
      ageVal = n;
    }

    let heightVal: number | null = null;
    if (chieuCao.trim()) {
      const n = Number(chieuCao.trim());
      if (Number.isNaN(n) || n <= 0 || n > 300) {
        setError('Chiều cao phải lớn hơn 0 và không quá 300 cm.');
        return;
      }
      heightVal = n;
    }

    let incidentId: number | null = null;
    if (maTinBao.trim()) {
      const n = Number(maTinBao.trim());
      if (!Number.isInteger(n) || n <= 0) {
        setError('Mã tin báo liên kết phải là số nguyên dương.');
        return;
      }
      incidentId = n;
    }

    setSaving(true);
    try {
      const created = await bodyService.createBody({
        // SQL datetime2 và WinForms dùng giờ địa phương như màn hình chỉnh sửa.
        thoiGianPhatHien,
        diaDiem: trimmedAddress,
        gioiTinh,
        tuoiUocLuong: ageVal,
        chieuCao: heightVal,
        maTinBao: incidentId,
        dacDiemCoThe: dacDiemCoThe.trim() || null,
      });
      onCreated(created);
    } catch (err: any) {
      setError(err?.message || 'Không thể lập hồ sơ thi thể mới.');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4" role="dialog" aria-modal="true" aria-labelledby="create-body-title">
      <div className="w-full max-w-2xl rounded-xl border border-slate-200 bg-white shadow-xl">
        <div className="flex items-center justify-between border-b border-slate-200 px-6 py-4">
          <div>
            <h2 id="create-body-title" className="text-lg font-bold text-[#0f2b4d]">
              Lập hồ sơ thi thể mới
            </h2>
            <p className="text-xs text-slate-500">
              Nhập thông tin tiếp nhận ban đầu. Hồ sơ mới sẽ có trạng thái Mới tiếp nhận.
            </p>
          </div>
          <button
            type="button"
            onClick={onClose}
            disabled={saving}
            className="rounded-lg p-1.5 text-slate-400 hover:bg-slate-100 hover:text-slate-700"
            aria-label="Đóng"
          >
            ✕
          </button>
        </div>

        <form onSubmit={handleSubmit} className="space-y-4 p-6">
          {initialData?.maTinBao && (
            <div className="rounded-lg border border-blue-200 bg-blue-50 px-4 py-2.5 text-xs text-blue-900">
              Kế thừa từ tin báo <strong>#{initialData.maTinBao}</strong> (thời gian, địa điểm
              {initialData.inheritedImageCount ? ` và ${initialData.inheritedImageCount} ảnh đính kèm` : ''}).
            </div>
          )}

          {error && (
            <div role="alert" className="rounded-lg border border-red-200 bg-red-50 px-4 py-2.5 text-sm text-red-700">
              {error}
            </div>
          )}

          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <div>
              <label className="mb-1 block text-xs font-semibold text-slate-700">
                Thời gian phát hiện <span className="text-red-600">*</span>
              </label>
              <input
                type="datetime-local"
                value={thoiGianPhatHien}
                onChange={(e) => setThoiGianPhatHien(e.target.value)}
                required
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
              />
            </div>

            <div>
              <label className="mb-1 block text-xs font-semibold text-slate-700">
                Giới tính ước tính
              </label>
              <select
                value={gioiTinh}
                onChange={(e) => setGioiTinh(e.target.value as BodyGender)}
                className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm"
              >
                {BODY_GENDER_OPTIONS.map((opt) => (
                  <option key={opt.value} value={opt.value}>
                    {opt.label}
                  </option>
                ))}
              </select>
            </div>

            <div className="sm:col-span-2">
              <label className="mb-1 block text-xs font-semibold text-slate-700">
                Địa điểm phát hiện <span className="text-red-600">*</span>
              </label>
              <input
                type="text"
                maxLength={255}
                value={diaDiem}
                onChange={(e) => setDiaDiem(e.target.value)}
                placeholder="VD: Bờ sông Sài Gòn, Phường Thảo Điền, TP. Thủ Đức..."
                required
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
              />
            </div>

            <div>
              <label className="mb-1 block text-xs font-semibold text-slate-700">
                Tuổi ước lượng (0–130)
              </label>
              <input
                type="number"
                min={0}
                max={130}
                value={tuoiUocLuong}
                onChange={(e) => setTuoiUocLuong(e.target.value)}
                placeholder="Để trống nếu chưa rõ"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
              />
            </div>

            <div>
              <label className="mb-1 block text-xs font-semibold text-slate-700">
                Chiều cao (cm)
              </label>
              <input
                type="number"
                step="0.1"
                min={1}
                max={300}
                value={chieuCao}
                onChange={(e) => setChieuCao(e.target.value)}
                placeholder="VD: 168"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
              />
            </div>

            <div className="sm:col-span-2">
              <label className="mb-1 block text-xs font-semibold text-slate-700">
                Mã tin báo liên kết (nếu có)
              </label>
              <input
                type="number"
                min={1}
                value={maTinBao}
                onChange={(e) => setMaTinBao(e.target.value)}
                placeholder="Nhập mã số tin báo (tùy chọn)"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
              />
            </div>

            <div className="sm:col-span-2">
              <label className="mb-1 block text-xs font-semibold text-slate-700">
                Đặc điểm cơ thể / nhận dạng ban đầu
              </label>
              <textarea
                rows={3}
                value={dacDiemCoThe}
                onChange={(e) => setDacDiemCoThe(e.target.value)}
                placeholder="Mô tả vết sẹo, hình xăm, trang phục, dị tật..."
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
          </div>

          <div className="flex items-center justify-end gap-2 border-t border-slate-200 pt-4">
            <button
              type="button"
              onClick={onClose}
              disabled={saving}
              className="rounded-lg border border-slate-300 bg-white px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50"
            >
              Hủy
            </button>
            <button
              type="submit"
              disabled={saving}
              className="rounded-lg bg-[#0f2b4d] px-4 py-2 text-sm font-semibold text-white hover:bg-[#173b66] disabled:opacity-50"
            >
              {saving ? 'Đang lưu...' : 'Lập hồ sơ'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default BodyCreateModal;
