"use client";

import { useRouter } from "next/navigation";
import { useCallback, useEffect, useState } from "react";
import { AuthApiError, clearAuthSession } from "@/lib/api/auth-client";
import { fetchMyAssignedDepartures } from "../services/guide.service";
import type {
  GuideScheduleScope,
  PagedGuideDeparturesResponse,
} from "../types/guide-api.types";

export function useGuideDepartures(
  accessToken: string | null,
  onForbidden: (message?: string) => void
) {
  const router = useRouter();

  const [scope, setScope] = useState<GuideScheduleScope>("ACTIVE_UPCOMING");
  const [departureStatus, setDepartureStatus] = useState("");
  const [guideRole, setGuideRole] = useState("");
  const [searchInput, setSearchInput] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize] = useState(12);
  const [reloadTick, setReloadTick] = useState(0);

  const [data, setData] = useState<PagedGuideDeparturesResponse | null>(null);
  const [loadedKey, setLoadedKey] = useState("");
  const [error, setError] = useState<string | null>(null);

  const handleUnauthorized = useCallback(() => {
    clearAuthSession();
    router.replace("/auth/login");
  }, [router]);

  const queryKey = `${accessToken ?? ""}|${scope}|${departureStatus}|${guideRole}|${appliedSearch}|${page}|${pageSize}|${reloadTick}`;
  const loading = Boolean(accessToken) && loadedKey !== queryKey;

  useEffect(() => {
    if (!accessToken) {
      return;
    }

    let active = true;

    async function runFetch() {
      try {
        const res = await fetchMyAssignedDepartures(accessToken!, {
          scope,
          departureStatus: departureStatus || undefined,
          guideRole: guideRole || undefined,
          search: appliedSearch || undefined,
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
            : "Không thể tải lịch phân công từ máy chủ Backend."
        );
        setLoadedKey(queryKey);
      }
    }

    void runFetch();

    return () => {
      active = false;
    };
  }, [
    accessToken,
    scope,
    departureStatus,
    guideRole,
    appliedSearch,
    page,
    pageSize,
    queryKey,
    handleUnauthorized,
    onForbidden,
  ]);

  const reload = useCallback(() => {
    setReloadTick((n) => n + 1);
  }, []);

  const changeScope = (nextScope: GuideScheduleScope) => {
    setScope(nextScope);
    setDepartureStatus("");
    setPage(1);
  };

  const changeDepartureStatus = (nextStatus: string) => {
    setDepartureStatus(nextStatus);
    setPage(1);
  };

  const changeGuideRole = (nextRole: string) => {
    setGuideRole(nextRole);
    setPage(1);
  };

  const applySearch = (value?: string) => {
    const next = value !== undefined ? value : searchInput;
    setAppliedSearch(next.trim());
    setPage(1);
  };

  const resetFilters = () => {
    setSearchInput("");
    setAppliedSearch("");
    setDepartureStatus("");
    setGuideRole("");
    setPage(1);
  };

  return {
    scope,
    departureStatus,
    guideRole,
    searchInput,
    setSearchInput,
    appliedSearch,
    page,
    setPage,
    pageSize,
    data,
    loading,
    error,
    reload,
    changeScope,
    changeDepartureStatus,
    changeGuideRole,
    applySearch,
    resetFilters,
  };
}
