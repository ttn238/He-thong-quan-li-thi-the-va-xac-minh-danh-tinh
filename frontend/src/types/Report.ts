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

export type ReportDataset =
  | 'ThongKe'
  | 'HoSoThiThe'
  | 'HoSoNguoiMatTich'
  | 'XacMinh'
  | 'NhatKyHeThong';

export type ReportExportFormat = 'csv' | 'xlsx';

export interface ExportReportParams {
  dataset: ReportDataset;
  format: ReportExportFormat;
  year?: number;
  fromDate?: string;
  toDate?: string;
}

export interface ExportSummaryParams {
  dataset?: ReportDataset;
  year?: number;
  fromDate?: string;
  toDate?: string;
  preparedBy?: string;
  download?: boolean;
}

export interface ThematicStatisticsFilter {
  tuNgay?: string;
  denNgay?: string;
  diaBan?: string;
}

export interface CountBreakdownItem {
  key: string;
  label: string;
  count: number;
  percentage: number;
  colorHex: string;
}

export interface AreaStatisticsRow {
  diaBan: string;
  soTinBao: number;
  thiTheChuaXacDinh: number;
  thiTheDaXacDinh: number;
  nguoiMatTichDangTim: number;
  nguoiMatTichDaTimThay: number;
}

export interface UnidentifiedBodySummary {
  maHoSoThiThe: number;
  thoiGianPhatHien: string;
  diaDiem: string;
  gioiTinh: string;
  tuoiUocLuong?: number | null;
  trangThai: string;
}

export interface ThematicStatisticsData {
  tuNgay?: string | null;
  denNgay?: string | null;
  diaBan?: string | null;
  thoiGianTaoBaoCao: string;

  tongTinBao: number;
  tinBaoTheoTrangThai: CountBreakdownItem[];
  tinBaoTheoMucDoUuTien: CountBreakdownItem[];

  tongThiThe: number;
  thiTheDaXacDinh: number;
  thiTheChuaXacDinh: number;
  tyLeXacDinhDanhTinh: number;
  thiTheTheoTrangThai: CountBreakdownItem[];

  tongNguoiMatTich: number;
  matTichDaTimThay: number;
  matTichDangTimKiem: number;
  matTichCoHoSoNghiVan: number;
  matTichDaDong: number;
  tyLeTimThay: number;
  matTichTheoTrangThai: CountBreakdownItem[];

  tongCapDoiSanh: number;
  capDoiSanhChuyenXacMinh: number;
  capDoiSanhLoaiBo: number;
  tyLeDoiSanhThanhCong: number;

  tongPhienXacMinh: number;
  xacMinhKhop: number;
  xacMinhKhongKhop: number;
  xacMinhChoKetLuan: number;
  xacMinhDaDuyet: number;
  tyLeXacMinhThanhCong: number;

  thongKeTheoDiaBan: AreaStatisticsRow[];
  thiTheChuaXacDinhGanDay: UnidentifiedBodySummary[];
}
