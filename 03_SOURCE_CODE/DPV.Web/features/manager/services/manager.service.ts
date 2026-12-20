import { apiRequest, AuthApiError, getApiBaseUrl } from "@/lib/api/auth-client";
import { getCachedManagerData, invalidateManagerCache } from "./manager-cache";
import type {
  ManagerDashboardResponse,
  ManagerDepartmentAssignment,
  ManagerDepartmentDetail,
  ManagerDepartmentSummary,
  ManagerDepartureDetail,
  ManagerDepartureGuideAssignment,
  ManagerItineraryInputItem,
  ManagerLookupsResponse,
  ManagerTourActionResponse,
  ManagerTourDetail,
  ManagerTourPayload,
  PagedManagerDepartmentsResponse,
  PagedManagerDeparturesResponse,
  PagedManagerToursResponse,
} from "../types/manager.types";

const LOOKUPS_TTL_MS = 60_000;
const DASHBOARD_TTL_MS = 15_000;

export function fetchManagerDashboard(
  accessToken: string,
  options?: { force?: boolean }
): Promise<ManagerDashboardResponse> {
  const key = "manager:dashboard";
  if (options?.force) invalidateManagerCache(key);
  return getCachedManagerData(key, DASHBOARD_TTL_MS, () =>
    apiRequest<ManagerDashboardResponse>("/api/v1/manager/dashboard", {
      method: "GET",
      accessToken,
    })
  );
}

export function fetchManagerLookups(
  accessToken: string,
  options?: { force?: boolean }
): Promise<ManagerLookupsResponse> {
  const key = "manager:lookups";
  if (options?.force) invalidateManagerCache(key);
  return getCachedManagerData(key, LOOKUPS_TTL_MS, () =>
    apiRequest<ManagerLookupsResponse>("/api/v1/manager/lookups", {
      method: "GET",
      accessToken,
    })
  );
}

// ===== MGR-01: Departments =====

export function fetchManagerDepartments(
  accessToken: string,
  params: { search?: string; status?: string; page?: number; pageSize?: number } = {}
): Promise<PagedManagerDepartmentsResponse> {
  const query = new URLSearchParams();
  if (params.search?.trim()) query.set("search", params.search.trim());
  if (params.status) query.set("status", params.status);
  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 20));
  return apiRequest<PagedManagerDepartmentsResponse>(
    `/api/v1/manager/departments?${query.toString()}`,
    { method: "GET", accessToken }
  );
}

export function fetchManagerDepartmentDetail(
  accessToken: string,
  departmentId: string
): Promise<ManagerDepartmentDetail> {
  return apiRequest<ManagerDepartmentDetail>(
    `/api/v1/manager/departments/${encodeURIComponent(departmentId)}`,
    { method: "GET", accessToken }
  );
}

export async function createManagerDepartment(
  accessToken: string,
  payload: { code: string; name: string; description?: string; domainArea?: string }
): Promise<ManagerDepartmentSummary> {
  const res = await apiRequest<ManagerDepartmentSummary>("/api/v1/manager/departments", {
    method: "POST",
    accessToken,
    body: payload,
  });
  invalidateManagerCache("manager:");
  return res;
}

export async function updateManagerDepartment(
  accessToken: string,
  departmentId: string,
  payload: { name: string; description?: string; domainArea?: string }
): Promise<ManagerDepartmentSummary> {
  const res = await apiRequest<ManagerDepartmentSummary>(
    `/api/v1/manager/departments/${encodeURIComponent(departmentId)}`,
    { method: "PUT", accessToken, body: payload }
  );
  invalidateManagerCache("manager:");
  return res;
}

export async function updateManagerDepartmentStatus(
  accessToken: string,
  departmentId: string,
  status: "HOAT_DONG" | "NGUNG_HOAT_DONG"
): Promise<ManagerDepartmentSummary> {
  const res = await apiRequest<ManagerDepartmentSummary>(
    `/api/v1/manager/departments/${encodeURIComponent(departmentId)}/status`,
    { method: "PATCH", accessToken, body: { status } }
  );
  invalidateManagerCache("manager:");
  return res;
}

