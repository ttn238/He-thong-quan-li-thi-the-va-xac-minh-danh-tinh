import { ApiClient } from './api';
import {
  StorageLocation,
  CreateStorageLocationPayload,
  UpdateStorageLocationPayload,
  StorageLocationFilterParams,
  PagedStorageLocationResult,
  MortuarySummary,
  StorageZone,
  MoveStorageRequest,
  MoveStorageResult,
  StorageMap,
} from '../types/StorageLocation';

export const storageService = {
  /**
   * Sơ đồ lưới ngăn lạnh theo Khu -> Tủ -> Ngăn (GET /api/v1/storage/map)
   */
  async getMap(khu?: string, tu?: string): Promise<StorageMap> {
    const q = new URLSearchParams();
    if (khu) q.set('khu', khu);
    if (tu) q.set('tu', tu);
    const qs = q.toString();
    return await ApiClient.request<StorageMap>(`/storage/map${qs ? `?${qs}` : ''}`);
  },

  /**
   * Lấy báo cáo tổng quan công suất kho lưu trữ nhà tang lễ / nhà xác (GET /api/v1/storage/overview)
   */
  async getOverview(): Promise<MortuarySummary> {
    return await ApiClient.request<MortuarySummary>('/storage/overview');
  },

  /**
   * Lấy danh sách thống kê sức chứa theo từng Khu lưu trữ
   */
  async getZones(): Promise<StorageZone[]> {
    return await ApiClient.request<StorageZone[]>('/storage/zones');
  },
  /**
   * Lấy danh sách vị trí lưu trữ có phân trang và lọc theo Khu, Tủ, từ khóa
   */
  async getLocations(params?: StorageLocationFilterParams): Promise<PagedStorageLocationResult> {
    const query = new URLSearchParams();
    if (params?.keyword) query.set('keyword', params.keyword);
    if (params?.khu) query.set('khu', params.khu);
    if (params?.tu) query.set('tu', params.tu);
    if (params?.pageIndex) query.set('pageIndex', params.pageIndex.toString());
    if (params?.pageSize) query.set('pageSize', params.pageSize.toString());

    const qs = query.toString();
    const endpoint = `/storage-locations${qs ? `?${qs}` : ''}`;
    return await ApiClient.request<PagedStorageLocationResult>(endpoint);
  },

  /**
   * Lấy chi tiết thông tin một vị trí lưu trữ
   */
  async getLocationById(id: number): Promise<StorageLocation> {
    return await ApiClient.request<StorageLocation>(`/storage-locations/${id}`);
  },

  /**
   * Lấy danh sách tên các Khu lưu trữ hiện có để nạp vào dropdown bộ lọc
   */
  async getAreas(): Promise<string[]> {
    return await ApiClient.request<string[]>('/storage-locations/areas');
  },

  /**
   * Thêm mới một vị trí lưu trữ (Khu, Tủ, Ngăn, Sức chứa)
   */
  async createLocation(payload: CreateStorageLocationPayload): Promise<StorageLocation> {
    return await ApiClient.request<StorageLocation>('/storage-locations', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

  /**
   * Cập nhật thông tin vị trí lưu trữ
   */
  async updateLocation(id: number, payload: UpdateStorageLocationPayload): Promise<StorageLocation> {
    return await ApiClient.request<StorageLocation>(`/storage-locations/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

  /**
   * Điều chuyển thi thể sang ngăn lưu trữ mới (POST /api/v1/storage/move)
   */
  async moveBody(payload: MoveStorageRequest): Promise<MoveStorageResult> {
    return await ApiClient.request<MoveStorageResult>('/storage/move', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

  /**
   * Xóa một vị trí lưu trữ (chỉ xóa được nếu chưa có lịch sử lưu trữ thi thể)
   */
  async deleteLocation(id: number): Promise<{ message: string }> {
    return await ApiClient.request<{ message: string }>(`/storage-locations/${id}`, {
      method: 'DELETE',
    });
  },
};

export default storageService;
