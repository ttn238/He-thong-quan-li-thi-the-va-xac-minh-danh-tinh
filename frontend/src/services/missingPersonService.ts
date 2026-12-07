import { ApiClient } from './api';
import type {
  MissingPerson,
  MissingPersonDetail,
  MissingPersonFilterParams,
  PagedMissingPersonResult,
  SaveMissingPersonPayload,
  UpdateCharacteristicsPayload,
} from '../types/MissingPerson';

export const missingPersonService = {
  /**
   * Lấy danh sách hồ sơ người mất tích kết hợp nhiều tiêu chí lọc (Task 8.8)
   */
  async getMissingPersons(params?: MissingPersonFilterParams): Promise<PagedMissingPersonResult> {
    const query = new URLSearchParams();
    if (params?.keyword) query.set('keyword', params.keyword);
    if (params?.gioiTinh) query.set('gioiTinh', params.gioiTinh);
    if (params?.trangThai) query.set('trangThai', params.trangThai);
    if (params?.tuTuoi !== undefined && params.tuTuoi !== null) query.set('tuTuoi', params.tuTuoi.toString());
    if (params?.denTuoi !== undefined && params.denTuoi !== null) query.set('denTuoi', params.denTuoi.toString());
    if (params?.tuNgay) query.set('tuNgay', params.tuNgay);
    if (params?.denNgay) query.set('denNgay', params.denNgay);
    if (params?.noiMatTich) query.set('noiMatTich', params.noiMatTich);
    if (params?.page) query.set('page', params.page.toString());
    if (params?.pageSize) query.set('pageSize', params.pageSize.toString());
    if (params?.sortBy) query.set('sortBy', params.sortBy);
    if (params?.sortDescending !== undefined) query.set('sortDescending', params.sortDescending.toString());

    const qs = query.toString();
    const endpoint = `/missing-persons${qs ? `?${qs}` : ''}`;
    return await ApiClient.request<PagedMissingPersonResult>(endpoint);
  },

  /**
   * Xem chi tiết một hồ sơ người mất tích
   */
  async getById(id: number): Promise<MissingPersonDetail> {
    return await ApiClient.request<MissingPersonDetail>(`/missing-persons/${id}`);
  },

  /**
   * Tạo mới hồ sơ người mất tích (Task 8.1 + 8.6)
   */
  async create(payload: SaveMissingPersonPayload): Promise<MissingPerson> {
    return await ApiClient.request<MissingPerson>('/missing-persons', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

  /**
   * Cập nhật thông tin hồ sơ và người thân (Task 8.2 + 8.6)
   */
  async update(id: number, payload: SaveMissingPersonPayload | Partial<MissingPerson>): Promise<MissingPerson> {
    return await ApiClient.request<MissingPerson>(`/missing-persons/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

  /**
   * Cập nhật chuẩn hóa đặc điểm nhận dạng & chiều cao (Task 8.6)
   */
  async updateCharacteristics(id: number, payload: UpdateCharacteristicsPayload): Promise<MissingPerson> {
    return await ApiClient.request<MissingPerson>(`/missing-persons/${id}/characteristics`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

  /**
   * Cập nhật trạng thái hồ sơ (Task 8.2)
   */
  async changeStatus(id: number, trangThaiMoi: string, lyDo?: string): Promise<MissingPerson> {
    return await ApiClient.request<MissingPerson>(`/missing-persons/${id}/status`, {
      method: 'PATCH',
      body: JSON.stringify({ trangThaiMoi, lyDo }),
    });
  },

  /**
   * Tải ảnh lên cho hồ sơ người mất tích (Task 8.5)
   */
  async uploadImage(
    id: number,
    file: File,
    loaiHinhAnh: 'MatTich_ChanDung' | 'MatTich_DacDiem' = 'MatTich_ChanDung',
    moTa?: string,
  ): Promise<any> {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('loaiHinhAnh', loaiHinhAnh);
    if (moTa && moTa.trim()) {
      formData.append('moTa', moTa.trim());
    }

    return await ApiClient.request<any>(`/missing-persons/${id}/images`, {
      method: 'POST',
      body: formData,
    });
  },

  /**
   * Xóa ảnh khỏi hồ sơ người mất tích (Task 8.5)
   */
  async deleteImage(id: number, imageId: number): Promise<void> {
    await ApiClient.request<void>(`/missing-persons/${id}/images/${imageId}`, {
      method: 'DELETE',
    });
  },
};

export default missingPersonService;
