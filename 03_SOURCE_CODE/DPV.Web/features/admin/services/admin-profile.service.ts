import { apiRequest } from "@/lib/api/auth-client";
import type {
  AdminSelfProfileResponse,
  UpdateAdminSelfProfileRequest,
  UpdateAdminSelfProfileResponse,
} from "../types/admin-profile.types";

export function fetchAdminSelfProfile(
  accessToken: string
): Promise<AdminSelfProfileResponse> {
  return apiRequest<AdminSelfProfileResponse>("/api/v1/admin/profile/me", {
    method: "GET",
    accessToken,
  });
}

export function updateAdminSelfProfile(
  accessToken: string,
  payload: UpdateAdminSelfProfileRequest
): Promise<UpdateAdminSelfProfileResponse> {
  return apiRequest<UpdateAdminSelfProfileResponse>("/api/v1/admin/profile/me", {
    method: "PATCH",
    accessToken,
    body: payload,
  });
}
