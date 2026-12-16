"use client";

import { useRouter } from "next/navigation";
import { useCallback, useEffect, useState } from "react";
import { AuthApiError, clearAuthSession } from "@/lib/api/auth-client";
import {
  fetchAdminCatalog,
  fetchAdminDashboard,
} from "../services/admin-dashboard.service";
import type {
  AdminCatalogType,
  AdminDashboardSummaryResponse,
  PagedAdminCatalogResponse,
} from "../types/admin-dashboard.types";

export function useAdminDashboard(
  accessToken: string | null,
  onForbidden: (message?: string) => void
) {
  const router = useRouter();
  const [data, setData] = useState<AdminDashboardSummaryResponse | null>(null);
  const [loadedKey, setLoadedKey] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [tick, setTick] = useState(0);

  const handleUnauthorized = useCallback(() => {
    clearAuthSession();
    router.replace("/auth/login");
  }, [router]);

  const queryKey = `${accessToken ?? ""}|${tick}`;
  const loading = Boolean(accessToken) && loadedKey !== queryKey;

  useEffect(() => {
    if (!accessToken) return;
    let active = true;

    async function load() {
      try {
        const res = await fetchAdminDashboard(accessToken!, 8);
        if (!active) return;
        setData(res);
        setError(null);
        setLoadedKey(queryKey);
      } catch (err) {
        if (!active) return;
        if (err instanceof AuthApiError) {
          if (err.status === 401) {
            handleUnauthorized();
            return;
          }
          if (err.status === 403) {
            onForbidden(err.message);
            return;
          }
        }
        setError(
          err instanceof AuthApiError
            ? err.message
            : "Không thể tải dữ liệu tổng quan từ Backend."
        );
        setLoadedKey(queryKey);
      }
    }

    void load();
    return () => {
      active = false;
    };
  }, [accessToken, queryKey, handleUnauthorized, onForbidden]);

  return {
    data,
    loading,
    error,
    reload: () => setTick((n) => n + 1),
  };
}

export function useAdminCatalogs(
  accessToken: string | null,
  onForbidden: (message?: string) => void
) {
  const router = useRouter();
  const [catalogType, setCatalogType] = useState<AdminCatalogType>("tour-types");
  const [searchInput, setSearchInput] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize] = useState(20);
  const [tick, setTick] = useState(0);

  const [data, setData] = useState<PagedAdminCatalogResponse | null>(null);
  const [loadedKey, setLoadedKey] = useState("");
  const [error, setError] = useState<string | null>(null);

  const handleUnauthorized = useCallback(() => {
    clearAuthSession();
    router.replace("/auth/login");
  }, [router]);

  const queryKey = `${accessToken ?? ""}|${catalogType}|${appliedSearch}|${statusFilter}|${page}|${pageSize}|${tick}`;
  const loading = Boolean(accessToken) && loadedKey !== queryKey;

  useEffect(() => {
    if (!accessToken) return;
    let active = true;

    async function load() {
      try {
        const res = await fetchAdminCatalog(accessToken!, catalogType, {
          search: appliedSearch,
          status: statusFilter,
          page,
          pageSize,
        });
        if (!active) return;
        setData(res);
        setError(null);
        setLoadedKey(queryKey);
      } catch (err) {
        if (!active) return;
        if (err instanceof AuthApiError) {
          if (err.status === 401) {
            handleUnauthorized();
            return;
          }
          if (err.status === 403) {
            onForbidden(err.message);
            return;
          }
        }
        setError(
          err instanceof AuthApiError
            ? err.message
            : "Không thể tải danh mục quản trị từ Backend."
        );
        setLoadedKey(queryKey);
      }
    }

    void load();
    return () => {
      active = false;
    };
  }, [
    accessToken,
    catalogType,
    appliedSearch,
    statusFilter,
    page,
    pageSize,
    queryKey,
    handleUnauthorized,
    onForbidden,
  ]);

  const selectTab = (nextType: AdminCatalogType) => {
    setCatalogType(nextType);
    setSearchInput("");
    setAppliedSearch("");
    setStatusFilter("");
    setPage(1);
  };

  return {
    catalogType,
    selectTab,
    searchInput,
    setSearchInput,
    appliedSearch,
    applySearch: () => {
      setAppliedSearch(searchInput.trim());
      setPage(1);
    },
    statusFilter,
    setStatusFilter: (v: string) => {
      setStatusFilter(v);
      setPage(1);
    },
    resetFilters: () => {
      setSearchInput("");
      setAppliedSearch("");
      setStatusFilter("");
      setPage(1);
    },
    page,
    setPage,
    data,
    loading,
    error,
    reload: () => setTick((n) => n + 1),
  };
}
