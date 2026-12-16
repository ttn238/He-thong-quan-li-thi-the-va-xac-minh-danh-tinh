import { useEffect, useMemo, useState } from 'react';
import { aiResultService } from '../../services/aiResultService';
import { authService } from '../../services/authService';
import { useAiResult } from './useAiResult';
import { S } from './aiResultStyles';
import { canVerifyAiFeature, layViewState, parseLinkedRecord } from './aiResultUtils';
import { EmptyState, ErrorState, LoadingState, ProcessingState, RetryingState } from './AiResultStates';
import {
    ImagePanel,
    LocationsPanel,
    MetaPanel,
    ObjectsPanel,
    OcrPanel,
    PartialTable,
    SummaryStrip,
} from './AiResultPanels';
import ImageLightboxModal, { buildDetectionBoxes } from './ImageLightboxModal';
import AiReviewForm, { type ReviewItem } from './AiReviewForm';
import AiApplyToProfileCard from './AiApplyToProfileCard';

export default function AiResultView({
    requestId,
    bodyId,
    incidentId,
    onUploadAnother,
    onAttachedRecordChange,
}: {
    requestId: string;
    bodyId?: number;
    incidentId?: number;
    onUploadAnother?: () => void;
    onAttachedRecordChange?: (attached: { bodyId?: number; incidentId?: number }) => void;
}) {
    const { data, loading, retrying, error, pollTimedOut, reload, patchReview } = useAiResult(requestId);
    const view = layViewState(data, loading, retrying, error);
    const canReview = canVerifyAiFeature(authService.getSession()?.user);

    const [hoveredBoxKey, setHoveredBoxKey] = useState<string | null>(null);
    const [pinnedBoxKey, setPinnedBoxKey] = useState<string | null>(null);
    const activeBoxKey = pinnedBoxKey ?? hoveredBoxKey;

    const [imageSrc, setImageSrc] = useState<string | null>(null);
    const [imageError, setImageError] = useState(false);
    const [lightboxOpen, setLightboxOpen] = useState(false);

    useEffect(() => {
        let active = true;
        let objectUrl: string | undefined;
        setImageSrc(null);
        setImageError(false);
        void aiResultService.getImage(requestId).then((blob) => {
            objectUrl = URL.createObjectURL(blob);
            if (active) setImageSrc(objectUrl);
            else URL.revokeObjectURL(objectUrl);
        }).catch(() => { if (active) setImageError(true); });
        return () => { active = false; if (objectUrl) URL.revokeObjectURL(objectUrl); };
    }, [requestId]);

    const parsedFromData = parseLinkedRecord(data?.linkedRecordId);
    const [attachedBodyId, setAttachedBodyId] = useState<number | undefined>(bodyId ?? parsedFromData.bodyId);
    const [attachedIncidentId, setAttachedIncidentId] = useState<number | undefined>(incidentId ?? parsedFromData.incidentId);

    useEffect(() => {
        setAttachedBodyId((prev) => prev ?? bodyId ?? parsedFromData.bodyId);
        setAttachedIncidentId((prev) => prev ?? incidentId ?? parsedFromData.incidentId);
    }, [bodyId, incidentId, parsedFromData.bodyId, parsedFromData.incidentId]);

    const effectiveLinkedRaw = attachedBodyId
        ? `Body#${attachedBodyId}`
        : attachedIncidentId
            ? `TinBao#${attachedIncidentId}`
            : data?.linkedRecordId;

    const hasAttachedProfile = Boolean((attachedBodyId && attachedBodyId > 0) || (attachedIncidentId && attachedIncidentId > 0));

    const boxes = useMemo(
        () => (data ? buildDetectionBoxes(data.ocr, data.objects) : []),
        [data],
    );

    const handleTogglePinBox = (key: string) => {
        setPinnedBoxKey((prev) => (prev === key ? null : key));
    };

    // Phương án A: gom danh mục đối chiếu theo tối đa 3 nhóm chức năng
    const reviewItems = useMemo<ReviewItem[]>(() => {
        if (!data) return [];
        const groups: ReviewItem[] = [];
        if (data.ocr.length > 0) {
            groups.push({
                id: 'group-ocr',
                label: `Thông tin chữ / giấy tờ (OCR) khớp thực tế (${data.ocr.length} dòng)`,
            });
        }
        if (data.objects.length > 0) {
            groups.push({
                id: 'group-objects',
                label: `Đối tượng / phương tiện nhận diện đúng (${data.objects.length} mục)`,
            });
        }
        if (data.locations.length > 0) {
            groups.push({
                id: 'group-locations',
                label: `Địa điểm gợi ý phù hợp thực tế (${data.locations.length} gợi ý)`,
            });
        }
        return groups;
    }, [data]);

    const handleAttachRecord = ({ bodyId: nextBodyId, incidentId: nextIncidentId }: { bodyId?: number; incidentId?: number }) => {
        setAttachedBodyId(nextBodyId);
        setAttachedIncidentId(nextIncidentId);
        onAttachedRecordChange?.({ bodyId: nextBodyId, incidentId: nextIncidentId });
    };

    return (
        <div className="flex flex-col gap-3.5">
            <div role="note" className="rounded-md bg-navy px-4 py-3 text-sm leading-relaxed text-white">
                <strong>Lưu ý nghiệp vụ:</strong> Kết quả AI chỉ mang tính gợi ý, không thay thế kết luận giám định. Cán bộ thực hiện lần lượt các bước bên dưới trước khi cập nhật hồ sơ chính thức.
            </div>

            {view === 'loading' && <LoadingState />}
            {view === 'processing' && (
                <ProcessingState
                    progress={data?.progress}
                    engine={data?.engine}
                    timedOut={pollTimedOut}
                    onRetry={() => void reload()}
                    onUploadAnother={onUploadAnother}
                />
            )}
            {view === 'retrying' && <RetryingState attempt={data?.attempt} />}
            {view === 'error' && (
                <ErrorState
                    error={data?.error}
                    message={error}
                    onRetry={() => void reload()}
                    onUploadAnother={onUploadAnother}
                />
            )}

            {data && view === 'empty' && (
                <>
                    <EmptyState onRetry={() => void reload()} onUploadAnother={onUploadAnother} />
                    <div className="grid grid-cols-1 items-start gap-3.5 lg:grid-cols-2">
                        <ImagePanel
                            image={data.image}
                            src={imageSrc}
                            imageError={imageError}
                            boxes={boxes}
                            onOpenLightbox={() => setLightboxOpen(true)}
                        />
                        <MetaPanel data={{ ...data, linkedRecordId: effectiveLinkedRaw }} />
                    </div>
                </>
            )}

            {data && (view === 'success' || view === 'partial') && (
                <>
                    <SummaryStrip data={{ ...data, linkedRecordId: effectiveLinkedRaw }} />
                    {view === 'partial' && <PartialTable fields={data.missingFields} />}

                    <section aria-labelledby="ai-step-1-title" className="space-y-2.5">
                        <div className="flex flex-wrap items-center justify-between gap-2 pt-1">
                            <div className="flex flex-wrap items-center gap-2">
                                <span className={S.stepBadge}>Bước 1</span>
                                <h3 id="ai-step-1-title" className={S.title}>Kiểm tra hình ảnh &amp; kết quả nhận diện AI</h3>
                            </div>
                            {pinnedBoxKey && (
                                <button type="button" className={S.link} onClick={() => setPinnedBoxKey(null)}>
                                    Bỏ ghim khung đang chọn
                                </button>
                            )}
                        </div>
                        <div className="grid grid-cols-1 items-start gap-3.5 lg:grid-cols-[minmax(0,1fr)_minmax(0,1.2fr)]">
                            <div className="lg:sticky lg:top-[78px]">
                                <ImagePanel
                                    image={data.image}
                                    src={imageSrc}
                                    imageError={imageError}
                                    boxes={boxes}
                                    activeBoxKey={activeBoxKey}
                                    pinnedBoxKey={pinnedBoxKey}
                                    onHoverBox={setHoveredBoxKey}
                                    onTogglePinBox={handleTogglePinBox}
                                    onOpenLightbox={() => setLightboxOpen(true)}
                                />
                            </div>
                            <div className="flex flex-col gap-3.5">
                                <OcrPanel
                                    items={data.ocr}
                                    activeBoxKey={activeBoxKey}
                                    pinnedBoxKey={pinnedBoxKey}
                                    onHoverBox={setHoveredBoxKey}
                                    onTogglePinBox={handleTogglePinBox}
                                />
                                <ObjectsPanel
                                    items={data.objects}
                                    activeBoxKey={activeBoxKey}
                                    pinnedBoxKey={pinnedBoxKey}
                                    onHoverBox={setHoveredBoxKey}
                                    onTogglePinBox={handleTogglePinBox}
                                />
                                <LocationsPanel items={data.locations} />
                            </div>
                        </div>
                    </section>

                    <AiApplyToProfileCard
                        data={data}
                        bodyId={attachedBodyId}
                        incidentId={attachedIncidentId}
                        hasImagePreview={!!imageSrc}
                        onOpenLightbox={() => setLightboxOpen(true)}
                        onAttachRecord={handleAttachRecord}
                    />

                    {canReview ? (
                        <AiReviewForm
                            items={reviewItems}
                            initial={data.review}
                            disabled={!hasAttachedProfile}
                            disabledReason="Ảnh đang ở chế độ phân tích thử (chưa gắn hồ sơ). Hãy chọn một Hồ sơ thi thể hoặc Tin báo ở Bước 2 để mở khóa phần thẩm định."
                            onSave={(input) => aiResultService.saveReview(data.requestId, input)}
                            onSaved={patchReview}
                        />
                    ) : (
                        <section className={S.card} aria-labelledby="ai-step-3-readonly">
                            <header className={S.head}>
                                <div className="flex flex-wrap items-center gap-2">
                                    <span className={S.stepBadge}>Bước 3</span>
                                    <h3 id="ai-step-3-readonly" className={S.title}>Thẩm định của cán bộ</h3>
                                </div>
                            </header>
                            <p className={S.muted}>
                                Tài khoản hiện tại chỉ có quyền xem kết quả AI. Chỉ cán bộ công an / xác minh mới có thể lập biên bản thẩm định.
                            </p>
                        </section>
                    )}

                    <MetaPanel data={{ ...data, linkedRecordId: effectiveLinkedRaw }} />
                </>
            )}

            <ImageLightboxModal
                open={lightboxOpen}
                src={imageSrc}
                image={data?.image}
                boxes={boxes}
                activeBoxKey={activeBoxKey}
                onSelectBox={(key) => setPinnedBoxKey(key)}
                onClose={() => setLightboxOpen(false)}
            />
        </div>
    );
}
