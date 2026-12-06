import React, { useEffect, useState } from 'react';
import missingPersonService from '../../services/missingPersonService';
import {
  formatMissingCharacteristicsText,
  type MissingPerson,
  type MissingPersonCharacteristics,
  type RelativeInputPayload,
} from '../../types/MissingPerson';
import MissingPersonCharacteristicsPicker, { EMPTY_CHARACTERISTICS } from './MissingPersonCharacteristicsPicker';

interface MissingPersonFormModalProps {
  open: boolean;
  initialData?: MissingPerson | null;
  onClose: () => void;
  onSaved: () => void;
}

function toDateInputValue(iso?: string | null): string {
  if (!iso) return '';
  return iso.slice(0, 10);
}

function toDateTimeLocalValue(iso?: string | null): string {
  if (!iso) return '';
  return iso.slice(0, 16);
}

export const MissingPersonFormModal: React.FC<MissingPersonFormModalProps> = ({
  open,
  initialData,
  onClose,
  onSaved,
}) => {
  const isEdit = Boolean(initialData?.maHoSoMatTich);

  const [hoTen, setHoTen] = useState('');
  const [ngaySinh, setNgaySinh] = useState('');
  const [gioiTinh, setGioiTinh] = useState('');
  const [thoiGianMatTich, setThoiGianMatTich] = useState('');
  const [noiMatTich, setNoiMatTich] = useState('');
  const [characteristics, setCharacteristics] = useState<MissingPersonCharacteristics>(EMPTY_CHARACTERISTICS);
  const [relatives, setRelatives] = useState<RelativeInputPayload[]>([]);

  // Inline relative draft
  const [relTen, setRelTen] = useState('');
  const [relQuanHe, setRelQuanHe] = useState('');
  const [relSdt, setRelSdt] = useState('');
  const [relDiaChi, setRelDiaChi] = useState('');

  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!open) return;
    setError(null);
    setRelTen('');
    setRelQuanHe('');
    setRelSdt('');
    setRelDiaChi('');

    if (initialData) {
      setHoTen(initialData.hoTen ?? '');
      setNgaySinh(toDateInputValue(initialData.ngaySinh));
      setGioiTinh(initialData.gioiTinh ?? '');
      setThoiGianMatTich(toDateTimeLocalValue(initialData.thoiGianMatTich));
      setNoiMatTich(initialData.noiMatTich ?? '');
      setCharacteristics(
        initialData.dacDiemChiTiet
          ? {
              chieuCao: initialData.dacDiemChiTiet.chieuCao ?? initialData.chieuCao ?? null,
              mauDa: initialData.dacDiemChiTiet.mauDa ?? '',
              mauToc: initialData.dacDiemChiTiet.mauToc ?? '',
              dauVetDacBiet: initialData.dacDiemChiTiet.dauVetDacBiet ?? [],
              moTaDauVet: initialData.dacDiemChiTiet.moTaDauVet ?? '',
              trangPhucVatDung: initialData.dacDiemChiTiet.trangPhucVatDung ?? '',
              ghiChuThem: initialData.dacDiemChiTiet.ghiChuThem ?? '',
            }
          : {
              ...EMPTY_CHARACTERISTICS,
              chieuCao: initialData.chieuCao ?? null,
              ghiChuThem: initialData.dacDiemNhanDang ?? '',
            },
      );
      setRelatives(
        (initialData.nguoiThans ?? []).map((r) => ({
          maNguoiThan: r.maNguoiThan,
          hoTen: r.hoTen,
          quanHe: r.quanHe ?? '',
          soDienThoai: r.soDienThoai ?? '',
          diaChi: r.diaChi ?? '',
        })),
      );
    } else {
      setHoTen('');
      setNgaySinh('');
      setGioiTinh('');
      setThoiGianMatTich('');
      setNoiMatTich('');
      setCharacteristics(EMPTY_CHARACTERISTICS);
      setRelatives([]);
    }
  }, [open, initialData]);

  if (!open) return null;

  const handleAddRelative = () => {
    if (!relTen.trim()) {
      setError('Vui lòng nhập họ tên thân nhân trước khi thêm.');
      return;
    }
    setError(null);
    setRelatives((prev) => [
      ...prev,
      {
        hoTen: relTen.trim(),
        quanHe: relQuanHe.trim() || null,
        soDienThoai: relSdt.trim() || null,
        diaChi: relDiaChi.trim() || null,
      },
    ]);
    setRelTen('');
    setRelQuanHe('');
    setRelSdt('');
    setRelDiaChi('');
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!hoTen.trim()) {
      setError('Họ tên người mất tích không được để trống.');
      return;
    }
    if (characteristics.chieuCao != null && (characteristics.chieuCao <= 0 || characteristics.chieuCao > 300)) {
      setError('Chiều cao ước tính phải lớn hơn 0 và không vượt quá 300 cm.');
      return;
    }

    setSaving(true);
    setError(null);
    try {
      const normalizedText = formatMissingCharacteristicsText(characteristics) || null;
      const payload = {
        hoTen: hoTen.trim(),
        ngaySinh: ngaySinh || null,
        gioiTinh: gioiTinh || null,
        thoiGianMatTich: thoiGianMatTich || null,
        noiMatTich: noiMatTich.trim() || null,
        chieuCao: characteristics.chieuCao ?? null,
        dacDiemNhanDang: normalizedText,
        dacDiemChiTiet: characteristics,
        nguoiThans: relatives,
      };

      if (isEdit && initialData) {
        await missingPersonService.update(initialData.maHoSoMatTich, payload);
      } else {
        await missingPersonService.create(payload);
      }
      onSaved();
      onClose();
    } catch (err: any) {
      setError(err?.message || 'Không thể lưu hồ sơ người mất tích.');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4"
      role="dialog"
      aria-modal="true"
    >
      <div className="flex max-h-[92vh] w-full max-w-4xl flex-col overflow-hidden rounded-2xl bg-white shadow-xl">
        <div className="flex items-center justify-between bg-[#0f2b4d] px-6 py-4 text-white">
          <div>
            <p className="text-xs uppercase tracking-wider text-slate-300">
              {isEdit ? `Chỉnh sửa hồ sơ #${initialData?.maHoSoMatTich}` : 'Khai báo hồ sơ mới'}
            </p>
            <h2 className="text-lg font-bold">
              {isEdit ? 'Cập nhật hồ sơ & đặc điểm nhận dạng' : 'Tạo hồ sơ người mất tích'}
            </h2>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="rounded-lg bg-white/10 px-3 py-1.5 text-xs font-semibold text-white hover:bg-white/20"
          >
            Đóng
          </button>
        </div>

        <form onSubmit={handleSubmit} className="flex-1 overflow-y-auto p-6 space-y-5">
          {error && (
            <div className="rounded-lg border border-red-200 bg-red-50 px-4 py-2.5 text-sm text-red-700">
              ⚠️ {error}
            </div>
          )}

          {/* Thông tin cơ bản */}
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div className="sm:col-span-2">
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Họ và tên người mất tích <span className="text-red-500">*</span>
              </label>
              <input
                type="text"
                required
                maxLength={150}
                value={hoTen}
                onChange={(e) => setHoTen(e.target.value)}
                placeholder="Nhập họ và tên đầy đủ..."
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Ngày sinh</label>
              <input
                type="date"
                value={ngaySinh}
                onChange={(e) => setNgaySinh(e.target.value)}
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Giới tính</label>
              <select
                value={gioiTinh}
                onChange={(e) => setGioiTinh(e.target.value)}
                className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              >
                <option value="">-- Chưa rõ --</option>
                <option value="Nam">Nam</option>
                <option value="Nu">Nữ</option>
                <option value="Khac">Khác</option>
              </select>
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Thời gian mất tích</label>
              <input
                type="datetime-local"
                value={thoiGianMatTich}
                onChange={(e) => setThoiGianMatTich(e.target.value)}
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Nơi mất tích</label>
              <input
                type="text"
                maxLength={255}
                value={noiMatTich}
                onChange={(e) => setNoiMatTich(e.target.value)}
                placeholder="Địa chỉ / Quận / Tỉnh thành..."
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              />
            </div>
          </div>

          {/* Component chuẩn hóa đặc điểm nhận dạng (Task 8.6) */}
          <MissingPersonCharacteristicsPicker
            value={characteristics}
            onChange={setCharacteristics}
            disabled={saving}
          />

          {/* Thân nhân */}
          <div className="rounded-xl border border-slate-200 p-4 space-y-3">
            <h4 className="text-sm font-bold text-[#0f2b4d]">Thân nhân liên hệ (tùy chọn)</h4>
            <div className="grid grid-cols-1 sm:grid-cols-5 gap-2">
              <input
                type="text"
                value={relTen}
                onChange={(e) => setRelTen(e.target.value)}
                placeholder="Họ tên thân nhân"
                className="rounded-lg border border-slate-300 px-2.5 py-1.5 text-sm"
              />
              <input
                type="text"
                value={relQuanHe}
                onChange={(e) => setRelQuanHe(e.target.value)}
                placeholder="Quan hệ"
                className="rounded-lg border border-slate-300 px-2.5 py-1.5 text-sm"
              />
              <input
                type="text"
                value={relSdt}
                onChange={(e) => setRelSdt(e.target.value)}
                placeholder="Số điện thoại"
                className="rounded-lg border border-slate-300 px-2.5 py-1.5 text-sm"
              />
              <input
                type="text"
                value={relDiaChi}
                onChange={(e) => setRelDiaChi(e.target.value)}
                placeholder="Địa chỉ"
                className="rounded-lg border border-slate-300 px-2.5 py-1.5 text-sm"
              />
              <button
                type="button"
                onClick={handleAddRelative}
                className="rounded-lg bg-blue-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-blue-700"
              >
                + Thêm thân nhân
              </button>
            </div>

            {relatives.length > 0 && (
              <div className="space-y-1.5">
                {relatives.map((r, idx) => (
                  <div
                    key={`${r.maNguoiThan ?? 'new'}-${idx}`}
                    className="flex items-center justify-between rounded-lg bg-slate-50 border border-slate-200 px-3 py-1.5 text-xs"
                  >
                    <div>
                      <span className="font-semibold text-slate-900">{r.hoTen}</span>
                      {r.quanHe && <span className="text-slate-500"> ({r.quanHe})</span>}
                      {r.soDienThoai && <span className="text-blue-700 ml-2">📞 {r.soDienThoai}</span>}
                      {r.diaChi && <span className="text-slate-500 ml-2">• {r.diaChi}</span>}
                    </div>
                    <button
                      type="button"
                      onClick={() => setRelatives((prev) => prev.filter((_, i) => i !== idx))}
                      className="text-red-600 hover:underline font-semibold"
                    >
                      Xóa
                    </button>
                  </div>
                ))}
              </div>
            )}
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-slate-200">
            <button
              type="button"
              onClick={onClose}
              disabled={saving}
              className="rounded-lg border border-slate-300 bg-white px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50"
            >
              Hủy
            </button>
            <button
              type="submit"
              disabled={saving}
              className="rounded-lg bg-[#0f2b4d] px-5 py-2 text-sm font-semibold text-white hover:bg-slate-800 disabled:opacity-50"
            >
              {saving ? 'Đang lưu...' : isEdit ? 'Lưu thay đổi' : 'Tạo hồ sơ'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default MissingPersonFormModal;
