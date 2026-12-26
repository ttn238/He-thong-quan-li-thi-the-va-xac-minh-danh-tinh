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
  coQuanGanNhat?: string | null;
  khoangCachKm?: number | null;
  coQuanTiepNhan?: {
    maCoQuan?: number;
    tenDonVi?: string | null;
    tenCoQuan?: string | null;
    soDienThoai?: string | null;
    khoangCachKm?: number | null;
  } | null;
}

export interface SubmitEmergencyPayload {
  lat?: number | null;
  lng?: number | null;
  diaDiem?: string;
  noiDung?: string;
  soDienThoaiNguoiBao?: string;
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

export type IncidentSource = 'NguoiDan' | 'CanBo';

export interface IncidentListFilterParams {
  keyword?: string;
  maLoaiTinBao?: number;
  nguonTin?: string;
  mucDoUuTien?: string;
  trangThai?: string;
  page?: number;
  pageSize?: number;
}

export interface IncidentListItem {
  maTinBao: number;
  maTin: string;
  maLoaiTinBao: number;
  tenLoaiTinBao: string;
  tieuDe: string;
  diaDiem: string;
  thoiGianXayRa: string;
  nguonTin: IncidentSource | string;
  nhanNguonTin: string;
  hoTenNguoiBao?: string | null;
  soDienThoaiNguoiBao?: string | null;
  mucDoUuTien: IncidentPriority | string;
  nhanMucDoUuTien: string;
  trangThai: IncidentStatus | string;
  nhanTrangThai: string;
  ngayTiepNhan: string;
  ngayCapNhat: string;
}

export interface PagedIncidentResult {
  items: IncidentListItem[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
  totalPages: number;
}

export interface IncidentAttachment {
  maHinhAnh?: number | null;
  maTep?: number | null;
  tenFile: string;
  duongDan: string;
  loaiTep: string;
  kichThuoc?: number | null;
  moTa?: string | null;
  thoiGianTaiLen: string;
  laHinhAnh: boolean;
}

export interface IncidentDetail {
  maTinBao: number;
  maTin: string;
  maLoaiTinBao: number;
  tenLoaiTinBao: string;
  tieuDe: string;
  noiDung: string;
  thoiGianXayRa: string;
  diaDiem: string;
  nguonTin: IncidentSource | string;
  nhanNguonTin: string;
  hoTenNguoiBao?: string | null;
  soDienThoaiNguoiBao?: string | null;
  emailNguoiBao?: string | null;
  maTaiKhoanTiepNhan?: number | null;
  mucDoUuTien: IncidentPriority | string;
  nhanMucDoUuTien: string;
  trangThai: IncidentStatus | string;
  nhanTrangThai: string;
  ghiChuXuLy?: string | null;
  phanHoiNguoiBao?: string | null;
  ngayTiepNhan: string;
  ngayCapNhat: string;
  tepDinhKem: IncidentAttachment[];
  lichSu: IncidentTrackingHistory[];
}

export const INCIDENT_SOURCE_OPTIONS: { value: IncidentSource; label: string }[] = [
  { value: 'NguoiDan', label: 'Người dân' },
  { value: 'CanBo', label: 'Cán bộ' },
];

export const INCIDENT_FILTER_STATUS_OPTIONS: { value: IncidentStatus; label: string; badgeClass: string }[] = [
  { value: 'MoiTiepNhan', label: 'Mới tiếp nhận', badgeClass: 'bg-sky-100 text-sky-800 border-sky-200' },
  { value: 'DaTiepNhan', label: 'Đã tiếp nhận', badgeClass: 'bg-blue-100 text-blue-800 border-blue-200' },
  { value: 'YeuCauBoSung', label: 'Yêu cầu bổ sung', badgeClass: 'bg-orange-100 text-orange-800 border-orange-200' },
  { value: 'TuChoi', label: 'Từ chối', badgeClass: 'bg-red-100 text-red-800 border-red-200' },
  { value: 'DangXacMinh', label: 'Đang xác minh', badgeClass: 'bg-amber-100 text-amber-800 border-amber-200' },
  { value: 'DaXuLy', label: 'Đã xử lý', badgeClass: 'bg-emerald-100 text-emerald-800 border-emerald-200' },
];

export const PRIORITY_OPTIONS: { value: IncidentPriority; label: string; badgeClass: string }[] = [
  { value: 'KhanCap', label: 'Cấp độ 1 — Khẩn cấp', badgeClass: 'bg-red-100 text-red-800' },
  { value: 'Cao', label: 'Cấp độ 2 — Cao', badgeClass: 'bg-amber-100 text-amber-800' },
  { value: 'BinhThuong', label: 'Cấp độ 3 — Bình thường', badgeClass: 'bg-blue-100 text-blue-800' },
  { value: 'Thap', label: 'Cấp độ 4 — Thấp', badgeClass: 'bg-slate-100 text-slate-700' },
];
