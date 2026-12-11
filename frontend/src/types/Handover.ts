export interface HandoverRelative {
  maNguoiThan: number;
  hoTen: string;
  quanHe?: string | null;
  soDienThoai?: string | null;
  diaChi?: string | null;
  maHoSoMatTich: number;
}

export interface HandoverEligibleCase {
  maXacMinh: number;
  maHoSoThiThe: number;
  maHoSoMatTich: number;
  hoTenNguoiMatTich: string;
  trangThaiThiThe: string;
  thoiGianDuyet?: string | null;
  viTriLuuTruHienThi?: string | null;
  danhSachNguoiThan: HandoverRelative[];
}

export interface HandoverItem {
  maBanGiao: number;
  thoiGian: string;
  diaDiem?: string | null;
  trangThai: string;
  nhanTrangThai: string;
  mauTrangThai: string;
  mauChuTrangThai: string;
  maXacMinh: number;
  trangThaiXacMinh?: string | null;
  maHoSoThiThe?: number | null;
  trangThaiThiThe?: string | null;
  nhanTrangThaiThiThe?: string | null;
  maHoSoMatTich?: number | null;
  hoTenNguoiMatTich?: string | null;
  maNguoiThan: number;
  hoTenNguoiThan?: string | null;
  quanHeNguoiThan?: string | null;
  soDienThoaiNguoiThan?: string | null;
  maNguoiGiao: number;
  hoTenNguoiGiao?: string | null;
  donViNguoiGiao?: string | null;
  maViTriHienTai?: number | null;
  viTriLuuTruHienThi?: string | null;
  buocTiepTheoHopLe: string[];
}

export interface PagedHandoverResult {
  items: HandoverItem[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
  totalPages: number;
}

export interface CreateHandoverPayload {
  maXacMinh: number;
  maNguoiThan: number;
  maNguoiGiao: number;
  diaDiem?: string;
}

export type HandoverStepCode = 'KIEMTRA' | 'GIAO' | 'XACNHAN' | 'HUY';
