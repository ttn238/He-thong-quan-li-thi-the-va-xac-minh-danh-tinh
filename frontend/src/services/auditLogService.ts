import { ApiClient } from './api';
import type {
  AuditLogFilterOptions,
  AuditLogFilterParams,
  AuditLogItem,
  LoginHistoryFilterParams,
  LoginHistoryItem,
  PagedLogResponse,
} from '../types/AuditLog';

function buildQuery(params: Record<string, string | number | boolean | undefined | null>): string {
  const sp = new URLSearchParams();
  for (const [k, v] of Object.entries(params)) {
    if (v === undefined || v === null || v === '') continue;
    sp.set(k, String(v));
  }
  const qs = sp.toString();
  return qs ? `?${qs}` : '';
}

export const auditLogService = {
  getAuditLogs(filter: AuditLogFilterParams = {}): Promise<PagedLogResponse<AuditLogItem>> {
    const qs = buildQuery({ ...filter });
    return ApiClient.get<PagedLogResponse<AuditLogItem>>(`/audit-logs${qs}`);
  },

  getLoginHistory(filter: LoginHistoryFilterParams = {}): Promise<PagedLogResponse<LoginHistoryItem>> {
    const qs = buildQuery({ ...filter });
    return ApiClient.get<PagedLogResponse<LoginHistoryItem>>(`/audit-logs/login-history${qs}`);
  },

  getFilterOptions(): Promise<AuditLogFilterOptions> {
    return ApiClient.get<AuditLogFilterOptions>('/audit-logs/filters');
  },
};

export default auditLogService;
