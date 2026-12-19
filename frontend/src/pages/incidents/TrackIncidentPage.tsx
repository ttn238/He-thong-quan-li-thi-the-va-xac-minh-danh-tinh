import { useState, type FormEvent } from 'react';
import { useSearchParams } from 'react-router-dom';
import { ApiError } from '../../services/api';
import incidentService from '../../services/incidentService';
import type { IncidentStatus, IncidentTrackingResult } from '../../types/Incident';
import { INCIDENT_STATUS_OPTIONS } from '../../types/Incident';
import authHelper from '../../features/auth/authHelper';

const STEPS = ['Tiếp nhận', 'Phân loại / xác minh', 'Đang xử lý', 'Hoàn tất'];
const STATUS_STEP: Record<IncidentStatus, number> = {
  MoiTiepNhan: 0,
  DaTiepNhan: 1,
  YeuCauBoSung: 1,
  DangXacMinh: 2,
  TuChoi: 3,
  DaXuLy: 3,
};
const STATUS_FLOW: Record<IncidentStatus, IncidentStatus[]> = {
  MoiTiepNhan: ['DaTiepNhan', 'YeuCauBoSung', 'TuChoi'],
  DaTiepNhan: ['DangXacMinh'],
  YeuCauBoSung: ['MoiTiepNhan'],
  DangXacMinh: ['DaXuLy'],
  TuChoi: [],
  DaXuLy: [],
};

function formatDate(value: string) {
  return new Date(value).toLocaleString('vi-VN', { dateStyle: 'medium', timeStyle: 'short' });
}

function InlineEditor({
  item,
  onSaved,
}: {
  item: IncidentTrackingResult;
  onSaved: () => Promise<void>;
}) {
  const [status, setStatus] = useState<IncidentStatus | ''>('');
  const [feedback, setFeedback] = useState(item.phanHoiNguoiBao ?? '');
  const [saving, setSaving] = useState(false);
  const [message, setMessage] = useState('');

  async function save(event: FormEvent) {
    event.preventDefault();
    if (!status && !feedback.trim()) {
      setMessage('Chọn trạng thái hoặc nhập phản hồi trước khi lưu.');
      return;
    }
    setSaving(true);
    setMessage('');
    try {
      await incidentService.process(Number(item.maTin.replace(/^TB/i, '')), {
        ...(status ? { trangThai: status } : {}),
        ...(feedback.trim() ? { phanHoiNguoiBao: feedback.trim() } : {}),
      });
      setMessage('Đã cập nhật tiến trình và phản hồi.');
      setStatus('');
      await onSaved();
    } catch (error) {
      setMessage(error instanceof ApiError ? error.message : 'Không lưu được cập nhật. Vui lòng thử lại.');
    } finally {
      setSaving(false);
    }
  }

  const allowed = STATUS_FLOW[item.trangThai];
  const options = INCIDENT_STATUS_OPTIONS.filter((option) => allowed.includes(option.value));
  return (
    <form onSubmit={save} className="mt-5 space-y-3 rounded-xl border border-blue-100 bg-blue-50/60 p-4">
      <h3 className="font-semibold text-slate-800">Cập nhật cho người báo</h3>
      <div className="grid gap-3 sm:grid-cols-[minmax(0,1fr)_minmax(0,2fr)]">
        <label className="text-sm font-medium text-slate-700">
          Trạng thái mới
          <select value={status} onChange={(e) => setStatus(e.target.value as IncidentStatus | '')}
            className="mt-1 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 font-normal">
            <option value="">Giữ nguyên trạng thái</option>
            {options.map((option) => <option key={option.value} value={option.value}>{option.label}</option>)}
          </select>
        </label>
        <label className="text-sm font-medium text-slate-700">
          Phản hồi công khai
          <textarea value={feedback} maxLength={1000} rows={3} onChange={(e) => setFeedback(e.target.value)}
            placeholder="Nội dung này sẽ hiển thị cho người gửi tin báo. Không nhập ghi chú nội bộ."
            className="mt-1 w-full resize-y rounded-lg border border-slate-300 bg-white px-3 py-2 font-normal" />
          <span className="mt-1 block text-right text-xs font-normal text-slate-500">{feedback.length}/1000</span>
        </label>
      </div>
      <div className="flex flex-wrap items-center justify-between gap-2">
        <p role="status" className="text-sm text-slate-600">{message}</p>
        <button disabled={saving} className="rounded-lg bg-[#0f2b4d] px-4 py-2 text-sm font-semibold text-white disabled:opacity-50">
          {saving ? 'Đang lưu…' : 'Lưu cập nhật'}
        </button>
      </div>
    </form>
  );
}

