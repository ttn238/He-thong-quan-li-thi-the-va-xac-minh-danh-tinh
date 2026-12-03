export type IncidentPriority = 'KhanCap' | 'Cao' | 'BinhThuong' | 'Thap';

export interface IncidentType {
  maLoaiTinBao: number;
  tenLoaiTinBao: string;
}

export interface SubmitIncidentPayload {
  maLoaiTinBao: number;
  tieuDe: string;
  noiDung: string;
  thoiGianXayRa: string;
  diaDiem: string;
  tinhThanh?: string;
  quanHuyen?: string;
  xaPhuong?: string;
  hoTenNguoiBao?: string;
  soDienThoaiNguoiBao?: string;
  mucDoUuTien: IncidentPriority;
  anDanh: boolean;
}

export interface SubmitIncidentResult {
  maTinBao: number;
  maTin: string;
  tieuDe: string;
  diaDiem: string;
  thoiGianXayRa: string;
  mucDoUuTien: string;
  soAnhDaTaiLen: number;
  thongBao: string;
}

export const PRIORITY_OPTIONS: { value: IncidentPriority; label: string; badgeClass: string }[] = [
  { value: 'KhanCap', label: 'Cấp độ 1 — Khẩn cấp', badgeClass: 'bg-red-100 text-red-800' },
  { value: 'Cao', label: 'Cấp độ 2 — Cao', badgeClass: 'bg-amber-100 text-amber-800' },
  { value: 'BinhThuong', label: 'Cấp độ 3 — Bình thường', badgeClass: 'bg-blue-100 text-blue-800' },
  { value: 'Thap', label: 'Cấp độ 4 — Thấp', badgeClass: 'bg-slate-100 text-slate-700' },
];
