"use client";

import { useRouter } from "next/navigation";
import { useCallback, useEffect, useState } from "react";
import { AuthApiError, clearAuthSession } from "@/lib/api/auth-client";
import {
  fetchAdminAuditLogDetail,
  fetchAdminAuditLogs,
} from "../services/admin-audit-logs.service";
import type {
  AdminAuditLogDetail,
  PagedAuditLogsResponse,
} from "../types/admin-audit-logs.types";

export function useAdminAuditLogs(
  accessToken: string | null,
  onForbidden: (message?: string) => void
) {
  const router = useRouter();

  const [searchInput, setSearchInput] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [actionFilter, setActionFilter] = useState("");
  const [resourceTypeFilter, setResourceTypeFilter] = useState("");
  const [resultFilter, setResultFilter] = useState("");
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize] = useState(15);
  const [reloadTick, setReloadTick] = useState(0);

  const [data, setData] = useState<PagedAuditLogsResponse | null>(null);
  const [loadedKey, setLoadedKey] = useState("");
  const [listError, setListError] = useState<string | null>(null);

  const [detailOpen, setDetailOpen] = useState(false);
  const [detailLoading, setDetailLoading] = useState(false);
  const [detailError, setDetailError] = useState<string | null>(null);
  const [selectedDetail, setSelectedDetail] = useState<AdminAuditLogDetail | null>(null);

  const handleUnauthorized = useCallback(() => {
    clearAuthSession();
    router.replace("/auth/login");
  }, [router]);

  const fromUtc = fromDate ? new Date(`${fromDate}T00:00:00.000Z`).toISOString() : undefined;
  const toUtc = toDate ? new Date(`${toDate}T23:59:59.999Z`).toISOString() : undefined;

  const queryKey = `${accessToken ?? ""}|${appliedSearch}|${actionFilter}|${resourceTypeFilter}|${resultFilter}|${fromUtc ?? ""}|${toUtc ?? ""}|${page}|${pageSize}|${reloadTick}`;
  const loading = Boolean(accessToken) && loadedKey !== queryKey;

  useEffect(() => {
    if (!accessToken) return;
    let active = true;

    async function load() {
      try {
        const res = await fetchAdminAuditLogs(accessToken!, {
          search: appliedSearch,
          action: actionFilter,
          resourceType: resourceTypeFilter,
          result: resultFilter,
          fromUtc,
          toUtc,
          page,
          pageSize,
        });
        if (!active) return;
        setData(res);
        setListError(null);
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
        setListError(
          err instanceof AuthApiError
            ? err.message
            : "Không thể tải nhật ký hệ thống từ Backend."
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
    appliedSearch,
    actionFilter,
    resourceTypeFilter,
    resultFilter,
    fromUtc,
    toUtc,
    page,
    pageSize,
    queryKey,
    handleUnauthorized,
    onForbidden,
  ]);

  const openDetail = async (auditLogId: string) => {
    if (!accessToken) return;
    setDetailOpen(true);
    setDetailLoading(true);
    setDetailError(null);
    setSelectedDetail(null);

    try {
      const detail = await fetchAdminAuditLogDetail(accessToken, auditLogId);
      setSelectedDetail(detail);
    } catch (err) {
      if (err instanceof AuthApiError) {
        if (err.status === 401) {
          handleUnauthorized();
          return;
        }
        if (err.status === 403) {
          setDetailOpen(false);
          onForbidden(err.message);
          return;
        }
      }
      setDetailError(
        err instanceof AuthApiError
          ? err.message
          : "Không thể tải chi tiết bản ghi nhật ký."
      );
    } finally {
      setDetailLoading(false);
    }
  };

  const closeDetail = () => {
    setDetailOpen(false);
    setSelectedDetail(null);
    setDetailError(null);
  };

  const applySearch = () => {
    setAppliedSearch(searchInput.trim());
    setPage(1);
  };

  const resetFilters = () => {
    setSearchInput("");
    setAppliedSearch("");
    setActionFilter("");
    setResourceTypeFilter("");
    setResultFilter("");
    setFromDate("");
    setToDate("");
    setPage(1);
  };

  return {
    searchInput,
    setSearchInput,
    appliedSearch,
    actionFilter,
    setActionFilter: (v: string) => {
      setActionFilter(v);
      setPage(1);
    },
    resourceTypeFilter,
    setResourceTypeFilter: (v: string) => {
      setResourceTypeFilter(v);
      setPage(1);
    },
    resultFilter,
    setResultFilter: (v: string) => {
      setResultFilter(v);
      setPage(1);
    },
    fromDate,
    setFromDate: (v: string) => {
      setFromDate(v);
      setPage(1);
    },
    toDate,
    setToDate: (v: string) => {
      setToDate(v);
      setPage(1);
    },
    page,
    setPage,
    data,
    loading,
    listError,
    reload: () => setReloadTick((n) => n + 1),
    applySearch,
    resetFilters,
    detailOpen,
    detailLoading,
    detailError,
    selectedDetail,
    openDetail,
    closeDetail,
  };
}