function TrackingCard({ item, onRefresh }: { item: IncidentTrackingResult; onRefresh: () => Promise<void> }) {
  const currentStep = STATUS_STEP[item.trangThai];
  const terminalReject = item.trangThai === 'TuChoi';
  const canProcess = authHelper.isOfficer() || authHelper.isApprover();
  return (
    <article className="dossier-panel dossier-corners p-5 sm:p-7">
      <div className="flex flex-wrap items-start justify-between gap-3 border-b border-[#1E1B17] pb-4">
        <div>
          <p className="noir-mono text-sm font-bold tracking-wide text-[#CA9A4E]">{item.maTin}</p>
          <h2 className="mt-1 text-xl font-bold text-[#F1EFEA]">{item.tieuDe}</h2>
          <p className="mt-1 text-xs noir-mono text-[#968D7E]">{item.tenLoaiTinBao} · Gửi lúc {formatDate(item.ngayTiepNhan)}</p>
        </div>
        <span className={`border px-3 py-1 text-xs noir-mono font-bold uppercase ${terminalReject ? 'border-[#B72C32] bg-[#B72C32]/15 text-[#B72C32]' : item.trangThai === 'DaXuLy' ? 'border-[#4FAE90] bg-[#4F817A]/15 text-[#4FAE90]' : item.trangThai === 'YeuCauBoSung' ? 'border-[#CA9A4E] bg-[#C49A45]/15 text-[#CA9A4E]' : 'border-[#2A2620] bg-[#151310] text-[#F1EFEA]'}`}>
          {item.nhanTrangThai}
        </span>
      </div>

      <ol aria-label="Tiến trình xử lý" className="mt-7 grid grid-cols-2 gap-4 sm:grid-cols-4">
        {STEPS.map((step, index) => {
          const reached = index <= currentStep;
          const active = index === currentStep;
          return <li key={step} className="relative flex items-center gap-2 sm:flex-col sm:items-start sm:gap-2">
            <span className={`grid h-8 w-8 shrink-0 place-items-center text-xs noir-mono font-bold ${terminalReject && active ? 'bg-[#B72C32] text-[#F1EFEA]' : reached ? 'bg-[#4FAE90] text-[#060605]' : 'bg-[#151310] border border-[#2A2620] text-[#8C8473]'}`}>
              {index < currentStep ? '✓' : index + 1}
            </span>
            <span className={`text-xs noir-mono uppercase ${active ? 'font-bold text-[#F1EFEA]' : reached ? 'text-[#4FAE90]' : 'text-[#8C8473]'}`}>{step}</span>
            {index < STEPS.length - 1 && <span className={`absolute left-9 top-4 hidden h-0.5 w-[calc(100%-2.5rem)] sm:block ${index < currentStep ? 'bg-[#4FAE90]' : 'bg-[#1E1B17]'}`} aria-hidden="true" />}
          </li>;
        })}
      </ol>
      {item.trangThai === 'YeuCauBoSung' && <p className="mt-4 dossier-dashed p-3 text-xs noir-mono text-[#CA9A4E]">Cán bộ cần thêm thông tin để tiếp tục xử lý. Xem phản hồi bên dưới hoặc liên hệ đơn vị tiếp nhận theo hướng dẫn.</p>}
      {item.trangThai === 'TuChoi' && <p className="mt-4 border border-[#B72C32] bg-[#B72C32]/15 p-3 text-xs noir-mono text-[#F1EFEA]">Tin báo chưa được tiếp nhận xử lý. Vui lòng xem lý do hoặc hướng dẫn của cán bộ trong phần phản hồi.</p>}

      {item.phanHoiNguoiBao && <section className="mt-5 border border-[#4FAE90] bg-[#4F817A]/15 p-4">
        <h3 className="text-xs noir-mono font-bold uppercase text-[#4FAE90]">Phản hồi từ cán bộ</h3>
        <p className="mt-1 whitespace-pre-wrap text-sm leading-6 text-[#F1EFEA]">{item.phanHoiNguoiBao}</p>
      </section>}

      <section className="mt-6">
        <h3 className="text-xs noir-mono font-bold uppercase tracking-wider text-[#968D7E]">Lịch sử xử lý</h3>
        <ol className="mt-3 space-y-3 border-l-2 border-[#2A2620] pl-4">
          {item.lichSu.map((event, index) => <li key={`${event.thoiGian}-${index}`} className="relative">
            <span className="absolute -left-[1.38rem] top-1.5 h-2.5 w-2.5 bg-[#B72C32]" />
            <p className="text-sm font-medium text-[#F1EFEA]">{event.nhanTrangThai}{event.tuTrangThai ? ` (từ ${event.tuTrangThai})` : ''}</p>
            <time className="text-xs noir-mono text-[#8C8473]">{formatDate(event.thoiGian)}</time>
          </li>)}
        </ol>
        <p className="mt-3 text-xs noir-mono text-[#8C8473]">Cập nhật lần cuối: {formatDate(item.ngayCapNhat)}</p>
      </section>

      {canProcess && <InlineEditor key={`${item.maTin}-${item.ngayCapNhat}`} item={item} onSaved={onRefresh} />}
    </article>
  );
}

