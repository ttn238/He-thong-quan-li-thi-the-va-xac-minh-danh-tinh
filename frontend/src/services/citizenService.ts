import { get, post } from './api';

export interface CitizenProfile {
    maCongDan: number;
    cccd: string;
    hoTen: string;
    ngaySinh?: string;
    gioiTinh?: string;
    queQuan?: string;
    noiThuongTru?: string;
    chieuCao?: number;
    nhomMau?: string;
    dacDiemNhanDang?: string;
    soDienThoai?: string;
    nguoiLienHeKhanCap?: string;
    sdtLienHeKhanCap?: string;
    anhChanDung?: string;
    trangThai: string;
    ngayTao: string;
}

export interface CitizenMatchResult {
    maCongDan: number;
    cccd: string;
    hoTen: string;
    gioiTinh?: string;
    tuoi?: number;
    chieuCao?: number;
    noiThuongTru?: string;
    dacDiemNhanDang?: string;
    anhChanDung?: string;
    nguoiLienHeKhanCap?: string;
    sdtLienHeKhanCap?: string;
    diemPhuHop: number;
    mucDoPhuHop: string;
    lyDoKhop: string;
}

const API_ORIGIN = import.meta.env.VITE_API_URL || 'https://localhost:7196/api/v1';

export const citizenService = {
    getAll(keyword?: string, gioiTinh?: string): Promise<CitizenProfile[]> {
        const params = new URLSearchParams();
        if (keyword?.trim()) params.set('keyword', keyword.trim());
        if (gioiTinh && gioiTinh !== 'Tất cả') params.set('gioiTinh', gioiTinh);
        const qs = params.toString();
        return get<CitizenProfile[]>(`/citizens${qs ? `?${qs}` : ''}`);
    },
    matchBody(bodyId: number): Promise<CitizenMatchResult[]> {
        return get<CitizenMatchResult[]>(`/citizens/match-body/${bodyId}`);
    },
    create(payload: Partial<CitizenProfile>): Promise<CitizenProfile> {
        return post<CitizenProfile>('/citizens', payload);
    },
    photoUrl(maCongDan: number): string {
        return `${API_ORIGIN}/citizens/${maCongDan}/photo`;
    },
};

