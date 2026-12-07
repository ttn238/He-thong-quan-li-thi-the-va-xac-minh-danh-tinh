import React from 'react';
import {
  HAIR_COLOR_OPTIONS,
  SKIN_TONE_OPTIONS,
  SPECIAL_MARK_TAGS,
  formatMissingCharacteristicsText,
  type MissingPersonCharacteristics,
} from '../../types/MissingPerson';

interface MissingPersonCharacteristicsPickerProps {
  value: MissingPersonCharacteristics;
  onChange: (next: MissingPersonCharacteristics) => void;
  disabled?: boolean;
}

export const EMPTY_CHARACTERISTICS: MissingPersonCharacteristics = {
  chieuCao: null,
  mauDa: '',
  mauToc: '',
  dauVetDacBiet: [],
  moTaDauVet: '',
  trangPhucVatDung: '',
  ghiChuThem: '',
};

export const MissingPersonCharacteristicsPicker: React.FC<MissingPersonCharacteristicsPickerProps> = ({
  value,
  onChange,
  disabled = false,
}) => {
  const toggleMark = (tag: string) => {
    if (disabled) return;
    const exists = value.dauVetDacBiet.some((x) => x.toLowerCase() === tag.toLowerCase());
    const nextMarks = exists
      ? value.dauVetDacBiet.filter((x) => x.toLowerCase() !== tag.toLowerCase())
      : [...value.dauVetDacBiet, tag];
    onChange({ ...value, dauVetDacBiet: nextMarks });
  };

  const previewText = formatMissingCharacteristicsText(value);

  return (
    <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-4 space-y-4">
      <div className="flex items-center justify-between gap-2">
        <div>
          <h4 className="text-sm font-bold text-[#0f2b4d]">
            Đặc điểm nhận dạng &amp; nhân trắc học chuẩn hóa
          </h4>
          <p className="text-xs text-slate-500">
            Chọn nhanh từ khóa chuẩn để đồng bộ dữ liệu đầu vào cho tìm kiếm và đối sánh.
          </p>
        </div>
      </div>

      {/* Hàng 1: Chiều cao, Màu da, Màu tóc */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">
            Chiều cao ước tính (cm)
          </label>
          <input
            type="number"
            step="0.5"
            min={1}
            max={300}
            disabled={disabled}
            value={value.chieuCao ?? ''}
            onChange={(e) => {
              const raw = e.target.value;
              onChange({
                ...value,
                chieuCao: raw === '' ? null : Number(raw),
              });
            }}
            placeholder="VD: 168"
            className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none disabled:bg-slate-100"
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">
            Màu da
          </label>
          <select
            disabled={disabled}
            value={value.mauDa ?? ''}
            onChange={(e) => onChange({ ...value, mauDa: e.target.value })}
            className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none disabled:bg-slate-100"
          >
            <option value="">-- Chưa rõ --</option>
            {SKIN_TONE_OPTIONS.map((opt) => (
              <option key={opt} value={opt}>
                {opt}
              </option>
            ))}
          </select>
        </div>

        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">
            Màu tóc
          </label>
          <select
            disabled={disabled}
            value={value.mauToc ?? ''}
            onChange={(e) => onChange({ ...value, mauToc: e.target.value })}
            className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none disabled:bg-slate-100"
          >
            <option value="">-- Chưa rõ --</option>
            {HAIR_COLOR_OPTIONS.map((opt) => (
              <option key={opt} value={opt}>
                {opt}
              </option>
            ))}
          </select>
        </div>
      </div>

      {/* Hàng 2: Tags dấu vết đặc biệt */}
      <div>
        <label className="block text-xs font-semibold text-slate-700 mb-1.5">
          Dấu vết đặc biệt (chọn nhanh)
        </label>
        <div className="flex flex-wrap gap-2">
          {SPECIAL_MARK_TAGS.map((tag) => {
            const active = value.dauVetDacBiet.some((x) => x.toLowerCase() === tag.toLowerCase());
            return (
              <button
                key={tag}
                type="button"
                disabled={disabled}
                onClick={() => toggleMark(tag)}
                aria-pressed={active}
                className={`inline-flex items-center gap-1.5 rounded-full border px-3 py-1 text-xs font-semibold transition ${
                  active
                    ? 'border-blue-600 bg-blue-600 text-white shadow-xs'
                    : 'border-slate-300 bg-white text-slate-700 hover:border-blue-400 hover:bg-blue-50'
                } disabled:opacity-50`}
              >
                <span>{active ? '✓' : '+'}</span>
                <span>{tag}</span>
              </button>
            );
          })}
        </div>
      </div>

      {/* Hàng 3: Mô tả dấu vết + Trang phục/Vật dụng + Ghi chú */}
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">
            Vị trí &amp; chi tiết dấu vết
          </label>
          <input
            type="text"
            maxLength={500}
            disabled={disabled}
            value={value.moTaDauVet ?? ''}
            onChange={(e) => onChange({ ...value, moTaDauVet: e.target.value })}
            placeholder="VD: Sẹo dài 3cm ở cẳng tay phải, nốt ruồi đuôi mắt trái..."
            className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none disabled:bg-slate-100"
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">
            Trang phục / Vật dụng lúc mất tích
          </label>
          <input
            type="text"
            maxLength={500}
            disabled={disabled}
            value={value.trangPhucVatDung ?? ''}
            onChange={(e) => onChange({ ...value, trangPhucVatDung: e.target.value })}
            placeholder="VD: Áo sơ mi trắng, quần jeans xanh, đeo đồng hồ bạc..."
            className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none disabled:bg-slate-100"
          />
        </div>
      </div>

      <div>
        <label className="block text-xs font-semibold text-slate-700 mb-1">
          Ghi chú bổ sung
        </label>
        <input
          type="text"
          maxLength={1000}
          disabled={disabled}
          value={value.ghiChuThem ?? ''}
          onChange={(e) => onChange({ ...value, ghiChuThem: e.target.value })}
          placeholder="Thông tin nhận dạng bổ sung khác (dáng đi, giọng nói, thói quen...)"
          className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none disabled:bg-slate-100"
        />
      </div>

      {/* Preview chuỗi chuẩn hóa */}
      <div className="rounded-lg border border-slate-200 bg-white px-3 py-2">
        <div className="text-[11px] font-semibold uppercase tracking-wide text-slate-400">
          Chuỗi đặc điểm chuẩn hóa sẽ lưu
        </div>
        <div className="mt-0.5 text-xs text-slate-700 break-words">
          {previewText || <span className="italic text-slate-400">Chưa có đặc điểm nào được chọn/nhập</span>}
        </div>
      </div>
    </div>
  );
};

export default MissingPersonCharacteristicsPicker;
