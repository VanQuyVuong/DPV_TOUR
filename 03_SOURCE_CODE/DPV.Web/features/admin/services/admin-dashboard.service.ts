import { apiRequest } from "@/lib/api/auth-client";
import type {
  AdminCatalogType,
  AdminDashboardSummaryResponse,
  PagedAdminCatalogResponse,
} from "../types/admin-dashboard.types";

export function fetchAdminDashboard(
  accessToken: string,
  recentAuditLimit = 8
): Promise<AdminDashboardSummaryResponse> {
  const qs = new URLSearchParams({
    recentAuditLimit: String(recentAuditLimit),
  }).toString();

  return apiRequest<AdminDashboardSummaryResponse>(`/api/v1/admin/dashboard?${qs}`, {
    method: "GET",
    accessToken,
  });
}

export function fetchAdminCatalog(
  accessToken: string,
  catalogType: AdminCatalogType,
  params: {
    search?: string;
    status?: string;
    page?: number;
    pageSize?: number;
  } = {}
): Promise<PagedAdminCatalogResponse> {
  const qs = new URLSearchParams();
  if (params.search?.trim()) qs.set("search", params.search.trim());
  if (params.status?.trim()) qs.set("status", params.status.trim());
  qs.set("page", String(params.page ?? 1));
  qs.set("pageSize", String(params.pageSize ?? 20));

  return apiRequest<PagedAdminCatalogResponse>(
    `/api/v1/admin/catalogs/${encodeURIComponent(catalogType)}?${qs.toString()}`,
    {
      method: "GET",
      accessToken,
    }
  );
}
