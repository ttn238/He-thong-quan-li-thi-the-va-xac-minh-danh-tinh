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
  const canProcess = authHelper.isAdmin() || authHelper.isOfficer() || authHelper.isApprover();
  return (
    <article className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm sm:p-7">
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div>
          <p className="font-mono text-sm font-bold tracking-wide text-blue-700">{item.maTin}</p>
          <h2 className="mt-1 text-xl font-bold text-slate-900">{item.tieuDe}</h2>
          <p className="mt-1 text-sm text-slate-500">{item.tenLoaiTinBao} · Gửi lúc {formatDate(item.ngayTiepNhan)}</p>
        </div>
        <span className={`rounded-full px-3 py-1 text-sm font-semibold ${terminalReject ? 'bg-red-100 text-red-800' : item.trangThai === 'DaXuLy' ? 'bg-emerald-100 text-emerald-800' : item.trangThai === 'YeuCauBoSung' ? 'bg-amber-100 text-amber-800' : 'bg-blue-100 text-blue-800'}`}>
          {item.nhanTrangThai}
        </span>
      </div>

      <ol aria-label="Tiến trình xử lý" className="mt-7 grid grid-cols-2 gap-4 sm:grid-cols-4">
        {STEPS.map((step, index) => {
          const reached = index <= currentStep;
          const active = index === currentStep;
          return <li key={step} className="relative flex items-center gap-2 sm:flex-col sm:items-start sm:gap-2">
            <span className={`grid h-8 w-8 shrink-0 place-items-center rounded-full text-sm font-bold ${terminalReject && active ? 'bg-red-600 text-white' : reached ? 'bg-blue-700 text-white' : 'bg-slate-200 text-slate-500'}`}>
              {index < currentStep ? '✓' : index + 1}
            </span>
            <span className={`text-sm ${active ? 'font-semibold text-slate-900' : reached ? 'text-slate-700' : 'text-slate-400'}`}>{step}</span>
            {index < STEPS.length - 1 && <span className={`absolute left-9 top-4 hidden h-0.5 w-[calc(100%-2.5rem)] sm:block ${index < currentStep ? 'bg-blue-500' : 'bg-slate-200'}`} aria-hidden="true" />}
          </li>;
        })}
      </ol>
      {item.trangThai === 'YeuCauBoSung' && <p className="mt-4 rounded-lg bg-amber-50 px-4 py-3 text-sm text-amber-900">Cán bộ cần thêm thông tin để tiếp tục xử lý. Xem phản hồi bên dưới hoặc liên hệ đơn vị tiếp nhận theo hướng dẫn.</p>}
      {item.trangThai === 'TuChoi' && <p className="mt-4 rounded-lg bg-red-50 px-4 py-3 text-sm text-red-900">Tin báo chưa được tiếp nhận xử lý. Vui lòng xem lý do hoặc hướng dẫn của cán bộ trong phần phản hồi.</p>}

      {item.phanHoiNguoiBao && <section className="mt-5 rounded-xl border border-emerald-200 bg-emerald-50 p-4">
        <h3 className="text-sm font-bold text-emerald-900">Phản hồi từ cán bộ</h3>
        <p className="mt-1 whitespace-pre-wrap text-sm leading-6 text-emerald-950">{item.phanHoiNguoiBao}</p>
      </section>}

      <section className="mt-6">
        <h3 className="font-semibold text-slate-800">Lịch sử xử lý</h3>
        <ol className="mt-3 space-y-3 border-l-2 border-slate-200 pl-4">
          {item.lichSu.map((event, index) => <li key={`${event.thoiGian}-${index}`} className="relative">
            <span className="absolute -left-[1.38rem] top-1.5 h-2.5 w-2.5 rounded-full bg-blue-600 ring-4 ring-white" />
            <p className="text-sm font-medium text-slate-800">{event.nhanTrangThai}{event.tuTrangThai ? ` (từ ${event.tuTrangThai})` : ''}</p>
            <time className="text-xs text-slate-500">{formatDate(event.thoiGian)}</time>
          </li>)}
        </ol>
        <p className="mt-3 text-xs text-slate-500">Cập nhật lần cuối: {formatDate(item.ngayCapNhat)}</p>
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

  return <main className="mx-auto max-w-4xl space-y-6 p-5 sm:p-8">
    <header>
      <p className="text-sm font-semibold uppercase tracking-wider text-blue-700">Tin báo sự việc</p>
      <h1 className="mt-1 text-2xl font-bold text-slate-900">Theo dõi trạng thái tin báo</h1>
      <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">Tra cứu tiến trình và phản hồi dành cho người gửi. Thông tin xử lý nội bộ và dữ liệu nhạy cảm không hiển thị tại đây.</p>
    </header>

    <form onSubmit={lookup} className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm sm:p-6">
      <div className="mb-4 flex gap-2" role="tablist" aria-label="Cách tra cứu">
        <button type="button" role="tab" aria-selected={mode === 'code'} onClick={() => setMode('code')}
          className={`rounded-lg px-4 py-2 text-sm font-semibold ${mode === 'code' ? 'bg-[#0f2b4d] text-white' : 'bg-slate-100 text-slate-700'}`}>Mã tra cứu</button>
        <button type="button" role="tab" aria-selected={mode === 'phone'} onClick={() => setMode('phone')}
          className={`rounded-lg px-4 py-2 text-sm font-semibold ${mode === 'phone' ? 'bg-[#0f2b4d] text-white' : 'bg-slate-100 text-slate-700'}`}>Số điện thoại</button>
      </div>
      <label className="block text-sm font-semibold text-slate-700">
        {mode === 'code' ? 'Mã tra cứu tin báo' : 'Số điện thoại đã cung cấp khi gửi tin'}
        <input autoComplete={mode === 'code' ? 'off' : 'tel'} value={mode === 'code' ? code : phone}
          onChange={(e) => mode === 'code' ? setCode(e.target.value.toUpperCase()) : setPhone(e.target.value)}
          placeholder={mode === 'code' ? 'Ví dụ: TB000123' : 'Ví dụ: 0901234567'}
          className="mt-1.5 w-full rounded-lg border border-slate-300 px-3 py-2.5 font-normal outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-100" />
      </label>
      <p className="mt-2 text-xs text-slate-500">Tra cứu chỉ trả về tin báo thuộc tài khoản đang đăng nhập. Tin báo ẩn danh cần dùng mã tra cứu.</p>
      <button disabled={loading || (mode === 'code' ? !code.trim() : !phone.trim())}
        className="mt-4 rounded-lg bg-[#0f2b4d] px-5 py-2.5 text-sm font-semibold text-white hover:bg-[#173d6d] disabled:cursor-not-allowed disabled:opacity-50">
        {loading ? 'Đang tra cứu…' : 'Tra cứu tiến trình'}
      </button>
    </form>

    {error && <div role="alert" className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800">{error}</div>}
    {searched && !loading && !error && items.length === 0 && <p className="rounded-xl bg-white p-5 text-sm text-slate-600">Không có tin báo phù hợp với thông tin tra cứu.</p>}
    {items.length > 0 && <section className="space-y-4" aria-live="polite">
      {items.length > 1 && <p className="text-sm text-slate-600">Tìm thấy {items.length} tin báo. Chọn tin báo cần xem tiến trình.</p>}
      {items.map((item) => <TrackingCard key={item.maTin} item={item} onRefresh={() => lookup()} />)}
    </section>}
  </main>;
}
