import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import GpsLocationPicker from '../../components/forms/GpsLocationPicker';
import incidentService from '../../services/incidentService';
import { appendOrReplaceGpsTag, type WebGpsLocationResult } from '../../utils/gpsUtils';
import {
  PRIORITY_OPTIONS,
  type IncidentPriority,
  type IncidentType,
  type SubmitIncidentResult,
} from '../../types/Incident';

const MAX_FILES = 10;
const MAX_FILE_SIZE_BYTES = 10 * 1024 * 1024;
const MAX_CONTENT_LENGTH = 2000;

interface SelectedAttachment {
  id: string;
  file: File;
  previewUrl: string;
}

interface FormErrors {
  maLoaiTinBao?: string;
  tieuDe?: string;
  thoiGianXayRa?: string;
  diaDiem?: string;
  noiDung?: string;
  soDienThoaiNguoiBao?: string;
  files?: string;
}

function defaultDateTimeLocal(): string {
  const now = new Date();
  const offsetMs = now.getTimezoneOffset() * 60_000;
  return new Date(now.getTime() - offsetMs).toISOString().slice(0, 16);
}

function formatFileSize(bytes: number): string {
  if (bytes >= 1024 * 1024) return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
  if (bytes >= 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${bytes} B`;
}

const FALLBACK_TYPES: IncidentType[] = [
  { maLoaiTinBao: 1, tenLoaiTinBao: 'Phát hiện thi thể chưa rõ danh tính' },
  { maLoaiTinBao: 2, tenLoaiTinBao: 'Trình báo người mất tích' },
  { maLoaiTinBao: 3, tenLoaiTinBao: 'Tin báo hiện trường tai nạn / sự cố' },
];

const ReportIncident: React.FC = () => {
  const [types, setTypes] = useState<IncidentType[]>(FALLBACK_TYPES);
  const [maLoaiTinBao, setMaLoaiTinBao] = useState<number>(1);
  const [tieuDe, setTieuDe] = useState('');
  const [thoiGianXayRa, setThoiGianXayRa] = useState(defaultDateTimeLocal());
  const [tinhThanh, setTinhThanh] = useState('');
  const [quanHuyen, setQuanHuyen] = useState('');
  const [xaPhuong, setXaPhuong] = useState('');
  const [diaDiem, setDiaDiem] = useState('');
  const [noiDung, setNoiDung] = useState('');
  const [mucDoUuTien, setMucDoUuTien] = useState<IncidentPriority>('BinhThuong');
  const [anDanh, setAnDanh] = useState(false);
  const [hoTenNguoiBao, setHoTenNguoiBao] = useState('');
  const [soDienThoaiNguoiBao, setSoDienThoaiNguoiBao] = useState('');
  const [attachments, setAttachments] = useState<SelectedAttachment[]>([]);

  const [errors, setErrors] = useState<FormErrors>({});
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [result, setResult] = useState<SubmitIncidentResult | null>(null);

  useEffect(() => {
    let active = true;
    incidentService
      .getTypes()
      .then((list) => {
        if (active && list.length > 0) {
          setTypes(list);
          setMaLoaiTinBao(list[0].maLoaiTinBao);
        }
      })
      .catch(() => {
        // Giữ danh sách dự phòng nếu chưa gọi được API
      });
    return () => {
      active = false;
    };
  }, []);

  useEffect(() => {
    return () => {
      attachments.forEach((a) => URL.revokeObjectURL(a.previewUrl));
    };
  }, [attachments]);

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const fileList = e.target.files;
    if (!fileList || fileList.length === 0) return;

    const fileErrors: string[] = [];
    const added: SelectedAttachment[] = [];

    for (const file of Array.from(fileList)) {
      if (attachments.length + added.length >= MAX_FILES) {
        fileErrors.push(`Chỉ được đính kèm tối đa ${MAX_FILES} tệp.`);
        break;
      }
      if (!file.type.startsWith('image/')) {
        fileErrors.push(`${file.name}: chỉ chấp nhận tệp hình ảnh (JPG, PNG, WEBP, BMP).`);
        continue;
      }
      if (file.size <= 0 || file.size > MAX_FILE_SIZE_BYTES) {
        fileErrors.push(`${file.name}: dung lượng phải lớn hơn 0 và không vượt quá 10 MB.`);
        continue;
      }
      const duplicated = attachments.some(
        (a) => a.file.name === file.name && a.file.size === file.size
      );
      if (duplicated) {
        fileErrors.push(`${file.name}: tệp đã được chọn trước đó.`);
        continue;
      }

      added.push({
        id: `${Date.now()}_${Math.random().toString(36).slice(2)}`,
        file,
        previewUrl: URL.createObjectURL(file),
      });
    }

    if (added.length > 0) {
      setAttachments((prev) => [...prev, ...added]);
    }
    setErrors((prev) => ({
      ...prev,
      files: fileErrors.length > 0 ? fileErrors.join(' ') : undefined,
    }));
    e.target.value = '';
  };

  const handleRemoveAttachment = (id: string) => {
    setAttachments((prev) => {
      const target = prev.find((a) => a.id === id);
      if (target) URL.revokeObjectURL(target.previewUrl);
      return prev.filter((a) => a.id !== id);
    });
  };

  const validateForm = (): FormErrors => {
    const next: FormErrors = {};

    if (!maLoaiTinBao || maLoaiTinBao <= 0) {
      next.maLoaiTinBao = 'Vui lòng chọn loại tin báo.';
    }
    if (!tieuDe.trim()) {
      next.tieuDe = 'Vui lòng nhập tiêu đề tin báo.';
    } else if (tieuDe.trim().length > 200) {
      next.tieuDe = 'Tiêu đề không được vượt quá 200 ký tự.';
    }

    if (!thoiGianXayRa) {
      next.thoiGianXayRa = 'Vui lòng chọn thời gian phát hiện sự việc.';
    } else {
      const dt = new Date(thoiGianXayRa);
      if (Number.isNaN(dt.getTime())) {
        next.thoiGianXayRa = 'Thời gian phát hiện không hợp lệ.';
      } else if (dt.getTime() > Date.now() + 5 * 60_000) {
        next.thoiGianXayRa = 'Thời gian phát hiện không được nằm ở tương lai.';
      }
    }

    const combinedAddress = [diaDiem, xaPhuong, quanHuyen, tinhThanh]
      .map((s) => s.trim())
      .filter(Boolean)
      .join(', ');
    if (!combinedAddress) {
      next.diaDiem = 'Vui lòng nhập địa điểm xảy ra sự việc.';
    }

    if (!noiDung.trim()) {
      next.noiDung = 'Vui lòng nhập nội dung mô tả chi tiết sự việc.';
    }

    if (!anDanh && soDienThoaiNguoiBao.trim()) {
      if (!/^\+?\d{9,12}$/.test(soDienThoaiNguoiBao.trim())) {
        next.soDienThoaiNguoiBao = 'Số điện thoại phải gồm 9–12 chữ số.';
      }
    }

    return next;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitError(null);

    const validationErrors = validateForm();
    setErrors(validationErrors);
    if (Object.keys(validationErrors).length > 0) return;

    setSubmitting(true);
    try {
      const res = await incidentService.submitIncident(
        {
          maLoaiTinBao,
          tieuDe: tieuDe.trim(),
          noiDung: noiDung.trim(),
          thoiGianXayRa: new Date(thoiGianXayRa).toISOString(),
          diaDiem: diaDiem.trim(),
          tinhThanh: tinhThanh.trim() || undefined,
          quanHuyen: quanHuyen.trim() || undefined,
          xaPhuong: xaPhuong.trim() || undefined,
          hoTenNguoiBao: anDanh ? undefined : hoTenNguoiBao.trim() || undefined,
          soDienThoaiNguoiBao: anDanh ? undefined : soDienThoaiNguoiBao.trim() || undefined,
          mucDoUuTien,
          anDanh,
        },
        attachments.map((a) => a.file)
      );
      setResult(res);
    } catch (err: any) {
      setSubmitError(err?.message || 'Không thể gửi tin báo. Vui lòng thử lại.');
    } finally {
      setSubmitting(false);
    }
  };

  const handleResetForm = () => {
    attachments.forEach((a) => URL.revokeObjectURL(a.previewUrl));
    setAttachments([]);
    setTieuDe('');
    setThoiGianXayRa(defaultDateTimeLocal());
    setTinhThanh('');
    setQuanHuyen('');
    setXaPhuong('');
    setDiaDiem('');
    setNoiDung('');
    setMucDoUuTien('BinhThuong');
    setAnDanh(false);
    setHoTenNguoiBao('');
    setSoDienThoaiNguoiBao('');
    setErrors({});
    setSubmitError(null);
    setResult(null);
  };

  if (result) {
    return (
      <div className="mx-auto max-w-2xl p-6">
        <div className="rounded-2xl border border-emerald-200 bg-white p-8 text-center shadow-sm">
          <div className="mx-auto mb-4 flex h-14 w-14 items-center justify-center rounded-full bg-emerald-100 text-emerald-700">
            <svg className="h-7 w-7" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={2.2} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
              <path d="M20 6 9 17l-5-5" />
            </svg>
          </div>
          <h1 className="text-2xl font-bold text-slate-900">Gửi tin báo thành công!</h1>
          <p className="mt-2 text-sm text-slate-600">{result.thongBao}</p>

          <div className="my-6 inline-block rounded-xl border border-emerald-200 bg-emerald-50 px-6 py-4">
            <p className="text-xs font-semibold uppercase tracking-wider text-emerald-700">
              Mã tra cứu tin báo
            </p>
            <p className="mt-1 font-mono text-3xl font-extrabold tracking-widest text-emerald-900">
              {result.maTin}
            </p>
          </div>

          <div className="mx-auto max-w-md rounded-lg bg-slate-50 p-4 text-left text-xs text-slate-700 space-y-1.5">
            <div>
              <span className="font-semibold">Tiêu đề:</span> {result.tieuDe}
            </div>
            <div>
              <span className="font-semibold">Địa điểm:</span> {result.diaDiem}
            </div>
            <div>
              <span className="font-semibold">Số ảnh đính kèm đã tải lên:</span>{' '}
              {result.soAnhDaTaiLen}
            </div>
          </div>

          <div className="mt-6 flex justify-center gap-3">
            <Link
              to={`/incidents/track?maTin=${encodeURIComponent(result.maTin)}`}
              className="rounded-lg bg-[#0f2b4d] px-5 py-2.5 text-sm font-semibold text-white hover:bg-[#173d6d] transition"
            >
              Theo dõi tiến trình
            </Link>
            <button
              type="button"
              onClick={handleResetForm}
              className="rounded-lg bg-[#0f2b4d] px-5 py-2.5 text-sm font-semibold text-white hover:bg-[#173d6d] transition"
            >
              + Gửi tin báo mới
            </button>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-4xl p-6">
      <div className="mb-6">
        <h1 className="text-2xl font-bold text-slate-900">Gửi Tin Báo Sự Việc / Hiện Trường</h1>
        <p className="mt-1 text-sm text-slate-500">
          Khai báo thông tin sự việc phát hiện tại hiện trường kèm hình ảnh đính kèm.
          Các trường có dấu <span className="font-semibold text-red-600">*</span> là bắt buộc.
        </p>
      </div>

      {submitError && (
        <div
          role="alert"
          className="mb-4 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
        >
          {submitError}
        </div>
      )}

      <form onSubmit={handleSubmit} className="space-y-6">
        {/* Phần 1: Thông tin sự việc */}
        <section className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm space-y-4">
          <h2 className="border-b border-slate-100 pb-2 text-base font-bold text-[#0f2b4d]">
            1. Thông tin sự việc
          </h2>

          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Loại tin báo <span className="text-red-600">*</span>
              </label>
              <select
                value={maLoaiTinBao}
                onChange={(e) => setMaLoaiTinBao(Number(e.target.value))}
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              >
                {types.map((t) => (
                  <option key={t.maLoaiTinBao} value={t.maLoaiTinBao}>
                    {t.tenLoaiTinBao}
                  </option>
                ))}
              </select>
              {errors.maLoaiTinBao && (
                <p className="mt-1 text-xs text-red-600">{errors.maLoaiTinBao}</p>
              )}
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Mức độ ưu tiên <span className="text-red-600">*</span>
              </label>
              <select
                value={mucDoUuTien}
                onChange={(e) => setMucDoUuTien(e.target.value as IncidentPriority)}
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              >
                {PRIORITY_OPTIONS.map((p) => (
                  <option key={p.value} value={p.value}>
                    {p.label}
                  </option>
                ))}
              </select>
            </div>
          </div>

          <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
            <div className="sm:col-span-2">
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Tiêu đề tin báo <span className="text-red-600">*</span>
              </label>
              <input
                type="text"
                maxLength={200}
                value={tieuDe}
                onChange={(e) => setTieuDe(e.target.value)}
                placeholder="VD: Phát hiện thi thể nam giới tại khu vực bờ sông..."
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              />
              {errors.tieuDe && <p className="mt-1 text-xs text-red-600">{errors.tieuDe}</p>}
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Thời gian phát hiện <span className="text-red-600">*</span>
              </label>
              <input
                type="datetime-local"
                value={thoiGianXayRa}
                onChange={(e) => setThoiGianXayRa(e.target.value)}
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              />
              {errors.thoiGianXayRa && (
                <p className="mt-1 text-xs text-red-600">{errors.thoiGianXayRa}</p>
              )}
            </div>
          </div>

          {/* Định vị GPS & Địa chỉ chi tiết */}
          <GpsLocationPicker
            initialAddress={diaDiem}
            onApplyLocation={(loc: WebGpsLocationResult) => {
              if (loc.tinhThanh) setTinhThanh(loc.tinhThanh);
              if (loc.quanHuyen) setQuanHuyen(loc.quanHuyen);
              if (loc.xaPhuong) setXaPhuong(loc.xaPhuong);
              const baseAddr = loc.diaChiCuThe || diaDiem;
              setDiaDiem(appendOrReplaceGpsTag(baseAddr, loc.latitude, loc.longitude));
            }}
          />

          <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Tỉnh / Thành phố
              </label>
              <input
                type="text"
                maxLength={100}
                value={tinhThanh}
                onChange={(e) => setTinhThanh(e.target.value)}
                placeholder="VD: TP. Hồ Chí Minh"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Quận / Huyện
              </label>
              <input
                type="text"
                maxLength={100}
                value={quanHuyen}
                onChange={(e) => setQuanHuyen(e.target.value)}
                placeholder="VD: Quận 1"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Xã / Phường
              </label>
              <input
                type="text"
                maxLength={100}
                value={xaPhuong}
                onChange={(e) => setXaPhuong(e.target.value)}
                placeholder="VD: Phường Bến Nghé"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700 mb-1">
              Địa chỉ cụ thể (Số nhà, tuyến đường, vị trí mô tả) <span className="text-red-600">*</span>
            </label>
            <input
              type="text"
              maxLength={250}
              value={diaDiem}
              onChange={(e) => setDiaDiem(e.target.value)}
              placeholder="VD: Số 12 đường Nguyễn Huệ, gần công viên..."
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
            />
            {errors.diaDiem && <p className="mt-1 text-xs text-red-600">{errors.diaDiem}</p>}
          </div>

          <div>
            <div className="flex items-center justify-between mb-1">
              <label className="block text-xs font-semibold text-slate-700">
                Nội dung mô tả chi tiết <span className="text-red-600">*</span>
              </label>
              <span className="text-xs text-slate-400">
                {noiDung.length} / {MAX_CONTENT_LENGTH}
              </span>
            </div>
            <textarea
              rows={4}
              maxLength={MAX_CONTENT_LENGTH}
              value={noiDung}
              onChange={(e) => setNoiDung(e.target.value)}
              placeholder="Mô tả chi tiết tình trạng hiện trường, đặc điểm nhận diện, vật dụng liên quan..."
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
            />
            {errors.noiDung && <p className="mt-1 text-xs text-red-600">{errors.noiDung}</p>}
          </div>
        </section>

        {/* Phần 2: Thông tin người báo */}
        <section className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm space-y-4">
          <h2 className="border-b border-slate-100 pb-2 text-base font-bold text-[#0f2b4d]">
            2. Thông tin người báo
          </h2>

          <label className="flex items-center gap-2 text-sm text-slate-700 cursor-pointer">
            <input
              type="checkbox"
              checked={anDanh}
              onChange={(e) => {
                setAnDanh(e.target.checked);
                if (e.target.checked) {
                  setHoTenNguoiBao('');
                  setSoDienThoaiNguoiBao('');
                  setErrors((prev) => ({ ...prev, soDienThoaiNguoiBao: undefined }));
                }
              }}
              className="h-4 w-4 rounded border-slate-300"
            />
            Gửi ẩn danh (bảo vệ danh tính người cung cấp tin báo)
          </label>

          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Họ và tên người báo
              </label>
              <input
                type="text"
                disabled={anDanh}
                maxLength={150}
                value={hoTenNguoiBao}
                onChange={(e) => setHoTenNguoiBao(e.target.value)}
                placeholder="Nguyễn Văn A"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm disabled:bg-slate-100 focus:border-blue-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Số điện thoại liên hệ
              </label>
              <input
                type="tel"
                disabled={anDanh}
                maxLength={20}
                value={soDienThoaiNguoiBao}
                onChange={(e) => setSoDienThoaiNguoiBao(e.target.value)}
                placeholder="0912345678"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm disabled:bg-slate-100 focus:border-blue-500 focus:outline-none"
              />
              {errors.soDienThoaiNguoiBao && (
                <p className="mt-1 text-xs text-red-600">{errors.soDienThoaiNguoiBao}</p>
              )}
            </div>
          </div>
        </section>

        {/* Phần 3: Đính kèm hình ảnh / tài liệu */}
        <section className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm space-y-4">
          <div className="flex items-center justify-between border-b border-slate-100 pb-2">
            <h2 className="text-base font-bold text-[#0f2b4d]">
              3. Hình ảnh / Tài liệu đính kèm ({attachments.length}/{MAX_FILES})
            </h2>
            <label className="cursor-pointer rounded-lg bg-slate-100 px-3.5 py-1.5 text-xs font-semibold text-[#0f2b4d] hover:bg-slate-200 transition">
              + Chọn nhiều ảnh
              <input
                type="file"
                accept="image/*"
                multiple
                onChange={handleFileChange}
                className="hidden"
              />
            </label>
          </div>

          {errors.files && <p className="text-xs text-red-600">{errors.files}</p>}

          {attachments.length === 0 ? (
            <div className="rounded-xl border-2 border-dashed border-slate-200 py-8 text-center text-xs text-slate-500">
              Chưa chọn tệp nào. Nhấn <strong>“+ Chọn nhiều ảnh”</strong> để tải lên ảnh hiện trường
              (JPG, PNG, WEBP — tối đa 10 MB/ảnh).
            </div>
          ) : (
            <div className="grid grid-cols-2 gap-3 sm:grid-cols-4">
              {attachments.map((item) => (
                <div
                  key={item.id}
                  className="group relative overflow-hidden rounded-xl border border-slate-200 bg-slate-50"
                >
                  <img
                    src={item.previewUrl}
                    alt={item.file.name}
                    className="h-28 w-full object-cover"
                  />
                  <button
                    type="button"
                    onClick={() => handleRemoveAttachment(item.id)}
                    aria-label={`Xóa ảnh ${item.file.name}`}
                    className="absolute right-1.5 top-1.5 rounded-full bg-red-600 px-2 py-0.5 text-xs font-bold text-white shadow hover:bg-red-700"
                  >
                    ✕
                  </button>
                  <div className="p-2 text-xs">
                    <p className="truncate font-medium text-slate-800" title={item.file.name}>
                      {item.file.name}
                    </p>
                    <p className="text-slate-400">{formatFileSize(item.file.size)}</p>
                  </div>
                </div>
              ))}
            </div>
          )}
        </section>

        {/* Action buttons */}
        <div className="flex items-center justify-end gap-3">
          <button
            type="button"
            onClick={handleResetForm}
            disabled={submitting}
            className="rounded-lg border border-slate-300 bg-white px-5 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50"
          >
            Làm mới
          </button>
          <button
            type="submit"
            disabled={submitting}
            className="rounded-lg bg-[#0f2b4d] px-6 py-2.5 text-sm font-semibold text-white hover:bg-[#173d6d] disabled:opacity-50 transition"
          >
            {submitting ? 'Đang gửi tin báo...' : 'Gửi tin báo'}
          </button>
        </div>
      </form>
    </div>
  );
};

export default ReportIncident;
