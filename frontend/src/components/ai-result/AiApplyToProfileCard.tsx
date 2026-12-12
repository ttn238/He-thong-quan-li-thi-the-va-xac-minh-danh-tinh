import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import type { AiResult } from '../../types/AiResult';
import type { BodyGender } from '../../types/Body';
import bodyService from '../../services/bodyService';
import incidentService from '../../services/incidentService';
import { S } from './aiResultStyles';

interface AiApplyToProfileCardProps {
  data: AiResult;
  bodyId?: number;
  incidentId?: number;
}

export const AiApplyToProfileCard: React.FC<AiApplyToProfileCardProps> = ({
  data,
  bodyId,
  incidentId,
}) => {
  const navigate = useNavigate();

  const [diaDiem, setDiaDiem] = useState('');
  const [bienSo, setBienSo] = useState('');
  const [ocrText, setOcrText] = useState('');
  const [vatThe, setVatThe] = useState('');
  const [saving, setSaving] = useState(false);
  const [message, setMessage] = useState<{ ok: boolean; text: string } | null>(null);

  useEffect(() => {
    const topLoc = [...data.locations].sort((a, b) => a.rank - b.rank)[0];
    setDiaDiem(topLoc ? [topLoc.name, topLoc.adminArea].filter(Boolean).join(', ') : '');

    const plates = data.ocr.filter((o) => o.kind === 'license_plate').map((o) => o.text);
    setBienSo(plates.join(', '));

    const otherOcr = data.ocr.filter((o) => o.kind !== 'license_plate').map((o) => o.text);
    setOcrText(otherOcr.join(' | '));

    const objSummary = data.objects
      .map((o) => `${o.label} (${Math.round(o.confidence * 100)}%)`)
      .join(', ');
    setVatThe(objSummary);
  }, [data]);

  const buildSummaryText = () => {
    const parts: string[] = [];
    if (diaDiem.trim()) parts.push(`Địa điểm AI: ${diaDiem.trim()}`);
    if (bienSo.trim()) parts.push(`Biển số xe: ${bienSo.trim()}`);
    if (ocrText.trim()) parts.push(`Thông tin OCR/Giấy tờ: ${ocrText.trim()}`);
    if (vatThe.trim()) parts.push(`Vật thể nhận diện: ${vatThe.trim()}`);
    return parts.join('\n');
  };

  const handleApply = async () => {
    const summary = buildSummaryText();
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

        await bodyService.updateBody(bodyId, {
          thoiGianPhatHien: current.thoiGianPhatHien,
          diaDiem: diaDiem.trim() || current.diaDiem || '',
          gioiTinh: (current.gioiTinh as BodyGender) || 'KhongXacDinh',
          tuoiUocLuong: current.tuoiUocLuong ?? undefined,
          chieuCao: current.chieuCao ?? undefined,
          dacDiemCoThe: mergedDacDiem,
        });
        setMessage({ ok: true, text: `Đã áp dụng kết quả AI vào Hồ sơ thi thể #${bodyId}.` });
        setTimeout(() => navigate(`/bodies/${bodyId}`), 600);
        return;
      }

      if (incidentId && incidentId > 0) {
        const current = await incidentService.getById(incidentId);
        const mergedNote = [current.phanHoiNguoiBao?.trim(), `[Kết quả phân tích AI]\n${summary}`]
          .filter(Boolean)
          .join('\n\n');

        await incidentService.process(incidentId, {
          phanHoiNguoiBao: mergedNote.slice(0, 1000),
        });
        setMessage({ ok: true, text: `Đã lưu dữ liệu AI vào Tin báo #${incidentId}.` });
        setTimeout(() => navigate(`/incidents/${incidentId}`), 600);
        return;
      }

      await navigator.clipboard.writeText(summary);
      setMessage({
        ok: true,
        text: 'Đã sao chép dữ liệu AI đã chỉnh sửa vào clipboard để dán vào hồ sơ.',
      });
    } catch (err: any) {
      setMessage({ ok: false, text: err?.message || 'Không thể áp dụng dữ liệu AI vào hồ sơ.' });
    } finally {
      setSaving(false);
    }
  };

  return (
    <section className={S.card}>
      <header className={S.head}>
        <div>
          <h3 className={S.title}>Chỉnh sửa &amp; Áp dụng vào hồ sơ</h3>
          <p className="m-0 text-xs text-muted">
            Cán bộ có thể hiệu chỉnh lại thông tin OCR, biển số, địa điểm trước khi lưu vào CSDL
          </p>
        </div>
      </header>

      <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
        <label className="block text-xs">
          <span className="font-semibold text-slate-700">Địa điểm suy luận / Chuẩn hóa</span>
          <input
            type="text"
            value={diaDiem}
            onChange={(e) => setDiaDiem(e.target.value)}
            placeholder="Nhập hoặc hiệu chỉnh địa điểm..."
            className="mt-1 w-full rounded border border-line px-2.5 py-1.5 text-sm"
          />
        </label>

        <label className="block text-xs">
          <span className="font-semibold text-slate-700">Biển số xe (OCR)</span>
          <input
            type="text"
            value={bienSo}
            onChange={(e) => setBienSo(e.target.value)}
            placeholder="VD: 59-X1 123.45"
            className="mt-1 w-full rounded border border-line px-2.5 py-1.5 text-sm"
          />
        </label>

        <label className="block text-xs sm:col-span-2">
          <span className="font-semibold text-slate-700">
            Thông tin OCR giấy tờ (Số CCCD/CMND, Họ tên, Ngày sinh, Quê quán...)
          </span>
          <textarea
            rows={2}
            value={ocrText}
            onChange={(e) => setOcrText(e.target.value)}
            placeholder="Chỉnh sửa văn bản OCR trước khi áp dụng..."
            className="mt-1 w-full rounded border border-line px-2.5 py-1.5 text-sm"
          />
        </label>

        <label className="block text-xs sm:col-span-2">
          <span className="font-semibold text-slate-700">Vật thể &amp; đặc điểm phát hiện (YOLO)</span>
          <input
            type="text"
            value={vatThe}
            onChange={(e) => setVatThe(e.target.value)}
            placeholder="Người, xe máy, ba lô, túi xách..."
            className="mt-1 w-full rounded border border-line px-2.5 py-1.5 text-sm"
          />
        </label>
      </div>

      {message && (
        <p
          role="status"
          className={`mt-3 text-xs font-medium ${message.ok ? 'text-emerald-700' : 'text-red-700'}`}
        >
          {message.text}
        </p>
      )}

      <div className="mt-3 flex flex-wrap items-center gap-2">
        <button type="button" className={S.btn} disabled={saving} onClick={() => void handleApply()}>
          {saving
            ? 'Đang áp dụng...'
            : bodyId
            ? `Áp dụng vào Hồ sơ thi thể #${bodyId}`
            : incidentId
            ? `Áp dụng vào Tin báo #${incidentId}`
            : 'Áp dụng / Sao chép dữ liệu'}
        </button>
      </div>
    </section>
  );
};

export default AiApplyToProfileCard;
