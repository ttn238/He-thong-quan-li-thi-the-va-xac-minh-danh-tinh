import { ApiClient } from './api';
import type {
  IncidentType,
  SubmitIncidentPayload,
  SubmitIncidentResult,
  TrackIncidentPayload,
  IncidentTrackingResult,
  ProcessIncidentPayload,
  IncidentListFilterParams,
  PagedIncidentResult,
  IncidentDetail,
} from '../types/Incident';

export const incidentService = {
  /**
   * Lấy danh sách loại tin báo đang hoạt động (GET /api/v1/incidents/types)
   */
  async getTypes(): Promise<IncidentType[]> {
    return await ApiClient.request<IncidentType[]>('/incidents/types');
  },

  /**
   * Lấy danh sách tin báo cho cán bộ có phân trang & bộ lọc (Task 10.6)
   */
  async getIncidents(params?: IncidentListFilterParams): Promise<PagedIncidentResult> {
    return await ApiClient.get<PagedIncidentResult>('/incidents', params);
  },

  /**
   * Lấy chi tiết toàn văn tin báo, tệp/ảnh đính kèm và lịch sử xử lý (Task 10.7)
   */
  async getById(id: number): Promise<IncidentDetail> {
    return await ApiClient.request<IncidentDetail>(`/incidents/${id}`);
  },

  /**
   * Gửi tin báo sự việc/hiện trường kèm nhiều tệp hình ảnh (Task 10.3)
   */
  async submitIncident(
    payload: SubmitIncidentPayload,
    files: File[] = []
  ): Promise<SubmitIncidentResult> {
    if (files.length === 0) {
      return await ApiClient.request<SubmitIncidentResult>('/incidents', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    }

    const formData = new FormData();
    formData.append('maLoaiTinBao', payload.maLoaiTinBao.toString());
    formData.append('tieuDe', payload.tieuDe);
    formData.append('noiDung', payload.noiDung);
    formData.append('thoiGianXayRa', payload.thoiGianXayRa);
    formData.append('diaDiem', payload.diaDiem);
    if (payload.tinhThanh) formData.append('tinhThanh', payload.tinhThanh);
    if (payload.quanHuyen) formData.append('quanHuyen', payload.quanHuyen);
    if (payload.xaPhuong) formData.append('xaPhuong', payload.xaPhuong);
    if (!payload.anDanh && payload.hoTenNguoiBao) {
      formData.append('hoTenNguoiBao', payload.hoTenNguoiBao);
    }
    if (!payload.anDanh && payload.soDienThoaiNguoiBao) {
      formData.append('soDienThoaiNguoiBao', payload.soDienThoaiNguoiBao);
    }
    formData.append('mucDoUuTien', payload.mucDoUuTien);
    formData.append('anDanh', payload.anDanh ? 'true' : 'false');

    for (const f of files) {
      formData.append('files', f);
    }

    return await ApiClient.request<SubmitIncidentResult>('/incidents/with-images', {
      method: 'POST',
      body: formData,
    });
  },

  async track(payload: TrackIncidentPayload): Promise<IncidentTrackingResult[]> {
    return await ApiClient.request<IncidentTrackingResult[]>('/incidents/track', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

  async process(maTinBao: number, payload: ProcessIncidentPayload): Promise<void> {
    await ApiClient.request<void>(`/incidents/${maTinBao}/process`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};

export default incidentService;
