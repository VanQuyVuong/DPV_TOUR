import type { OfficialRoleCode } from "@/lib/api/auth-client";

export type AccountStatusCode = "HOAT_DONG" | "DA_KHOA";

export const ACCOUNT_STATUS_LABELS: Record<AccountStatusCode, string> = {
  HOAT_DONG: "Hoạt động",
  DA_KHOA: "Đã khóa",
};

export interface AdminAccountSummary {
  accountId: string;
  username: string;
  email: string;
  status: string;
  emailVerified: boolean;
  phoneNumber: string | null;
  roles: string[];
  isTemporarilyLocked: boolean;
  lockedUntilUtc: string | null;
  lastLoginAtUtc: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
  staffName?: string | null;
  departmentAssignments?: AdminAccountDepartmentAssignment[] | null;
}

export interface PagedAccountsResponse {
  items: AdminAccountSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface AdminAccountRoleItem {
  roleCode: string;
  roleName: string;
  assignedAtUtc: string;
  endsAtUtc: string | null;
}

export interface AdminAccountDepartmentAssignment {
  departmentId: string;
  departmentCode: string;
  departmentName: string;
  departmentStatus: string;
  position: string;
  assignedAtUtc: string;
}

export interface LinkedStaffProfileSummary {
  staffProfileId: string;
  staffCode: string;
  fullName: string;
  phoneNumber: string | null;
  status: string;
  joinedAtUtc: string | null;
  departmentAssignments?: AdminAccountDepartmentAssignment[] | null;
}

export interface LinkedCustomerProfileSummary {
  customerProfileId: string;
  customerCode: string;
  fullName: string;
  phoneNumber: string | null;
  nationality: string | null;
  createdAtUtc: string;
}

export interface AdminAccountDetail {
  accountId: string;
  username: string;
  email: string;
  status: string;
  emailVerified: boolean;
  phoneNumber: string | null;
  failedLoginCount: number;
  isTemporarilyLocked: boolean;
  lockedUntilUtc: string | null;
  lastLoginAtUtc: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
  activeRoles: AdminAccountRoleItem[];
  staffProfile: LinkedStaffProfileSummary | null;
  customerProfile: LinkedCustomerProfileSummary | null;
}

export interface UpdateAccountStatusRequest {
  status: AccountStatusCode;
  reason?: string;
}

export interface UpdateAccountStatusResponse {
  accountId: string;
  username: string;
  previousStatus: string;
  status: string;
  failedLoginCount: number;
  lockedUntilUtc: string | null;
  updatedAtUtc: string;
  auditLogId: string;
  message: string;
}

export interface AdminAccountsFilterParams {
  search?: string;
  role?: OfficialRoleCode | "";
  status?: AccountStatusCode | "";
  page?: number;
  pageSize?: number;
}
