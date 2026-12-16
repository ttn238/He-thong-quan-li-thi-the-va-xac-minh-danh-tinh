import { useEffect, useRef, useState } from 'react';
import { aiResultService } from '../../services/aiResultService';
import { S } from './aiResultStyles';
import { isValidManualRecordCode, parseLinkedRecord } from './aiResultUtils';
import { useLinkableRecords } from './useAiResult';
import RecordLinkPicker from './RecordLinkPicker';

const ACCEPT = ['image/jpeg', 'image/png', 'image/webp', 'image/bmp'];
const MAX_BYTES = 10 * 1024 * 1024;

export interface UploadedAiContext {
    requestId: string;
    bodyId?: number;
    incidentId?: number;
}

export default function AiUploadBox({
    defaultBodyId,
    defaultIncidentId,
    onUploaded,
}: {
    defaultBodyId?: number;
    defaultIncidentId?: number;
    onUploaded: (ctx: UploadedAiContext) => void;
}) {
    const initialLinked = defaultBodyId
        ? `Body#${defaultBodyId}`
        : defaultIncidentId
            ? `TinBao#${defaultIncidentId}`
            : '';

    const [file, setFile] = useState<File | null>(null);
    const [preview, setPreview] = useState<string | null>(null);
    const [linked, setLinked] = useState(initialLinked);
    const [manualValid, setManualValid] = useState(true);
    const { options: recordOptions, loading: loadingRecords, loadError } = useLinkableRecords(true);
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [dragging, setDragging] = useState(false);
    const input = useRef<HTMLInputElement>(null);

    useEffect(() => () => { if (preview) URL.revokeObjectURL(preview); }, [preview]);

    const choose = (next?: File) => {
        if (!next) return;
        if (!ACCEPT.includes(next.type)) return setError('Chỉ hỗ trợ ảnh JPG, PNG, WEBP hoặc BMP.');
        if (!next.size) return setError('Tệp ảnh đang rỗng.');
        if (next.size > MAX_BYTES) return setError('Ảnh vượt quá giới hạn 10 MB.');
        setError(null);
        setFile(next);
        setPreview(URL.createObjectURL(next));
    };

    const submit = async () => {
        if (!file) return setError('Hãy chọn ảnh cần phân tích.');
        const trimmedLinked = linked.trim();
        if (!manualValid || !isValidManualRecordCode(trimmedLinked)) {
            return setError('Mã hồ sơ nhập tay chưa đúng định dạng (VD: Body#1 hoặc TinBao#5).');
        }
        setBusy(true);
        setError(null);
        try {
            const result = await aiResultService.analyze(file, trimmedLinked || undefined);
            const parsed = parseLinkedRecord(trimmedLinked);
            onUploaded({
                requestId: result.requestId,
                bodyId: parsed.bodyId ?? defaultBodyId,
                incidentId: parsed.incidentId ?? defaultIncidentId,
            });
        } catch (e) {
            setError(e instanceof Error ? e.message : 'Không gửi được ảnh tới dịch vụ AI.');
            setBusy(false);
        }
    };

    return (
        <section className={S.card}>
            <header className={S.head}>
                <div>
                    <h3 className={S.title}>Tải ảnh hiện trường hoặc giấy tờ để AI phân tích</h3>
                    <p className="m-0 mt-0.5 text-xs text-muted">
                        AI hỗ trợ trích xuất chữ (CCCD, biển số, bảng tên đường), nhận diện vật thể và gợi ý địa điểm.
                    </p>
                </div>
            </header>

            <div
                onDragOver={(e) => { e.preventDefault(); setDragging(true); }}
                onDragLeave={() => setDragging(false)}
                onDrop={(e) => { e.preventDefault(); setDragging(false); choose(e.dataTransfer.files[0]); }}
                className={`rounded-md border-2 border-dashed p-6 text-center transition-colors ${dragging ? 'border-brand bg-blue-50' : 'border-line bg-soft'}`}
            >
                {preview
                    ? <img src={preview} alt="Ảnh xem trước" className="mx-auto mb-3 max-h-64 rounded object-contain" />
                    : <p className="m-0 mb-2 text-sm text-muted">Kéo thả ảnh vào đây hoặc nhấn nút bên dưới để chọn tệp.</p>}
                <p className={S.muted}>
                    {file ? `${file.name} · ${(file.size / 1048576).toFixed(2)} MB` : 'Hỗ trợ JPG, PNG, WEBP, BMP · tối đa 10 MB'}
                </p>
                <div className="mt-2 flex flex-wrap justify-center gap-2">
                    <button type="button" className={S.btnGhost} onClick={() => input.current?.click()}>
                        {file ? 'Đổi hình ảnh khác' : 'Chọn hình ảnh'}
                    </button>
                    {file && (
                        <button
                            type="button"
                            className="cursor-pointer rounded border border-line bg-white px-3 py-2 text-sm text-muted hover:bg-slate-50"
                            onClick={() => { setFile(null); setPreview(null); setError(null); }}
                        >
                            Xóa ảnh
                        </button>
                    )}
                </div>
                <input
                    ref={input}
                    type="file"
                    accept={ACCEPT.join(',')}
                    className="hidden"
                    onChange={(e) => { choose(e.target.files?.[0]); e.target.value = ''; }}
                />
            </div>

            <div className="mt-4 space-y-2 rounded-md border border-line bg-soft p-3.5">
                <div className="flex flex-wrap items-center justify-between gap-2">
                    <span className="text-sm font-semibold text-navy">
                        Gắn kết với hồ sơ đang xử lý (tùy chọn)
                    </span>
                    <span className="text-xs text-muted">
                        Chọn hồ sơ để lưu trực tiếp kết quả AI ở bước tiếp theo
                    </span>
                </div>

                <RecordLinkPicker
                    value={linked}
                    onChange={setLinked}
                    options={recordOptions}
                    loading={loadingRecords}
                    loadError={loadError}
                    emptyOptionLabel="-- Không gắn hồ sơ (chỉ phân tích thử) --"
                    allowManualCode
                    onManualValidityChange={setManualValid}
                />
            </div>

            {error && <p role="alert" className="my-2.5 rounded border border-red-200 bg-red-50 px-3 py-2 text-[13px] text-red-700">{error}</p>}

            <div className="mt-4 flex flex-wrap items-center gap-2">
                <button type="button" className={S.btn} disabled={busy || !file || !manualValid} onClick={() => void submit()}>
                    {busy ? 'Đang gửi ảnh & phân tích…' : 'Bắt đầu phân tích AI'}
                </button>
            </div>
        </section>
    );
}
