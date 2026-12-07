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

export type IncidentStatus = 'MoiTiepNhan' | 'DaTiepNhan' | 'YeuCauBoSung' | 'TuChoi' | 'DangXacMinh' | 'DaXuLy';

export interface IncidentTrackingHistory {
  thoiGian: string;
  trangThai: IncidentStatus;
  nhanTrangThai: string;
  tuTrangThai?: string | null;
}

export interface IncidentTrackingResult {
  maTin: string;
  tieuDe: string;
  tenLoaiTinBao: string;
  ngayTiepNhan: string;
  ngayCapNhat: string;
  trangThai: IncidentStatus;
  nhanTrangThai: string;
  phanHoiNguoiBao?: string | null;
  lichSu: IncidentTrackingHistory[];
}

export interface TrackIncidentPayload {
  maTin?: string;
  soDienThoai?: string;
}

export interface ProcessIncidentPayload {
  trangThai?: IncidentStatus;
  phanHoiNguoiBao?: string;
}

export const INCIDENT_STATUS_OPTIONS: { value: IncidentStatus; label: string }[] = [
  { value: 'MoiTiepNhan', label: 'Tiếp tục xử lý' },
  { value: 'DaTiepNhan', label: 'Đã tiếp nhận' },
  { value: 'DangXacMinh', label: 'Đang xác minh' },
  { value: 'YeuCauBoSung', label: 'Yêu cầu bổ sung' },
  { value: 'TuChoi', label: 'Từ chối tiếp nhận' },
  { value: 'DaXuLy', label: 'Hoàn tất xử lý' },
];

export const PRIORITY_OPTIONS: { value: IncidentPriority; label: string; badgeClass: string }[] = [
  { value: 'KhanCap', label: 'Cấp độ 1 — Khẩn cấp', badgeClass: 'bg-red-100 text-red-800' },
  { value: 'Cao', label: 'Cấp độ 2 — Cao', badgeClass: 'bg-amber-100 text-amber-800' },
  { value: 'BinhThuong', label: 'Cấp độ 3 — Bình thường', badgeClass: 'bg-blue-100 text-blue-800' },
  { value: 'Thap', label: 'Cấp độ 4 — Thấp', badgeClass: 'bg-slate-100 text-slate-700' },
];
