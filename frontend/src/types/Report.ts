export interface MonthlyTrendPoint {
  thang: number;
  nhanThang: string;
  soTinBao: number;
  soThiTheTiepNhan: number;
  soXacMinhThanhCong: number;
}

export interface BodyStatusSlice {
  trangThai: string;
  nhanTrangThai: string;
  soLuong: number;
  tyLePhanTram: number;
  mauHex: string;
}

export interface ZoneOccupancyBar {
  khu: string;
  tongSucChua: number;
  dangChua: number;
  conTrong: number;
  tyLeLapDay: number;
}

export interface DashboardChartsData {
  nam: number;
  tongTinBaoNam: number;
  tongThiTheNam: number;
  tongXacMinhThanhCongNam: number;
  tongHoSoThiThe: number;
  thongKeTheoThang: MonthlyTrendPoint[];
  phanBoTrangThaiThiThe: BodyStatusSlice[];
  congSuatTheoKhu: ZoneOccupancyBar[];
}

export interface DashboardPendingTask {
  loai: 'XAC_MINH' | 'TIN_BAO' | 'THI_THE' | string;
  tieuDe: string;
  moTa: string;
  trangThai: string;
  mucDoUuTien: string;
  thoiGian: string;
  targetRoute: string;
}

export interface OfficerDashboardSummary {
  tinBaoChoTiepNhan: number;
  thiTheDangXuLy: number;
  matTichDangTim: number;
  thiTheDaXacDinh: number;
  tongThiThe: number;
  viTriTrong: number;
  xacMinhChoDuyet: number;
  thoiGianCapNhat: string;
  congViecCanXuLy: DashboardPendingTask[];
}
