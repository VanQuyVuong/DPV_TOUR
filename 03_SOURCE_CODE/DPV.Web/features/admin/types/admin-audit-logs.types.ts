export interface AdminAuditLogSummary {
  auditLogId: string;
  actorAccountId: string | null;
  actorUsername: string | null;
  actorEmail: string | null;
  action: string;
  tableName: string | null;
  recordId: string | null;
  resourceType: string | null;
  resourceId: string | null;
  result: string | null;
  ipAddress: string | null;
  correlationId: string | null;
  createdAtUtc: string;
  hasChanges: boolean;
}

export interface PagedAuditLogsResponse {
  items: AdminAuditLogSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface AdminAuditLogDetail {
  auditLogId: string;
  actorAccountId: string | null;
  actorUsername: string | null;
  actorEmail: string | null;
  action: string;
  tableName: string | null;
  recordId: string | null;
  resourceType: string | null;
  resourceId: string | null;
  result: string | null;
  ipAddress: string | null;
  correlationId: string | null;
  createdAtUtc: string;
  oldData: Record<string, string | null> | null;
  newData: Record<string, string | null> | null;
}

export interface AdminAuditLogsFilterParams {
  action?: string;
  resourceType?: string;
  result?: string;
  search?: string;
  fromUtc?: string;
  toUtc?: string;
  page?: number;
  pageSize?: number;
}

export const KNOWN_AUDIT_ACTIONS: readonly string[] = [
  "LOCK_ACCOUNT",
  "UNLOCK_ACCOUNT",
  "ASSIGN_ROLE",
  "REVOKE_ROLE",
  "UPDATE_ADMIN_PROFILE",
] as const;
