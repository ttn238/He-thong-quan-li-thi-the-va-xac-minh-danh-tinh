import type { AiResultError } from '../../types/AiResult';
import { S } from './aiResultStyles';
import { dt, text } from './aiResultUtils';

export function LoadingState() {
    return (
        <div className={S.state} role="status">
            <div className="mx-auto mb-2.5 h-6 w-6 animate-spin rounded-full border-2 border-line border-t-navy" />
            <p className="m-0 text-sm font-medium text-navy">Đang tải kết quả phân tích AI…</p>
        </div>
    );
}

export function ProcessingState({
    progress,
    engine,
    timedOut,
    onRetry,
    onUploadAnother,
}: {
    progress?: number;
    engine?: string;
    timedOut?: boolean;
    onRetry?: () => void;
    onUploadAnother?: () => void;
}) {
    const value = Math.min(100, Math.max(0, progress ?? 0));
    return (
        <div className={S.state} role="status">
            <h3 className="m-0 mb-2 text-base font-semibold text-navy">
                {timedOut ? 'Quá trình phân tích đang mất nhiều thời gian hơn dự kiến' : 'Đang phân tích hình ảnh'}
            </h3>
            <p className={S.muted}>
                {timedOut
                    ? 'Hệ thống chưa nhận được kết quả hoàn tất sau khoảng 60 giây. Bạn có thể bấm kiểm tra lại hoặc chọn ảnh khác.'
                    : `Hệ thống đang nhận diện vật thể, trích xuất chữ và gợi ý địa điểm${engine ? ` (${text(engine)})` : ''}. Trang sẽ tự cập nhật khi hoàn tất.`}
            </p>
            <div
                role="progressbar"
                aria-label="Tiến độ phân tích AI"
                aria-valuemin={0}
                aria-valuemax={100}
                aria-valuenow={progress === undefined ? undefined : value}
                className="mx-auto my-3 h-2 max-w-105 overflow-hidden rounded bg-line"
            >
                <div className="h-full bg-brand transition-all" style={{ width: `${progress === undefined ? 35 : value}%` }} />
            </div>
            <p className={S.muted}>{progress === undefined ? 'Đang xử lý…' : `${value}% hoàn tất`}</p>
            {timedOut && (
                <div className="mt-3 flex flex-wrap justify-center gap-2">
                    {onRetry && <button type="button" className={S.btn} onClick={onRetry}>Kiểm tra lại ngay</button>}
                    {onUploadAnother && <button type="button" className={S.btnGhost} onClick={onUploadAnother}>Tải ảnh khác</button>}
                </div>
            )}
        </div>
    );
}

export function RetryingState({ attempt }: { attempt?: number }) {
    return (
        <div className={S.state} role="status">
            <h3 className="m-0 mb-2 text-base font-semibold text-navy">Đang thử lấy lại kết quả</h3>
            <p className={S.muted}>Vui lòng chờ trong giây lát{attempt ? ` (lần thử ${attempt})` : ''}.</p>
        </div>
    );
}

export function EmptyState({ onRetry, onUploadAnother }: { onRetry: () => void; onUploadAnother?: () => void }) {
    return (
        <div className={S.state}>
            <h3 className="m-0 mb-2 text-base font-semibold text-navy">Ảnh chưa có dữ liệu nhận diện tự động</h3>
            <p className={S.muted}>
                AI không đọc được chữ hoặc không phát hiện đối tượng phù hợp trong ảnh này. Bạn có thể thử ảnh rõ nét hơn hoặc tự nhập thông tin vào hồ sơ ở bên dưới.
            </p>
            <div className="mt-3 flex flex-wrap justify-center gap-2">
                <button type="button" className={S.btn} onClick={onRetry}>Tải lại kết quả</button>
                {onUploadAnother && (
                    <button type="button" className={S.btnGhost} onClick={onUploadAnother}>Chọn ảnh khác</button>
                )}
            </div>
        </div>
    );
}

export function ErrorState({
    error,
    message,
    onRetry,
    onUploadAnother,
}: {
    error?: AiResultError;
    message?: string | null;
    onRetry: () => void;
    onUploadAnother?: () => void;
}) {
    return (
        <div className="rounded-md border border-red-400 bg-red-50 p-6 text-center" role="alert">
            <h3 className="m-0 mb-2 text-base font-semibold text-red-800">
                {error?.httpStatus ? `Lỗi xử lý phân tích (HTTP ${error.httpStatus})` : 'Không tải được kết quả AI'}
            </h3>
            <p className="m-0 mb-3 text-sm text-slate-800">
                {text(error?.message ?? message, 'Không thể lấy kết quả phân tích từ máy chủ.')}
            </p>
            <ul className="mx-auto mb-4 max-w-md list-disc pl-5 text-left text-xs leading-relaxed text-slate-700">
                <li>Kiểm tra ảnh đúng định dạng JPG, PNG, WEBP hoặc BMP và dung lượng ≤ 10 MB.</li>
                <li>Nếu lỗi lặp lại, kiểm tra kết nối mạng nội bộ hoặc liên hệ quản trị viên hệ thống.</li>
                <li>Nếu ảnh gốc bị hỏng, bấm <strong>Tải ảnh khác</strong> để chọn lại tệp.</li>
            </ul>
            {error && (
                <details className="mx-auto mb-4 max-w-md text-left text-xs text-muted">
                    <summary className="cursor-pointer select-none font-medium text-slate-700">Chi tiết lỗi kỹ thuật</summary>
                    <dl className={`${S.kv} mt-2 font-mono text-xs`}>
                        <dt>Mã lỗi</dt><dd>{text(error.code)}</dd>
                        <dt>Thời điểm</dt><dd>{dt(error.occurredAt)}</dd>
                    </dl>
                </details>
            )}
            <div className="flex flex-wrap justify-center gap-2">
                <button type="button" className={S.btn} onClick={onRetry}>Thử lại</button>
                {onUploadAnother && (
                    <button type="button" className={S.btnGhost} onClick={onUploadAnother}>Tải ảnh khác</button>
                )}
            </div>
        </div>
    );
}
