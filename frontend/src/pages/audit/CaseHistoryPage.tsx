import { useState, useEffect, type FormEvent } from 'react';
import { useSearchParams } from 'react-router-dom';
import { ApiError } from '../../services/api';
import auditLogService, { type CaseTimelineResponse } from '../../services/auditLogService';

const STAGE_OPTIONS = [
  { value: '', label: 'Tất cả giai đoạn' },
  { value: 'TinBao', label: 'Tin báo' },
  { value: 'HoSoThiThe', label: 'Hồ sơ thi thể' },
  { value: 'LuuTru', label: 'Lưu trữ' },
  { value: 'DoiSanh', label: 'Đối sánh' },
  { value: 'XacMinh', label: 'Xác minh' },
  { value: 'PheDuyet', label: 'Phê duyệt' },
  { value: 'BanGiao', label: 'Bàn giao' },
  { value: 'NhatKy', label: 'Nhật ký hệ thống' },
];

function formatDateTime(iso: string) {
  const d = new Date(iso);
  return Number.isNaN(d.valueOf()) ? iso : d.toLocaleString('vi-VN', { dateStyle: 'medium', timeStyle: 'medium' });
}

export default function CaseHistoryPage() {
  const [searchParams] = useSearchParams();
  const [bodyIdInput, setBodyIdInput] = useState(searchParams.get('maHoSoThiThe') ?? '');
  const [incidentIdInput, setIncidentIdInput] = useState(searchParams.get('maTinBao') ?? '');
  const [stageFilter, setStageFilter] = useState('');
  const [data, setData] = useState<CaseTimelineResponse | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  async function loadTimeline(maHoSoThiThe?: number, maTinBao?: number) {
    if (!maHoSoThiThe && !maTinBao) {
      setError('Vui lòng nhập Mã hồ sơ thi thể hoặc Mã tin báo để truy vết.');
      return;
    }
    setLoading(true);
    setError('');
    try {
      const res = await auditLogService.getCaseTimeline({ maHoSoThiThe, maTinBao });
      setData(res);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Không tải được dòng thời gian vụ việc.');
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    const b = Number(searchParams.get('maHoSoThiThe'));
    const i = Number(searchParams.get('maTinBao'));
    if (b > 0 || i > 0) {
      void loadTimeline(b > 0 ? b : undefined, i > 0 ? i : undefined);
    }
  }, [searchParams]);

  function handleSubmit(e: FormEvent) {
    e.preventDefault();
    const b = Number(bodyIdInput.trim());
    const i = Number(incidentIdInput.trim());
    void loadTimeline(b > 0 ? b : undefined, i > 0 ? i : undefined);
  }

  const events = (data?.suKien ?? []).filter((ev) => !stageFilter || ev.giaiDoan === stageFilter);

  return (
    <main className="mx-auto max-w-5xl space-y-6 p-6">
      <header>
        <p className="text-xs font-bold uppercase tracking-[0.18em] text-blue-700">Nhật ký &amp; Truy vết (Task 11.2)</p>
        <h1 className="mt-1 text-2xl font-bold text-slate-900">Lịch sử xử lý vụ việc (Case Timeline)</h1>
        <p className="mt-1 text-sm text-slate-600">
          Gom toàn bộ sự kiện theo trình tự thời gian từ Tin báo, Hồ sơ thi thể, Lưu trữ, Đối sánh, Xác minh, Phê duyệt, Bàn giao đến Nhật ký hệ thống.
        </p>
      </header>

      <form onSubmit={handleSubmit} className="grid gap-3 rounded-2xl border border-slate-200 bg-white p-4 shadow-sm sm:grid-cols-4 sm:items-end">
        <label className="block text-sm font-medium text-slate-700">
          Mã hồ sơ thi thể
          <input
            type="number"
            min={1}
            value={bodyIdInput}
            onChange={(e) => setBodyIdInput(e.target.value)}
            placeholder="VD: 1"
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
        </label>
        <label className="block text-sm font-medium text-slate-700">
          Hoặc Mã tin báo
          <input
            type="number"
            min={1}
            value={incidentIdInput}
            onChange={(e) => setIncidentIdInput(e.target.value)}
            placeholder="VD: 1"
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
        </label>
        <label className="block text-sm font-medium text-slate-700">
          Lọc giai đoạn
          <select
            value={stageFilter}
            onChange={(e) => setStageFilter(e.target.value)}
            className="mt-1 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm"
          >
            {STAGE_OPTIONS.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
        </label>
        <button
          type="submit"
          disabled={loading}
          className="rounded-lg bg-[#0f2b4d] px-4 py-2.5 text-sm font-semibold text-white hover:bg-[#173d6d] disabled:opacity-50"
        >
          {loading ? 'Đang truy vết…' : '🔍 Truy vết Timeline'}
        </button>
      </form>

      {error && <div role="alert" className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800">{error}</div>}

      {data && (
        <section className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
          <div className="mb-5 flex flex-wrap items-center justify-between gap-2 border-b border-slate-100 pb-4">
            <div className="flex flex-wrap items-center gap-2 text-sm">
              {data.maHoSoThiThe && <span className="rounded-full bg-slate-100 px-3 py-1 font-semibold text-slate-800">HS Thi thể #{data.maHoSoThiThe}</span>}
              {data.maTinBao && <span className="rounded-full bg-sky-50 px-3 py-1 font-semibold text-sky-800">Tin báo {data.maTin ?? `#${data.maTinBao}`}</span>}
              {data.trangThaiHienTai && <span className="rounded-full bg-emerald-50 px-3 py-1 font-semibold text-emerald-800">Trạng thái: {data.trangThaiHienTai}</span>}
            </div>
            <span className="text-xs font-medium text-slate-500">Hiển thị {events.length} / {data.tongSuKien} sự kiện</span>
          </div>

          {events.length === 0 ? (
            <p className="py-8 text-center text-sm text-slate-500">Chưa có sự kiện nào cho hồ sơ / bộ lọc này.</p>
          ) : (
            <ol className="relative ml-3 space-y-5 border-l-2 border-slate-200 pl-6">
              {events.map((ev, idx) => (
                <li key={`${ev.giaiDoan}-${ev.thoiGian}-${idx}`} className="relative">
                  <span
                    className="absolute -left-[31px] top-1.5 h-3.5 w-3.5 rounded-full border-2 border-white shadow"
                    style={{ backgroundColor: ev.mauSac }}
                  />
                  <div className="rounded-xl border border-slate-100 bg-slate-50/70 p-4">
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <span
                        className="rounded-full px-2.5 py-0.5 text-xs font-bold text-white"
                        style={{ backgroundColor: ev.mauSac }}
                      >
                        {ev.giaiDoan}
                      </span>
                      <time className="text-xs font-medium text-slate-500">{formatDateTime(ev.thoiGian)}</time>
                    </div>
                    <h3 className="mt-2 font-semibold text-slate-900">{ev.tieuDe}</h3>
                    <p className="mt-1 text-sm text-slate-600">{ev.moTa}</p>
                    <div className="mt-2 flex flex-wrap gap-4 text-xs text-slate-500">
                      {ev.nguoiThucHien && <span>👤 {ev.nguoiThucHien}</span>}
                      {ev.trangThai && <span>🏷 {ev.trangThai}</span>}
                      {ev.doiTuong && <span>🔗 {ev.doiTuong}</span>}
                    </div>
                  </div>
                </li>
              ))}
            </ol>
          )}
        </section>
      )}
    </main>
  );
}
