import React, { useEffect, useRef, useState } from 'react';
import { Link } from 'react-router-dom';
import type { AiResult } from '../../types/AiResult';
import type { BodyGender } from '../../types/Body';
import bodyService from '../../services/bodyService';
import incidentService from '../../services/incidentService';
import { S } from './aiResultStyles';
import { copyTextSafe, formatDocumentOcrSummary, parseLinkedRecord, splitOcrPlatesAndDocs } from './aiResultUtils';
import { useLinkableRecords } from './useAiResult';
import RecordLinkPicker from './RecordLinkPicker';

interface AiApplyToProfileCardProps {
  data: AiResult;
  bodyId?: number;
  incidentId?: number;
  hasImagePreview?: boolean;
  onOpenLightbox?: () => void;
  onAttachRecord?: (attached: { bodyId?: number; incidentId?: number }) => void;
}

const INCIDENT_NOTE_LIMIT = 1000;

export const AiApplyToProfileCard: React.FC<AiApplyToProfileCardProps> = ({
  data,
  bodyId,
  incidentId,
  hasImagePreview,
  onOpenLightbox,
  onAttachRecord,
}) => {
  const [diaDiem, setDiaDiem] = useState('');
  const [bienSo, setBienSo] = useState('');
  const [ocrText, setOcrText] = useState('');
  const [vatThe, setVatThe] = useState('');
  const [keepExistingLocation, setKeepExistingLocation] = useState(false);
  const [existingBodyLocation, setExistingBodyLocation] = useState<string | null>(null);
  const [loadingExistingLocation, setLoadingExistingLocation] = useState(false);
  const [confirmTruncate, setConfirmTruncate] = useState(false);
  const [saving, setSaving] = useState(false);
  const [message, setMessage] = useState<{ ok: boolean; text: string; targetPath?: string; targetLabel?: string } | null>(null);

  const initializedRequestRef = useRef<string | null>(null);

  const hasAttached = Boolean((bodyId && bodyId > 0) || (incidentId && incidentId > 0));
  const [changingRecord, setChangingRecord] = useState(false);
  const [pendingRecord, setPendingRecord] = useState('');
  const { options: recordOptions, loading: loadingRecords, loadError } = useLinkableRecords(!hasAttached || changingRecord);

  // Chỉ khởi tạo giá trị gợi ý 1 lần theo requestId để không ghi đè nội dung cán bộ đang sửa (F5)
  useEffect(() => {
    if (initializedRequestRef.current === data.requestId) return;
    initializedRequestRef.current = data.requestId;

    const topLoc = [...data.locations].sort((a, b) => a.rank - b.rank)[0];
    setDiaDiem(topLoc ? [topLoc.name, topLoc.adminArea].filter(Boolean).join(', ') : '');

    const { plates, otherItems } = splitOcrPlatesAndDocs(data.ocr);
    setBienSo(plates.join(', '));
    setOcrText(formatDocumentOcrSummary(otherItems));

    const objSummary = data.objects
      .map((o) => `${o.label} (${Math.round(o.confidence * 100)}%)`)
      .join(', ');
    setVatThe(objSummary);
  }, [data]);

  // Nạp địa điểm hiện có của hồ sơ thi thể để cán bộ đối chiếu trước khi ghi đè (F2)
  useEffect(() => {
    if (!bodyId || bodyId <= 0) {
      setExistingBodyLocation(null);
      setKeepExistingLocation(false);
      return;
    }
    let active = true;
    setLoadingExistingLocation(true);
    bodyService.getBodyById(bodyId).then((body) => {
      if (!active) return;
      const currentLoc = body.diaDiem?.trim() || null;
      setExistingBodyLocation(currentLoc);
    }).catch(() => {
      if (active) setExistingBodyLocation(null);
    }).finally(() => {
      if (active) setLoadingExistingLocation(false);
    });
    return () => { active = false; };
  }, [bodyId]);

  const handleSelectRecord = (value: string) => {
    setPendingRecord(value);
    setConfirmTruncate(false);
    const parsed = parseLinkedRecord(value);
    if (!parsed.bodyId && !parsed.incidentId) {
      onAttachRecord?.({});
      setChangingRecord(false);
      setMessage(null);
      return;
    }
    onAttachRecord?.(parsed);
    setChangingRecord(false);
    setMessage({
      ok: true,
      text: parsed.bodyId
        ? `Đã gắn kết quả AI này với Hồ sơ thi thể #${parsed.bodyId}. Bước 3 (Thẩm định) đã được mở khóa.`
        : `Đã gắn kết quả AI này với Tin báo #${parsed.incidentId}. Bước 3 (Thẩm định) đã được mở khóa.`,
    });
  };

  const buildSummaryText = (includeLocation = true) => {
    const parts: string[] = [];
    if (includeLocation && diaDiem.trim()) parts.push(`Địa điểm AI: ${diaDiem.trim()}`);
    if (bienSo.trim()) parts.push(`Biển số xe: ${bienSo.trim()}`);
    if (ocrText.trim()) parts.push(`Thông tin OCR/Giấy tờ: ${ocrText.trim()}`);
    if (vatThe.trim()) parts.push(`Vật thể nhận diện: ${vatThe.trim()}`);
    return parts.join('\n');
  };

  const handleApply = async () => {
    const summary = buildSummaryText(true);
    if (!summary) {
      setMessage({ ok: false, text: 'Chưa có thông tin nào để áp dụng vào hồ sơ.' });
      return;
    }

    setSaving(true);
    setMessage(null);
    try {
      if (bodyId && bodyId > 0) {
        const current = await bodyService.getBodyById(bodyId);
        const mergedDacDiem = [current.dacDiemCoThe?.trim(), `[AI #${data.requestId}]\n${summary}`]
          .filter(Boolean)
          .join('\n\n');

        const nextLocation = keepExistingLocation
          ? (current.diaDiem || '')
          : (diaDiem.trim() || current.diaDiem || '');

        await bodyService.updateBody(bodyId, {
          thoiGianPhatHien: current.thoiGianPhatHien,
          diaDiem: nextLocation,
          gioiTinh: (current.gioiTinh as BodyGender) || 'KhongXacDinh',
          tuoiUocLuong: current.tuoiUocLuong ?? undefined,
          chieuCao: current.chieuCao ?? undefined,
          dacDiemCoThe: mergedDacDiem,
        });
        setExistingBodyLocation(nextLocation || null);
        setMessage({
          ok: true,
          text: `Đã lưu kết quả AI vào Hồ sơ thi thể #${bodyId}. Bạn có thể hoàn tất Bước 3 hoặc mở hồ sơ để kiểm tra.`,
          targetPath: `/bodies/${bodyId}`,
          targetLabel: `Mở Hồ sơ thi thể #${bodyId} →`,
        });
        return;
      }

      if (incidentId && incidentId > 0) {
        const current = await incidentService.getById(incidentId);
        const mergedNote = [current.phanHoiNguoiBao?.trim(), `[Kết quả phân tích AI]\n${summary}`]
          .filter(Boolean)
          .join('\n\n');

        if (mergedNote.length > INCIDENT_NOTE_LIMIT && !confirmTruncate) {
          setConfirmTruncate(true);
          setMessage({
            ok: false,
            text: `Ghi chú sau khi ghép dài ${mergedNote.length}/${INCIDENT_NOTE_LIMIT} ký tự (vượt giới hạn của Tin báo). Hãy rút gọn bớt ở trên hoặc bấm nút lưu thêm lần nữa để xác nhận cắt gọn tự động.`,
          });
          return;
        }

        await incidentService.process(incidentId, {
          phanHoiNguoiBao: mergedNote.slice(0, INCIDENT_NOTE_LIMIT),
        });
        setConfirmTruncate(false);
        setMessage({
          ok: true,
          text: `Đã lưu dữ liệu AI vào Tin báo #${incidentId}. Bạn có thể hoàn tất Bước 3 bên dưới hoặc mở lại tin báo.`,
          targetPath: `/incidents/${incidentId}`,
          targetLabel: `Mở Tin báo #${incidentId} →`,
        });
        return;
      }

      const copied = await copyTextSafe(summary);
      setMessage(
        copied
          ? {
              ok: true,
              text: 'Ảnh này chưa gắn với hồ sơ — dữ liệu đã hiệu chỉnh được sao chép vào clipboard để bạn dán thủ công.',
            }
          : {
              ok: false,
              text: 'Trình duyệt không cho phép sao chép tự động ở kết nối này. Hãy chọn hồ sơ ở trên để lưu thẳng hoặc bôi đen sao chép thủ công.',
            },
      );
    } catch (err: any) {
      setMessage({ ok: false, text: err?.message || 'Không thể áp dụng dữ liệu AI vào hồ sơ.' });
    } finally {
      setSaving(false);
    }
  };

  return (
    <section className={S.card} aria-labelledby="ai-step-2-title">
      <header className={S.head}>
        <div>
          <div className="flex flex-wrap items-center gap-2">
            <span className={S.stepBadge}>Bước 2</span>
            <h3 id="ai-step-2-title" className={S.title}>Hiệu chỉnh &amp; áp dụng vào hồ sơ</h3>
          </div>
          <p className="m-0 mt-1 text-xs text-muted">
            Nếu AI đọc sai hoặc thiếu dấu, hãy nhìn ảnh ở Bước 1 và sửa trực tiếp vào các ô bên dưới trước khi lưu vào hồ sơ.
          </p>
        </div>
        <div className="flex flex-wrap items-center gap-3">
          {hasImagePreview && onOpenLightbox && (
            <button type="button" className={S.link} onClick={onOpenLightbox}>
              Xem lại ảnh đối chiếu
            </button>
          )}
          {hasAttached && !changingRecord && onAttachRecord && (
            <button
              type="button"
              className={S.link}
              onClick={() => {
                setPendingRecord(bodyId ? `Body#${bodyId}` : `TinBao#${incidentId}`);
                setChangingRecord(true);
              }}
            >
              Đổi hồ sơ gắn kết
            </button>
          )}
        </div>
      </header>

      {(!hasAttached || changingRecord) && onAttachRecord && (
        <div className="mb-3 rounded-md border border-amber-300 bg-amber-50 p-3">
          <div className="mb-2 flex flex-wrap items-center justify-between gap-2">
            <span className="text-xs font-semibold text-navy">
              {hasAttached
                ? 'Chọn hồ sơ khác để gắn với kết quả phân tích này'
                : 'Ảnh đang ở chế độ phân tích thử — chọn hồ sơ để lưu thẳng vào DB & mở khóa Bước 3 (Thẩm định)'}
            </span>
            {changingRecord && (
              <button type="button" className={S.link} onClick={() => setChangingRecord(false)}>
                Hủy đổi
              </button>
            )}
          </div>
          <RecordLinkPicker
            value={pendingRecord}
            onChange={handleSelectRecord}
            options={recordOptions}
            loading={loadingRecords}
            loadError={loadError}
            emptyOptionLabel={
              hasAttached
                ? '-- Bỏ gắn hồ sơ (quay về phân tích thử) --'
                : '-- Chọn Hồ sơ thi thể hoặc Tin báo để gắn ngay --'
            }
          />
        </div>
      )}

      <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
        <div className="text-xs">
          <label htmlFor="ai-apply-location" className="block font-semibold text-slate-700">
            Địa điểm phát hiện / chuẩn hóa
          </label>
          <input
            id="ai-apply-location"
            type="text"
            value={diaDiem}
            onChange={(e) => { setDiaDiem(e.target.value); setConfirmTruncate(false); }}
            disabled={keepExistingLocation}
            placeholder="Nhập hoặc hiệu chỉnh địa điểm..."
            className="mt-1 w-full rounded border border-line px-2.5 py-1.5 text-sm disabled:bg-slate-100 disabled:text-slate-500"
          />
          {bodyId && (
            <div className="mt-1.5 space-y-1 text-[11px]">
              <p className="m-0 text-slate-600">
                {loadingExistingLocation
                  ? 'Đang kiểm tra địa điểm hiện tại trong hồ sơ…'
                  : existingBodyLocation
                    ? <>Địa điểm hiện tại trong hồ sơ: <strong className="text-navy">{existingBodyLocation}</strong></>
                    : 'Hồ sơ hiện chưa có địa điểm.'}
              </p>
              {existingBodyLocation && diaDiem.trim() && (
                <label className="flex cursor-pointer items-center gap-1.5 text-amber-900">
                  <input
                    type="checkbox"
                    className="accent-navy"
                    checked={keepExistingLocation}
                    onChange={(e) => setKeepExistingLocation(e.target.checked)}
                  />
                  <span>Giữ nguyên địa điểm hiện tại của hồ sơ (không ghi đè, chỉ nối vào mô tả)</span>
                </label>
              )}
            </div>
          )}
        </div>

        <div className="text-xs">
          <label htmlFor="ai-apply-plate" className="block font-semibold text-slate-700">
            Biển số xe (nếu có)
          </label>
          <input
            id="ai-apply-plate"
            type="text"
            value={bienSo}
            onChange={(e) => { setBienSo(e.target.value); setConfirmTruncate(false); }}
            placeholder="VD: 59-X1 123.45"
            className="mt-1 w-full rounded border border-line px-2.5 py-1.5 text-sm"
          />
        </div>

        <div className="text-xs sm:col-span-2">
          <label htmlFor="ai-apply-ocr" className="block font-semibold text-slate-700">
            Thông tin giấy tờ / văn bản (Số CCCD, Họ tên, Ngày sinh, Quê quán…)
          </label>
          <textarea
            id="ai-apply-ocr"
            rows={2}
            value={ocrText}
            onChange={(e) => { setOcrText(e.target.value); setConfirmTruncate(false); }}
            placeholder="Chỉnh sửa văn bản trước khi áp dụng..."
            className="mt-1 w-full rounded border border-line px-2.5 py-1.5 text-sm"
          />
        </div>

        <div className="text-xs sm:col-span-2">
          <label htmlFor="ai-apply-objects" className="block font-semibold text-slate-700">
            Vật thể &amp; đặc điểm phát hiện
          </label>
          <input
            id="ai-apply-objects"
            type="text"
            value={vatThe}
            onChange={(e) => { setVatThe(e.target.value); setConfirmTruncate(false); }}
            placeholder="Người, xe máy, ba lô, túi xách..."
            className="mt-1 w-full rounded border border-line px-2.5 py-1.5 text-sm"
          />
          <span className="mt-1 block text-[11px] text-muted">
            Biển số, thông tin giấy tờ và vật thể sẽ được nối thêm vào mục Đặc điểm cơ thể / Ghi chú (không ghi đè mô tả cũ).
          </span>
        </div>
      </div>

      {message && (
        <div
          role={message.ok ? 'status' : 'alert'}
          className={`mt-3 flex flex-wrap items-center justify-between gap-2 rounded border px-3 py-2 text-xs font-medium ${
            message.ok
              ? 'border-emerald-200 bg-emerald-50 text-emerald-800'
              : 'border-red-200 bg-red-50 text-red-700'
          }`}
        >
          <span>{message.text}</span>
          {message.targetPath && message.targetLabel && (
            <Link to={message.targetPath} className="font-semibold text-navy underline">
              {message.targetLabel}
            </Link>
          )}
        </div>
      )}

      <div className="mt-3 flex flex-wrap items-center gap-2">
        <button type="button" className={S.btn} disabled={saving} onClick={() => void handleApply()}>
          {saving
            ? 'Đang lưu vào hồ sơ…'
            : confirmTruncate
              ? 'Xác nhận cắt gọn & lưu vào Tin báo'
              : bodyId
                ? `Áp dụng vào Hồ sơ thi thể #${bodyId}`
                : incidentId
                  ? `Áp dụng vào Tin báo #${incidentId}`
                  : 'Sao chép dữ liệu đã chỉnh sửa'}
        </button>
      </div>
    </section>
  );
};

export default AiApplyToProfileCard;
