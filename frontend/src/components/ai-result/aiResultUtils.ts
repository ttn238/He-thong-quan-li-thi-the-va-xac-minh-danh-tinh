import type { AiResult, AiViewState, BBox } from '../../types/AiResult';
import type { User } from '../../types/User';

type SessionUserLike = (User & { roleCode?: string }) | null | undefined;

const LAST_AI_SESSION_KEY = 'qltt.lastAiResult';

export interface LastAiSession {
    requestId: string;
    bodyId?: number;
    incidentId?: number;
    savedAt: string;
}

function resolveRoleCode(user: SessionUserLike): string {
    if (!user) return '';
    const code = (user.roleCode ?? user.maCodeVaiTro ?? '').trim().toUpperCase();
    if (code) return code;
    if (user.maVaiTro === 1) return 'ADMIN';
    if (user.maVaiTro === 2) return 'CONG_AN';
    if (user.maVaiTro === 3) return 'CONG_AN_DUYET';
    const name = (user.tenVaiTro ?? '').toLowerCase();
    if (name.includes('quản trị') || name === 'quantrivien') return 'ADMIN';
    if (name.includes('thẩm quyền duyệt')) return 'CONG_AN_DUYET';
    if (name.includes('công an') || name === 'canbogiamdinh') return 'CONG_AN';
    return '';
}

export function canAccessAiFeature(user: SessionUserLike): boolean {
    const code = resolveRoleCode(user);
    return code === 'ADMIN' || code === 'CONG_AN' || code === 'CONG_AN_DUYET';
}

export function canVerifyAiFeature(user: SessionUserLike): boolean {
    const code = resolveRoleCode(user);
    return code === 'CONG_AN' || code === 'CONG_AN_DUYET';
}

