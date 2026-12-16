import type { OfficialRoleCode } from "@/lib/api/auth-client";

export interface AdminPermissionItem {
  permissionId: string;
  code: string;
  name: string;
  group: string | null;
  description: string | null;
}

export interface AdminRoleCatalogItem {
  roleId: string;
  roleCode: string;
  roleName: string;
  description: string | null;
  activeAccountCount: number;
  totalAssignedCount: number;
  permissions: AdminPermissionItem[];
}

export interface AdminRoleCatalogResponse {
  items: AdminRoleCatalogItem[];
}

export interface AccountActiveRoleItem {
  assignmentId: string;
  roleId: string;
  roleCode: string;
  roleName: string;
  assignedAtUtc: string;
  endsAtUtc: string | null;
  assignedByAccountId: string | null;
  assignedByUsername: string | null;
  reason: string | null;
}

export interface AccountRoleHistoryItem {
  historyId: string;
  roleId: string;
  roleCode: string;
  roleName: string;
  action: string;
  startedAtUtc: string | null;
  endedAtUtc: string | null;
  performedByAccountId: string | null;
  performedByUsername: string | null;
  reason: string | null;
  createdAtUtc: string;
}

export interface AccountRoleAssignmentsResponse {
  accountId: string;
  username: string;
  email: string;
  status: string;
  activeRoles: AccountActiveRoleItem[];
  roleHistory: AccountRoleHistoryItem[];
}

export interface AssignAccountRoleRequest {
  roleCode: OfficialRoleCode;
  reason?: string;
  endsAtUtc?: string | null;
}

export interface AssignAccountRoleResponse {
  assignmentId: string;
  accountId: string;
  username: string;
  roleCode: string;
  roleName: string;
  reactivated: boolean;
  assignedAtUtc: string;
  endsAtUtc: string | null;
  roleHistoryId: string;
  auditLogId: string;
  activeRoles: string[];
  message: string;
}

export interface RevokeAccountRoleRequest {
  reason?: string;
}

export interface RevokeAccountRoleResponse {
  accountId: string;
  username: string;
  revokedRoleCode: string;
  revokedRoleName: string;
  revokedAtUtc: string;
  roleHistoryId: string;
  auditLogId: string;
  remainingActiveRoles: string[];
  message: string;
}
