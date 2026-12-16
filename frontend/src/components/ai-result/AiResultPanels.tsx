import { useEffect, useRef, useState, type KeyboardEvent, type MouseEvent } from 'react';
import type {
    AiResult,
    AiResultImage,
    DetectedObject,
    MissingField,
    OcrItem,
    SuggestedLocation,
} from '../../types/AiResult';
import { S } from './aiResultStyles';
import {
    LOW_CONFIDENCE,
    bboxText,
    computeLensMetrics,
    copyTextSafe,
    dt,
    formatLinkedRecordLabel,
    formatObjectAttributeKey,
    pct,
    text,
    type LensMetrics,
} from './aiResultUtils';
import { useNonPassiveWheel } from './useAiResult';
import type { BoxItem } from './ImageLightboxModal';
import './aiResult.css';

const KIND_LABEL = { street_sign: 'Biển tên đường', license_plate: 'Biển số xe', other: 'Văn bản khác' } as const;

function useCopyFeedback() {
    const [copiedKey, setCopiedKey] = useState<string | null>(null);
    const [copyErrorKey, setCopyErrorKey] = useState<string | null>(null);
    const timerRef = useRef<number | null>(null);

    useEffect(() => () => {
        if (timerRef.current !== null) window.clearTimeout(timerRef.current);
    }, []);

    const copyWithFeedback = async (key: string, value: string) => {
        const ok = await copyTextSafe(value);
        if (timerRef.current !== null) window.clearTimeout(timerRef.current);

        if (ok) {
            setCopyErrorKey(null);
            setCopiedKey(key);
        } else {
            setCopiedKey(null);
            setCopyErrorKey(key);
        }

        timerRef.current = window.setTimeout(() => {
            setCopiedKey((current) => (current === key ? null : current));
            setCopyErrorKey((current) => (current === key ? null : current));
        }, 2500);
    };

    const labelFor = (key: string, defaultLabel: string) => {
        if (copiedKey === key) return 'Đã sao chép ✓';
        if (copyErrorKey === key) return 'Lỗi sao chép — hãy bôi đen copy';
        return defaultLabel;
    };

    return { labelFor, copyWithFeedback };
}

export function SummaryStrip({ data }: { data: AiResult }) {
    const topLoc = [...data.locations].sort((a, b) => a.rank - b.rank)[0];
    return (
        <section className={`${S.card} flex flex-wrap items-center justify-between gap-3`} aria-label="Tóm tắt kết quả AI">
            <div className="flex flex-wrap items-center gap-2 text-sm">
                <span className="font-semibold text-navy">Tóm tắt nhanh:</span>
                <span className={S.tag}>{data.ocr.length} dòng chữ OCR</span>
                <span className={S.tag}>{data.objects.length} đối tượng</span>
                <span className={S.tag}>{data.locations.length} địa điểm gợi ý</span>
                {topLoc && (
                    <span className="text-xs text-slate-700">
                        · Gợi ý gần nhất: <strong>{topLoc.name}</strong> ({pct(topLoc.confidence)})
                    </span>
                )}
            </div>
            <div className="text-xs text-muted">
                Hồ sơ: <strong className="text-navy">{formatLinkedRecordLabel(data.linkedRecordId)}</strong>
            </div>
        </section>
    );
}

export function MetaPanel({ data }: { data: AiResult }) {
    return (
        <details className={S.card}>
            <summary className="cursor-pointer select-none text-sm font-semibold text-navy">
                Thông tin kỹ thuật &amp; nhật ký yêu cầu AI (nhấn để mở)
            </summary>
            <dl className={`${S.kv} mt-3 border-t border-line pt-3`}>
                <dt>Mã yêu cầu AI</dt><dd className="font-mono text-xs">{text(data.requestId)}</dd>
                <dt>Hồ sơ liên kết</dt><dd>{formatLinkedRecordLabel(data.linkedRecordId)}</dd>
                <dt>Thời điểm gửi</dt><dd>{dt(data.submittedAt)}</dd>
                <dt>Hoàn tất suy luận</dt>
                <dd>{dt(data.completedAt)}{data.durationMs ? ` (${(data.durationMs / 1000).toFixed(2)} giây)` : ''}</dd>
                <dt>Động cơ xử lý</dt><dd>{text(data.engine)}</dd>
                <dt>Mã băm ảnh (MD5)</dt><dd className="font-mono text-xs break-all">{text(data.imageHash)}</dd>
            </dl>
        </details>
    );
}

