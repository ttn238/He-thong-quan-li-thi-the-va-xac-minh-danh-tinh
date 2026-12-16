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

export interface CompareProfileImagesResult {
  maHoSoThiThe: number;
  maHoSoMatTich: number;
  bodyImageId: number;
  missingImageId: number;
  similarityScore: number;
  cosineSimilarity: number;
  euclideanDistance: number;
  isMatch: boolean;
  confidence: number;
  matchLevel: string;
  faceDetectedA: boolean;
  faceDetectedB: boolean;
  embeddingDim: number;
  modelName: string;
}

export interface CombinedMatchScoreResult {
  maDoiSanh?: number | null;
  maHoSoThiThe?: number | null;
  maHoSoMatTich?: number | null;
  diemThongTinCaNhan?: number | null;
  diemHinhAnh?: number | null;
  diemDacDiemNhanDang?: number | null;
  diemDiaDiem?: number | null;
  diemThoiGian?: number | null;
  diemDoiSanh?: number | null;
  mucDoPhuHop?: string | null;
  tieuChi?: string | null;
  daCapNhatDoiSanh: boolean;
}
