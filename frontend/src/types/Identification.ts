export interface MatchCandidate {
  maDoiSanh: number;
  maHoSoThiThe: number;
  maHoSoMatTich: number;
  hoTen: string;
  diemDoiSanh?: number | null;
  mucDoPhuHop?: string | null;
  nhanMucDoPhuHop: string;
  trangThai: string;
  tieuChi?: string | null;
}

export interface MatchRunResult {
  maHoSoThiThe: number;
  tongUngVien: number;
  diemToiThieu: number;
  thoiGianChay: string;
  ungVien: MatchCandidate[];
}

export interface MatchRunRequest {
  maHoSoThiThe: number;
  diemToiThieu?: number;
}

export interface CreateVerificationResult {
  maXacMinh: number;
  maDoiSanh: number;
  maHoSoThiThe: number;
  maHoSoMatTich: number;
  message: string;
}