export default function TrackIncidentPage() {
  const [searchParams] = useSearchParams();
  const [mode, setMode] = useState<'code' | 'phone'>(searchParams.has('maTin') ? 'code' : 'phone');
  const [code, setCode] = useState(searchParams.get('maTin') ?? '');
  const [phone, setPhone] = useState('');
  const [items, setItems] = useState<IncidentTrackingResult[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [searched, setSearched] = useState(false);

  async function lookup(event?: FormEvent) {
    event?.preventDefault();
    setLoading(true);
    setError('');
    setSearched(true);
    try {
      const result = await incidentService.track(mode === 'code' ? { maTin: code.trim() } : { soDienThoai: phone.trim() });
      setItems(result);
    } catch (err) {
      setItems([]);
      setError(err instanceof ApiError ? err.message : 'Tra cứu chưa thành công. Vui lòng thử lại.');
    } finally {
      setLoading(false);
    }
  }

  return <div className="space-y-6">
    <header className="border-b border-[#1E1B17] pb-4">
      <p className="text-[11px] noir-mono font-bold uppercase tracking-widest text-[#B72C32]">01 / TIN BÁO CỦA TÔI (OWN)</p>
      <h1 className="mt-1 text-2xl sm:text-3xl font-extrabold uppercase tracking-tight text-[#F1EFEA]">THEO DÕI TRẠNG THÁI TIN BÁO</h1>
      <p className="mt-2 max-w-2xl text-xs noir-mono text-[#968D7E]">Tra cứu tiến trình và phản hồi dành cho người gửi. Thông tin xử lý nội bộ và dữ liệu nhạy cảm không hiển thị tại đây.</p>
    </header>

    <form onSubmit={lookup} className="dossier-panel dossier-corners p-5 sm:p-6">
      <div className="mb-4 grid grid-cols-2 border border-[#2A2620] bg-[#0C0B0A] max-w-sm" role="tablist" aria-label="Cách tra cứu">
        <button type="button" role="tab" aria-selected={mode === 'code'} onClick={() => setMode('code')}
          className={`py-2.5 text-xs noir-mono font-bold uppercase ${mode === 'code' ? 'bg-[#B72C32] text-[#F1EFEA]' : 'bg-[#0C0B0A] text-[#968D7E] hover:text-[#F1EFEA]'}`}>MÃ TRA CỨU</button>
        <button type="button" role="tab" aria-selected={mode === 'phone'} onClick={() => setMode('phone')}
          className={`py-2.5 text-xs noir-mono font-bold uppercase border-l border-[#2A2620] ${mode === 'phone' ? 'bg-[#B72C32] text-[#F1EFEA]' : 'bg-[#0C0B0A] text-[#968D7E] hover:text-[#F1EFEA]'}`}>SỐ ĐIỆN THOẠI</button>
      </div>
      <label className="block text-[11px] noir-mono font-bold uppercase tracking-wider text-[#968D7E]">
        {mode === 'code' ? 'MÃ TRA CỨU TIN BÁO' : 'SỐ ĐIỆN THOẠI ĐÃ CUNG CẤP KHI GỬI TIN'}
        <input autoComplete={mode === 'code' ? 'off' : 'tel'} value={mode === 'code' ? code : phone}
          onChange={(e) => mode === 'code' ? setCode(e.target.value.toUpperCase()) : setPhone(e.target.value)}
          placeholder={mode === 'code' ? 'Ví dụ: TB000123' : 'Ví dụ: 0901234567'}
          className="mt-2 w-full bg-[#060605] border border-[#2A2620] px-3.5 py-2.5 text-sm text-[#F1EFEA] noir-mono placeholder:text-[#8C8473] focus:border-[#B72C32] focus:outline-none" />
      </label>
      <p className="mt-2 text-xs noir-mono text-[#8C8473]">Tra cứu chỉ trả về tin báo thuộc tài khoản đang đăng nhập. Tin báo ẩn danh cần dùng mã tra cứu.</p>
      <button disabled={loading || (mode === 'code' ? !code.trim() : !phone.trim())}
        className="mt-4 bg-[#B72C32] hover:bg-[#9c2227] px-6 py-2.5 text-xs noir-mono font-bold uppercase tracking-widest text-[#F1EFEA] noir-glow-red disabled:cursor-not-allowed disabled:opacity-50">
        {loading ? 'ĐANG TRA CỨU…' : 'TRA CỨU TIẾN TRÌNH'}
      </button>
    </form>

    {error && <div role="alert" className="border border-[#B72C32] bg-[#B72C32]/15 px-4 py-3 text-xs noir-mono text-[#F1EFEA]">[ERR] {error}</div>}
    {searched && !loading && !error && items.length === 0 && <p className="dossier-panel p-5 text-xs noir-mono text-[#968D7E]">KHÔNG CÓ TIN BÁO PHÙ HỢP VỚI THÔNG TIN TRA CỨU.</p>}
    {items.length > 0 && <section className="space-y-4" aria-live="polite">
      {items.length > 1 && <p className="text-xs noir-mono text-[#968D7E]">TÌM THẤY {items.length} TIN BÁO. CHỌN TIN BÁO CẦN XEM TIẾN TRÌNH.</p>}
      {items.map((item) => <TrackingCard key={item.maTin} item={item} onRefresh={() => lookup()} />)}
    </section>}
  </div>;
}
