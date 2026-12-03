export interface VerificationHistoryItem {
  maXacMinh: number;
  phuongPhap?: string | null;
  thoiGianXacMinh: string;
  trangThaiXacMinh: string;
  nhanTrangThaiXacMinh?: string;
  ketQua?: string | null;
  nhanKetQua?: string;
  nhanXet?: string | null;
  mucDoChacChan?: number | null;
  mucDoChacChanHienThi?: string;
  bangChung?: string | null;
  maTaiKhoanThucHien: number;
  nguoiThucHien: string;

  maDoiSanh: number;
  maHoSoThiThe: number;
  maHoSoMatTich: number;
  hoTenNguoiMatTich: string;
  diemDoiSanh?: number | null;
  diemDoiSanhHienThi?: string;
  mucDoPhuHop?: string | null;
  trangThaiDoiSanh: string;
  tieuChiDoiSanh?: string | null;
  thoiGianDoiSanh: string;
  nguoiYeuCauDoiSanh?: string | null;

  maPheDuyet?: number | null;
  thoiGianPheDuyet?: string | null;
  trangThaiPheDuyet?: string | null;
  nhanTrangThaiPheDuyet?: string;
  yKienPheDuyet?: string | null;
  maNguoiDuyet?: number | null;
  nguoiDuyet?: string | null;
}

export interface VerificationAuditEntry {
  maNhatKy: number;
  thoiGian: string;
  hanhDong: string;
  doiTuongTacDong: string;
  maTaiKhoan?: number | null;
  nguoiThaoTac: string;
  loaiSuKien?: string;
}

export interface VerificationHistoryResult {
  maHoSoThiThe?: number | null;
  maHoSoMatTich?: number | null;
  tongSoPhien: number;
  soPhienDaDuyet: number;
  soPhienChoDuyet: number;
  soPhienTuChoi: number;
  phienXacMinh: VerificationHistoryItem[];
  nhatKyLienQuan: VerificationAuditEntry[];
}

export const VERIFICATION_STATUS_BADGES: Record<string, string> = {
  DangXacMinh: 'bg-blue-100 text-blue-800 border-blue-200',
  ChoDuyet: 'bg-amber-100 text-amber-800 border-amber-200',
  DaDuyet: 'bg-emerald-100 text-emerald-800 border-emerald-200',
  TuChoiDuyet: 'bg-red-100 text-red-800 border-red-200',
  KhongPhuHop: 'bg-slate-200 text-slate-700 border-slate-300',
};
