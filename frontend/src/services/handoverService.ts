import { ApiClient } from './api';
import type {
  CreateHandoverPayload,
  HandoverEligibleCase,
  HandoverItem,
  HandoverStepCode,
  PagedHandoverResult,
} from '../types/Handover';

export const handoverService = {
  async getEligibleCases(): Promise<HandoverEligibleCase[]> {
    return await ApiClient.request<HandoverEligibleCase[]>('/handovers/eligible');
  },

  async getHandovers(params?: {
    keyword?: string;
    trangThai?: string;
    pageIndex?: number;
    pageSize?: number;
  }): Promise<PagedHandoverResult> {
    return await ApiClient.get<PagedHandoverResult>('/handovers', params);
  },

  async createHandover(payload: CreateHandoverPayload): Promise<HandoverItem> {
    return await ApiClient.request<HandoverItem>('/handovers', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

  async executeStep(
    maBanGiao: number,
    buoc: HandoverStepCode,
    diaDiem?: string
  ): Promise<HandoverItem> {
    return await ApiClient.request<HandoverItem>(`/handovers/${maBanGiao}/step`, {
      method: 'POST',
      body: JSON.stringify({ buoc, diaDiem }),
    });
  },
};

export default handoverService;
