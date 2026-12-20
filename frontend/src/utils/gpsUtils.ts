export interface WebGpsLocationResult {
    latitude: number;
    longitude: number;
    accuracyMeters?: number;
    source: 'BrowserGps' | 'IpGeolocation' | 'Geocoding' | 'Manual';
    tinhThanh?: string;
    quanHuyen?: string;
    xaPhuong?: string;
    diaChiCuThe?: string;
    displayName?: string;
}

export function isValidCoordinate(lat: number, lon: number): boolean {
    return (
        Number.isFinite(lat) &&
        Number.isFinite(lon) &&
        lat >= -90 &&
        lat <= 90 &&
        lon >= -180 &&
        lon <= 180 &&
        !(Math.abs(lat) < 1e-9 && Math.abs(lon) < 1e-9)
    );
}

export function isInVietnamBounds(lat: number, lon: number): boolean {
    return lat >= 8.15 && lat <= 23.45 && lon >= 102.1 && lon <= 109.55;
}

export function formatGpsTag(lat: number, lon: number): string {
    return `[GPS: ${lat.toFixed(6)}, ${lon.toFixed(6)}]`;
}

export function appendOrReplaceGpsTag(
    address: string | undefined | null,
    lat: number,
    lon: number,
    maxLength = 255,
): string {
    const clean = (address ?? '')
        .replace(/\s*\[GPS:\s*-?\d+(?:\.\d+)?\s*,\s*-?\d+(?:\.\d+)?\s*\]/gi, '')
        .trim();
    const tag = formatGpsTag(lat, lon);
    if (!clean) return tag;
    const combined = `${clean} ${tag}`;
    if (combined.length <= maxLength) return combined;
    const keep = Math.max(0, maxLength - tag.length - 1);
    return `${clean.slice(0, keep).trimEnd()} ${tag}`;
}

export function tryExtractGpsTag(text: string | undefined | null): { lat: number; lon: number } | null {
    if (!text) return null;
    const m = text.match(/\[GPS:\s*(-?\d+(?:\.\d+)?)\s*,\s*(-?\d+(?:\.\d+)?)\s*\]/i);
    if (!m) return null;
    const lat = Number(m[1]);
    const lon = Number(m[2]);
    return isValidCoordinate(lat, lon) ? { lat, lon } : null;
}

export function buildOsmEmbedUrl(lat: number, lon: number, delta = 0.008): string {
    const left = (lon - delta).toFixed(6);
    const bottom = (lat - delta).toFixed(6);
    const right = (lon + delta).toFixed(6);
    const top = (lat + delta).toFixed(6);
    return `https://www.openstreetmap.org/export/embed.html?bbox=${left}%2C${bottom}%2C${right}%2C${top}&layer=mapnik&marker=${lat.toFixed(6)}%2C${lon.toFixed(6)}`;
}

export function buildGoogleMapsUrl(lat: number, lon: number): string {
    return `https://www.google.com/maps?q=${lat.toFixed(6)},${lon.toFixed(6)}`;
}

interface NominatimAddress {
    city?: string;
    state?: string;
    province?: string;
    county?: string;
    district?: string;
    city_district?: string;
    suburb?: string;
    quarter?: string;
    village?: string;
    town?: string;
    road?: string;
    house_number?: string;
}

function mapAddressParts(addr: NominatimAddress | undefined, displayName?: string) {
    const tinhThanh = addr?.city || addr?.state || addr?.province || '';
    const quanHuyen = addr?.city_district || addr?.district || addr?.county || '';
    const xaPhuong = addr?.suburb || addr?.quarter || addr?.village || addr?.town || '';
    const street = [addr?.house_number, addr?.road].filter(Boolean).join(' ').trim();
    return {
        tinhThanh: tinhThanh || undefined,
        quanHuyen: quanHuyen || undefined,
        xaPhuong: xaPhuong || undefined,
        diaChiCuThe: street || displayName || undefined,
    };
}

