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
