import type { AdminAuditLogSummary } from "./admin-audit-logs.types";

export interface AdminDashboardRoleBreakdown {
  roleCode: string;
  roleName: string;
  activeAccountCount: number;
  totalAssignedCount: number;
}

export interface AdminDashboardAccountMetrics {
  total: number;
  active: number;
  locked: number;
  temporarilyLocked: number;
  byRole: AdminDashboardRoleBreakdown[];
}

export interface AdminDashboardCatalogMetrics {
  departmentsTotal: number;
  departmentsActive: number;
  tourTypesTotal: number;
  tourTypesActive: number;
  countriesTotal: number;
  provincesTotal: number;
  placesTotal: number;
  languagesTotal: number;
}

export interface AdminDashboardOperationMetrics {
  toursTotal: number;
  toursByStatus: Record<string, number>;
  departuresTotal: number;
  departuresByStatus: Record<string, number>;
  bookingsTotal: number;
  bookingsByStatus: Record<string, number>;
}

export interface AdminDashboardSummaryResponse {
  generatedAtUtc: string;
  accounts: AdminDashboardAccountMetrics;
  organizationAndCatalogs: AdminDashboardCatalogMetrics;
  operations: AdminDashboardOperationMetrics;
  totalAuditLogs: number;
  recentAuditLogs: AdminAuditLogSummary[];
}

export type AdminCatalogType =
  | "tour-types"
  | "departments"
  | "countries"
  | "provinces"
  | "places"
  | "languages";

export interface AdminCatalogTabMeta {
  type: AdminCatalogType;
  label: string;
  collectionName: string;
}

export const ADMIN_CATALOG_TABS: readonly AdminCatalogTabMeta[] = [
  { type: "tour-types", label: "Loại tour", collectionName: "LOAI_TOUR" },
  { type: "departments", label: "Phòng ban", collectionName: "BAN" },
  { type: "countries", label: "Quốc gia", collectionName: "QUOC_GIA" },
  { type: "provinces", label: "Tỉnh thành", collectionName: "TINH_THANH" },
  { type: "places", label: "Địa điểm", collectionName: "DIA_DIEM" },
  { type: "languages", label: "Ngôn ngữ", collectionName: "NGON_NGU" },
] as const;

export interface AdminCatalogItem {
  id: string;
  code: string | null;
  name: string;
  status: string;
  description: string | null;
  category: string | null;
  parentId: string | null;
  parentName: string | null;
  address: string | null;
  createdAtUtc: string | null;
  updatedAtUtc: string | null;
}

export interface PagedAdminCatalogResponse {
  catalogType: string;
  collectionName: string;
  items: AdminCatalogItem[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
