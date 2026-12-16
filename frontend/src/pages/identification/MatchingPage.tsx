import { useEffect, useMemo, useState, type FormEvent } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { ApiError } from '../../services/api';
import bodyService from '../../services/bodyService';
import identificationService from '../../services/identificationService';
import missingPersonService from '../../services/missingPersonService';
import { authService } from '../../services/authService';
import { canVerifyAiFeature } from '../../components/ai-result/aiResultUtils';
import type { BodyDetail, BodyRecord } from '../../types/Body';
import type { MissingPersonDetail } from '../../types/MissingPerson';
import type { CompareProfileImagesResult, MatchCandidate, MatchRunResult } from '../../types/Identification';

interface CriteriaScores {
  CoBan?: number;
  DiaDiem?: number;
  ThoiGian?: number;
  HinhAnh?: number;
}

function parseCriteriaScores(raw?: string | null): CriteriaScores {
  if (!raw) return {};
  const trimmed = raw.trim();
  if (trimmed.startsWith('{')) {
    try {
      const obj = JSON.parse(trimmed) as Record<string, unknown>;
      const pick = (k: string) => (typeof obj[k] === 'number' ? obj[k] as number : undefined);
      return { CoBan: pick('CoBan'), DiaDiem: pick('DiaDiem'), ThoiGian: pick('ThoiGian'), HinhAnh: pick('HinhAnh') };
    } catch { /* fallback regex */ }
  }
  const out: CriteriaScores = {};
  const regex = /(CoBan|DiaDiem|ThoiGian|HinhAnh)\s*[:=]\s*(\d+(?:[.,]\d+)?)/gi;
  for (const m of trimmed.matchAll(regex)) {
    const num = Number(m[2].replace(',', '.'));
    if (!Number.isNaN(num)) {
      const key = m[1].toLowerCase();
      if (key === 'coban') out.CoBan = num;
      else if (key === 'diadiem') out.DiaDiem = num;
      else if (key === 'thoigian') out.ThoiGian = num;
      else if (key === 'hinhanh') out.HinhAnh = num;
    }
  }
  return out;
}

function barColorClass(score?: number | null) {
  if (score == null) return 'bg-slate-300';
  if (score > 90) return 'bg-red-500';
  if (score > 75) return 'bg-amber-500';
  if (score > 50) return 'bg-emerald-500';
  return 'bg-slate-400';
}

function scoreBadge(score?: number | null) {
  if (score == null) return 'border-slate-200 bg-slate-100 text-slate-700';
  if (score > 90) return 'border-red-200 bg-red-100 text-red-800';
  if (score > 75) return 'border-amber-200 bg-amber-100 text-amber-900';
  if (score > 50) return 'border-emerald-200 bg-emerald-100 text-emerald-900';
  return 'border-slate-200 bg-slate-100 text-slate-700';
}

function scoreLabel(score?: number | null) {
  if (score == null) return 'Chưa có điểm';
  if (score > 90) return 'Ưu tiên xác minh';
  if (score > 75) return 'Cần xác minh';
  if (score > 50) return 'Có khả năng';
  return 'Độ phù hợp thấp';
}

function formatDate(value?: string | null) {
  if (!value) return 'Chưa có dữ liệu';
  const date = new Date(value);
  return Number.isNaN(date.valueOf()) ? 'Chưa có dữ liệu' : date.toLocaleDateString('vi-VN');
}

