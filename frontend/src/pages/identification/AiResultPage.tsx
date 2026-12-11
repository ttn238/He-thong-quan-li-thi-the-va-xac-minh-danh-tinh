import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import AiResultView from '../../components/ai-result/AiResultView';
import AiUploadBox from '../../components/ai-result/AiUploadBox';
import { S } from '../../components/ai-result/aiResultStyles';
import { authService } from '../../services/authService';
import { aiResultService } from '../../services/aiResultService';
import ApiClient from '../../services/api';

function toApiEndpoint(rawUrl: string): string {
    return rawUrl.startsWith('/api/v1') ? rawUrl.slice('/api/v1'.length) : rawUrl;
}

export default function AiResultPage() {
    const { requestId } = useParams();
    const [searchParams] = useSearchParams();
    const navigate = useNavigate();

    const imageUrl = searchParams.get('imageUrl');
    const fileName = searchParams.get('fileName') || 'scene-image.jpg';
    const bodyIdParam = Number(searchParams.get('bodyId'));
    const incidentIdParam = Number(searchParams.get('incidentId'));
    const bodyId = Number.isInteger(bodyIdParam) && bodyIdParam > 0 ? bodyIdParam : undefined;
    const incidentId = Number.isInteger(incidentIdParam) && incidentIdParam > 0 ? incidentIdParam : undefined;

    const [autoAnalyzing, setAutoAnalyzing] = useState(false);
    const [autoError, setAutoError] = useState<string | null>(null);

    const roleId = authService.getSession()?.user.maVaiTro;
    const canAccessAi = roleId === 1 || roleId === 2 || roleId === 3;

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

                const nextParams = new URLSearchParams();
                if (bodyId) nextParams.set('bodyId', String(bodyId));
                if (incidentId) nextParams.set('incidentId', String(incidentId));
                const qs = nextParams.toString();
                navigate(`/identification/ai-result/${result.requestId}${qs ? `?${qs}` : ''}`, { replace: true });
            } catch (err: any) {
                if (!cancelled) {
                    setAutoError(err?.message || 'Không thể gửi ảnh tới AI Service để phân tích.');
                    setAutoAnalyzing(false);
                }
            }
        };

        void runAutoAnalyze();
        return () => { cancelled = true; };
    }, [canAccessAi, requestId, imageUrl, fileName, bodyId, incidentId, navigate]);

    return (
        <main className="mx-auto max-w-300 px-4 py-4 md:px-6">
            <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
                <div className="flex flex-wrap items-center gap-2">
                    {bodyId && (
                        <Link to={`/bodies/${bodyId}`} className="text-xs font-semibold text-blue-600 hover:underline">
                            ← Hồ sơ thi thể #{bodyId}
                        </Link>
                    )}
                    {incidentId && (
                        <Link to={`/incidents/${incidentId}`} className="text-xs font-semibold text-blue-600 hover:underline">
                            ← Chi tiết tin báo #{incidentId}
                        </Link>
                    )}
                    <h2 className="m-0 text-xl font-bold text-navy">
                        Phân tích ảnh &amp; kết quả AI{requestId ? ` · #${requestId}` : ''}
                    </h2>
                </div>
                {requestId && (
                    <button className={S.btnGhost} onClick={() => navigate('/identification/ai-result')}>
                        Phân tích ảnh khác
                    </button>
                )}
            </div>

            {!canAccessAi ? (
                <p className="rounded border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900" role="alert">
                    Tài khoản hiện tại chưa được cấp quyền phân tích ảnh hoặc xem kết quả AI.
                </p>
            ) : requestId ? (
                <AiResultView key={requestId} requestId={requestId} bodyId={bodyId} incidentId={incidentId} />
            ) : autoAnalyzing ? (
                <div className="rounded-xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-600">
                    Đang tải ảnh <strong>{fileName}</strong> và gửi tới AI Service (YOLOv8 + OCR + Địa điểm)...
                </div>
            ) : (
                <div className="space-y-3">
                    {autoError && (
                        <div className="rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
                            {autoError}
                        </div>
                    )}
                    <AiUploadBox
                        onUploaded={(id) => {
                            const nextParams = new URLSearchParams();
                            if (bodyId) nextParams.set('bodyId', String(bodyId));
                            if (incidentId) nextParams.set('incidentId', String(incidentId));
                            const qs = nextParams.toString();
                            navigate(`/identification/ai-result/${id}${qs ? `?${qs}` : ''}`);
                        }}
                    />
                </div>
            )}
        </main>
    );
}
