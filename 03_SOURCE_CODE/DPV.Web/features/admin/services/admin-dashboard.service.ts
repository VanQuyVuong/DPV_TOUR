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

export interface PublicProvinceDestination {
  id: string;
  countryId: string;
  countryName: string | null;
  code: string | null;
  name: string;
  description: string | null;
  bannerImageUrl: string | null;
}

export interface PublicPlaceDestination {
  id: string;
  name: string;
  provinceId: string | null;
  provinceName: string | null;
  countryId: string | null;
  countryName: string | null;
  address: string | null;
  description: string | null;
  bannerImageUrl: string | null;
}

export interface PublicDestinationsCatalog {
  countries: PublicCountryDestination[];
  provinces: PublicProvinceDestination[];
  places: PublicPlaceDestination[];
}

export interface AdminCountryWritePayload {
  code: string;
  name: string;
  description?: string | null;
  bannerImageUrl?: string | null;
}

export interface AdminProvinceWritePayload {
  countryId: string;
  code?: string | null;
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

export interface AdminSimpleCatalogWritePayload {
  code: string;
  name: string;
  description?: string | null;
}

export interface AdminQuickDepartureWritePayload {
  startDateUtc: string;
  maxSeats: number;
  adultPrice?: number | null;
  childPrice?: number | null;
  infantPrice?: number | null;
}

export interface AdminQuickDepartureResult {
  departureId: string;
  code: string;
  startDateUtc: string;
  endDateUtc: string;
  maxSeats: number;
  adultPrice: number;
  status: string;
}

export function fetchPublicDestinations(): Promise<PublicDestinationsCatalog> {
  return apiRequest<PublicDestinationsCatalog>("/api/v1/destinations/public", {
    method: "GET",
  });
}

export function createAdminCatalogRecord(
  accessToken: string,
  catalogType: AdminCatalogType,
  payload:
    | AdminCountryWritePayload
    | AdminProvinceWritePayload
    | AdminPlaceWritePayload
    | AdminSimpleCatalogWritePayload
): Promise<unknown> {
  return apiRequest(`/api/v1/admin/catalogs/${encodeURIComponent(catalogType)}`, {
    method: "POST",
    accessToken,
    body: payload,
  });
}

export function updateAdminCatalogRecord(
  accessToken: string,
  catalogType: AdminCatalogType,
  id: string,
  payload:
    | AdminCountryWritePayload
    | AdminProvinceWritePayload
    | AdminPlaceWritePayload
    | AdminSimpleCatalogWritePayload
): Promise<unknown> {
  return apiRequest(
    `/api/v1/admin/catalogs/${encodeURIComponent(catalogType)}/${encodeURIComponent(id)}`,
    {
      method: "PUT",
      accessToken,
      body: payload,
    }
  );
}

export function deleteAdminCatalogRecord(
  accessToken: string,
  catalogType: AdminCatalogType,
  id: string
): Promise<void> {
  return apiRequest<void>(
    `/api/v1/admin/catalogs/${encodeURIComponent(catalogType)}/${encodeURIComponent(id)}`,
    {
      method: "DELETE",
      accessToken,
    }
  );
}

export function createAdminQuickDeparture(
  accessToken: string,
  tourId: string,
  payload: AdminQuickDepartureWritePayload
): Promise<AdminQuickDepartureResult> {
  return apiRequest<AdminQuickDepartureResult>(
    `/api/v1/admin/tours/${encodeURIComponent(tourId)}/departures`,
    {
      method: "POST",
      accessToken,
      body: payload,
    }
  );
}

export function deleteAdminDeparture(accessToken: string, departureId: string): Promise<void> {
  return apiRequest<void>(
    `/api/v1/admin/tours/departures/${encodeURIComponent(departureId)}`,
    {
      method: "DELETE",
      accessToken,
    }
  );
}

export function assignAdminAccountDepartment(
  accessToken: string,
  accountId: string,
  payload: { departmentId: string; position: "TRUONG_BAN" | "HDV"; fullName?: string | null }
): Promise<{ message: string }> {
  return apiRequest<{ message: string }>(
    `/api/v1/admin/accounts/${encodeURIComponent(accountId)}/department-assignment`,
    {
      method: "POST",
      accessToken,
      body: payload,
    }
  );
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