function ProtectedPhoto({
  type,
  profileId,
  imageId,
  alt,
}: {
  type: 'body' | 'missing';
  profileId: number;
  imageId: number;
  alt: string;
}) {
  const [url, setUrl] = useState('');
  const [failed, setFailed] = useState(false);
  useEffect(() => {
    let cancelled = false;
    let objectUrl = '';
    const request = type === 'body'
      ? bodyService.getImage(profileId, imageId)
      : bodyService.getMissingPersonImage(profileId, imageId);
    request.then((blob) => {
      if (cancelled) return;
      objectUrl = URL.createObjectURL(blob);
      setUrl(objectUrl);
    }).catch(() => {
      if (!cancelled) setFailed(true);
    });
    return () => {
      cancelled = true;
      if (objectUrl) URL.revokeObjectURL(objectUrl);
    };
  }, [type, profileId, imageId]);

  if (failed) return <div className="grid aspect-[4/3] place-items-center rounded-lg bg-slate-100 px-3 text-center text-xs text-slate-500">Không tải được ảnh</div>;
  if (!url) return <div className="grid aspect-[4/3] animate-pulse place-items-center rounded-lg bg-slate-100 text-xs text-slate-400">Đang tải ảnh…</div>;
  return <img src={url} alt={alt} className="aspect-[4/3] w-full rounded-lg bg-slate-100 object-cover" />;
}

