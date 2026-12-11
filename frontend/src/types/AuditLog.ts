export interface AuditLogItem {
  maNhatKy: number;
  hanhDong: string;
  nhanHanhDong: string;
  thoiGian: string;
  doiTuongTacDong?: string | null;
  maTaiKhoan?: number | null;
  tenDangNhap?: string | null;
  hoTenNguoiThucHien?: string | null;
  vaiTro?: string | null;
}

export interface LoginHistoryItem {
  maLichSu: number;
  tenDangNhap: string;
  maTaiKhoan?: number | null;
  hoTen?: string | null;
  thoiGian: string;
  diaChiIP?: string | null;
  userAgent?: string | null;
  thanhCong: boolean;
  lyDoThatBai?: string | null;
}

export interface AuditActorOption {
  maTaiKhoan: number;
  tenDangNhap: string;
  hoTen: string;
  vaiTro?: string | null;
}

export interface AuditLogFilterOptions {
  actors: AuditActorOption[];
  actions: string[];
}

export interface AuditLogFilterParams {
  maTaiKhoan?: number;
  hanhDong?: string;
  doiTuongTacDong?: string;
  tuNgay?: string;
  denNgay?: string;
  keyword?: string;
  pageIndex?: number;
  pageSize?: number;
}

export interface LoginHistoryFilterParams {
  maTaiKhoan?: number;
  tenDangNhap?: string;
  thanhCong?: boolean;
  tuNgay?: string;
  denNgay?: string;
  pageIndex?: number;
  pageSize?: number;
}

export interface PagedLogResponse<T> {
  items: T[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
