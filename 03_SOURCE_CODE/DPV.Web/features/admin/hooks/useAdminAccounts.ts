"use client";

import { useRouter } from "next/navigation";
import { useCallback, useEffect, useState } from "react";
import {
  AuthApiError,
  clearAuthSession,
  type OfficialRoleCode,
} from "@/lib/api/auth-client";
import {
  fetchAdminAccountDetail,
  fetchAdminAccounts,
  updateAdminAccountStatus,
} from "../services/admin-accounts.service";
import type {
  AccountStatusCode,
  AdminAccountDetail,
  AdminAccountSummary,
  PagedAccountsResponse,
} from "../types/admin-accounts.types";

export interface AdminBannerMessage {
  kind: "success" | "error";
  text: string;
}

export function useAdminAccounts(accessToken: string | null) {
  const router = useRouter();

  const [searchInput, setSearchInput] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [roleFilter, setRoleFilter] = useState<OfficialRoleCode | "">("");
  const [statusFilter, setStatusFilter] = useState<AccountStatusCode | "">("");
  const [page, setPage] = useState(1);
  const [pageSize] = useState(10);
  const [reloadTick, setReloadTick] = useState(0);

  const [data, setData] = useState<PagedAccountsResponse | null>(null);
  const [loadedKey, setLoadedKey] = useState("");
  const [listError, setListError] = useState<string | null>(null);
  const [banner, setBanner] = useState<AdminBannerMessage | null>(null);

  const [selectedDetail, setSelectedDetail] = useState<AdminAccountDetail | null>(null);
  const [detailLoading, setDetailLoading] = useState(false);
  const [detailError, setDetailError] = useState<string | null>(null);
  const [detailOpen, setDetailOpen] = useState(false);

  const [statusTarget, setStatusTarget] = useState<{
    account: AdminAccountSummary;
    targetStatus: AccountStatusCode;
  } | null>(null);
  const [submittingStatus, setSubmittingStatus] = useState(false);
  const [statusDialogError, setStatusDialogError] = useState<string | null>(null);

  const handleUnauthorized = useCallback(() => {
    clearAuthSession();
    router.replace("/auth/login");
  }, [router]);

  const queryKey = `${accessToken ?? ""}|${appliedSearch}|${roleFilter}|${statusFilter}|${page}|${pageSize}|${reloadTick}`;
  const loading = Boolean(accessToken) && loadedKey !== queryKey;

  useEffect(() => {
    if (!accessToken) {
      return;
    }

    let active = true;

    async function runFetch() {
      try {
        const response = await fetchAdminAccounts(accessToken!, {
          search: appliedSearch,
          role: roleFilter,
          status: statusFilter,
          page,
          pageSize,
        });
        if (!active) return;
        setData(response);
        setListError(null);
        setLoadedKey(queryKey);
      } catch (err) {
        if (!active) return;
        if (err instanceof AuthApiError && err.status === 401) {
          handleUnauthorized();
          return;
        }

        const message =
          err instanceof AuthApiError
            ? err.message
            : "Không thể tải danh sách tài khoản từ máy chủ Backend.";
        setListError(message);
        setLoadedKey(queryKey);
      }
    }

    void runFetch();

    return () => {
      active = false;
    };
  }, [accessToken, appliedSearch, roleFilter, statusFilter, page, pageSize, queryKey, handleUnauthorized]);

  const reload = useCallback(() => {
    setReloadTick((n) => n + 1);
  }, []);

  const applySearch = (value?: string) => {
    const next = value !== undefined ? value : searchInput;
    setAppliedSearch(next.trim());
    setPage(1);
  };

  const resetFilters = () => {
    setSearchInput("");
    setAppliedSearch("");
    setRoleFilter("");
    setStatusFilter("");
    setPage(1);
  };

  const changeRoleFilter = (role: OfficialRoleCode | "") => {
    setRoleFilter(role);
    setPage(1);
  };

  const changeStatusFilter = (status: AccountStatusCode | "") => {
    setStatusFilter(status);
    setPage(1);
  };

  const openDetail = async (accountId: string) => {
    if (!accessToken) return;

    setDetailOpen(true);
    setDetailLoading(true);
    setDetailError(null);
    setSelectedDetail(null);

    try {
      const detail = await fetchAdminAccountDetail(accessToken, accountId);
      setSelectedDetail(detail);
    } catch (err) {
      if (err instanceof AuthApiError && err.status === 401) {
        handleUnauthorized();
        return;
      }

      setDetailError(
        err instanceof AuthApiError
          ? err.message
          : "Không thể tải chi tiết tài khoản."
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

  const openStatusDialog = (account: AdminAccountSummary) => {
    const targetStatus: AccountStatusCode =
      account.status === "HOAT_DONG" ? "DA_KHOA" : "HOAT_DONG";
    setStatusDialogError(null);
    setStatusTarget({ account, targetStatus });
  };

  const closeStatusDialog = () => {
    if (submittingStatus) return;
    setStatusTarget(null);
    setStatusDialogError(null);
  };

  const confirmStatusChange = async (reason: string) => {
    if (!accessToken || !statusTarget) return;

    setSubmittingStatus(true);
    setStatusDialogError(null);

    try {
      const result = await updateAdminAccountStatus(
        accessToken,
        statusTarget.account.accountId,
        {
          status: statusTarget.targetStatus,
          reason,
        }
      );

      setBanner({
        kind: "success",
        text: `${result.message} (${result.username}: ${result.previousStatus} → ${result.status} • Mã nhật ký: ${result.auditLogId})`,
      });

      const updatedAccountId = statusTarget.account.accountId;
      setStatusTarget(null);
      reload();

      if (detailOpen && selectedDetail?.accountId === updatedAccountId) {
        const refreshedDetail = await fetchAdminAccountDetail(accessToken, updatedAccountId);
        setSelectedDetail(refreshedDetail);
      }
    } catch (err) {
      if (err instanceof AuthApiError && err.status === 401) {
        handleUnauthorized();
        return;
      }

      setStatusDialogError(
        err instanceof AuthApiError
          ? err.message
          : "Không thể cập nhật trạng thái tài khoản."
      );
    } finally {
      setSubmittingStatus(false);
    }
  };

  return {
    searchInput,
    setSearchInput,
    appliedSearch,
    roleFilter,
    statusFilter,
    page,
    setPage,
    pageSize,
    data,
    loading,
    listError,
    banner,
    dismissBanner: () => setBanner(null),
    reload,
    applySearch,
    resetFilters,
    changeRoleFilter,
    changeStatusFilter,
    detailOpen,
    detailLoading,
    detailError,
    selectedDetail,
    openDetail,
    closeDetail,
    statusTarget,
    submittingStatus,
    statusDialogError,
    openStatusDialog,
    closeStatusDialog,
    confirmStatusChange,
  };
}
