import { ApiClient } from './api';
import type { CompareProfileImagesResult, CreateVerificationResult, MatchRunRequest, MatchRunResult } from '../types/Identification';

export const identificationService = {
  async runMatch(request: MatchRunRequest): Promise<MatchRunResult> {
    return ApiClient.post<MatchRunResult>('/identification/match', request);
  },

  async createVerification(maDoiSanh: number): Promise<CreateVerificationResult> {
    return ApiClient.post<CreateVerificationResult>(
      `/identification/matches/${maDoiSanh}/verification`,
      { phuongPhap: 'Đối chiếu hồ sơ và hình ảnh' },
    );
  },

  async compareImages(maHoSoThiThe: number, maHoSoMatTich: number): Promise<CompareProfileImagesResult> {
    return ApiClient.post<CompareProfileImagesResult>('/identification/compare-images', {
      maHoSoThiThe,
      maHoSoMatTich,
    });
  },
};

export default identificationService;