export function ImagePanel({
    image,
    src,
    imageError,
    boxes,
    activeBoxKey,
    pinnedBoxKey,
    onHoverBox,
    onTogglePinBox,
    onOpenLightbox,
}: {
    image?: AiResultImage;
    src: string | null;
    imageError: boolean;
    boxes: BoxItem[];
    activeBoxKey?: string | null;
    pinnedBoxKey?: string | null;
    onHoverBox?: (key: string | null) => void;
    onTogglePinBox?: (key: string) => void;
    onOpenLightbox?: () => void;
}) {
    const [showBoxes, setShowBoxes] = useState(true);
    const [hoverZoom, setHoverZoom] = useState(false);
    const [lensZoom, setLensZoom] = useState(3.5);
    const [lensPos, setLensPos] = useState<{ x: number; y: number; rect: DOMRect } | null>(null);
    const imageContainerRef = useRef<HTMLDivElement>(null);
    const w = image?.width;
    const h = image?.height;
    const canDraw = !!w && !!h && boxes.length > 0;

    useNonPassiveWheel(imageContainerRef, hoverZoom && !!src, (e) => {
        e.preventDefault();
        e.stopPropagation();
        const delta = e.deltaY < 0 ? 0.5 : -0.5;
        setLensZoom((prev) => Math.min(6, Math.max(2, Number((prev + delta).toFixed(1)))));
    });

    const handleMouseMove = (e: MouseEvent<HTMLDivElement>) => {
        if (!hoverZoom || !src) return;
        const rect = e.currentTarget.getBoundingClientRect();
        if (!rect.width || !rect.height) return;
        setLensPos({ x: e.clientX, y: e.clientY, rect });
    };

    const lensMetrics: LensMetrics | null = hoverZoom && src && lensPos
        ? computeLensMetrics(lensPos.x, lensPos.y, lensPos.rect, lensZoom)
        : null;

    return (
        <section className={S.card}>
            <header className={S.head}>
                <h4 className={S.title}>Hình ảnh đối chiếu</h4>
                <div className="flex flex-wrap items-center gap-3">
                    {src && (
                        <button
                            type="button"
                            className={S.link}
                            aria-pressed={hoverZoom}
                            onClick={() => {
                                setHoverZoom((prev) => !prev);
                                setLensPos(null);
                            }}
                        >
                            {hoverZoom ? `Tắt kính lúp (${lensZoom}x)` : 'Kính lúp hover'}
                        </button>
                    )}
                    {src && onOpenLightbox && (
                        <button type="button" className={S.link} onClick={onOpenLightbox}>
                            Phóng to xem ảnh
                        </button>
                    )}
                    {canDraw && (
                        <button type="button" className={S.link} onClick={() => setShowBoxes((value) => !value)}>
                            {showBoxes ? 'Ẩn khung' : 'Hiện khung'}
                        </button>
                    )}
                </div>
            </header>

            <div
                ref={imageContainerRef}
                className={`ai-image${hoverZoom && src ? ' ai-image--zoomable' : ''}`}
                style={{ aspectRatio: w && h ? `${w} / ${h}` : '16 / 9' }}
                onMouseMove={handleMouseMove}
                onMouseLeave={() => setLensPos(null)}
            >
                {src ? (
                    <img
                        src={src}
                        alt={text(image?.fileName, 'Ảnh phân tích')}
                    />
                ) : (
                    <div className="ai-image__empty">
                        {imageError ? 'Không tải được ảnh xem trước từ máy chủ.' : 'Đang tải ảnh xem trước…'}
                    </div>
                )}
                {showBoxes && canDraw && boxes.map((item) => {
                    const isActive = activeBoxKey === item.key;
                    return (
                        <button
                            key={item.key}
                            type="button"
                            aria-pressed={pinnedBoxKey === item.key}
                            aria-label={`Chọn vùng nhận diện: ${item.label}`}
                            onMouseEnter={() => onHoverBox?.(item.key)}
                            onMouseLeave={() => onHoverBox?.(null)}
                            onClick={() => onTogglePinBox?.(item.key)}
                            className={`ai-box ai-box--${item.cls}${isActive ? ' ai-box--active' : ''}`}
                            style={{
                                left: `${(item.b[0] / w!) * 100}%`,
                                top: `${(item.b[1] / h!) * 100}%`,
                                width: `${(item.b[2] / w!) * 100}%`,
                                height: `${(item.b[3] / h!) * 100}%`,
                            }}
                        >
                            <span>{item.label}</span>
                        </button>
                    );
                })}
                {lensMetrics && src && (
                    <div
                        aria-hidden="true"
                        className="ai-zoom-lens"
                        style={{
                            left: `${lensMetrics.x}px`,
                            top: `${lensMetrics.y}px`,
                            backgroundImage: `url("${src}")`,
                            backgroundPosition: `${lensMetrics.bgPosX}px ${lensMetrics.bgPosY}px`,
                            backgroundSize: `${lensMetrics.bgWidth}px ${lensMetrics.bgHeight}px`,
                        }}
                    >
                        <span className="ai-zoom-lens__badge">{lensZoom}x</span>
                    </div>
                )}
            </div>

            <div className="mt-2 flex flex-wrap items-center justify-between gap-2 text-xs text-muted">
                <span>
                    {text(image?.fileName)} · {image?.sizeBytes ? `${Math.round(image.sizeBytes / 1024)} KB` : 'Chưa rõ dung lượng'} · {text(image?.format)}
                </span>
                <span>
                    {hoverZoom
                        ? 'Đang bật kính lúp: rê chuột để soi · lăn con lăn chuột để chỉnh 2x–6x.'
                        : canDraw
                            ? 'Vàng: OCR · Cam: Đối tượng · Bật kính lúp hoặc Phóng to để soi chi tiết'
                            : 'Bật Kính lúp hover hoặc Phóng to xem ảnh để soi chi tiết'}
                </span>
            </div>
        </section>
    );
}

