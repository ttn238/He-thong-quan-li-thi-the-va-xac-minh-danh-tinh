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

  /**
   * Cán bộ thẩm tra ra kết luận Khớp / Không khớp (sp_KetLuanXacMinh - Task 9.8)
   */
  async conclude(
    maXacMinh: number,
    payload: {
      ketLuan: 'Khop' | 'KhongKhop';
      phuongPhap?: string;
      mucDoChacChan?: number;
      nhanXet?: string;
      bangChung?: string;
    }
  ): Promise<{ message: string }> {
    return await ApiClient.request<{ message: string }>(`/verifications/${maXacMinh}/conclude`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

  /**
   * Cấp chỉ huy phê duyệt hoặc từ chối kết luận xác minh (sp_DuyetKetLuan - Task 9.8)
   */
  async approve(
    maXacMinh: number,
    payload: {
      quyetDinh: 'Duyet' | 'TuChoi';
      yKien?: string;
    }
  ): Promise<{ message: string }> {
    return await ApiClient.request<{ message: string }>(`/verifications/${maXacMinh}/approve`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};

export default verificationService;