function ProfileCompare({
  body,
  missing,
}: {
  body: BodyDetail;
  missing: MissingPersonDetail;
}) {
  const bodyPhotos = body.coQuyenXemHinhAnh ? body.hinhAnh?.slice(0, 3) ?? [] : [];
  const missingPhotos = missing.coQuyenXemHinhAnh ? missing.hinhAnh?.slice(0, 3) ?? [] : [];
  return <section className="grid gap-4 lg:grid-cols-2" aria-label="So sánh hai hồ sơ">
    <article className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
      <div className="mb-3 flex items-center justify-between gap-2">
        <div><p className="text-xs font-semibold uppercase tracking-wide text-blue-700">Hồ sơ thi thể</p><h3 className="font-bold text-slate-900">#{body.maHoSoThiThe}</h3></div>
        <span className="rounded-full bg-slate-100 px-2.5 py-1 text-xs font-medium text-slate-600">{body.nhanTrangThai ?? body.trangThai}</span>
      </div>
      {bodyPhotos.length ? <div className="grid grid-cols-3 gap-2">{bodyPhotos.map((photo) => <ProtectedPhoto key={photo.maHinhAnh} type="body" profileId={body.maHoSoThiThe} imageId={photo.maHinhAnh} alt={photo.tenGoc} />)}</div>
        : <div className="rounded-lg bg-slate-50 p-4 text-sm text-slate-500">Chưa có ảnh thi thể được phép xem. Có thể tải ảnh trong hồ sơ thi thể.</div>}
      <dl className="mt-4 grid grid-cols-2 gap-x-4 gap-y-3 text-sm">
        <div><dt className="text-xs text-slate-500">Thời điểm phát hiện</dt><dd className="font-medium text-slate-800">{formatDate(body.thoiGianPhatHien)}</dd></div>
        <div><dt className="text-xs text-slate-500">Giới tính ước tính</dt><dd className="font-medium text-slate-800">{body.nhanGioiTinh ?? body.gioiTinh ?? 'Chưa rõ'}</dd></div>
        <div><dt className="text-xs text-slate-500">Tuổi ước lượng</dt><dd className="font-medium text-slate-800">{body.tuoiUocLuong ?? 'Chưa rõ'}</dd></div>
        <div><dt className="text-xs text-slate-500">Chiều cao</dt><dd className="font-medium text-slate-800">{body.chieuCao ? `${body.chieuCao} cm` : 'Chưa rõ'}</dd></div>
        <div className="col-span-2"><dt className="text-xs text-slate-500">Địa điểm phát hiện</dt><dd className="font-medium text-slate-800">{body.diaDiem ?? 'Chưa có dữ liệu'}</dd></div>
        <div className="col-span-2"><dt className="text-xs text-slate-500">Đặc điểm cơ thể</dt><dd className="whitespace-pre-wrap font-medium text-slate-800">{body.dacDiemCoThe || 'Chưa có mô tả'}</dd></div>
      </dl>
      {body.dacDiemNhanDang?.length ? <div className="mt-3 border-t border-slate-100 pt-3"><h4 className="text-xs font-semibold text-slate-600">Đặc điểm nhận dạng</h4><ul className="mt-1 list-inside list-disc text-sm text-slate-700">{body.dacDiemNhanDang.map((item) => <li key={item.maDacDiem}>{item.loaiDacDiem}: {item.moTa}</li>)}</ul></div> : null}
    </article>

    <article className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
      <div className="mb-3 flex items-center justify-between gap-2">
        <div><p className="text-xs font-semibold uppercase tracking-wide text-violet-700">Hồ sơ người mất tích</p><h3 className="font-bold text-slate-900">{missing.hoTen} · #{missing.maHoSoMatTich}</h3></div>
        <span className="rounded-full bg-slate-100 px-2.5 py-1 text-xs font-medium text-slate-600">{missing.nhanTrangThai ?? missing.trangThai}</span>
      </div>
      {missingPhotos.length ? <div className="grid grid-cols-3 gap-2">{missingPhotos.map((photo) => <ProtectedPhoto key={photo.maHinhAnh} type="missing" profileId={missing.maHoSoMatTich} imageId={photo.maHinhAnh} alt={photo.tenGoc} />)}</div>
        : <div className="rounded-lg bg-slate-50 p-4 text-sm text-slate-500">Chưa có ảnh người mất tích được phép xem.</div>}
      <dl className="mt-4 grid grid-cols-2 gap-x-4 gap-y-3 text-sm">
        <div><dt className="text-xs text-slate-500">Ngày sinh / tuổi</dt><dd className="font-medium text-slate-800">{missing.ngaySinh ? `${formatDate(missing.ngaySinh)}${missing.tuoiUocTinh != null ? ` · ${missing.tuoiUocTinh} tuổi` : ''}` : missing.tuoiUocTinh != null ? `${missing.tuoiUocTinh} tuổi` : 'Chưa rõ'}</dd></div>
        <div><dt className="text-xs text-slate-500">Giới tính</dt><dd className="font-medium text-slate-800">{missing.nhanGioiTinh ?? missing.gioiTinh ?? 'Chưa rõ'}</dd></div>
        <div><dt className="text-xs text-slate-500">Thời gian mất tích</dt><dd className="font-medium text-slate-800">{formatDate(missing.thoiGianMatTich)}</dd></div>
        <div><dt className="text-xs text-slate-500">Chiều cao</dt><dd className="font-medium text-slate-800">{missing.chieuCao ? `${missing.chieuCao} cm` : 'Chưa rõ'}</dd></div>
        <div className="col-span-2"><dt className="text-xs text-slate-500">Nơi mất tích</dt><dd className="font-medium text-slate-800">{missing.noiMatTich ?? 'Chưa có dữ liệu'}</dd></div>
        <div className="col-span-2"><dt className="text-xs text-slate-500">Đặc điểm nhận dạng</dt><dd className="whitespace-pre-wrap font-medium text-slate-800">{missing.dacDiemNhanDang || 'Chưa có mô tả'}</dd></div>
      </dl>
      {missing.dacDiemChiTiet?.dauVetDacBiet?.length ? <div className="mt-3 border-t border-slate-100 pt-3"><h4 className="text-xs font-semibold text-slate-600">Dấu vết đặc biệt</h4><ul className="mt-1 list-inside list-disc text-sm text-slate-700">{missing.dacDiemChiTiet.dauVetDacBiet.map((item, i) => <li key={`${item}-${i}`}>{item}</li>)}</ul></div> : null}
    </article>
  </section>;
}

