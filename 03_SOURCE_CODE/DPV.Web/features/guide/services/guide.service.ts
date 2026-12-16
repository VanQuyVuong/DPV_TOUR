import { apiRequest } from "@/lib/api/auth-client";
import type {
  GuideDepartureDetailResponse,
  GuideDeparturesFilterParams,
  GuidePassengersFilterParams,
  PagedGuideDeparturesResponse,
  PagedGuidePassengersResponse,
} from "../types/guide-api.types";

export function fetchMyAssignedDepartures(
  accessToken: string,
  params: GuideDeparturesFilterParams = {}
): Promise<PagedGuideDeparturesResponse> {
  const query = new URLSearchParams();

  if (params.scope) {
    query.set("scope", params.scope);
  }

  if (params.departureStatus) {
    query.set("departureStatus", params.departureStatus);
  }

  if (params.guideRole) {
    query.set("guideRole", params.guideRole);
  }

  if (params.search && params.search.trim().length > 0) {
    query.set("search", params.search.trim());
  }

  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 12));

  return apiRequest<PagedGuideDeparturesResponse>(
    `/api/v1/guides/me/departures?${query.toString()}`,
    {
      method: "GET",
      accessToken,
    }
  );
}

export function fetchGuideDepartureDetail(
  accessToken: string,
  departureId: string
): Promise<GuideDepartureDetailResponse> {
  return apiRequest<GuideDepartureDetailResponse>(
    `/api/v1/departures/${encodeURIComponent(departureId)}/guide-detail`,
    {
      method: "GET",
      accessToken,
    }
  );
}

export function fetchGuideDeparturePassengers(
  accessToken: string,
  departureId: string,
  params: GuidePassengersFilterParams = {}
): Promise<PagedGuidePassengersResponse> {
  const query = new URLSearchParams();

  if (params.search && params.search.trim().length > 0) {
    query.set("search", params.search.trim());
  }

  if (params.passengerType) {
    query.set("passengerType", params.passengerType);
  }

  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 50));

  return apiRequest<PagedGuidePassengersResponse>(
    `/api/v1/departures/${encodeURIComponent(departureId)}/passengers?${query.toString()}`,
    {
      method: "GET",
      accessToken,
    }
  );
}
