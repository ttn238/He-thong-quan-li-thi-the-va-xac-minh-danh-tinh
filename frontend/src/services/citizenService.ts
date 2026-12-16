import { ApiClient, get, post } from './api';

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
    getAll(keyword?: string, gioiTinh?: string, trangThai?: string): Promise<CitizenProfile[]> {
        const params = new URLSearchParams();
        if (keyword?.trim()) params.set('keyword', keyword.trim());
        if (gioiTinh && gioiTinh !== 'Tất cả') params.set('gioiTinh', gioiTinh);
        if (trangThai && trangThai !== 'Tất cả') params.set('trangThai', trangThai);
        const qs = params.toString();
        return get<CitizenProfile[]>(`/citizens${qs ? `?${qs}` : ''}`);
    },
    getById(id: number): Promise<CitizenProfile> {
        return get<CitizenProfile>(`/citizens/${id}`);
    },
    matchBody(bodyId: number): Promise<CitizenMatchResult[]> {
        return get<CitizenMatchResult[]>(`/citizens/match-body/${bodyId}`);
    },
    create(payload: Partial<CitizenProfile>): Promise<CitizenProfile> {
        return post<CitizenProfile>('/citizens', payload);
    },
    getPhotoBlob(maCongDan: number): Promise<Blob> {
        return ApiClient.getBlob(`/citizens/${maCongDan}/photo`);
    },
    photoUrl(maCongDan: number): string {
        return `${API_ORIGIN}/citizens/${maCongDan}/photo`;
    },
};

