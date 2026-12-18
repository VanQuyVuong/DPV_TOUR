import { apiRequest } from "@/lib/api/auth-client";
import type { AdminToursPage } from "../types/admin-tours.types";

export function fetchAdminTours(
  accessToken: string,
  params: { search?: string; status?: string; page?: number; pageSize?: number }
): Promise<AdminToursPage> {
  const query = new URLSearchParams();
  if (params.search?.trim()) query.set("search", params.search.trim());
  if (params.status) query.set("status", params.status);
  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 20));
  return apiRequest<AdminToursPage>(`/api/v1/admin/tours?${query.toString()}`, {
    method: "GET",
    accessToken,
  });
}
