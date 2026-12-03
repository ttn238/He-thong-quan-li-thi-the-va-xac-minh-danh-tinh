import { ApiClient } from './api';
import type { VerificationHistoryResult } from '../types/Verification';

export const verificationService = {
  /**
   * Tra cứu lịch sử xác minh tổng hợp (Task 9.10)
   * GET /api/v1/verifications/history
   */
  async getHistory(params?: {
    maHoSoThiThe?: number;
    maHoSoMatTich?: number;
  }): Promise<VerificationHistoryResult> {
    const query = new URLSearchParams();
    if (params?.maHoSoThiThe) query.set('maHoSoThiThe', params.maHoSoThiThe.toString());
    if (params?.maHoSoMatTich) query.set('maHoSoMatTich', params.maHoSoMatTich.toString());
    const qs = query.toString();
    return await ApiClient.request<VerificationHistoryResult>(
      `/verifications/history${qs ? `?${qs}` : ''}`
    );
  },

  /**
   * Tra cứu lịch sử xác minh theo hồ sơ thi thể (Task 9.10)
   */
  async getHistoryByBody(maHoSoThiThe: number): Promise<VerificationHistoryResult> {
    return await ApiClient.request<VerificationHistoryResult>(
      `/verifications/body/${maHoSoThiThe}/history`
    );
  },

  /**
   * Tra cứu lịch sử xác minh theo hồ sơ người mất tích (Task 9.10)
   */
  async getHistoryByMissingPerson(maHoSoMatTich: number): Promise<VerificationHistoryResult> {
    return await ApiClient.request<VerificationHistoryResult>(
      `/verifications/missing-person/${maHoSoMatTich}/history`
    );
  },
};

export default verificationService;
