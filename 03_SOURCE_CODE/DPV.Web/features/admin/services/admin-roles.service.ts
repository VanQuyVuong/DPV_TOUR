import { apiRequest } from "@/lib/api/auth-client";
import type {
  AccountRoleAssignmentsResponse,
  AdminRoleCatalogResponse,
  AssignAccountRoleRequest,
  AssignAccountRoleResponse,
  RevokeAccountRoleRequest,
  RevokeAccountRoleResponse,
} from "../types/admin-roles.types";

export function fetchAdminRoleCatalog(
  accessToken: string,
  includePermissions = true
): Promise<AdminRoleCatalogResponse> {
  const qs = new URLSearchParams({ includePermissions: String(includePermissions) }).toString();
  return apiRequest<AdminRoleCatalogResponse>(`/api/v1/admin/roles?${qs}`, {
    method: "GET",
    accessToken,
  });
}

export function fetchAccountRoleAssignments(
  accessToken: string,
  accountId: string,
  historyLimit = 20
): Promise<AccountRoleAssignmentsResponse> {
  const qs = new URLSearchParams({ historyLimit: String(historyLimit) }).toString();
  return apiRequest<AccountRoleAssignmentsResponse>(
    `/api/v1/admin/accounts/${encodeURIComponent(accountId)}/roles?${qs}`,
    {
      method: "GET",
      accessToken,
    }
  );
}

export function assignAccountRole(
  accessToken: string,
  accountId: string,
  payload: AssignAccountRoleRequest
): Promise<AssignAccountRoleResponse> {
  return apiRequest<AssignAccountRoleResponse>(
    `/api/v1/admin/accounts/${encodeURIComponent(accountId)}/roles`,
    {
      method: "POST",
      accessToken,
      body: {
        roleCode: payload.roleCode,
        reason: payload.reason?.trim() ? payload.reason.trim() : undefined,
        endsAtUtc: payload.endsAtUtc || undefined,
      },
    }
  );
}

export function revokeAccountRole(
  accessToken: string,
  accountId: string,
  roleCode: string,
  payload: RevokeAccountRoleRequest = {}
): Promise<RevokeAccountRoleResponse> {
  return apiRequest<RevokeAccountRoleResponse>(
    `/api/v1/admin/accounts/${encodeURIComponent(accountId)}/roles/${encodeURIComponent(roleCode)}/revoke`,
    {
      method: "POST",
      accessToken,
      body: {
        reason: payload.reason?.trim() ? payload.reason.trim() : undefined,
      },
    }
  );
}
