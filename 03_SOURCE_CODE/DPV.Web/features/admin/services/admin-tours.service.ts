import { apiRequest } from "@/lib/api/auth-client";
import { AuthApiError, getApiBaseUrl } from "@/lib/api/auth-client";
import type { AdminTourDeleteResult, AdminTourDetail, AdminToursPage, AdminTourWritePayload, AdminTourWriteResult } from "../types/admin-tours.types";

export function fetchAdminTours(
  accessToken: string,
  params: { search?: string; status?: string; page?: number; pageSize?: number }
): Promise<AdminToursPage> {
  const query = new URLSearchParams();
  if (params.search?.trim()) query.set("search", params.search.trim());
  if (params.status) query.set("status", params.status);
  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 20));
  return apiRequest<AdminToursPage>(`/api/v1/admin/tours?${query.toString()}`, {
    method: "GET",
    accessToken,
  });
}

export function fetchAdminTourDetail(accessToken: string, tourId: string): Promise<AdminTourDetail> {
  return apiRequest<AdminTourDetail>(`/api/v1/admin/tours/${encodeURIComponent(tourId)}`, {
    method: "GET",
    accessToken,
  });
}

export function approveAdminTour(accessToken: string, tourId: string): Promise<void> {
  return apiRequest<void>(`/api/v1/admin/tours/${encodeURIComponent(tourId)}/approve`, {
    method: "POST",
    accessToken,
  });
}

export function rejectAdminTour(accessToken: string, tourId: string, reason: string): Promise<void> {
  return apiRequest<void>(`/api/v1/admin/tours/${encodeURIComponent(tourId)}/reject`, {
    method: "POST",
    accessToken,
    body: { reason },
  });
}

export function publishAdminTour(accessToken: string, tourId: string): Promise<void> {
  return apiRequest<void>(`/api/v1/admin/tours/${encodeURIComponent(tourId)}/publish`, {
    method: "POST",
    accessToken,
  });
}

export function discontinueAdminTour(accessToken: string, tourId: string): Promise<void> {
  return apiRequest<void>(`/api/v1/admin/tours/${encodeURIComponent(tourId)}/discontinue`, {
    method: "POST",
    accessToken,
  });
}

export function createAdminTour(accessToken: string, payload: AdminTourWritePayload): Promise<AdminTourWriteResult> {
  return apiRequest<AdminTourWriteResult>("/api/v1/admin/tours", { method: "POST", accessToken, body: payload });
}

export function updateAdminTour(accessToken: string, tourId: string, payload: AdminTourWritePayload): Promise<AdminTourWriteResult> {
  return apiRequest<AdminTourWriteResult>(`/api/v1/admin/tours/${encodeURIComponent(tourId)}`, { method: "PUT", accessToken, body: payload });
}

export function deleteAdminTour(accessToken: string, tourId: string): Promise<AdminTourDeleteResult> {
  return apiRequest<AdminTourDeleteResult>(`/api/v1/admin/tours/${encodeURIComponent(tourId)}`, { method: "DELETE", accessToken });
}

export async function uploadAdminTourImage(accessToken: string, file: File): Promise<string> {
  const body = new FormData();
  body.append("file", file);
  const response = await fetch(`${getApiBaseUrl()}/api/v1/media/tours`, {
    method: "POST",
    headers: { Authorization: `Bearer ${accessToken}`, Accept: "application/json" },
    body,
  });
  const value = await response.json().catch(() => null) as { url?: string; title?: string; code?: string } | null;
  if (!response.ok || !value?.url) {
    throw new AuthApiError(response.status, value?.code || `HTTP_${response.status}`, value?.title || "Không thể tải ảnh tour lên Backend.");
  }
  return value.url;
}
