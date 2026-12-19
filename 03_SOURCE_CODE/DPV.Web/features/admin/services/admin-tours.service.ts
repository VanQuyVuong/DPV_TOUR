import { apiRequest } from "@/lib/api/auth-client";
import type { AdminTourDetail, AdminToursPage } from "../types/admin-tours.types";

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