export async function assignDepartmentStaff(
  accessToken: string,
  departmentId: string,
  payload: { staffProfileId: string; position: "TRUONG_BAN" | "HDV"; note?: string }
): Promise<ManagerDepartmentAssignment> {
  const res = await apiRequest<ManagerDepartmentAssignment>(
    `/api/v1/manager/departments/${encodeURIComponent(departmentId)}/assignments`,
    { method: "POST", accessToken, body: payload }
  );
  invalidateManagerCache("manager:dashboard");
  return res;
}

export async function endDepartmentAssignment(
  accessToken: string,
  departmentId: string,
  assignmentId: string
): Promise<ManagerDepartmentAssignment> {
  const res = await apiRequest<ManagerDepartmentAssignment>(
    `/api/v1/manager/departments/${encodeURIComponent(departmentId)}/assignments/${encodeURIComponent(assignmentId)}/end`,
    { method: "POST", accessToken }
  );
  invalidateManagerCache("manager:dashboard");
  return res;
}

// ===== MGR-02: Tours =====

export function fetchManagerTours(
  accessToken: string,
  params: {
    status?: string;
    departmentId?: string;
    tourTypeId?: string;
    search?: string;
    page?: number;
    pageSize?: number;
  } = {}
): Promise<PagedManagerToursResponse> {
  const query = new URLSearchParams();
  if (params.status) query.set("status", params.status);
  if (params.departmentId) query.set("departmentId", params.departmentId);
  if (params.tourTypeId) query.set("tourTypeId", params.tourTypeId);
  if (params.search?.trim()) query.set("search", params.search.trim());
  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 20));
  return apiRequest<PagedManagerToursResponse>(`/api/v1/manager/tours?${query.toString()}`, {
    method: "GET",
    accessToken,
  });
}

export function fetchManagerTourDetail(
  accessToken: string,
  tourId: string
): Promise<ManagerTourDetail> {
  return apiRequest<ManagerTourDetail>(`/api/v1/manager/tours/${encodeURIComponent(tourId)}`, {
    method: "GET",
    accessToken,
  });
}

export async function createManagerTour(
  accessToken: string,
  payload: ManagerTourPayload
): Promise<ManagerTourDetail> {
  const res = await apiRequest<ManagerTourDetail>("/api/v1/manager/tours", {
    method: "POST",
    accessToken,
    body: payload,
  });
  invalidateManagerCache("manager:dashboard");
  return res;
}

export async function updateManagerTour(
  accessToken: string,
  tourId: string,
  payload: Omit<ManagerTourPayload, "code">
): Promise<ManagerTourDetail> {
  const res = await apiRequest<ManagerTourDetail>(`/api/v1/manager/tours/${encodeURIComponent(tourId)}`, {
    method: "PUT",
    accessToken,
    body: payload,
  });
  invalidateManagerCache("manager:dashboard");
  return res;
}

export async function triggerManagerTourAction(
  accessToken: string,
  tourId: string,
  action: "submit" | "approve" | "reject" | "publish" | "discontinue" | "return-to-draft",
  reason?: string
): Promise<ManagerTourActionResponse> {
  const res = await apiRequest<ManagerTourActionResponse>(
    `/api/v1/manager/tours/${encodeURIComponent(tourId)}/${action}`,
    {
      method: "POST",
      accessToken,
      body: action === "reject" ? { reason: (reason ?? "").trim() } : undefined,
    }
  );
  invalidateManagerCache("manager:dashboard");
  return res;
}

// ===== MGR-03: Departures =====

export function fetchManagerDepartures(
  accessToken: string,
  params: {
    tourId?: string;
    status?: string;
    fromDate?: string;
    toDate?: string;
    search?: string;
    page?: number;
    pageSize?: number;
  } = {}
): Promise<PagedManagerDeparturesResponse> {
  const query = new URLSearchParams();
  if (params.tourId) query.set("tourId", params.tourId);
  if (params.status) query.set("status", params.status);
  if (params.fromDate) query.set("fromDate", params.fromDate);
  if (params.toDate) query.set("toDate", params.toDate);
  if (params.search?.trim()) query.set("search", params.search.trim());
  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 20));
  return apiRequest<PagedManagerDeparturesResponse>(
    `/api/v1/manager/departures?${query.toString()}`,
    { method: "GET", accessToken }
  );
}

