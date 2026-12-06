export interface StorageLocation {
  maViTri: number;
  khu: string;
  tu: string;
  ngan: string;
  sucChua: number;
  viTriDayDu?: string;
}

export interface CreateStorageLocationPayload {
  khu: string;
  tu: string;
  ngan: string;
  sucChua: number;
}

export interface UpdateStorageLocationPayload {
  khu: string;
  tu: string;
  ngan: string;
  sucChua: number;
}

export interface StorageLocationFilterParams {
  keyword?: string;
  khu?: string;
  tu?: string;
  pageIndex?: number;
  pageSize?: number;
}

export interface PagedStorageLocationResult {
  items: StorageLocation[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface StorageMovementItem {
  maLichSu: number;
  maHoSoThiThe: number;
  maViTri: number;
  khu: string;
  tu: string;
  ngan: string;
  viTriDayDu?: string;
  thoiGianVao: string;
  thoiGianRa?: string | null;
  maTaiKhoan?: number | null;
  nguoiThaoTac: string;
  lyDo: string;
  laViTriHienTai: boolean;
}

export interface StorageLocationAvailability {
  maViTri: number;
  khu: string;
  tu: string;
  ngan: string;
  sucChua: number;
  dangChua: number;
  conTrong: number;
  trangThaiViTri: string;
  viTriDayDu?: string;
  hienThiDropdown?: string;
}

export interface StorageCapacityCheck {
  maViTri: number;
  khu: string;
  tu: string;
  ngan: string;
  sucChua: number;
  dangChua: number;
  conTrong: number;
  trangThaiViTri: string;
  conCho: boolean;
  thongBao: string;
}

export interface AvailableStorageLocation {
  maViTri: number;
  khu: string;
  tu: string;
  ngan: string;
  sucChua: number;
  dangChua: number;
  conTrong: number;
  trangThaiViTri: string;
  viTriDayDu?: string;
  sucChuaHienThi?: string;
  nhanTrangThai?: string;
  hienThiChon?: string;
}

export interface AssignStorageLocationPayload {
  maHoSoThiThe: number;
  maViTri: number;
}

export interface AssignStorageLocationResult {
  maHoSoThiThe: number;
  maViTri: number;
  khu: string;
  tu: string;
  ngan: string;
  sucChua: number;
  viTriDayDu: string;
  trangThaiTruoc: string;
  trangThaiSau: string;
  nhanTrangThaiTruoc: string;
  nhanTrangThaiSau: string;
  tuDongChuyenTrangThai: boolean;
  thoiGianXep: string;
  thongBao: string;
}