function handlePinKeyDown(e: KeyboardEvent<HTMLElement>, key: string, onTogglePinBox?: (key: string) => void) {
    if (e.key === 'Enter' || e.key === ' ') {
        e.preventDefault();
        onTogglePinBox?.(key);
    }
}

export function OcrPanel({
    items,
    activeBoxKey,
    pinnedBoxKey,
    onHoverBox,
    onTogglePinBox,
}: {
    items: OcrItem[];
    activeBoxKey?: string | null;
    pinnedBoxKey?: string | null;
    onHoverBox?: (key: string | null) => void;
    onTogglePinBox?: (key: string) => void;
}) {
    const { labelFor, copyWithFeedback } = useCopyFeedback();

    return (
        <section className={S.card}>
            <header className={S.head}>
                <div className="flex items-center gap-2">
                    <h4 className={S.title}>Văn bản trích xuất (OCR)</h4>
                    <span className={S.tag}>{items.length}</span>
                </div>
                {items.length > 0 && (
                    <button
                        type="button"
                        className={S.link}
                        onClick={() => void copyWithFeedback('all-ocr', items.map((item) => item.text).join('\n'))}
                    >
                        {labelFor('all-ocr', 'Sao chép toàn bộ')}
                    </button>
                )}
            </header>

            {items.length === 0 ? (
                <p className={S.muted}>Không nhận dạng được văn bản nào trong ảnh.</p>
            ) : (
                <ul className="m-0 flex list-none flex-col gap-2 p-0">
                    {items.map((item, i) => {
                        const key = `ocr-${i}`;
                        const isActive = activeBoxKey === key;
                        const isPinned = pinnedBoxKey === key;
                        return (
                            <li
                                key={key}
                                tabIndex={item.bbox ? 0 : undefined}
                                onMouseEnter={() => onHoverBox?.(key)}
                                onMouseLeave={() => onHoverBox?.(null)}
                                onFocus={() => onHoverBox?.(key)}
                                onBlur={() => onHoverBox?.(null)}
                                onClick={(e) => {
                                    if ((e.target as HTMLElement).closest('button')) return;
                                    if (item.bbox) onTogglePinBox?.(key);
                                }}
                                onKeyDown={(e) => {
                                    if ((e.target as HTMLElement).closest('button')) return;
                                    if (item.bbox) handlePinKeyDown(e, key, onTogglePinBox);
                                }}
                                className={`${item.confidence < LOW_CONFIDENCE ? S.itemLow : S.item}${isActive ? ` ${S.itemActive}` : ''}${item.bbox ? ' cursor-pointer' : ''}`}
                            >
                                <div className="flex flex-wrap items-start justify-between gap-2">
                                    <div className="flex flex-wrap items-center gap-1.5">
                                        <strong className="text-slate-900">{text(item.text)}</strong>
                                        <span className={S.tag}>{KIND_LABEL[item.kind ?? 'other']}</span>
                                        {item.confidence < LOW_CONFIDENCE && <span className={S.tagWarn}>Cần kiểm tra lại</span>}
                                        {isPinned && <span className={S.tag}>Đang ghim trên ảnh</span>}
                                    </div>
                                    <button
                                        type="button"
                                        className={S.link}
                                        aria-label={`Sao chép văn bản "${item.text}"`}
                                        onClick={() => void copyWithFeedback(key, item.text)}
                                    >
                                        {labelFor(key, 'Sao chép')}
                                    </button>
                                </div>
                                <div className="mt-1 flex flex-wrap items-center gap-x-3 gap-y-1 text-xs text-muted">
                                    <span>Độ tin cậy: <strong className="text-slate-700">{pct(item.confidence)}</strong></span>
                                    {item.note && <span>{item.note}</span>}
                                    {item.bbox && (
                                        <span title={`Tọa độ khung ảnh: ${bboxText(item.bbox)}`} className="text-[11px] text-slate-400">
                                            Chọn để ghim khung trên ảnh
                                        </span>
                                    )}
                                </div>
                            </li>
                        );
                    })}
                </ul>
            )}
        </section>
    );
}