export function parseLinkedRecord(raw?: string | null): { bodyId?: number; incidentId?: number } {
    if (!raw) return {};
    const cleaned = raw.trim().replace(/^#+/, '');
    const bodyMatch = /^Body#?(\d+)$/i.exec(cleaned);
    if (bodyMatch) return { bodyId: Number(bodyMatch[1]) };
    const incMatch = /^(?:TinBao|Incident)#?(\d+)$/i.exec(cleaned);
    if (incMatch) return { incidentId: Number(incMatch[1]) };
    return {};
}

export function isValidManualRecordCode(raw: string): boolean {
    const trimmed = raw.trim();
    if (!trimmed) return true;
    return /^(Body|TinBao)#\d+$/i.test(trimmed);
}

export function formatLinkedRecordLabel(raw?: string | null): string {
    if (!raw) return 'Chưa gắn hồ sơ (chỉ phân tích tham khảo)';
    const parsed = parseLinkedRecord(raw);
    if (parsed.bodyId) return `Hồ sơ thi thể #${parsed.bodyId}`;
    if (parsed.incidentId) return `Tin báo #${parsed.incidentId}`;
    return raw.replace(/^#+/, '');
}

const ATTR_LABELS: Record<string, string> = {
    color: 'Màu sắc',
    type: 'Loại',
    brand: 'Nhãn hiệu',
    plate: 'Biển số',
    clothing: 'Trang phục',
    gender: 'Giới tính',
    helmet: 'Mũ bảo hiểm',
    bag: 'Túi / ba lô',
    vehicle_type: 'Loại phương tiện',
    confidence: 'Độ tin cậy',
};

export function formatObjectAttributeKey(key: string): string {
    const normalized = key.trim().toLowerCase();
    if (ATTR_LABELS[normalized]) return ATTR_LABELS[normalized];
    const spaced = key.replace(/_/g, ' ').trim();
    return spaced ? spaced.charAt(0).toUpperCase() + spaced.slice(1) : key;
}

const SINGLE_PLATE_RE = /^\d{2}[-\s]?[A-Z]{1,2}\d?[-\s.]?\d{3,5}(?:\.\d{2})?$/i;
const PLATE_PREFIX_RE = /^\d{2}[-\s]?[A-Z]{1,2}\d?$/i;
const PLATE_NUMBER_RE = /^\d{3}\.?\d{2}$|^\d{4,5}$/;

export function splitOcrPlatesAndDocs<T extends { text: string; kind?: string; bbox?: BBox }>(items: T[]): {
    plates: string[];
    otherTexts: string[];
    otherItems: T[];
} {
    const plates: string[] = [];
    const used = new Set<number>();

    for (let i = 0; i < items.length; i++) {
        if (used.has(i)) continue;
        const curr = items[i].text.trim();

        if (items[i].kind === 'license_plate' || SINGLE_PLATE_RE.test(curr)) {
            plates.push(curr);
            used.add(i);
            continue;
        }

        // Biển số xe máy Việt Nam 2 dòng: dòng trên "50-CA" / "29-B1", dòng dưới "5874" / "123.45"
        if (PLATE_PREFIX_RE.test(curr) && i + 1 < items.length && !used.has(i + 1)) {
            const next = items[i + 1].text.trim();
            if (PLATE_NUMBER_RE.test(next)) {
                plates.push(`${curr} ${next}`);
                used.add(i);
                used.add(i + 1);
            }
        }
    }

    const otherItems = items.filter((_, idx) => !used.has(idx) && items[idx].text.trim());
    const otherTexts = otherItems.map((o) => o.text.trim());

    return { plates, otherTexts, otherItems };
}

function foldVn(s: string): string {
    return s
        .replace(/Đ/g, 'D')
        .replace(/đ/g, 'd')
        .normalize('NFD')
        .replace(/[\u0300-\u036f]/g, '')
        .toUpperCase()
        .replace(/\s+/g, ' ')
        .trim();
}

const DOC_BOILERPLATE_RE = /^(CONG HOA|XA HOI CHU NGHIA|DOC LAP|TU DO|SOCIALIST REPUBLIC|INDEPENDENCE|CAN\s*C[UO]OC|IDENTITY\s*CARD|CHUNG\s*MINH|GIAY\s*PHEP\s*LAI\s*XE|DRIVER'?S\s*LICENSE)/;

const DOC_ANCHORS: { key: string; label: string; re: RegExp }[] = [
    { key: 'id', label: 'Số CCCD/CMND', re: /(?:SO\s*(?:DINH\s*DANH|CCCD|CMND|GPLX|CAN\s*C[UO]OC|THE)|PERSONAL\s*IDENTIFICAT|ID\s*NO|\bSO\s*\/\s*NO)/ },
    { key: 'name', label: 'Họ tên', re: /(?:\bHO[\s,]*(?:CHU\s*DEM[\s,]*)?(?:VA\s*)?TEN|FULL\s*NAME)/ },
    { key: 'dob', label: 'Ngày sinh', re: /(?:NGAY[\s,]*(?:THANG[\s,]*NAM[\s,]*)?SINH|DATE\s*OF\s*BIRTH|\bDOB\b)/ },
    { key: 'gender', label: 'Giới tính', re: /(?:(?:GIOI|GIDI)\s*TINH|\bSEX\b)/ },
    { key: 'nation', label: 'Quốc tịch', re: /(?:QUOC\s*TICH|NATIONALITY)/ },
    { key: 'origin', label: 'Quê quán', re: /(?:QUE\s*QUAN|NGUYEN\s*QUAN|PLACE\s*OF\s*ORIGIN)/ },
    { key: 'residence', label: 'Thường trú', re: /(?:THUONG\s*TRU|NOI\s*CU\s*TRU|PLACE\s*OF\s*RESIDENCE)/ },
    { key: 'expiry', label: 'Giá trị đến', re: /(?:GIA\s*TRI\s*DEN|DATE\s*OF\s*EXPIRY)/ },
];

const DATE_VAL_RE = /\b\d{1,2}[\/.-]\d{1,2}[\/.-]\d{2,4}\b/;
const GENDER_VAL_RE = /^(?:NAM|NU|MALE|FEMALE|M|F)(?:\s*\/\s*(?:NAM|NU|MALE|FEMALE))?$/;

function matchesFieldValueType(key: string, valFolded: string): boolean {
    if (key === 'dob' || key === 'expiry') return DATE_VAL_RE.test(valFolded);
    if (key === 'gender') return GENDER_VAL_RE.test(valFolded);
    if (key === 'id') return /\d{2,}/.test(valFolded) && !DATE_VAL_RE.test(valFolded);
    if (key === 'name' || key === 'nation') return !DATE_VAL_RE.test(valFolded) && !GENDER_VAL_RE.test(valFolded);
    return !DATE_VAL_RE.test(valFolded);
}

export function formatDocumentOcrSummary(input: (string | { text: string; bbox?: BBox })[]): string {
    const items = input
        .map((x) => (typeof x === 'string' ? { text: x.trim() } : { text: x.text.trim(), bbox: x.bbox }))
        .filter((x) => x.text);
    if (items.length === 0) return '';

    const folded = items.map((x) => foldVn(x.text));
    const markerCount = folded.filter(
        (f) => DOC_BOILERPLATE_RE.test(f) || DOC_ANCHORS.some((a) => a.re.test(f)),
    ).length;

    if (markerCount < 2) {
        return items.map((x) => x.text).join(' | ');
    }

    const extracted = new Map<string, { label: string; value: string }>();
    const used = new Set<number>();

    const isAnchorOrBoilerplate = (idx: number) =>
        DOC_BOILERPLATE_RE.test(folded[idx]) || DOC_ANCHORS.some((a) => a.re.test(folded[idx]));

    for (let i = 0; i < items.length; i++) {
        if (DOC_BOILERPLATE_RE.test(folded[i])) used.add(i);
    }

    for (let i = 0; i < items.length; i++) {
        const anchor = DOC_ANCHORS.find((a) => a.re.test(folded[i]));
        if (!anchor) continue;
        used.add(i);

        const colonIdx = items[i].text.lastIndexOf(':');
        const sameLineVal = colonIdx >= 0 ? items[i].text.slice(colonIdx + 1).trim() : '';
        if (sameLineVal && !DOC_ANCHORS.some((a) => a.re.test(foldVn(sameLineVal)))) {
            extracted.set(anchor.key, { label: anchor.label, value: sameLineVal });
            continue;
        }

        const anchorBox = items[i].bbox;
        let bestIdx = -1;
        let bestScore = Number.POSITIVE_INFINITY;

        for (let j = 0; j < items.length; j++) {
            if (used.has(j) || isAnchorOrBoilerplate(j)) continue;
            if (!matchesFieldValueType(anchor.key, folded[j])) continue;

            const candBox = items[j].bbox;
            if (anchorBox && candBox) {
                const ah = Math.max(10, anchorBox.yMax - anchorBox.yMin);
                const acy = (anchorBox.yMin + anchorBox.yMax) / 2;
                const ccy = (candBox.yMin + candBox.yMax) / 2;
                const dy = ccy - acy;
                const dx = Math.abs(candBox.xMin - anchorBox.xMin);

                const isBelow = dy >= 0 && dy <= ah * 3.5 && dx <= Math.max(120, (anchorBox.xMax - anchorBox.xMin) * 1.2);
                const isRight = Math.abs(dy) <= ah * 0.75 && candBox.xMin >= anchorBox.xMax - 12;
                if (!isBelow && !isRight) continue;

                const dist = isBelow ? dy + dx * 0.8 : (candBox.xMin - anchorBox.xMax) + Math.abs(dy);
                if (dist < bestScore) {
                    bestScore = dist;
                    bestIdx = j;
                }
            } else if (bestIdx === -1) {
                bestIdx = j;
            }
        }

        if (bestIdx >= 0) {
            extracted.set(anchor.key, { label: anchor.label, value: items[bestIdx].text });
            used.add(bestIdx);
        }
    }

    if (!extracted.has('id')) {
        for (let i = 0; i < items.length; i++) {
            if (used.has(i)) continue;
            const m = /\b\d{12}\b|\b\d{9}\b/.exec(items[i].text);
            if (m) {
                extracted.set('id', { label: 'Số CCCD/CMND', value: m[0] });
                if (items[i].text === m[0]) used.add(i);
                break;
            }
        }
    }

    const summaryParts: string[] = [];
    for (const anchor of DOC_ANCHORS) {
        const item = extracted.get(anchor.key);
        if (item) summaryParts.push(`${item.label}: ${item.value}`);
    }

    const leftover = items.filter((_, idx) => !used.has(idx)).map((x) => x.text);
    if (leftover.length > 0) {
        summaryParts.push(`Khác: ${leftover.join(' | ')}`);
    }

    return summaryParts.length > 0 ? summaryParts.join(' | ') : items.map((x) => x.text).join(' | ');
}

export async function copyTextSafe(value: string): Promise<boolean> {
    try {
        if (navigator.clipboard?.writeText) {
            await navigator.clipboard.writeText(value);
            return true;
        }
    } catch {
        // Fallback cho môi trường HTTP nội bộ bị chặn Clipboard API
    }

    try {
        const ta = document.createElement('textarea');
        ta.value = value;
        ta.setAttribute('readonly', '');
        ta.style.position = 'fixed';
        ta.style.opacity = '0';
        document.body.appendChild(ta);
        ta.select();
        const ok = document.execCommand('copy');
        document.body.removeChild(ta);
        return ok;
    } catch {
        return false;
    }
}

export function saveLastAiSession(entry: Omit<LastAiSession, 'savedAt'>): void {
    try {
        const payload: LastAiSession = { ...entry, savedAt: new Date().toISOString() };
        sessionStorage.setItem(LAST_AI_SESSION_KEY, JSON.stringify(payload));
    } catch { /* bỏ qua nếu storage bị chặn */ }
}

export function readLastAiSession(): LastAiSession | null {
    try {
        const raw = sessionStorage.getItem(LAST_AI_SESSION_KEY);
        if (!raw) return null;
        const parsed = JSON.parse(raw) as Partial<LastAiSession>;
        if (!parsed.requestId || typeof parsed.requestId !== 'string') return null;
        return {
            requestId: parsed.requestId,
            bodyId: typeof parsed.bodyId === 'number' && parsed.bodyId > 0 ? parsed.bodyId : undefined,
            incidentId: typeof parsed.incidentId === 'number' && parsed.incidentId > 0 ? parsed.incidentId : undefined,
            savedAt: typeof parsed.savedAt === 'string' ? parsed.savedAt : '',
        };
    } catch {
        return null;
    }
}

export function clearLastAiSession(): void {
    try {
        sessionStorage.removeItem(LAST_AI_SESSION_KEY);
    } catch { /* bỏ qua */ }
}

export const LENS_SIZE_PX = 240;

export interface LensMetrics {
    x: number;
    y: number;
    bgWidth: number;
    bgHeight: number;
    bgPosX: number;
    bgPosY: number;
}

export function computeLensMetrics(
    clientX: number,
    clientY: number,
    rect: DOMRect,
    zoom: number,
): LensMetrics | null {
    if (!rect.width || !rect.height) return null;
    const x = Math.min(rect.width, Math.max(0, clientX - rect.left));
    const y = Math.min(rect.height, Math.max(0, clientY - rect.top));
    const bgWidth = rect.width * zoom;
    const bgHeight = rect.height * zoom;
    const half = LENS_SIZE_PX / 2;
    return {
        x,
        y,
        bgWidth,
        bgHeight,
        bgPosX: half - x * zoom,
        bgPosY: half - y * zoom,
    };
}

// Dưới ngưỡng này thì gắn cảnh báo "độ tin cậy thấp" (có thể chỉnh)
export const LOW_CONFIDENCE = 0.8;

const NO_DATA = 'Chưa có dữ liệu';

export const pct = (c?: number | null) =>
    typeof c === 'number' && !Number.isNaN(c) ? `${(c * 100).toFixed(1)}%` : '—';

export const text = (v?: string | number | null, fallback = NO_DATA) =>
    v === undefined || v === null || v === '' ? fallback : String(v);

export const dt = (iso?: string) => {
    if (!iso) return NO_DATA;
    const d = new Date(iso);
    return Number.isNaN(d.getTime()) ? NO_DATA : d.toLocaleString('vi-VN');
};

export const bboxText = (b?: BBox) => (b ? `[${b.xMin}, ${b.yMin}, ${b.xMax}, ${b.yMax}]` : 'Không có tọa độ');

export function layViewState(
    data: AiResult | null,
    loading: boolean,
    retrying: boolean,
    error: string | null,
): AiViewState {
    if (retrying) return 'retrying';
    if (loading) return 'loading';
    if (error || !data || data.status === 'failed') return 'error';
    if (data.status === 'retrying') return 'retrying';
    if (data.status === 'processing') return 'processing';
    if (data.ocr.length + data.objects.length + data.locations.length === 0) return 'empty';
    return data.missingFields.some((f) => f.status !== 'done') ? 'partial' : 'success';
}