export function fetchManagerDepartureDetail(
  accessToken: string,
  departureId: string
): Promise<ManagerDepartureDetail> {
  return apiRequest<ManagerDepartureDetail>(
    `/api/v1/manager/departures/${encodeURIComponent(departureId)}`,
    { method: "GET", accessToken }
  );
}

export async function createManagerDeparture(
  accessToken: string,
  payload: {
    tourId: string;
    code: string;
    startDateUtc: string;
    endDateUtc: string;
    maxCapacity: number;
    adultPrice: number;
    childPrice?: number | null;
    infantPrice?: number | null;
    status: "MOI_TAO" | "MO_DANG_KY";
  }
): Promise<ManagerDepartureDetail> {
  const res = await apiRequest<ManagerDepartureDetail>("/api/v1/manager/departures", {
    method: "POST",
    accessToken,
    body: payload,
  });
  invalidateManagerCache("manager:dashboard");
  return res;
}

export async function updateManagerDeparture(
  accessToken: string,
  departureId: string,
  payload: {
    startDateUtc: string;
    endDateUtc: string;
    maxCapacity: number;
    adultPrice: number;
    childPrice?: number | null;
    infantPrice?: number | null;
  }
): Promise<ManagerDepartureDetail> {
  const res = await apiRequest<ManagerDepartureDetail>(
    `/api/v1/manager/departures/${encodeURIComponent(departureId)}`,
    { method: "PUT", accessToken, body: payload }
  );
  invalidateManagerCache("manager:dashboard");
  return res;
}

export async function updateManagerDepartureStatus(
  accessToken: string,
  departureId: string,
  status: string
): Promise<ManagerDepartureDetail> {
  const res = await apiRequest<ManagerDepartureDetail>(
    `/api/v1/manager/departures/${encodeURIComponent(departureId)}/status`,
    { method: "PATCH", accessToken, body: { status } }
  );
  invalidateManagerCache("manager:dashboard");
  return res;
}

export function saveDepartureItinerary(
  accessToken: string,
  departureId: string,
  items: ManagerItineraryInputItem[]
): Promise<ManagerDepartureDetail> {
  return apiRequest<ManagerDepartureDetail>(
    `/api/v1/manager/departures/${encodeURIComponent(departureId)}/itinerary`,
    { method: "PUT", accessToken, body: { items } }
  );
}

export function assignDepartureGuide(
  accessToken: string,
  departureId: string,
  payload: { staffProfileId: string; role: "HDV_CHINH" | "HDV_PHU" | "HDV"; note?: string }
): Promise<ManagerDepartureGuideAssignment> {
  return apiRequest<ManagerDepartureGuideAssignment>(
    `/api/v1/manager/departures/${encodeURIComponent(departureId)}/guides`,
    { method: "POST", accessToken, body: payload }
  );
}

export function cancelDepartureGuide(
  accessToken: string,
  departureId: string,
  assignmentId: string
): Promise<ManagerDepartureGuideAssignment> {
  return apiRequest<ManagerDepartureGuideAssignment>(
    `/api/v1/manager/departures/${encodeURIComponent(departureId)}/guides/${encodeURIComponent(assignmentId)}/cancel`,
    { method: "POST", accessToken }
  );
}

export async function uploadManagerTourImage(
  accessToken: string,
  file: File
): Promise<string> {
  const body = new FormData();
  body.append("file", file);
  const response = await fetch(`${getApiBaseUrl()}/api/v1/media/tours`, {
    method: "POST",
    headers: {
      Authorization: `Bearer ${accessToken}`,
      Accept: "application/json",
    },
    body,
  });
  const value = (await response.json().catch(() => null)) as {
    url?: string;
    title?: string;
    code?: string;
  } | null;
  if (!response.ok || !value?.url) {
    throw new AuthApiError(
      response.status,
      value?.code || `HTTP_${response.status}`,
      value?.title || "Không thể tải ảnh tour lên Backend."
    );
  }
  return value.url;
}
