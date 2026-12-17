import { apiRequest } from "@/lib/api/auth-client";
import type {
  DepartmentHeadDashboardResponse,
  PagedDepartmentDeparturesResponse,
  PagedDepartmentToursResponse,
  TourReviewActionResponse,
  TourReviewDetailResponse,
} from "../types/truong-ban.types";

export function fetchDepartmentHeadDashboard(
  accessToken: string
): Promise<DepartmentHeadDashboardResponse> {
  return apiRequest<DepartmentHeadDashboardResponse>("/api/v1/department-head/dashboard", {
    method: "GET",
    accessToken,
  });
}

export function fetchTourReviewQueue(
  accessToken: string,
  params: { search?: string; departmentId?: string; page?: number; pageSize?: number } = {}
): Promise<PagedDepartmentToursResponse> {
  const query = new URLSearchParams();
  if (params.search?.trim()) query.set("search", params.search.trim());
  if (params.departmentId) query.set("departmentId", params.departmentId);
  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 20));

  return apiRequest<PagedDepartmentToursResponse>(
    `/api/v1/department-head/tours/review-queue?${query.toString()}`,
    { method: "GET", accessToken }
  );
}

export function fetchDepartmentTours(
  accessToken: string,
  params: {
    status?: string;
    search?: string;
    departmentId?: string;
    page?: number;
    pageSize?: number;
  } = {}
): Promise<PagedDepartmentToursResponse> {
  const query = new URLSearchParams();
  if (params.status) query.set("status", params.status);
  if (params.search?.trim()) query.set("search", params.search.trim());
  if (params.departmentId) query.set("departmentId", params.departmentId);
  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 20));

  return apiRequest<PagedDepartmentToursResponse>(
    `/api/v1/department-head/tours?${query.toString()}`,
    { method: "GET", accessToken }
  );
}

export function fetchTourReviewDetail(
  accessToken: string,
  tourId: string
): Promise<TourReviewDetailResponse> {
  return apiRequest<TourReviewDetailResponse>(
    `/api/v1/department-head/tours/${encodeURIComponent(tourId)}`,
    { method: "GET", accessToken }
  );
}

export function approveTourReview(
  accessToken: string,
  tourId: string
): Promise<TourReviewActionResponse> {
  return apiRequest<TourReviewActionResponse>(
    `/api/v1/department-head/tours/${encodeURIComponent(tourId)}/approve`,
    { method: "POST", accessToken }
  );
}

export function requestTourChanges(
  accessToken: string,
  tourId: string,
  reason: string
): Promise<TourReviewActionResponse> {
  return apiRequest<TourReviewActionResponse>(
    `/api/v1/department-head/tours/${encodeURIComponent(tourId)}/request-changes`,
    {
      method: "POST",
      accessToken,
      body: { reason: reason.trim() },
    }
  );
}

export function fetchDepartmentDepartures(
  accessToken: string,
  params: {
    fromDate?: string;
    toDate?: string;
    status?: string;
    tourId?: string;
    page?: number;
    pageSize?: number;
  } = {}
): Promise<PagedDepartmentDeparturesResponse> {
  const query = new URLSearchParams();
  if (params.fromDate) query.set("fromDate", params.fromDate);
  if (params.toDate) query.set("toDate", params.toDate);
  if (params.status) query.set("status", params.status);
  if (params.tourId) query.set("tourId", params.tourId);
  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 20));

  return apiRequest<PagedDepartmentDeparturesResponse>(
    `/api/v1/department-head/departures?${query.toString()}`,
    { method: "GET", accessToken }
  );
}
