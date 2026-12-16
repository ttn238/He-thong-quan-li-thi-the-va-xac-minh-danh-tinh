import { useCallback, useEffect, useRef, useState, type RefObject } from 'react';
import type { AiResult, ReviewRecord } from '../../types/AiResult';
import { aiResultService } from '../../services/aiResultService';
import { ApiError, get } from '../../services/api';

export function useNonPassiveWheel(
    targetRef: RefObject<HTMLElement | null>,
    enabled: boolean,
    onWheel: (e: globalThis.WheelEvent) => void,
) {
    const handlerRef = useRef(onWheel);
    handlerRef.current = onWheel;

    useEffect(() => {
        const el = targetRef.current;
        if (!enabled || !el) return;
        const listener = (e: globalThis.WheelEvent) => handlerRef.current(e);
        el.addEventListener('wheel', listener, { passive: false });
        return () => el.removeEventListener('wheel', listener);
    }, [targetRef, enabled]);
}

type Mode = 'first' | 'retry' | 'poll';

const MAX_AUTO_POLLS = 20; // tối đa ~60 giây tự động hỏi lại khi trạng thái processing

export interface LinkableRecordOption {
    value: string;
    label: string;
    group: 'body' | 'incident';
}

export function useAiResult(requestId: string) {
    const [data, setData] = useState<AiResult | null>(null);
    const [loading, setLoading] = useState(true);
    const [retrying, setRetrying] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [pollCount, setPollCount] = useState(0);
    const seq = useRef(0); // bỏ qua phản hồi cũ nếu đã có yêu cầu mới hơn

    const load = useCallback(async (mode: Mode) => {
        const my = ++seq.current;
        if (mode === 'first') {
            setLoading(true);
            setPollCount(0);
        }
        if (mode === 'retry') {
            setRetrying(true);
            setPollCount(0);
        }
        try {
            const res = await aiResultService.getAiResult(requestId);
            if (my !== seq.current) return;
            setData(res);
            setError(null);
        } catch (e) {
            if (my !== seq.current) return;
            setData(null);
            setError(e instanceof Error ? e.message : 'Lỗi không xác định.');
        } finally {
            if (my === seq.current) { setLoading(false); setRetrying(false); }
        }
    }, [requestId]);

    useEffect(() => { void load('first'); }, [load]);

    // Máy chủ báo đang xử lý / đang thử lại thì hỏi lại mỗi 3 giây (giới hạn số lần để tránh treo vô hạn)
    const status = data?.status;
    const pollTimedOut = (status === 'processing' || status === 'retrying') && pollCount >= MAX_AUTO_POLLS;

    useEffect(() => {
        if ((status !== 'processing' && status !== 'retrying') || pollTimedOut) return;
        const t = setInterval(() => {
            setPollCount((c) => c + 1);
            void load('poll');
        }, 3000);
        return () => clearInterval(t);
    }, [status, pollTimedOut, load]);

    const reload = useCallback(() => load('retry'), [load]);

    const patchReview = useCallback((review: ReviewRecord) => {
        setData((prev) => (prev ? { ...prev, review } : prev));
    }, []);

    return { data, loading, retrying, error, pollTimedOut, reload, patchReview };
}

export function useLinkableRecords(enabled = true) {
    const [options, setOptions] = useState<LinkableRecordOption[]>([]);
    const [loading, setLoading] = useState(enabled);
    const [loadError, setLoadError] = useState<string | null>(null);

    useEffect(() => {
        if (!enabled) {
            setLoading(false);
            return;
        }
        let cancelled = false;
        setLoading(true);
        setLoadError(null);

        Promise.allSettled([
            get<any>('/bodies?soLuong=50'),
            get<any>('/incidents?pageSize=30'),
        ]).then(([bodiesSettled, incSettled]) => {
            if (cancelled) return;
            const opts: LinkableRecordOption[] = [];

            if (bodiesSettled.status === 'fulfilled') {
                const bodiesRes = bodiesSettled.value;
                const bodies = Array.isArray(bodiesRes) ? bodiesRes : (bodiesRes?.items ?? []);
                for (const b of bodies) {
                    opts.push({
                        value: `Body#${b.maHoSoThiThe}`,
                        label: `Thi thể #${b.maHoSoThiThe} · ${b.diaDiem || 'Chưa rõ địa điểm'}`,
                        group: 'body',
                    });
                }
            }

            if (incSettled.status === 'fulfilled') {
                const incRes = incSettled.value;
                const incs = Array.isArray(incRes) ? incRes : (incRes?.items ?? []);
                for (const inc of incs) {
                    opts.push({
                        value: `TinBao#${inc.maTinBao}`,
                        label: `Tin báo #${inc.maTinBao} · ${inc.tieuDe || 'Chưa có tiêu đề'}`,
                        group: 'incident',
                    });
                }
            }

            if (bodiesSettled.status === 'rejected' && incSettled.status === 'rejected') {
                const reason = bodiesSettled.reason;
                setLoadError(
                    reason instanceof ApiError
                        ? reason.message
                        : 'Không tải được danh sách hồ sơ để gắn kết. Bạn vẫn có thể nhập mã thủ công.',
                );
            }

            setOptions(opts);
        }).finally(() => {
            if (!cancelled) setLoading(false);
        });

        return () => { cancelled = true; };
    }, [enabled]);

    return { options, loading, loadError };
}
