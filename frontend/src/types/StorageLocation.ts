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


export interface StorageZone {
  khu: string;
  tongSoTu: number;
  tongSoNgan: number;
  tongSucChua: number;
  dangChua: number;
  conTrong: number;
  tiLeLapDay: number;
  daDay: boolean;
  mucDoCanhBao: 'BinhThuong' | 'CanhBao' | 'DaDay';
  canhBao: string;
  mauCanhBao: string;
  danhSachTu: string[];
}

export interface MortuarySummary {
  tongSoKhuVuc: number;
  tongSoTu: number;
  tongSoNgan: number;
  tongSucChua: number;
  soLuongThiTheDangLuuGiu: number;
  soNganDangDung: number;
  soNganConTrong: number;
  soChoConTrong: number;
  tiLeLapDay: number;
  daDay: boolean;
  mucDoCanhBao: 'BinhThuong' | 'CanhBao' | 'DaDay';
  mauCanhBao: string;
  thoiGianCapNhat: string;
  chiTietTheoKhu: StorageZone[];
}

export interface MoveStorageRequest {
  maHoSoThiThe: number;
  maViTriMoi: number;
  lyDoDiChuyen: string;
}

export interface MoveStorageResult {
  maHoSoThiThe: number;
  maViTriCu?: number | null;
  viTriCuHienThi: string;
  maViTriMoi: number;
  viTriMoiHienThi: string;
  lyDoDiChuyen: string;
  thoiGianDiChuyen: string;
  message: string;
}

export interface StorageMapOccupant {
  maHoSoThiThe: number;
  thoiGianTiepNhan: string;
}

export interface StorageMapCompartment {
  maViTri: number;
  khu: string;
  tu: string;
  ngan: string;
  sucChua: number;
  dangChua: number;
  conTrong: number;
  trangThaiViTri: string;
  mucDo: 'Trong' | 'MotPhan' | 'DaDay';
  mauSac: string;
  thiTheDangLuuGiu: StorageMapOccupant[];
}

export interface StorageMap {
  danhSachKhu: string[];
  danhSachTu: string[];
  khuDangChon?: string | null;
  tuDangChon?: string | null;
  danhSachNgan: StorageMapCompartment[];
  thoiGianCapNhat: string;
}

export interface ReceiveBodyNewProfileInput {
  thoiGianPhatHien: string;
  diaDiem: string;
  gioiTinh: 'Nam' | 'Nu' | 'Khac' | 'KhongXacDinh';
  tuoiUocLuong?: number | null;
  chieuCao?: number | null;
  dacDiemCoThe?: string | null;
  maTinBao?: number | null;
}

export interface ReceiveBodyRequest {
  maHoSoThiThe?: number | null;
  maViTri: number;
  ghiChu?: string | null;
  hoSoMoi?: ReceiveBodyNewProfileInput | null;
}

export interface ReceiveBodyResult {
  maHoSoThiThe: number;
  maViTri: number;
  khu: string;
  tu: string;
  ngan: string;
  viTriHienThi: string;
  trangThaiHoSo: string;
  nhanTrangThai: string;
  thoiGianTiepNhan: string;
  nguoiTiepNhanId: number;
  ghiChu?: string | null;
  daTaoHoSoMoi: boolean;
  message: string;
}