export async function reverseGeocode(lat: number, lon: number): Promise<Partial<WebGpsLocationResult>> {
    try {
        const url = `https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=${lat.toFixed(6)}&lon=${lon.toFixed(6)}&addressdetails=1&accept-language=vi`;
        const res = await fetch(url);
        if (!res.ok) return {};
        const data = (await res.json()) as { display_name?: string; address?: NominatimAddress };
        return {
            displayName: data.display_name,
            ...mapAddressParts(data.address, data.display_name),
        };
    } catch {
        return {};
    }
}

export async function forwardGeocodeAddress(query: string): Promise<WebGpsLocationResult> {
    const q = query.trim();
    if (!q) throw new Error('Vui lòng nhập địa chỉ để tìm tọa độ.');

    const url = `https://nominatim.openstreetmap.org/search?format=jsonv2&addressdetails=1&countrycodes=vn&limit=1&accept-language=vi&q=${encodeURIComponent(q)}`;
    const res = await fetch(url);
    if (!res.ok) throw new Error('Không thể kết nối dịch vụ bản đồ Nominatim.');

    const list = (await res.json()) as Array<{
        lat: string;
        lon: string;
        display_name?: string;
        address?: NominatimAddress;
    }>;

    if (!Array.isArray(list) || list.length === 0) {
        throw new Error('Không tìm thấy tọa độ phù hợp tại Việt Nam cho địa chỉ này.');
    }

    const first = list[0];
    const latitude = Number(first.lat);
    const longitude = Number(first.lon);
    if (!isValidCoordinate(latitude, longitude)) {
        throw new Error('Tọa độ trả về không hợp lệ.');
    }

    return {
        latitude,
        longitude,
        source: 'Geocoding',
        displayName: first.display_name,
        ...mapAddressParts(first.address, first.display_name),
    };
}

function getBrowserGeolocation(): Promise<{ lat: number; lon: number; accuracy?: number } | null> {
    return new Promise((resolve) => {
        if (typeof navigator === 'undefined' || !navigator.geolocation) {
            resolve(null);
            return;
        }
        navigator.geolocation.getCurrentPosition(
            (pos) => {
                const lat = pos.coords.latitude;
                const lon = pos.coords.longitude;
                if (isValidCoordinate(lat, lon)) {
                    resolve({ lat, lon, accuracy: pos.coords.accuracy });
                } else {
                    resolve(null);
                }
            },
            () => resolve(null),
            { enableHighAccuracy: true, timeout: 8000, maximumAge: 15000 },
        );
    });
}

async function getIpGeolocation(): Promise<{ lat: number; lon: number } | null> {
    try {
        const res = await fetch('https://ipwho.is/');
        if (!res.ok) return null;
        const data = (await res.json()) as { success?: boolean; latitude?: number; longitude?: number };
        if (data.success === false) return null;
        if (typeof data.latitude === 'number' && typeof data.longitude === 'number' && isValidCoordinate(data.latitude, data.longitude)) {
            return { lat: data.latitude, lon: data.longitude };
        }
        return null;
    } catch {
        return null;
    }
}

export async function getCurrentLocationWithFallback(): Promise<WebGpsLocationResult> {
    const browserPos = await getBrowserGeolocation();
    let result: WebGpsLocationResult | null = null;

    if (browserPos) {
        result = {
            latitude: browserPos.lat,
            longitude: browserPos.lon,
            accuracyMeters: browserPos.accuracy,
            source: 'BrowserGps',
        };
    } else {
        const ipPos = await getIpGeolocation();
        if (ipPos) {
            result = {
                latitude: ipPos.lat,
                longitude: ipPos.lon,
                source: 'IpGeolocation',
            };
        }
    }

    if (!result) {
        throw new Error('Không thể lấy tọa độ GPS từ trình duyệt hoặc IP. Vui lòng cấp quyền Vị trí hoặc tìm theo địa chỉ.');
    }

    const rev = await reverseGeocode(result.latitude, result.longitude);
    return { ...result, ...rev };
}