export default function MatchingPage() {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const initialBodyIdParam = Number(searchParams.get('bodyId'));
  const initialBodyId = Number.isInteger(initialBodyIdParam) && initialBodyIdParam > 0
    ? String(initialBodyIdParam)
    : '';

  const [bodies, setBodies] = useState<BodyRecord[]>([]);
  const [bodyQuery, setBodyQuery] = useState('');
  const [selectedBodyId, setSelectedBodyId] = useState(initialBodyId);
  const [minimumScore, setMinimumScore] = useState(50.01);
  const [result, setResult] = useState<MatchRunResult | null>(null);
  const [selectedCandidateId, setSelectedCandidateId] = useState<number | null>(null);
  const [comparison, setComparison] = useState<{ body: BodyDetail; missing: MissingPersonDetail } | null>(null);
  const [loadingBodies, setLoadingBodies] = useState(true);
  const [matching, setMatching] = useState(false);
  const [loadingComparison, setLoadingComparison] = useState(false);
  const [creatingVerification, setCreatingVerification] = useState(false);
  const [comparingAi, setComparingAi] = useState(false);
  const [aiCompareResult, setAiCompareResult] = useState<CompareProfileImagesResult | null>(null);
  const [aiCompareError, setAiCompareError] = useState('');
  const [error, setError] = useState('');

  useEffect(() => {
    if (initialBodyId) {
      setSelectedBodyId(initialBodyId);
    }
  }, [initialBodyId]);

  useEffect(() => {
    let active = true;
    const timer = window.setTimeout(() => {
    setLoadingBodies(true);
    bodyService.getBodies({ trang: 1, soLuong: 100, tuKhoa: bodyQuery.trim() || undefined }).then((data) => {
      if (!active) return;
      const available = data.items.filter((body) => !['DaXacDinh', 'DaBanGiao', 'DongHoSo'].includes(body.trangThai));
      setBodies(available);
    }).catch((err) => {
      if (active) setError(err instanceof ApiError ? err.message : 'Không tải được danh sách hồ sơ thi thể.');
    }).finally(() => { if (active) setLoadingBodies(false); });
    }, 250);
    return () => { active = false; window.clearTimeout(timer); };
  }, [bodyQuery]);

  const candidates = useMemo(() => [...(result?.ungVien ?? [])]
    .sort((a, b) => (b.diemDoiSanh ?? -1) - (a.diemDoiSanh ?? -1)), [result]);
  const selectedCandidate: MatchCandidate | undefined = candidates.find((item) => item.maDoiSanh === selectedCandidateId);
  const session = authService.getSession();
  const canStartVerification = canVerifyAiFeature(session?.user);

  useEffect(() => {
    if (!selectedCandidate) { setComparison(null); setAiCompareResult(null); setAiCompareError(''); return; }
    let active = true;
    setLoadingComparison(true);
    setAiCompareResult(null);
    setAiCompareError('');
    setError('');
    Promise.all([
      bodyService.getDetail(selectedCandidate.maHoSoThiThe),
      missingPersonService.getById(selectedCandidate.maHoSoMatTich),
    ]).then(([body, missing]) => {
      if (active) setComparison({ body, missing });
    }).catch((err) => {
      if (active) setError(err instanceof ApiError ? err.message : 'Không tải được dữ liệu so sánh hồ sơ.');
    }).finally(() => { if (active) setLoadingComparison(false); });
    return () => { active = false; };
  }, [selectedCandidate?.maDoiSanh]);

  async function runMatch(event: FormEvent) {
    event.preventDefault();
    if (!selectedBodyId) { setError('Vui lòng chọn hồ sơ thi thể trước khi chạy đối sánh.'); return; }
    setMatching(true);
    setError('');
    setResult(null);
    setComparison(null);
    setSelectedCandidateId(null);
    try {
      const matchResult = await identificationService.runMatch({ maHoSoThiThe: Number(selectedBodyId), diemToiThieu: minimumScore });
      const sorted = [...matchResult.ungVien].sort((a, b) => (b.diemDoiSanh ?? -1) - (a.diemDoiSanh ?? -1));
      matchResult.ungVien = sorted;
      setResult(matchResult);
      if (sorted.length) setSelectedCandidateId(sorted[0].maDoiSanh);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Không chạy được đối sánh. Vui lòng thử lại.');
    } finally {
      setMatching(false);
    }
  }

  function resetFilters() {
    setBodyQuery('');
    setMinimumScore(50.01);
    setSelectedBodyId('');
    setResult(null);
    setSelectedCandidateId(null);
    setComparison(null);
    setAiCompareResult(null);
    setAiCompareError('');
    setError('');
  }

  async function runAiImageCompare() {
    if (!selectedCandidate) return;
    setComparingAi(true);
    setAiCompareError('');
    try {
      const res = await identificationService.compareImages(selectedCandidate.maHoSoThiThe, selectedCandidate.maHoSoMatTich);
      setAiCompareResult(res);

      // Tự động kết hợp điểm dữ liệu + điểm ảnh AI (30/25/20/15/10) và lưu lại vào bảng DoiSanh
      const combined = await identificationService.combinedScore({
        maDoiSanh: selectedCandidate.maDoiSanh,
        maHoSoThiThe: selectedCandidate.maHoSoThiThe,
        maHoSoMatTich: selectedCandidate.maHoSoMatTich,
        diemHinhAnh: res.similarityScore,
        capNhatDb: true,
      });
      if (combined.diemDoiSanh != null) {
        setResult((prev) => prev ? {
          ...prev,
          ungVien: prev.ungVien.map((c) => c.maDoiSanh === selectedCandidate.maDoiSanh
            ? {
                ...c,
                diemDoiSanh: combined.diemDoiSanh ?? c.diemDoiSanh,
                mucDoPhuHop: combined.mucDoPhuHop ?? c.mucDoPhuHop,
                tieuChi: combined.tieuChi ?? c.tieuChi,
              }
            : c),
        } : prev);
      }
    } catch (err) {
      setAiCompareError(err instanceof ApiError ? err.message : 'Không thể so sánh ảnh bằng AI Service.');
    } finally {
      setComparingAi(false);
    }
  }

  async function transferToVerification() {
    if (!selectedCandidate) return;
    setCreatingVerification(true);
    setError('');
    try {
      await identificationService.createVerification(selectedCandidate.maDoiSanh);
      navigate(`/verifications/history?maHoSoThiThe=${selectedCandidate.maHoSoThiThe}&maHoSoMatTich=${selectedCandidate.maHoSoMatTich}`);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Không tạo được phiên thẩm tra. Vui lòng thử lại.');
    } finally {
      setCreatingVerification(false);
    }
  }

  return <main className="mx-auto max-w-7xl space-y-5 p-5 sm:p-7">
    <header>
      <p className="text-xs font-bold uppercase tracking-[0.18em] text-blue-700">Đối sánh &amp; xác minh</p>
      <h1 className="mt-1 text-2xl font-bold text-slate-900">Đối sánh hồ sơ thi thể</h1>
      <p className="mt-2 max-w-3xl text-sm leading-6 text-slate-600">Xếp hạng hồ sơ người mất tích theo điểm từ các tiêu chí dữ liệu, rồi so sánh ảnh và đặc điểm để quyết định có chuyển sang thẩm tra hay không. Điểm số chỉ là gợi ý, không xác nhận danh tính.</p>
    </header>

    <form onSubmit={runMatch} className="grid gap-4 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm md:grid-cols-[minmax(0,1fr)_minmax(0,1.2fr)_minmax(190px,.7fr)_auto] md:items-end">
      <div>
        <label htmlFor="match-body-filter" className="block text-sm font-semibold text-slate-700">Tìm hồ sơ thi thể</label>
        <input
          id="match-body-filter"
          value={bodyQuery}
          onChange={(e) => setBodyQuery(e.target.value)}
          placeholder="Lọc theo mã, địa điểm hoặc đặc điểm"
          className="mt-1.5 w-full rounded-lg border border-slate-300 px-3 py-2.5 text-sm font-normal"
        />
      </div>
      <div>
        <label htmlFor="match-body-select" className="block text-sm font-semibold text-slate-700">Chọn hồ sơ thi thể</label>
        <select
          id="match-body-select"
          value={selectedBodyId}
          onChange={(e) => setSelectedBodyId(e.target.value)}
          disabled={loadingBodies || bodies.length === 0}
          className="mt-1.5 w-full rounded-lg border border-slate-300 bg-white px-3 py-2.5 text-sm font-normal"
        >
          {loadingBodies && <option value="">Đang tải hồ sơ…</option>}
          {!loadingBodies && bodies.length === 0 && <option value="">Không có hồ sơ phù hợp</option>}
          {!loadingBodies && bodies.length > 0 && <option value="">-- Chọn hồ sơ thi thể --</option>}
          {bodies.map((body) => <option key={body.maHoSoThiThe} value={body.maHoSoThiThe}>#{body.maHoSoThiThe} · {body.diaDiem || 'Chưa có địa điểm'} · {body.nhanTrangThai ?? body.trangThai}</option>)}
        </select>
      </div>
      <div>
        <label htmlFor="match-min-score" className="block text-sm font-semibold text-slate-700">Ngưỡng hiển thị ứng viên</label>
        <select
          id="match-min-score"
          value={minimumScore}
          onChange={(e) => setMinimumScore(Number(e.target.value))}
          className="mt-1.5 w-full rounded-lg border border-slate-300 bg-white px-3 py-2.5 text-sm font-normal"
        >
          <option value={0}>Tất cả điểm (≥0%)</option><option value={50.01}>Có khả năng trở lên (&gt;50%)</option><option value={75.01}>Cần xác minh trở lên (&gt;75%)</option><option value={90.01}>Ưu tiên xác minh (&gt;90%)</option>
        </select>
      </div>
      <div className="flex flex-wrap items-center gap-2">
        <button type="submit" disabled={matching || loadingBodies || !selectedBodyId} className="rounded-lg bg-[#0f2b4d] px-5 py-2.5 text-sm font-semibold text-white hover:bg-[#173d6d] disabled:cursor-not-allowed disabled:opacity-50">
          {matching ? 'Đang tìm ứng viên…' : '1. Tìm ứng viên theo dữ liệu'}
        </button>
        <button
          type="button"
          onClick={resetFilters}
          disabled={matching}
          className="rounded-lg border border-slate-300 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-50"
        >
          Đặt lại
        </button>
      </div>
      <p className="text-xs text-slate-500 md:col-span-4">
        <strong>Quy trình 2 bước:</strong> Bước 1 lọc và xếp hạng ứng viên theo thông tin hồ sơ (giới tính, độ tuổi, địa điểm, thời gian). Sau khi chọn một ứng viên bên dưới, bấm <strong>2. So sánh ảnh bằng AI</strong> để tính thêm điểm tương đồng khuôn mặt/hình ảnh và cập nhật điểm tổng.
      </p>
    </form>

    {error && <div role="alert" className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800">{error}</div>}

    {result && <section className="grid items-start gap-5 xl:grid-cols-[minmax(320px,.8fr)_minmax(0,1.7fr)]">
      <div className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
        <div className="border-b border-slate-100 p-4">
          <div className="flex items-center justify-between gap-2"><h2 className="font-bold text-slate-900">Ứng viên tiềm năng</h2><span className="rounded-full bg-blue-50 px-2.5 py-1 text-xs font-bold text-blue-800">{result.tongUngVien}</span></div>
          <p className="mt-1 text-xs text-slate-500">Xếp theo điểm tương đồng giảm dần · ngưỡng {result.diemToiThieu === 0 ? '0%' : `>${Math.floor(result.diemToiThieu - 0.01)}%`}</p>
        </div>
        {candidates.length === 0 ? <div className="p-6 text-center text-sm text-slate-500">Không tìm thấy ứng viên đạt ngưỡng. Có thể giảm ngưỡng để xem thêm kết quả.</div>
          : <ul className="divide-y divide-slate-100">{candidates.map((candidate, index) => <li key={candidate.maDoiSanh}>
            <button type="button" onClick={() => setSelectedCandidateId(candidate.maDoiSanh)} className={`w-full p-4 text-left transition hover:bg-slate-50 ${candidate.maDoiSanh === selectedCandidateId ? 'bg-blue-50/70 ring-1 ring-inset ring-blue-200' : ''}`}>
              <div className="flex items-start justify-between gap-3"><div className="flex min-w-0 gap-3"><span className="grid h-7 w-7 shrink-0 place-items-center rounded-full bg-slate-100 text-xs font-bold text-slate-600">{index + 1}</span><div className="min-w-0"><p className="truncate font-semibold text-slate-900">{candidate.hoTen}</p><p className="mt-0.5 text-xs text-slate-500">Hồ sơ mất tích #{candidate.maHoSoMatTich}</p></div></div><span className={`shrink-0 rounded-lg border px-2.5 py-1 text-sm font-extrabold ${scoreBadge(candidate.diemDoiSanh)}`}>{candidate.diemDoiSanh?.toFixed(1) ?? '—'}%</span></div>
              <div className="mt-3 flex flex-wrap items-center justify-between gap-2"><span className={`rounded-full px-2.5 py-1 text-xs font-semibold ${scoreBadge(candidate.diemDoiSanh)}`}>{scoreLabel(candidate.diemDoiSanh)}</span><span className="text-xs text-slate-500">{candidate.trangThai === 'ChuyenXacMinh' ? 'Đã chuyển thẩm tra' : candidate.trangThai === 'LoaiBo' ? 'Đã loại' : 'Chờ xử lý'}</span></div>
              <div className="mt-3 h-1.5 overflow-hidden rounded-full bg-slate-100"><div className={`h-full rounded-full ${candidate.diemDoiSanh && candidate.diemDoiSanh > 90 ? 'bg-red-500' : candidate.diemDoiSanh && candidate.diemDoiSanh > 75 ? 'bg-amber-500' : 'bg-emerald-500'}`} style={{ width: `${Math.min(100, Math.max(0, candidate.diemDoiSanh ?? 0))}%` }} /></div>
            </button>
          </li>)}</ul>}
      </div>

      <div className="space-y-4">
        {loadingComparison && <div className="rounded-xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">Đang tải hai hồ sơ và ảnh được phép xem…</div>}
        {!loadingComparison && comparison && <>
          {selectedCandidate && (
            <div className="rounded-xl border border-blue-200 bg-blue-50 px-4 py-2.5 text-xs font-semibold text-blue-900 flex flex-wrap items-center justify-between gap-2">
              <span>Đang đối sánh: Thi thể #{selectedCandidate.maHoSoThiThe} ↔ Người mất tích #{selectedCandidate.maHoSoMatTich} ({selectedCandidate.hoTen})</span>
              <span>Điểm tổng hiện tại: {selectedCandidate.diemDoiSanh?.toFixed(1) ?? '—'}%</span>
            </div>
          )}
          <div className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm space-y-3">
            <div className="flex flex-wrap items-center justify-between gap-3">
              <div>
                <h2 className="font-bold text-slate-900">So sánh song song</h2>
                <p className="mt-0.5 text-xs text-slate-500">Thi thể bên trái · người mất tích bên phải</p>
              </div>
              <div className="flex flex-wrap items-center gap-2">
                <button
                  type="button"
                  disabled={comparingAi}
                  onClick={() => void runAiImageCompare()}
                  className="rounded-lg bg-teal-700 px-3 py-1.5 text-xs font-semibold text-white hover:bg-teal-800 disabled:opacity-50"
                >
                  {comparingAi ? 'Đang so sánh ảnh AI…' : '2. So sánh ảnh bằng AI'}
                </button>
                {selectedCandidate && <span className={`rounded-full border px-3 py-1.5 text-sm font-bold ${scoreBadge(selectedCandidate.diemDoiSanh)}`}>{selectedCandidate.diemDoiSanh?.toFixed(1) ?? '—'}% · {scoreLabel(selectedCandidate.diemDoiSanh)}</span>}
              </div>
            </div>

            {selectedCandidate && (() => {
              const parsed = parseCriteriaScores(selectedCandidate.tieuChi);
              const imgScore = aiCompareResult ? aiCompareResult.similarityScore : parsed.HinhAnh;
              const criteriaList = [
                { key: 'CoBan', label: 'Cơ bản (Giới tính, Tuổi)', val: parsed.CoBan },
                { key: 'DiaDiem', label: 'Địa điểm', val: parsed.DiaDiem },
                { key: 'ThoiGian', label: 'Thời gian', val: parsed.ThoiGian },
                { key: 'HinhAnh', label: 'Hình ảnh (AI)', val: imgScore },
              ];
              return <div className="border-t border-slate-100 pt-3">
                <div className="grid grid-cols-2 gap-3 sm:grid-cols-4">
                  {criteriaList.map((c) => <div key={c.key} className="rounded-lg bg-slate-50 p-2.5">
                    <div className="flex items-center justify-between text-xs">
                      <span className="font-medium text-slate-600">{c.label}</span>
                      <span className="font-bold text-slate-900">{c.val != null ? `${c.val.toFixed(1)}%` : '—'}</span>
                    </div>
                    <div className="mt-1.5 h-1.5 overflow-hidden rounded-full bg-slate-200">
                      <div className={`h-full rounded-full ${barColorClass(c.val)}`} style={{ width: `${Math.min(100, Math.max(0, c.val ?? 0))}%` }} />
                    </div>
                  </div>)}
                </div>
                {aiCompareResult && <p className="mt-2 rounded-lg bg-teal-50 px-3 py-2 text-xs text-teal-900">
                  <strong>Kết quả so sánh ảnh AI:</strong> Độ tương đồng <strong>{aiCompareResult.similarityScore.toFixed(2)}%</strong> · {aiCompareResult.faceDetectedA || aiCompareResult.faceDetectedB ? 'Có phát hiện khuôn mặt để đối chiếu' : 'Đối chiếu đặc trưng toàn ảnh'}.
                </p>}
                {(selectedCandidate.tieuChi || aiCompareResult) && (
                  <details className="mt-2 text-xs text-slate-500">
                    <summary className="cursor-pointer select-none font-medium text-slate-600 hover:underline">
                      Chi tiết kỹ thuật điểm số
                    </summary>
                    <div className="mt-1.5 space-y-1 rounded bg-slate-50 p-2">
                      {selectedCandidate.tieuChi && (
                        <div>Điểm thành phần thô: <code>{selectedCandidate.tieuChi}</code></div>
                      )}
                      {aiCompareResult && (
                        <div>
                          Mô hình: <code>{aiCompareResult.modelName}</code> · Cosine: <code>{aiCompareResult.cosineSimilarity.toFixed(4)}</code>
                        </div>
                      )}
                    </div>
                  </details>
                )}
                {aiCompareError && <p className="mt-2 rounded-lg bg-amber-50 px-3 py-2 text-xs text-amber-900">{aiCompareError}</p>}
              </div>;
            })()}
          </div>
          <ProfileCompare body={comparison.body} missing={comparison.missing} />
          {canStartVerification && selectedCandidate && <div className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-amber-200 bg-amber-50 p-4">
            <p className="max-w-xl text-sm text-amber-950"><strong>Quyết định của cán bộ:</strong> nếu cần kiểm tra thêm, tạo phiên thẩm tra. Hệ thống không tự kết luận danh tính theo điểm này.</p>
            <button type="button" disabled={creatingVerification || selectedCandidate.trangThai === 'ChuyenXacMinh' || selectedCandidate.trangThai === 'LoaiBo'} onClick={() => void transferToVerification()} className="rounded-lg bg-amber-700 px-4 py-2.5 text-sm font-bold text-white hover:bg-amber-800 disabled:cursor-not-allowed disabled:opacity-50">
              {creatingVerification ? 'Đang chuyển…' : selectedCandidate.trangThai === 'ChuyenXacMinh' ? 'Đã chuyển thẩm tra' : 'Chuyển sang thẩm tra xác minh'}
            </button>
          </div>}
        </>}
      </div>
    </section>}
  </main>;
}
