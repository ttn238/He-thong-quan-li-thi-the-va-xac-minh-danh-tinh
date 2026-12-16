import { useCallback, useEffect, useState } from 'react';
import { Link, useLocation, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import AiResultView from '../../components/ai-result/AiResultView';
import AiUploadBox from '../../components/ai-result/AiUploadBox';
import AiHistoryCard from '../../components/ai-result/AiHistoryCard';
import { S } from '../../components/ai-result/aiResultStyles';
import {
    canAccessAiFeature,
    clearLastAiSession,
    readLastAiSession,
    saveLastAiSession,
} from '../../components/ai-result/aiResultUtils';
import { authService } from '../../services/authService';
import { aiResultService } from '../../services/aiResultService';
import ApiClient from '../../services/api';

function toApiEndpoint(rawUrl: string): string {
    return rawUrl.startsWith('/api/v1') ? rawUrl.slice('/api/v1'.length) : rawUrl;
}

function buildResultUrl(requestId: string, bodyId?: number, incidentId?: number): string {
    const nextParams = new URLSearchParams();
    if (bodyId) nextParams.set('bodyId', String(bodyId));
    if (incidentId) nextParams.set('incidentId', String(incidentId));
    const qs = nextParams.toString();
    return `/identification/ai-result/${requestId}${qs ? `?${qs}` : ''}`;
}

export default function AiResultPage() {
    const { requestId } = useParams();
    const [searchParams, setSearchParams] = useSearchParams();
    const location = useLocation();
    const navigate = useNavigate();

    const imageUrl = searchParams.get('imageUrl');
    const fileName = searchParams.get('fileName') || 'scene-image.jpg';
    const bodyIdParam = Number(searchParams.get('bodyId'));
    const incidentIdParam = Number(searchParams.get('incidentId'));
    const bodyId = Number.isInteger(bodyIdParam) && bodyIdParam > 0 ? bodyIdParam : undefined;
    const incidentId = Number.isInteger(incidentIdParam) && incidentIdParam > 0 ? incidentIdParam : undefined;

    const isExplicitNewUpload = Boolean((location.state as { newUpload?: boolean } | null)?.newUpload);

    const [autoAnalyzing, setAutoAnalyzing] = useState(false);
    const [autoError, setAutoError] = useState<string | null>(null);
    const [autoRetryNonce, setAutoRetryNonce] = useState(0);
    const [lastSession, setLastSession] = useState(() => readLastAiSession());

    const canAccessAi = canAccessAiFeature(authService.getSession()?.user);

    // Lưu phiên AI đang xem vào sessionStorage để chuyển tab/sidebar quay lại không bị mất (Ý #3)
    useEffect(() => {
        if (!canAccessAi || !requestId) return;
        saveLastAiSession({ requestId, bodyId, incidentId });
        setLastSession(readLastAiSession());
    }, [canAccessAi, requestId, bodyId, incidentId]);

    // Tự động khôi phục phiên AI gần nhất khi quay lại từ menu sidebar (trừ khi bấm "Phân tích ảnh khác" hoặc đang mở ảnh từ hồ sơ)
    useEffect(() => {
        if (!canAccessAi || requestId || imageUrl || isExplicitNewUpload) return;
        const saved = readLastAiSession();
        if (!saved) return;
        navigate(
            buildResultUrl(saved.requestId, bodyId ?? saved.bodyId, incidentId ?? saved.incidentId),
            { replace: true },
        );
    }, [canAccessAi, requestId, imageUrl, isExplicitNewUpload, bodyId, incidentId, navigate]);

    useEffect(() => {
        if (!canAccessAi || requestId || !imageUrl) return;
        let cancelled = false;

        const runAutoAnalyze = async () => {
            setAutoAnalyzing(true);
            setAutoError(null);
            try {
                const blob = await ApiClient.getBlob(toApiEndpoint(imageUrl));
                if (cancelled) return;
                const mime = blob.type || 'image/jpeg';
                const file = new File([blob], fileName, { type: mime });
                const linked = bodyId ? `Body#${bodyId}` : incidentId ? `TinBao#${incidentId}` : undefined;
                const result = await aiResultService.analyze(file, linked);
                if (cancelled) return;

                navigate(buildResultUrl(result.requestId, bodyId, incidentId), { replace: true });
            } catch (err: any) {
                if (!cancelled) {
                    setAutoError(err?.message || 'Không thể gửi ảnh tới dịch vụ AI để phân tích.');
                    setAutoAnalyzing(false);
                }
            }
        };

        void runAutoAnalyze();
        return () => { cancelled = true; };
    }, [canAccessAi, requestId, imageUrl, fileName, bodyId, incidentId, autoRetryNonce, navigate]);

    const handleCancelAutoAnalyze = () => {
        if (bodyId) {
            navigate(`/bodies/${bodyId}`);
            return;
        }
        if (incidentId) {
            navigate(`/incidents/${incidentId}`);
            return;
        }
        navigate('/identification/ai-result', { replace: true, state: { newUpload: true } });
    };

    const goUploadPage = () => {
        const nextParams = new URLSearchParams();
        if (bodyId) nextParams.set('bodyId', String(bodyId));
        if (incidentId) nextParams.set('incidentId', String(incidentId));
        const qs = nextParams.toString();
        navigate(`/identification/ai-result${qs ? `?${qs}` : ''}`, { state: { newUpload: true } });
    };

    const handleAttachedRecordChange = useCallback(
        ({ bodyId: nextBodyId, incidentId: nextIncidentId }: { bodyId?: number; incidentId?: number }) => {
            const nextParams = new URLSearchParams(searchParams);
            if (nextBodyId) nextParams.set('bodyId', String(nextBodyId));
            else nextParams.delete('bodyId');
            if (nextIncidentId) nextParams.set('incidentId', String(nextIncidentId));
            else nextParams.delete('incidentId');
            setSearchParams(nextParams, { replace: true });
            if (requestId) {
                saveLastAiSession({ requestId, bodyId: nextBodyId, incidentId: nextIncidentId });
                setLastSession(readLastAiSession());
            }
        },
        [requestId, searchParams, setSearchParams],
    );

    return (
        <main className="mx-auto max-w-300 px-4 py-4 md:px-6">
            <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
                <div className="flex flex-wrap items-center gap-2.5">
                    {bodyId && (
                        <Link to={`/bodies/${bodyId}`} className="text-xs font-semibold text-brand hover:underline">
                            ← Hồ sơ thi thể #{bodyId}
                        </Link>
                    )}
                    {incidentId && (
                        <Link to={`/incidents/${incidentId}`} className="text-xs font-semibold text-brand hover:underline">
                            ← Chi tiết tin báo #{incidentId}
                        </Link>
                    )}
                    <h2 className="m-0 text-xl font-bold text-navy">
                        Phân tích ảnh &amp; kết quả AI
                    </h2>
                    {requestId && (
                        <span className="rounded bg-slate-100 px-2 py-0.5 font-mono text-xs text-slate-600">
                            {requestId}
                        </span>
                    )}
                </div>
                {requestId && (
                    <button type="button" className={S.btnGhost} onClick={goUploadPage}>
                        Phân tích ảnh khác
                    </button>
                )}
            </div>

            {!canAccessAi ? (
                <p className="rounded border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900" role="alert">
                    Tài khoản hiện tại chưa được cấp quyền phân tích ảnh hoặc xem kết quả AI.
                </p>
            ) : requestId ? (
                <AiResultView
                    key={requestId}
                    requestId={requestId}
                    bodyId={bodyId}
                    incidentId={incidentId}
                    onUploadAnother={goUploadPage}
                    onAttachedRecordChange={handleAttachedRecordChange}
                />
            ) : autoAnalyzing ? (
                <div className="rounded-md border border-line bg-white p-8 text-center" role="status">
                    <div className="mx-auto mb-3 h-7 w-7 animate-spin rounded-full border-2 border-line border-t-navy" />
                    <p className="m-0 text-sm font-semibold text-navy">
                        Đang tải ảnh <strong>{fileName}</strong> và gửi tới dịch vụ AI…
                    </p>
                    <p className="m-0 mt-1 text-xs text-muted">
                        Hệ thống đang nhận diện vật thể, trích xuất chữ và gợi ý địa điểm.
                    </p>
                    <button type="button" className={`mt-4 ${S.btnGhost}`} onClick={handleCancelAutoAnalyze}>
                        Hủy &amp; quay lại
                    </button>
                </div>
            ) : (
                <div className="space-y-3">
                    {!imageUrl && lastSession && (
                        <div className="flex flex-wrap items-center justify-between gap-2 rounded-md border border-blue-200 bg-blue-50 px-4 py-2.5 text-xs text-navy">
                            <span>
                                Kết quả phân tích gần nhất (<strong className="font-mono">{lastSession.requestId}</strong>) vẫn đang được lưu.
                            </span>
                            <div className="flex flex-wrap items-center gap-3">
                                <Link
                                    to={buildResultUrl(lastSession.requestId, lastSession.bodyId, lastSession.incidentId)}
                                    className="font-semibold text-brand hover:underline"
                                >
                                    Mở lại kết quả vừa xem →
                                </Link>
                                <button
                                    type="button"
                                    className="cursor-pointer border-0 bg-transparent p-0 text-xs text-muted hover:underline"
                                    onClick={() => {
                                        clearLastAiSession();
                                        setLastSession(null);
                                    }}
                                >
                                    Ẩn nhắc này
                                </button>
                            </div>
                        </div>
                    )}
                    {autoError && (
                        <div className="flex flex-wrap items-center justify-between gap-3 rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700" role="alert">
                            <span>{autoError}</span>
                            <div className="flex flex-wrap items-center gap-2">
                                <button
                                    type="button"
                                    className={S.btn}
                                    onClick={() => setAutoRetryNonce((n) => n + 1)}
                                >
                                    Thử lại
                                </button>
                                <button
                                    type="button"
                                    className={S.btnGhost}
                                    onClick={handleCancelAutoAnalyze}
                                >
                                    Quay lại
                                </button>
                            </div>
                        </div>
                    )}
                    <AiUploadBox
                        defaultBodyId={bodyId}
                        defaultIncidentId={incidentId}
                        onUploaded={(ctx) => {
                            navigate(buildResultUrl(ctx.requestId, ctx.bodyId, ctx.incidentId));
                        }}
                    />
                    <AiHistoryCard
                        defaultBodyId={bodyId}
                        defaultIncidentId={incidentId}
                        buildTargetUrl={buildResultUrl}
                    />
                </div>
            )}
        </main>
    );
}
