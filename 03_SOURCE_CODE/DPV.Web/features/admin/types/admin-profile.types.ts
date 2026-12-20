import type { AdminAccountRoleItem } from "./admin-accounts.types";

export interface AdminSelfAccount {
  accountId: string;
  username: string;
  email: string;
  status: string;
  emailVerified: boolean;
  phoneNumber: string | null;
  failedLoginCount: number;
  lastLoginAtUtc: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface AdminStaffProfileDetail {
  staffProfileId: string;
  staffCode: string;
  fullName: string;
  birthDateUtc: string | null;
  gender: string | null;
  phoneNumber: string | null;
  address: string | null;
  joinedAtUtc: string | null;
  status: string;
  note: string | null;
}

export interface InternalRoleCount {
  roleCode: string;
  roleName: string;
  activeAccountCount: number;
}

export interface PrivilegedProvisioningPolicy {
  publicSignupAllowedRoles: string[];
  privilegedBootstrapMethod: string;
  webPrivilegedCreationEnabled: boolean;
  bootstrapCommandHint: string;
  activeAdminCount: number;
  internalRoleCounts: InternalRoleCount[];
}

export interface AdminSelfProfileResponse {
  account: AdminSelfAccount;
  activeRoles: AdminAccountRoleItem[];
  staffProfile: AdminStaffProfileDetail | null;
  privilegedPolicy: PrivilegedProvisioningPolicy;
}

export interface UpdateAdminSelfProfileRequest {
  phoneNumber?: string;
  fullName?: string;
  birthDateUtc?: string;
  clearBirthDate?: boolean;
  gender?: string;
  address?: string;
  note?: string;
}

export interface UpdateAdminSelfProfileResponse {
  profile: AdminSelfProfileResponse;
  auditLogId: string;
  message: string;
}
