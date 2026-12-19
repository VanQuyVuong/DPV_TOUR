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

export interface PublicCountryDestination {
  id: string;
  code: string;
  name: string;
  description: string | null;
  bannerImageUrl: string | null;
}

export interface PublicPlaceDestination {
  id: string;
  name: string;
  provinceName: string | null;
  countryName: string | null;
  description: string | null;
  bannerImageUrl: string | null;
}

export interface PublicDestinationsCatalog {
  countries: PublicCountryDestination[];
  places: PublicPlaceDestination[];
}

export interface AdminCountryWritePayload {
  code: string;
  name: string;
  description?: string | null;
  bannerImageUrl?: string | null;
}

export interface AdminPlaceWritePayload {
  name: string;
  provinceId?: string | null;
  address?: string | null;
  description?: string | null;
  bannerImageUrl?: string | null;
}

export function fetchPublicDestinations(): Promise<PublicDestinationsCatalog> {
  return apiRequest<PublicDestinationsCatalog>("/api/v1/destinations/public", {
    method: "GET",
  });
}

export function createAdminCountry(
  accessToken: string,
  payload: AdminCountryWritePayload
): Promise<PublicCountryDestination> {
  return apiRequest<PublicCountryDestination>("/api/v1/admin/catalogs/countries", {
    method: "POST",
    accessToken,
    body: payload,
  });
}

export function updateAdminCountry(
  accessToken: string,
  id: string,
  payload: AdminCountryWritePayload
): Promise<PublicCountryDestination> {
  return apiRequest<PublicCountryDestination>(
    `/api/v1/admin/catalogs/countries/${encodeURIComponent(id)}`,
    {
      method: "PUT",
      accessToken,
      body: payload,
    }
  );
}

export function deleteAdminCountry(accessToken: string, id: string): Promise<void> {
  return apiRequest<void>(`/api/v1/admin/catalogs/countries/${encodeURIComponent(id)}`, {
    method: "DELETE",
    accessToken,
  });
}

export function createAdminPlace(
  accessToken: string,
  payload: AdminPlaceWritePayload
): Promise<PublicPlaceDestination> {
  return apiRequest<PublicPlaceDestination>("/api/v1/admin/catalogs/places", {
    method: "POST",
    accessToken,
    body: payload,
  });
}

export function updateAdminPlace(
  accessToken: string,
  id: string,
  payload: AdminPlaceWritePayload
): Promise<PublicPlaceDestination> {
  return apiRequest<PublicPlaceDestination>(
    `/api/v1/admin/catalogs/places/${encodeURIComponent(id)}`,
    {
      method: "PUT",
      accessToken,
      body: payload,
    }
  );
}

export function deleteAdminPlace(accessToken: string, id: string): Promise<void> {
  return apiRequest<void>(`/api/v1/admin/catalogs/places/${encodeURIComponent(id)}`, {
    method: "DELETE",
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