export function ObjectsPanel({
    items,
    activeBoxKey,
    pinnedBoxKey,
    onHoverBox,
    onTogglePinBox,
}: {
    items: DetectedObject[];
    activeBoxKey?: string | null;
    pinnedBoxKey?: string | null;
    onHoverBox?: (key: string | null) => void;
    onTogglePinBox?: (key: string) => void;
}) {
    return (
        <section className={S.card}>
            <header className={S.head}>
                <div className="flex items-center gap-2">
                    <h4 className={S.title}>Đối tượng &amp; phương tiện phát hiện</h4>
                    <span className={S.tag}>{items.length}</span>
                </div>
            </header>

            {items.length === 0 ? (
                <p className={S.muted}>Không phát hiện đối tượng thuộc các lớp hỗ trợ.</p>
            ) : (
                <div className="grid grid-cols-1 gap-2 sm:grid-cols-2">
                    {items.map((item, i) => {
                        const key = `obj-${i}`;
                        const isActive = activeBoxKey === key;
                        const isPinned = pinnedBoxKey === key;
                        const attrEntries = Object.entries(item.attributes ?? {});
                        return (
                            <article
                                key={key}
                                tabIndex={0}
                                onMouseEnter={() => onHoverBox?.(key)}
                                onMouseLeave={() => onHoverBox?.(null)}
                                onFocus={() => onHoverBox?.(key)}
                                onBlur={() => onHoverBox?.(null)}
                                onClick={() => onTogglePinBox?.(key)}
                                onKeyDown={(e) => handlePinKeyDown(e, key, onTogglePinBox)}
                                className={`cursor-pointer ${item.confidence < LOW_CONFIDENCE ? S.itemLow : S.item}${isActive ? ` ${S.itemActive}` : ''}`}
                            >
                                <div className="flex flex-wrap items-center justify-between gap-1.5">
                                    <strong className="text-slate-900">{text(item.label)}</strong>
                                    <div className="flex items-center gap-1">
                                        {isPinned && <span className={S.tag}>Đang ghim</span>}
                                        <span className={S.tag}>{pct(item.confidence)}</span>
                                    </div>
                                </div>
                                <p className="my-1 text-xs text-muted">
                                    Phân loại: {item.category === 'person' ? 'Người' : 'Phương tiện / Vật thể'}
                                </p>
                                {attrEntries.length > 0 && (
                                    <ul className="m-0 list-disc pl-4 text-xs text-slate-700">
                                        {attrEntries.map(([k, v]) => (
                                            <li key={k}>{formatObjectAttributeKey(k)}: {v}</li>
                                        ))}
                                    </ul>
                                )}
                                <span title={`Tọa độ khung ảnh: ${bboxText(item.box)}`} className="mt-1 inline-block text-[11px] text-slate-400">
                                    Chọn hoặc rê chuột để xem khung trên ảnh
                                </span>
                            </article>
                        );
                    })}
                </div>
            )}
        </section>
    );
}

