import { apiRequest } from "@/lib/api/auth-client";
import type {
  AdminAuditLogDetail,
  AdminAuditLogsFilterParams,
  PagedAuditLogsResponse,
} from "../types/admin-audit-logs.types";

export function fetchAdminAuditLogs(
  accessToken: string,
  params: AdminAuditLogsFilterParams = {}
): Promise<PagedAuditLogsResponse> {
  const query = new URLSearchParams();

  if (params.action?.trim()) query.set("action", params.action.trim());
  if (params.resourceType?.trim()) query.set("resourceType", params.resourceType.trim());
  if (params.result?.trim()) query.set("result", params.result.trim());
  if (params.search?.trim()) query.set("search", params.search.trim());
  if (params.fromUtc?.trim()) query.set("fromUtc", params.fromUtc.trim());
  if (params.toUtc?.trim()) query.set("toUtc", params.toUtc.trim());

  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 20));

  return apiRequest<PagedAuditLogsResponse>(`/api/v1/admin/audit-logs?${query.toString()}`, {
    method: "GET",
    accessToken,
  });
}

export function fetchAdminAuditLogDetail(
  accessToken: string,
  auditLogId: string
): Promise<AdminAuditLogDetail> {
  return apiRequest<AdminAuditLogDetail>(
    `/api/v1/admin/audit-logs/${encodeURIComponent(auditLogId)}`,
    {
      method: "GET",
      accessToken,
    }
  );
}
