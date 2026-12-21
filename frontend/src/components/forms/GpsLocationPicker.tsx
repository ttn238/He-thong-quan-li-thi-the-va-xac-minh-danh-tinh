import { useState } from 'react';
import {
    buildGoogleMapsUrl,
    buildOsmEmbedUrl,
    forwardGeocodeAddress,
    getCurrentLocationWithFallback,
    isInVietnamBounds,
    isValidCoordinate,
    reverseGeocode,
    type WebGpsLocationResult,
} from '../../utils/gpsUtils';

interface GpsLocationPickerProps {
    initialAddress?: string;
    onApplyLocation: (loc: WebGpsLocationResult) => void;
}

export default function GpsLocationPicker({ initialAddress = '', onApplyLocation }: GpsLocationPickerProps) {
    const [searchQuery, setSearchQuery] = useState(initialAddress);
    const [latText, setLatText] = useState('');
    const [lonText, setLonText] = useState('');
    const [sourceLabel, setSourceLabel] = useState<string>('');
    const [statusMsg, setStatusMsg] = useState<string>('');
    const [errorMsg, setErrorMsg] = useState<string>('');
    const [busy, setBusy] = useState(false);

    const lat = Number(latText);
    const lon = Number(lonText);
    const hasCoords = latText.trim() !== '' && lonText.trim() !== '' && isValidCoordinate(lat, lon);
    const inVn = hasCoords && isInVietnamBounds(lat, lon);

    const applyResult = (res: WebGpsLocationResult) => {
        setLatText(res.latitude.toFixed(6));
        setLonText(res.longitude.toFixed(6));
        const acc = res.accuracyMeters ? ` (±${Math.round(res.accuracyMeters)}m)` : '';
        const srcName =
            res.source === 'BrowserGps'
                ? `GPS trình duyệt${acc}`
                : res.source === 'IpGeolocation'
                    ? 'Định vị IP (fallback)'
                    : res.source === 'Geocoding'
                        ? 'Tìm từ địa chỉ (OSM)'
                        : 'Nhập thủ công';
        setSourceLabel(srcName);
        setStatusMsg(
            isInVietnamBounds(res.latitude, res.longitude)
                ? `Đã xác định tọa độ hợp lệ tại Việt Nam (${srcName}).`
                : `Cảnh báo: tọa độ (${res.latitude.toFixed(4)}, ${res.longitude.toFixed(4)}) nằm ngoài lãnh thổ Việt Nam.`,
        );
        onApplyLocation(res);
    };

    const handleGetCurrentGps = async () => {
        setBusy(true);
        setErrorMsg('');
        setStatusMsg('Đang lấy tọa độ GPS thiết bị...');
        try {
            const res = await getCurrentLocationWithFallback();
            applyResult(res);
        } catch (err: any) {
            setErrorMsg(err?.message || 'Không thể lấy GPS hiện tại.');
            setStatusMsg('');
        } finally {
            setBusy(false);
        }
    };

    const handleSearchAddress = async () => {
        setBusy(true);
        setErrorMsg('');
        setStatusMsg('Đang tìm tọa độ từ địa chỉ...');
        try {
            const res = await forwardGeocodeAddress(searchQuery);
            applyResult(res);
        } catch (err: any) {
            setErrorMsg(err?.message || 'Không tìm thấy địa chỉ.');
            setStatusMsg('');
        } finally {
            setBusy(false);
        }
    };

    const handleApplyManualCoords = async () => {
        setErrorMsg('');
        if (!hasCoords) {
            setErrorMsg('Tọa độ Vĩ độ (-90..90) hoặc Kinh độ (-180..180) không hợp lệ.');
            return;
        }
        setBusy(true);
        const rev = await reverseGeocode(lat, lon);
        setBusy(false);
        applyResult({
            latitude: lat,
            longitude: lon,
            source: 'Manual',
            ...rev,
        });
    };

    return (
        <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-4 space-y-3">
            <div className="flex flex-wrap items-center justify-between gap-2">
                <div>
                    <div className="text-xs font-bold uppercase tracking-wide text-slate-800">
                        Định vị GPS &amp; Chuẩn hóa địa chỉ GIS
                    </div>
                    <div className="text-xs text-slate-500">
                        Lấy tọa độ tự động từ trình duyệt (fallback IP) hoặc tìm theo địa chỉ để tự điền Tỉnh/Huyện/Xã.
                    </div>
                </div>
                <div className="flex flex-wrap gap-2">
                    <button
                        type="button"
                        disabled={busy}
                        onClick={() => void handleGetCurrentGps()}
                        className="rounded-lg bg-teal-700 px-3 py-1.5 text-xs font-semibold text-white hover:bg-teal-800 disabled:opacity-60"
                    >
                        📡 Lấy GPS hiện tại
                    </button>
                    {hasCoords && (
                        <a
                            href={buildGoogleMapsUrl(lat, lon)}
                            target="_blank"
                            rel="noreferrer"
                            className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-100"
                        >
                            🗺️ Mở Google Maps
                        </a>
                    )}
                </div>
            </div>

            <div className="flex flex-col sm:flex-row sm:flex-wrap gap-2">
                <input
                    type="text"
                    value={searchQuery}
                    onChange={(e) => setSearchQuery(e.target.value)}
                    placeholder="Tìm tọa độ theo địa chỉ (VD: Bến Thành, Quận 1, TP.HCM)..."
                    className="w-full sm:w-auto sm:flex-1 min-w-0 rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm outline-none focus:border-blue-500"
                />
                <button
                    type="button"
                    disabled={busy}
                    onClick={() => void handleSearchAddress()}
                    className="w-full sm:w-auto rounded-lg bg-blue-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-blue-700 disabled:opacity-60"
                >
                    🔍 Tìm tọa độ
                </button>
            </div>

            <div className="grid grid-cols-1 gap-2 sm:grid-cols-3">
                <div>
                    <label className="block text-[11px] font-semibold text-slate-600 mb-1">Vĩ độ (Lat)</label>
                    <input
                        type="text"
                        value={latText}
                        onChange={(e) => setLatText(e.target.value)}
                        placeholder="VD: 10.776889"
                        className="w-full rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-xs font-mono outline-none focus:border-blue-500"
                    />
                </div>
                <div>
                    <label className="block text-[11px] font-semibold text-slate-600 mb-1">Kinh độ (Lon)</label>
                    <input
                        type="text"
                        value={lonText}
                        onChange={(e) => setLonText(e.target.value)}
                        placeholder="VD: 106.700806"
                        className="w-full rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-xs font-mono outline-none focus:border-blue-500"
                    />
                </div>
                <div className="flex items-end">
                    <button
                        type="button"
                        disabled={busy}
                        onClick={() => void handleApplyManualCoords()}
                        className="w-full rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-100 disabled:opacity-60"
                    >
                        ✓ Áp dụng tọa độ &amp; tách địa chỉ
                    </button>
                </div>
            </div>

            {errorMsg && <div className="text-xs font-medium text-red-600">{errorMsg}</div>}
            {statusMsg && (
                <div className={`text-xs font-medium ${inVn || !hasCoords ? 'text-teal-700' : 'text-amber-700'}`}>
                    {statusMsg} {sourceLabel ? `(${sourceLabel})` : ''}
                </div>
            )}

            {hasCoords && (
                <div className="overflow-hidden rounded-lg border border-slate-200 bg-white">
                    <iframe
                        title="Bản đồ vị trí GPS"
                        src={buildOsmEmbedUrl(lat, lon)}
                        className="h-44 w-full border-0"
                    />
                </div>
            )}
        </div>
    );
}
