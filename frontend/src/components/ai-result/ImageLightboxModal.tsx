import { useEffect, useRef, useState, type MouseEvent } from 'react';
import type { AiResultImage, DetectedObject, OcrItem } from '../../types/AiResult';
import { S } from './aiResultStyles';
import { computeLensMetrics, text, type LensMetrics } from './aiResultUtils';
import { useNonPassiveWheel } from './useAiResult';
import './aiResult.css';

interface BoxItem {
    key: string;
    b: [number, number, number, number];
    label: string;
    cls: 'ocr' | 'obj';
}

export default function ImageLightboxModal({
    open,
    src,
    image,
    boxes,
    activeBoxKey,
    onSelectBox,
    onClose,
}: {
    open: boolean;
    src: string | null;
    image?: AiResultImage;
    boxes: BoxItem[];
    activeBoxKey: string | null;
    onSelectBox: (key: string | null) => void;
    onClose: () => void;
}) {
    const [showBoxes, setShowBoxes] = useState(true);
    const [scale, setScale] = useState(1.5);
    const [wheelMode, setWheelMode] = useState<'zoom' | 'scroll'>('zoom');
    const [hoverLens, setHoverLens] = useState(false);
    const [lensZoom, setLensZoom] = useState(3.5);
    const [lensPos, setLensPos] = useState<{ x: number; y: number; rect: DOMRect } | null>(null);
    const scrollAreaRef = useRef<HTMLDivElement>(null);

    useEffect(() => {
        if (!open) return;
        setScale(1.5);
        setLensPos(null);
        const handleKey = (e: KeyboardEvent) => {
            if (e.key === 'Escape') onClose();
        };
        window.addEventListener('keydown', handleKey);
        return () => window.removeEventListener('keydown', handleKey);
    }, [open, onClose]);

    useNonPassiveWheel(scrollAreaRef, open && !!src && (hoverLens || wheelMode === 'zoom'), (e) => {
        e.preventDefault();
        e.stopPropagation();
        if (hoverLens) {
            const delta = e.deltaY < 0 ? 0.5 : -0.5;
            setLensZoom((prev) => Math.min(6, Math.max(2, Number((prev + delta).toFixed(1)))));
            return;
        }
        const delta = e.deltaY < 0 ? 0.25 : -0.25;
        setScale((prev) => Math.min(4, Math.max(1, Number((prev + delta).toFixed(2)))));
    });

    if (!open) return null;

    const w = image?.width;
    const h = image?.height;
    const canDraw = !!w && !!h && boxes.length > 0;

    const handleMove = (e: MouseEvent<HTMLDivElement>) => {
        if (!hoverLens || !src) return;
        const rect = e.currentTarget.getBoundingClientRect();
        if (!rect.width || !rect.height) return;
        setLensPos({ x: e.clientX, y: e.clientY, rect });
    };

    const lensMetrics: LensMetrics | null = hoverLens && src && lensPos
        ? computeLensMetrics(lensPos.x, lensPos.y, lensPos.rect, lensZoom)
        : null;

    return (
        <div
            role="dialog"
            aria-modal="true"
            aria-label="Phóng to xem ảnh đối chiếu"
            className="fixed inset-0 z-50 flex items-center justify-center bg-slate-950/75 p-4"
            onClick={(e) => {
                if (e.target === e.currentTarget) onClose();
            }}
        >
            <div className="flex max-h-[92vh] w-full max-w-6xl flex-col overflow-hidden rounded-lg border border-line bg-white shadow-xl">
                <header className="flex flex-wrap items-center justify-between gap-2 border-b border-line bg-soft px-4 py-3">
                    <div className="min-w-0">
                        <h3 className="m-0 truncate text-sm font-bold text-navy">
                            Xem phóng to ảnh đối chiếu · {text(image?.fileName, 'Ảnh phân tích')}
                        </h3>
                        <p className="m-0 text-xs text-muted">
                            {w && h ? `${w}×${h}px · ` : ''}Mức phóng {Math.round(scale * 100)}% · Esc để đóng
                        </p>
                    </div>
                    <div className="flex flex-wrap items-center gap-2">
                        <div className="inline-flex items-center rounded border border-line bg-white p-0.5 text-xs" role="group" aria-label="Mức phóng đại">
                            <button
                                type="button"
                                aria-label="Thu nhỏ"
                                onClick={() => setScale((s) => Math.max(1, Number((s - 0.25).toFixed(2))))}
                                className="cursor-pointer rounded px-2 py-1 font-bold text-slate-700 hover:bg-soft"
                            >
                                −
                            </button>
                            {([1, 1.5, 2, 3] as const).map((level) => (
                                <button
                                    key={level}
                                    type="button"
                                    onClick={() => setScale(level)}
                                    className={`cursor-pointer rounded px-2 py-1 font-semibold ${
                                        scale === level ? 'bg-navy text-white' : 'bg-transparent text-slate-700 hover:bg-soft'
                                    }`}
                                >
                                    {level}x
                                </button>
                            ))}
                            <button
                                type="button"
                                aria-label="Phóng to"
                                onClick={() => setScale((s) => Math.min(4, Number((s + 0.25).toFixed(2))))}
                                className="cursor-pointer rounded px-2 py-1 font-bold text-slate-700 hover:bg-soft"
                            >
                                +
                            </button>
                        </div>

                        <div className="inline-flex rounded border border-line bg-white p-0.5 text-xs" role="group" aria-label="Chế độ con lăn chuột">
                            <button
                                type="button"
                                onClick={() => setWheelMode('zoom')}
                                className={`cursor-pointer rounded px-2.5 py-1 font-semibold ${
                                    wheelMode === 'zoom' ? 'bg-navy text-white' : 'bg-transparent text-slate-700 hover:bg-soft'
                                }`}
                            >
                                Con lăn: Thu/phóng
                            </button>
                            <button
                                type="button"
                                onClick={() => setWheelMode('scroll')}
                                className={`cursor-pointer rounded px-2.5 py-1 font-semibold ${
                                    wheelMode === 'scroll' ? 'bg-navy text-white' : 'bg-transparent text-slate-700 hover:bg-soft'
                                }`}
                            >
                                Cuộn ảnh
                            </button>
                        </div>

                        <button
                            type="button"
                            onClick={() => {
                                setHoverLens((prev) => !prev);
                                setLensPos(null);
                            }}
                            className={`cursor-pointer rounded border px-3 py-1.5 text-xs font-semibold ${
                                hoverLens ? 'border-navy bg-navy text-white' : 'border-line bg-white text-navy hover:bg-soft'
                            }`}
                        >
                            {hoverLens ? `Tắt kính lúp (${lensZoom}x)` : 'Kính lúp hover'}
                        </button>
                        {canDraw && (
                            <button
                                type="button"
                                onClick={() => setShowBoxes((v) => !v)}
                                className="cursor-pointer rounded border border-line bg-white px-3 py-1.5 text-xs font-semibold text-navy hover:bg-soft"
                            >
                                {showBoxes ? 'Ẩn khung' : 'Hiện khung'}
                            </button>
                        )}
                        <button type="button" className={S.btn} onClick={onClose}>
                            Đóng
                        </button>
                    </div>
                </header>

                <div ref={scrollAreaRef} className="flex-1 overflow-auto overscroll-contain bg-slate-900 p-4">
                    {src ? (
                        <div className="flex min-h-full items-center justify-center">
                            <div
                                className={`ai-image mx-auto${hoverLens ? ' ai-image--zoomable' : ''}`}
                                style={{
                                    width: `${Math.round(scale * 760)}px`,
                                    maxWidth: scale <= 1 ? '100%' : 'none',
                                    aspectRatio: w && h ? `${w} / ${h}` : '16 / 9',
                                }}
                                onMouseMove={handleMove}
                                onMouseLeave={() => setLensPos(null)}
                            >
                                <img src={src} alt={text(image?.fileName, 'Ảnh phóng to')} />
                                {showBoxes && canDraw && boxes.map((item) => {
                                    const isActive = activeBoxKey === item.key;
                                    return (
                                        <button
                                            key={item.key}
                                            type="button"
                                            aria-label={`Chọn vùng nhận diện: ${item.label}`}
                                            onClick={() => onSelectBox(isActive ? null : item.key)}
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
                                {lensMetrics && (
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
                        </div>
                    ) : (
                        <p className="py-16 text-center text-sm text-slate-300">Không có dữ liệu ảnh để hiển thị.</p>
                    )}
                </div>
            </div>
        </div>
    );
}

export type { BoxItem };
export function buildDetectionBoxes(ocr: OcrItem[], objects: DetectedObject[]): BoxItem[] {
    return [
        ...ocr.flatMap((o, i) =>
            o.bbox
                ? [{ key: `ocr-${i}`, b: [o.bbox.xMin, o.bbox.yMin, o.bbox.xMax - o.bbox.xMin, o.bbox.yMax - o.bbox.yMin] as [number, number, number, number], label: o.text, cls: 'ocr' as const }]
                : [],
        ),
        ...objects.map((o, i) => ({
            key: `obj-${i}`,
            b: [o.box.xMin, o.box.yMin, o.box.xMax - o.box.xMin, o.box.yMax - o.box.yMin] as [number, number, number, number],
            label: o.label,
            cls: 'obj' as const,
        })),
    ];
}
