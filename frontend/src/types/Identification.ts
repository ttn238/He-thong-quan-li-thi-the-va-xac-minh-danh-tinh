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
