export type MissingPersonStatus = 'DangTimKiem' | 'CoHoSoNghiVan' | 'DaTimThay' | 'DaXacDinh' | 'DaDong';

export interface MissingPersonRelative {
  maNguoiThan: number;
  maHoSoMatTich: number;
  hoTen: string;
  quanHe?: string | null;
  soDienThoai?: string | null;
  diaChi?: string | null;
}

export interface MissingPersonImage {
  maHinhAnh: number;
  tenGoc: string;
  duongDan: string;
  loaiHinhAnh: string;
  dinhDang: string;
  kichThuoc: number;
  kichThuocHienThi?: string;
  laNhayCam: boolean;
  moTa?: string | null;
  thoiGianTaiLen: string;
  nguoiTaiLen: string;
}

export interface MissingPersonMatch {
  maDoiSanh: number;
  maHoSoThiThe: number;
  maHoSoMatTich: number;
  hoTenNguoiMatTich: string;
  diemDoiSanh?: number | null;
  diemHienThi?: string;
  mucDoPhuHop?: string | null;
  nhanMucDoPhuHop?: string;
  trangThai: string;
  nhanTrangThai?: string;
  tieuChi?: string | null;
  thoiGianYeuCau: string;
  nguoiYeuCau?: string | null;
}

export interface MissingPersonDetail {
  maHoSoMatTich: number;
  hoTen: string;
  ngaySinh?: string | null;
  tuoiUocTinh?: number | null;
  gioiTinh?: string | null;
  nhanGioiTinh?: string;
  thoiGianMatTich?: string | null;
  noiMatTich?: string | null;
  dacDiemNhanDang?: string | null;
  maNguoiTao?: number | null;
  trangThai: MissingPersonStatus | string;
  nhanTrangThai?: string;
  mauTrangThai?: string;
  mauChuTrangThai?: string;
  nguoiThan: MissingPersonRelative[];
  hinhAnh: MissingPersonImage[];
  ketQuaDoiSanh: MissingPersonMatch[];
  coQuyenXemHinhAnh: boolean;
  coQuyenXemDoiSanh: boolean;
}

export const MISSING_STATUS_LABELS: Record<string, string> = {
  DangTimKiem: 'Đang tìm kiếm',
  CoHoSoNghiVan: 'Có hồ sơ nghi vấn',
  DaTimThay: 'Đã tìm thấy',
  DaXacDinh: 'Đã xác định',
  DaDong: 'Đã đóng',
};

export const MISSING_STATUS_BADGES: Record<string, string> = {
  DangTimKiem: 'bg-blue-100 text-blue-800 border-blue-200',
  CoHoSoNghiVan: 'bg-amber-100 text-amber-800 border-amber-200',
  DaTimThay: 'bg-emerald-100 text-emerald-800 border-emerald-200',
  DaXacDinh: 'bg-emerald-100 text-emerald-800 border-emerald-200',
  DaDong: 'bg-slate-200 text-slate-700 border-slate-300',
};
export interface Relative {
  maNguoiThan: number;
  hoTen: string;
  quanHe?: string;
  soDienThoai?: string;
  diaChi?: string;
  maHoSoMatTich: number;
}

export interface MissingPerson {
  maHoSoMatTich: number;
  hoTen: string;
  ngaySinh?: string;
  gioiTinh?: string;
  thoiGianMatTich?: string;
  noiMatTich?: string;
  trangThai: string;
  dacDiemNhanDang?: string;
  maNguoiTao?: number;
  nhanTrangThai: string;
  mauTrangThai: string;
  nguoiThans: Relative[];
}

export interface MissingPersonFilterParams {
  keyword?: string;
  gioiTinh?: string;
  trangThai?: string;
  tuTuoi?: number;
  denTuoi?: number;
  tuNgay?: string;
  denNgay?: string;
  noiMatTich?: string;
  page?: number;
  pageSize?: number;
  sortBy?: string;
  sortDescending?: boolean;
}

export interface PagedMissingPersonResult {
  items: MissingPerson[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
  totalPages: number;
}

export const GENDER_OPTIONS = [
  { value: '', label: '-- Tất cả giới tính --' },
  { value: 'Nam', label: 'Nam' },
  { value: 'Nu', label: 'Nữ' },
  { value: 'Khac', label: 'Khác' },
];

export const STATUS_OPTIONS = [
  { value: '', label: '-- Tất cả trạng thái --', color: '#6b7280' },
  { value: 'DangTimKiem', label: 'Đang tìm kiếm', color: '#2563eb' },
  { value: 'CoHoSoNghiVan', label: 'Có hồ sơ nghi vấn', color: '#d97706' },
  { value: 'DaTimThay', label: 'Đã tìm thấy', color: '#16a34a' },
  { value: 'DaDong', label: 'Đã đóng hồ sơ', color: '#6b7280' },
];
