import { useEffect, useState } from 'react';
import type { ReviewDecision, ReviewInput, ReviewRecord } from '../../types/AiResult';
import { S } from './aiResultStyles';
import { dt, text } from './aiResultUtils';

export interface ReviewItem { id: string; label: string }
const DECISIONS: { value: ReviewDecision; title: string; hint: string }[] = [
    { value: 'confirm', title: 'Xác nhận kết quả tham khảo', hint: 'Đã đối chiếu các nhóm cần thiết' },
    { value: 'need_more', title: 'Yêu cầu bổ sung', hint: 'Cần thêm ảnh hoặc thông tin thực địa' },
    { value: 'reject', title: 'Bác bỏ kết quả', hint: 'Nhận diện không phù hợp với thực tế' },
];

export default function AiReviewForm({
    items,
    initial,
    disabled = false,
    disabledReason,
    onSave,
    onSaved,
}: {
    items: ReviewItem[];
    initial?: ReviewRecord;
    disabled?: boolean;
    disabledReason?: string;
    onSave: (input: ReviewInput) => Promise<ReviewRecord>;
    onSaved?: (saved: ReviewRecord) => void;
}) {
    const [checked, setChecked] = useState<Record<string, boolean>>(
        () => Object.fromEntries((initial?.checkedItems ?? []).map((id) => [id, true])));
    const [decision, setDecision] = useState<ReviewDecision | null>(initial?.decision ?? null);
    const [note, setNote] = useState(initial?.note ?? '');
    const [message, setMessage] = useState<{ ok: boolean; text: string } | null>(null);
    const [saving, setSaving] = useState(false);

    useEffect(() => {
        if (!initial) return;
        setChecked(Object.fromEntries((initial.checkedItems ?? []).map((id) => [id, true])));
        setDecision(initial.decision ?? null);
        setNote(initial.note ?? '');
    }, [initial?.reviewedAt, initial?.decision, initial?.note]);

    const submit = async () => {
        if (disabled) return;
        const checkedItems = items.filter((item) => checked[item.id]).map((item) => item.id);
        if (!decision) return setMessage({ ok: false, text: 'Hãy chọn kết luận thẩm định.' });
        if (decision === 'confirm' && items.length > 0 && checkedItems.length === 0)
            return setMessage({ ok: false, text: 'Hãy tích ít nhất một nhóm kết quả đạt yêu cầu trước khi xác nhận.' });
        if (decision !== 'confirm' && !note.trim())
            return setMessage({ ok: false, text: 'Hãy ghi lý do cho kết luận này.' });
        setSaving(true);
        setMessage(null);
        try {
            const saved = await onSave({ decision, checkedItems, note: note.trim() });
            onSaved?.(saved);
            setMessage({ ok: true, text: 'Đã lưu biên bản thẩm định thành công.' });
        } catch (e) {
            setMessage({ ok: false, text: e instanceof Error ? e.message : 'Không lưu được biên bản.' });
        } finally { setSaving(false); }
    };

    return (
        <section
            className={`${S.card}${disabled ? ' bg-slate-50/80' : ''}`}
            aria-labelledby="ai-step-3-title"
        >
            <header className={S.head}>
                <div>
                    <div className="flex flex-wrap items-center gap-2">
                        <span className={`${S.stepBadge}${disabled ? ' opacity-60' : ''}`}>Bước 3</span>
                        <h3 id="ai-step-3-title" className={S.title}>Thẩm định của cán bộ</h3>
                    </div>
                    <p className="m-0 mt-1 text-xs text-muted">
                        Đánh dấu các nhóm thông tin AI nhận diện đúng (nếu có) và chốt biên bản lưu vết xử lý.
                    </p>
                </div>
            </header>

            {disabled && (
                <div
                    role="note"
                    className="mb-3 rounded border border-slate-300 bg-slate-100 px-3 py-2 text-xs font-medium text-slate-700"
                >
                    {disabledReason ?? 'Chưa gắn hồ sơ: Vui lòng chọn một Hồ sơ thi thể hoặc Tin báo ở Bước 2 để mở khóa phần thẩm định.'}
                </div>
            )}

            {initial && (
                <p className="my-2 rounded bg-blue-50 px-3 py-2 text-[13px] text-navy">
                    Đã có biên bản ({text(initial.reviewer, 'cán bộ')} · {dt(initial.reviewedAt)}). Lưu lại sẽ cập nhật biên bản.
                </p>
            )}

            <fieldset
                disabled={disabled}
                className={`m-0 border-0 p-0 ${disabled ? 'pointer-events-none select-none opacity-50' : ''}`}
            >
                <div className="grid grid-cols-1 gap-5 md:grid-cols-2">
                    <div>
                        <h4 className="my-2 text-sm font-semibold text-navy">Nhóm kết quả đối chiếu đạt yêu cầu</h4>
                        {items.length === 0 && (
                            <p className={S.muted}>Không có nhóm nhận diện nào để đánh dấu (có thể chọn Yêu cầu bổ sung hoặc Bác bỏ).</p>
                        )}
                        {items.map((item) => (
                            <label key={item.id} className="my-2 flex cursor-pointer items-start gap-2 text-sm">
                                <input
                                    type="checkbox"
                                    className="mt-0.5 accent-navy"
                                    checked={!!checked[item.id]}
                                    onChange={(e) => setChecked((value) => ({ ...value, [item.id]: e.target.checked }))}
                                />
                                <span>{item.label}</span>
                            </label>
                        ))}
                        <p className="mt-2 text-xs text-muted">
                            Nhóm nào AI đọc sai thì bỏ trống và ghi rõ trong phần ghi chú bên cạnh.
                        </p>
                    </div>
                    <div>
                        <h4 className="my-2 text-sm font-semibold text-navy">Kết luận thẩm định</h4>
                        {DECISIONS.map((item) => (
                            <label key={item.value} className="my-1.5 flex cursor-pointer items-start gap-2 text-sm">
                                <input
                                    type="radio"
                                    name="ai-decision"
                                    className="mt-0.5 accent-navy"
                                    checked={decision === item.value}
                                    onChange={() => setDecision(item.value)}
                                />
                                <span>
                                    <strong>{item.title}</strong>
                                    <br />
                                    <span className={S.muted}>{item.hint}</span>
                                </span>
                            </label>
                        ))}
                        <label htmlFor="ai-review-note" className="mt-2 block text-xs font-medium text-muted">
                            Ghi chú thẩm định {decision && decision !== 'confirm' ? '(bắt buộc)' : '(tùy chọn)'}
                        </label>
                        <textarea
                            id="ai-review-note"
                            rows={3}
                            placeholder="Ghi nhận nhóm đúng/sai, nội dung đã tự sửa ở Bước 2 hoặc lý do yêu cầu bổ sung…"
                            className="my-1.5 w-full resize-y rounded border border-line bg-white p-2 text-sm"
                            value={note}
                            onChange={(e) => setNote(e.target.value)}
                        />
                        {message && (
                            <p
                                role={message.ok ? 'status' : 'alert'}
                                className={`my-1.5 rounded border px-2.5 py-1.5 text-[13px] ${
                                    message.ok
                                        ? 'border-emerald-200 bg-emerald-50 text-emerald-800'
                                        : 'border-red-200 bg-red-50 text-red-700'
                                }`}
                            >
                                {message.text}
                            </p>
                        )}
                        <button type="button" className={`mt-1 ${S.btn}`} disabled={disabled || saving} onClick={() => void submit()}>
                            {saving ? 'Đang lưu…' : 'Lưu biên bản thẩm định'}
                        </button>
                    </div>
                </div>
            </fieldset>
        </section>
    );
}
