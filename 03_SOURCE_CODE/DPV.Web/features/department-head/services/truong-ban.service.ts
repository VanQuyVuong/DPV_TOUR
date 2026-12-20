import { apiRequest } from "@/lib/api/auth-client";
import type {
  DepartmentDeparturePassengersDetailResponse,
  DepartmentHeadAnalyticsResponse,
  DepartmentHeadDashboardResponse,
  DepartmentHeadLookupsResponse,
  DepartmentProposalResponse,
  DepartmentTeamMemberResponse,
  PagedDepartmentDeparturesResponse,
  PagedDepartmentToursResponse,
  ProposeDepartmentTourOrDeparturePayload,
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

export function fetchDepartmentHeadAnalytics(
  accessToken: string
): Promise<DepartmentHeadAnalyticsResponse> {
  return apiRequest<DepartmentHeadAnalyticsResponse>("/api/v1/department-head/analytics", {
    method: "GET",
    accessToken,
  });
}

export function fetchDepartmentDeparturePassengers(
  accessToken: string,
  departureId: string
): Promise<DepartmentDeparturePassengersDetailResponse> {
  return apiRequest<DepartmentDeparturePassengersDetailResponse>(
    `/api/v1/department-head/departures/${encodeURIComponent(departureId)}/passengers`,
    { method: "GET", accessToken }
  );
}

export function fetchDepartmentTeam(
  accessToken: string
): Promise<DepartmentTeamMemberResponse[]> {
  return apiRequest<DepartmentTeamMemberResponse[]>("/api/v1/department-head/team", {
    method: "GET",
    accessToken,
  });
}

export function fetchDepartmentHeadLookups(
  accessToken: string
): Promise<DepartmentHeadLookupsResponse> {
  return apiRequest<DepartmentHeadLookupsResponse>("/api/v1/department-head/lookups", {
    method: "GET",
    accessToken,
  });
}

export function createDepartmentProposal(
  accessToken: string,
  payload: ProposeDepartmentTourOrDeparturePayload
): Promise<DepartmentProposalResponse> {
  return apiRequest<DepartmentProposalResponse>("/api/v1/department-head/proposals", {
    method: "POST",
    accessToken,
    body: payload,
  });
}
