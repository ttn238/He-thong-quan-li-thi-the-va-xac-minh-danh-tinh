import React, { useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import VerificationHistoryTable from './VerificationHistoryTable';

const VerificationHistoryPage: React.FC = () => {
  const [searchParams, setSearchParams] = useSearchParams();
  const initialBody = searchParams.get('maHoSoThiThe') ?? '';
  const initialMissing = searchParams.get('maHoSoMatTich') ?? '';
  const [bodyInput, setBodyInput] = useState(initialBody);
  const [missingInput, setMissingInput] = useState(initialMissing);
  const [appliedBodyId, setAppliedBodyId] = useState<number | undefined>(() => Number(initialBody) > 0 ? Number(initialBody) : undefined);
  const [appliedMissingId, setAppliedMissingId] = useState<number | undefined>(() => Number(initialMissing) > 0 ? Number(initialMissing) : undefined);

  const handleApply = (e: React.FormEvent) => {
    e.preventDefault();
    const b = Number(bodyInput.trim());
    const m = Number(missingInput.trim());
    setAppliedBodyId(bodyInput.trim() && b > 0 ? b : undefined);
    setAppliedMissingId(missingInput.trim() && m > 0 ? m : undefined);
    const next = new URLSearchParams();
    if (bodyInput.trim() && b > 0) next.set('maHoSoThiThe', String(b));
    if (missingInput.trim() && m > 0) next.set('maHoSoMatTich', String(m));
    setSearchParams(next, { replace: true });
  };

  const handleReset = () => {
    setBodyInput('');
    setMissingInput('');
    setAppliedBodyId(undefined);
    setAppliedMissingId(undefined);
    setSearchParams({}, { replace: true });
  };

  return (
    <div className="mx-auto max-w-7xl p-6 space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">📜 Lịch sử Xác minh &amp; Phê duyệt</h1>
          <p className="mt-1 text-sm text-slate-500">
            Tra cứu đầy đủ các lần thẩm tra, kết luận, trình duyệt, phê duyệt/từ chối và nhật ký hệ thống
          </p>
        </div>
        <Link
          to="/verifications"
          className="rounded-lg bg-[#0f2b4d] px-4 py-2 text-xs font-semibold text-white hover:bg-slate-800"
        >
          ⚖️ Mở phiên thẩm tra &amp; phê duyệt
        </Link>
      </div>

      <form
        onSubmit={handleApply}
        className="flex flex-wrap items-end gap-3 rounded-xl border border-slate-200 bg-white p-4 shadow-xs"
      >
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">Mã HS Thi thể</label>
          <input
            type="number"
            min={1}
            value={bodyInput}
            onChange={(e) => setBodyInput(e.target.value)}
            placeholder="Tất cả"
            className="w-36 rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
          />
        </div>
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">Mã HS Mất tích</label>
          <input
            type="number"
            min={1}
            value={missingInput}
            onChange={(e) => setMissingInput(e.target.value)}
            placeholder="Tất cả"
            className="w-36 rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
          />
        </div>
        <button
          type="submit"
          className="rounded-lg bg-[#0f2b4d] px-4 py-1.5 text-sm font-semibold text-white hover:bg-[#173d6d]"
        >
          Tra cứu
        </button>
        <button
          type="button"
          onClick={handleReset}
          className="rounded-lg border border-slate-300 bg-white px-4 py-1.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
        >
          Đặt lại
        </button>
      </form>

      <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
        <VerificationHistoryTable
          maHoSoThiThe={appliedBodyId}
          maHoSoMatTich={appliedMissingId}
        />
      </div>
    </div>
  );
};

export default VerificationHistoryPage;
