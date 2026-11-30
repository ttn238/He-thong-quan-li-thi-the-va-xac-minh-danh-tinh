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
