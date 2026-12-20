import { apiRequest } from "@/lib/api/auth-client";
import type {
  AdminAccountDetail,
  AdminAccountsFilterParams,
  PagedAccountsResponse,
  UpdateAccountStatusRequest,
  UpdateAccountStatusResponse,
} from "../types/admin-accounts.types";

export function fetchAdminAccounts(
  accessToken: string,
  params: AdminAccountsFilterParams = {}
): Promise<PagedAccountsResponse> {
  const query = new URLSearchParams();

  if (params.search && params.search.trim().length > 0) {
    query.set("search", params.search.trim());
  }

  if (params.role) {
    query.set("role", params.role);
  }

  if (params.status) {
    query.set("status", params.status);
  }

  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 20));

  const qs = query.toString();
  return apiRequest<PagedAccountsResponse>(`/api/v1/admin/accounts?${qs}`, {
    method: "GET",
    accessToken,
  });
}

export function fetchAdminAccountDetail(
  accessToken: string,
  accountId: string
): Promise<AdminAccountDetail> {
  return apiRequest<AdminAccountDetail>(
    `/api/v1/admin/accounts/${encodeURIComponent(accountId)}`,
    {
      method: "GET",
      accessToken,
    }
  );
}

export function updateAdminAccountStatus(
  accessToken: string,
  accountId: string,
  payload: UpdateAccountStatusRequest
): Promise<UpdateAccountStatusResponse> {
  return apiRequest<UpdateAccountStatusResponse>(
    `/api/v1/admin/accounts/${encodeURIComponent(accountId)}/status`,
    {
      method: "PATCH",
      accessToken,
      body: {
        status: payload.status,
        reason: payload.reason?.trim() ? payload.reason.trim() : undefined,
      },
    }
  );
}

export interface CreateAdminAccountPayload {
  username: string;
  email: string;
  password: string;
  phoneNumber?: string | null;
  fullName?: string | null;
  roleCodes: string[];
}

export interface UpdateAdminAccountPayload {
  email: string;
  phoneNumber?: string | null;
  newPassword?: string | null;
  fullName?: string | null;
}

export function createAdminAccount(
  accessToken: string,
  payload: CreateAdminAccountPayload
): Promise<{ accountId: string; username: string; message: string }> {
  return apiRequest("/api/v1/admin/accounts", {
    method: "POST",
    accessToken,
    body: payload,
  });
}

export function updateAdminAccount(
  accessToken: string,
  accountId: string,
  payload: UpdateAdminAccountPayload
): Promise<{ accountId: string; username: string; message: string }> {
  return apiRequest(`/api/v1/admin/accounts/${encodeURIComponent(accountId)}`, {
    method: "PUT",
    accessToken,
    body: payload,
  });
}

export function deleteAdminAccount(
  accessToken: string,
  accountId: string
): Promise<void> {
  return apiRequest(`/api/v1/admin/accounts/${encodeURIComponent(accountId)}`, {
    method: "DELETE",
    accessToken,
  });
}
