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

export interface MissingPersonCharacteristics {
  chieuCao?: number | null;
  mauDa?: string | null;
  mauToc?: string | null;
  dauVetDacBiet: string[];
  moTaDauVet?: string | null;
  trangPhucVatDung?: string | null;
  ghiChuThem?: string | null;
}

export interface RelativeInputPayload {
  maNguoiThan?: number | null;
  hoTen: string;
  quanHe?: string | null;
  soDienThoai?: string | null;
  diaChi?: string | null;
}

export interface SaveMissingPersonPayload {
  hoTen: string;
  ngaySinh?: string | null;
  gioiTinh?: string | null;
  thoiGianMatTich?: string | null;
  noiMatTich?: string | null;
  chieuCao?: number | null;
  dacDiemNhanDang?: string | null;
  dacDiemChiTiet?: MissingPersonCharacteristics | null;
  nguoiThans: RelativeInputPayload[];
}

export interface UpdateCharacteristicsPayload {
  chieuCao?: number | null;
  dacDiemNhanDang?: string | null;
  dacDiemChiTiet?: MissingPersonCharacteristics | null;
}

export const SKIN_TONE_OPTIONS = [
  'Sáng',
  'Trung bình / Vàng',
  'Ngăm đen',
  'Tái nhợt',
  'Khác',
] as const;

export const HAIR_COLOR_OPTIONS = [
  'Đen',
  'Đen bạc / Hoa râm',
  'Bạc trắng',
  'Nâu',
  'Vàng / Nhuộm',
  'Hói / Ít tóc',
  'Khác',
] as const;

export const SPECIAL_MARK_TAGS = [
  'Vết sẹo',
  'Nốt ruồi',
  'Vết xăm',
  'Vết bớt',
  'Dị tật',
  'Răng giả',
  'Khác',
] as const;

export function formatMissingCharacteristicsText(c?: MissingPersonCharacteristics | null): string {
  if (!c) return '';
  const parts: string[] = [];
  if (c.chieuCao != null && !Number.isNaN(c.chieuCao) && c.chieuCao > 0) {
    parts.push(`Chiều cao: ${c.chieuCao} cm`);
  }
  if (c.mauDa?.trim()) parts.push(`Màu da: ${c.mauDa.trim()}`);
  if (c.mauToc?.trim()) parts.push(`Màu tóc: ${c.mauToc.trim()}`);
  if (c.dauVetDacBiet?.length) parts.push(`Dấu vết đặc biệt: ${c.dauVetDacBiet.join(', ')}`);
  if (c.moTaDauVet?.trim()) parts.push(`Mô tả dấu vết: ${c.moTaDauVet.trim()}`);
  if (c.trangPhucVatDung?.trim()) parts.push(`Trang phục/Vật dụng: ${c.trangPhucVatDung.trim()}`);
  if (c.ghiChuThem?.trim()) parts.push(`Ghi chú: ${c.ghiChuThem.trim()}`);
  return parts.join(' | ');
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
  chieuCao?: number | null;
  dacDiemNhanDang?: string | null;
  dacDiemChiTiet?: MissingPersonCharacteristics | null;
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
  DangTimKiem: 'Đang tiếp nhận & tìm kiếm',
  CoHoSoNghiVan: 'Đang đối chiếu thông tin',
  DaTimThay: 'Đã hoàn tất xác minh',
  DaXacDinh: 'Đã cập nhật thông tin',
  DaDong: 'Đã đóng hồ sơ',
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
  tuoiUocTinh?: number | null;
  gioiTinh?: string;
  thoiGianMatTich?: string;
  noiMatTich?: string;
  trangThai: string;
  chieuCao?: number | null;
  dacDiemNhanDang?: string;
  dacDiemChiTiet?: MissingPersonCharacteristics | null;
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
  { value: 'DangTimKiem', label: 'Đang tiếp nhận & tìm kiếm', color: '#2563eb' },
  { value: 'CoHoSoNghiVan', label: 'Đang đối chiếu thông tin', color: '#d97706' },
  { value: 'DaTimThay', label: 'Đã hoàn tất xác minh', color: '#16a34a' },
  { value: 'DaDong', label: 'Đã đóng hồ sơ', color: '#6b7280' },
];
