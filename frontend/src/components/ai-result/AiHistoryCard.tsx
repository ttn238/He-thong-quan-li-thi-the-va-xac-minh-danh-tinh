import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { aiResultService } from '../../services/aiResultService';
import type { AiHistoryItem, AiJobStatus, ReviewDecision } from '../../types/AiResult';
import { S } from './aiResultStyles';
import { dt, formatLinkedRecordLabel, parseLinkedRecord } from './aiResultUtils';

const STATUS_META: Record<AiJobStatus, { label: string; cls: string }> = {
    completed: { label: 'Hoàn tất', cls: 'bg-emerald-100 text-emerald-800' },
    processing: { label: 'Đang xử lý', cls: 'bg-blue-100 text-navy' },
    retrying: { label: 'Đang thử lại', cls: 'bg-amber-100 text-amber-800' },
    failed: { label: 'Thất bại', cls: 'bg-red-100 text-red-700' },
};

const REVIEW_META: Record<ReviewDecision, { label: string; cls: string }> = {
    confirm: { label: 'Đã xác nhận', cls: 'bg-emerald-50 text-emerald-700 border border-emerald-200' },
    need_more: { label: 'Cần bổ sung', cls: 'bg-amber-50 text-amber-800 border border-amber-200' },
    reject: { label: 'Đã bác bỏ', cls: 'bg-red-50 text-red-700 border border-red-200' },
};

export default function AiHistoryCard({
    defaultBodyId,
    defaultIncidentId,
    buildTargetUrl,
}: {
    defaultBodyId?: number;
    defaultIncidentId?: number;
    buildTargetUrl: (requestId: string, bodyId?: number, incidentId?: number) => string;
}) {
    const [items, setItems] = useState<AiHistoryItem[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const loadHistory = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            const list = await aiResultService.getHistory(20);
            setItems(list);
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Không tải được lịch sử phân tích AI.');
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        void loadHistory();
    }, [loadHistory]);

    return (
        <section className={S.card} aria-labelledby="ai-history-title">
            <header className={S.head}>
                <div className="flex flex-wrap items-center gap-2">
                    <h3 id="ai-history-title" className={S.title}>
                        Lịch sử phân tích gần đây
                    </h3>
                    {!loading && !error && (
                        <span className={S.tag}>{items.length}</span>
                    )}
                </div>
                <button
                    type="button"
                    className={S.link}
                    disabled={loading}
                    onClick={() => void loadHistory()}
                >
                    {loading ? 'Đang tải…' : 'Làm mới'}
                </button>
            </header>

            {error ? (
                <div className="flex flex-wrap items-center justify-between gap-2 rounded border border-amber-200 bg-amber-50 px-3 py-2 text-xs text-amber-900" role="alert">
                    <span>{error}</span>
                    <button type="button" className={S.link} onClick={() => void loadHistory()}>
                        Thử lại
                    </button>
                </div>
            ) : loading && items.length === 0 ? (
                <p className={S.muted}>Đang tải danh sách các lần phân tích AI gần đây…</p>
            ) : items.length === 0 ? (
                <p className={S.muted}>Chưa có kết quả phân tích AI nào được lưu trên dịch vụ AI.</p>
            ) : (
                <div className="overflow-x-auto">
                    <table className="w-full border-collapse text-left text-[13px]">
                        <thead>
                            <tr className="border-b border-line bg-soft text-xs font-semibold text-navy">
                                <th className="px-2.5 py-2">Mã yêu cầu</th>
                                <th className="px-2.5 py-2">Tên ảnh</th>
                                <th className="px-2.5 py-2">Hồ sơ liên kết</th>
                                <th className="px-2.5 py-2">Tóm tắt AI</th>
                                <th className="px-2.5 py-2">Thời điểm</th>
                                <th className="px-2.5 py-2">Trạng thái</th>
                                <th className="px-2.5 py-2 text-right">Thao tác</th>
                            </tr>
                        </thead>
                        <tbody>
                            {items.map((item) => {
                                const parsed = parseLinkedRecord(item.linkedRecordId);
                                const targetUrl = buildTargetUrl(
                                    item.requestId,
                                    parsed.bodyId ?? defaultBodyId,
                                    parsed.incidentId ?? defaultIncidentId,
                                );
                                const st = STATUS_META[item.status] ?? STATUS_META.completed;
                                const rv = item.reviewDecision ? REVIEW_META[item.reviewDecision] : null;
                                const hasLinked = Boolean(item.linkedRecordId?.trim());

                                return (
                                    <tr key={item.requestId} className="border-b border-line/70 transition-colors hover:bg-soft/60 last:border-b-0">
                                        <td className="px-2.5 py-2 font-mono text-xs whitespace-nowrap">
                                            <Link to={targetUrl} className="font-semibold text-brand hover:underline">
                                                {item.requestId}
                                            </Link>
                                        </td>
                                        <td className="max-w-[200px] truncate px-2.5 py-2 text-slate-800" title={item.fileName}>
                                            {item.fileName || '—'}
                                        </td>
                                        <td className="px-2.5 py-2 text-xs">
                                            <span className={hasLinked ? 'font-medium text-navy' : 'text-muted'}>
                                                {formatLinkedRecordLabel(item.linkedRecordId)}
                                            </span>
                                        </td>
                                        <td className="px-2.5 py-2 text-xs text-slate-600 whitespace-nowrap">
                                            {item.ocrCount} OCR · {item.objectCount} đối tượng · {item.locationCount} địa điểm
                                        </td>
                                        <td className="px-2.5 py-2 text-xs text-muted whitespace-nowrap">
                                            {dt(item.submittedAt)}
                                        </td>
                                        <td className="px-2.5 py-2 whitespace-nowrap">
                                            <div className="flex flex-wrap items-center gap-1">
                                                <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-[11px] font-medium ${st.cls}`}>
                                                    {st.label}
                                                </span>
                                                {rv && (
                                                    <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-[11px] font-medium ${rv.cls}`}>
                                                        {rv.label}
                                                    </span>
                                                )}
                                            </div>
                                        </td>
                                        <td className="px-2.5 py-2 text-right whitespace-nowrap">
                                            <Link to={targetUrl} className="text-xs font-semibold text-brand hover:underline">
                                                Mở lại →
                                            </Link>
                                        </td>
                                    </tr>
                                );
                            })}
                        </tbody>
                    </table>
                </div>
            )}
        </section>
    );
}
