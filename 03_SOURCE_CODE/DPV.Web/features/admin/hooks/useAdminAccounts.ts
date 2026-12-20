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

export function useAdminAccounts(
  accessToken: string | null,
  onForbidden: (message?: string) => void
) {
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

  const [selectedDetailAccountId, setSelectedDetailAccountId] = useState<string | null>(null);
  const [selectedDetail, setSelectedDetail] = useState<AdminAccountDetail | null>(null);
  const [detailLoading, setDetailLoading] = useState(false);
  const [detailError, setDetailError] = useState<string | null>(null);
  const [detailRefreshWarning, setDetailRefreshWarning] = useState<string | null>(null);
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
  }, [
    accessToken,
    appliedSearch,
    roleFilter,
    statusFilter,
    page,
    pageSize,
    queryKey,
    handleUnauthorized,
    onForbidden,
  ]);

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

    setSelectedDetailAccountId(accountId);
    setDetailOpen(true);
    setDetailLoading(true);
    setDetailError(null);
    setDetailRefreshWarning(null);
    setSelectedDetail(null);

    try {
      const detail = await fetchAdminAccountDetail(accessToken, accountId);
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
          : "Không thể tải chi tiết tài khoản."
      );
    } finally {
      setDetailLoading(false);
    }
  };

  const reloadDetail = async () => {
    if (!selectedDetailAccountId) return;
    await openDetail(selectedDetailAccountId);
  };

  const closeDetail = () => {
    setDetailOpen(false);
    setSelectedDetailAccountId(null);
    setSelectedDetail(null);
    setDetailError(null);
    setDetailRefreshWarning(null);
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

  const confirmStatusChange = async (reason: string): Promise<boolean> => {
    if (!accessToken || !statusTarget) return false;

    setSubmittingStatus(true);
    setStatusDialogError(null);

    const updatedAccountId = statusTarget.account.accountId;
    let patchResult;

    // 1. Isolated PATCH request — errors here belong strictly to the status change operation.
    try {
      patchResult = await updateAdminAccountStatus(
        accessToken,
        updatedAccountId,
        {
          status: statusTarget.targetStatus,
          reason,
        }
      );
    } catch (err) {
      if (err instanceof AuthApiError) {
        if (err.status === 401) {
          setSubmittingStatus(false);
          handleUnauthorized();
          return false;
        }

        if (err.status === 403) {
          setSubmittingStatus(false);
          setStatusTarget(null);
          onForbidden(err.message);
          return false;
        }
      }

      setStatusDialogError(
        err instanceof AuthApiError
          ? err.message
          : "Không thể cập nhật trạng thái tài khoản."
      );
      setSubmittingStatus(false);
      return false;
    }

    // PATCH succeeded: close dialog, report success, update opened detail snapshot, and trigger list reload.
    setStatusTarget(null);
    setSubmittingStatus(false);
    setBanner({
      kind: "success",
      text: `${patchResult.message} (${patchResult.username}: ${patchResult.previousStatus} → ${patchResult.status} • Mã nhật ký: ${patchResult.auditLogId})`,
    });
    reload();

    if (detailOpen && selectedDetail?.accountId === updatedAccountId) {
      const confirmedLockedUntil = patchResult.lockedUntilUtc;
      const isTempLockedNow =
        confirmedLockedUntil !== null &&
        new Date(confirmedLockedUntil).getTime() > Date.now();

      setSelectedDetail((prev) =>
        prev && prev.accountId === updatedAccountId
          ? {
              ...prev,
              status: patchResult.status,
              failedLoginCount: patchResult.failedLoginCount,
              lockedUntilUtc: confirmedLockedUntil,
              isTemporarilyLocked: isTempLockedNow,
              updatedAtUtc: patchResult.updatedAtUtc,
            }
          : prev
      );

      // 2. Isolated detail refresh — failures here NEVER report the PATCH as failed.
      try {
        const refreshedDetail = await fetchAdminAccountDetail(accessToken, updatedAccountId);
        setSelectedDetail(refreshedDetail);
        setDetailRefreshWarning(null);
      } catch (refreshErr) {
        if (refreshErr instanceof AuthApiError) {
          if (refreshErr.status === 401) {
            handleUnauthorized();
            return true;
          }

          if (refreshErr.status === 403) {
            setDetailOpen(false);
            onForbidden(refreshErr.message);
            return true;
          }
        }

        setDetailRefreshWarning(
          "Trạng thái tài khoản đã được cập nhật thành công, nhưng chưa thể tải lại toàn bộ chi tiết mới nhất. Bạn có thể bấm 'Tải lại chi tiết' để đồng bộ."
        );
      }
    }

    return true;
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
    detailRefreshWarning,
    selectedDetail,
    openDetail,
    reloadDetail,
    closeDetail,
    statusTarget,
    submittingStatus,
    statusDialogError,
    openStatusDialog,
    closeStatusDialog,
    confirmStatusChange,
  };
}