export function LocationsPanel({ items }: { items: SuggestedLocation[] }) {
    const sorted = [...items].sort((a, b) => a.rank - b.rank);
    const { labelFor, copyWithFeedback } = useCopyFeedback();

    return (
        <section className={S.card}>
            <header className={S.head}>
                <h4 className={S.title}>Địa điểm suy luận</h4>
                <span className={S.tagWarn}>Gợi ý AI, chưa xác minh</span>
            </header>
            {sorted.length === 0 ? (
                <p className={S.muted}>AI chưa gợi ý địa điểm. Cán bộ cần xác minh vị trí thực địa.</p>
            ) : (
                <ul className="m-0 flex list-none flex-col gap-2 p-0">
                    {sorted.map((item, i) => {
                        const coordText = item.lat !== undefined && item.lng !== undefined ? `${item.lat}, ${item.lng}` : null;
                        const copyKey = `loc-coord-${item.rank}-${i}`;
                        return (
                            <li key={`${item.rank}-${i}`} className={S.item}>
                                <div className="flex flex-wrap items-center justify-between gap-2">
                                    <div className="flex flex-wrap items-center gap-1.5">
                                        <span className={S.tag}>Ưu tiên {item.rank}</span>
                                        <strong className="text-slate-900">{text(item.name)}</strong>
                                        <span className={S.tag}>{pct(item.confidence)}</span>
                                    </div>
                                    {coordText && (
                                        <button
                                            type="button"
                                            className={S.link}
                                            onClick={() => void copyWithFeedback(copyKey, coordText)}
                                        >
                                            {labelFor(copyKey, 'Sao chép tọa độ')}
                                        </button>
                                    )}
                                </div>
                                <div className="mt-1 text-xs text-muted">
                                    {text(item.adminArea, 'Chưa rõ địa bàn')}
                                    {coordText ? ` · Tọa độ: ${coordText}` : ''}
                                </div>
                                {item.basis && <div className="mt-0.5 text-xs text-muted">Cơ sở gợi ý: {item.basis}</div>}
                            </li>
                        );
                    })}
                </ul>
            )}
        </section>
    );
}

const FIELD_STATUS: Record<MissingField['status'], string> = {
    done: 'Hoàn tất', missing: 'Thiếu dữ liệu', out_of_scope: 'Ngoài phạm vi', unsupported: 'Chưa hỗ trợ',
};

export function PartialTable({ fields }: { fields: MissingField[] }) {
    return (
        <section className={S.cardWarn}>
            <header className={S.head}><h4 className={S.title}>Thông tin cần kiểm tra thêm</h4></header>
            <div className="overflow-x-auto">
                <table className="w-full border-collapse text-left text-[13px]">
                    <thead>
                        <tr className="border-b border-line text-navy">
                            <th className="px-2 py-1.5 font-semibold">Hạng mục</th>
                            <th className="px-2 py-1.5 font-semibold">Trạng thái</th>
                            <th className="px-2 py-1.5 font-semibold">Giá trị</th>
                            <th className="px-2 py-1.5 font-semibold">Khuyến nghị</th>
                        </tr>
                    </thead>
                    <tbody>
                        {fields.map((field, i) => (
                            <tr key={i} className="border-b border-line/70 last:border-b-0">
                                <td className="px-2 py-1.5">{text(field.field)}</td>
                                <td className="px-2 py-1.5">{FIELD_STATUS[field.status]}</td>
                                <td className="px-2 py-1.5">{text(field.value, '—')}</td>
                                <td className="px-2 py-1.5">{text(field.recommendation, '—')}</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            </div>
        </section>
    );
}
