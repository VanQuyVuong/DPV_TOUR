"use client";

import { useRouter } from "next/navigation";
import { useCallback, useEffect, useState } from "react";
import {
  AuthApiError,
  clearAuthSession,
  type OfficialRoleCode,
} from "@/lib/api/auth-client";
import { fetchAdminAccounts } from "../services/admin-accounts.service";
import {
  assignAccountRole,
  fetchAccountRoleAssignments,
  fetchAdminRoleCatalog,
  revokeAccountRole,
} from "../services/admin-roles.service";
import type { AdminAccountSummary } from "../types/admin-accounts.types";
import type {
  AccountRoleAssignmentsResponse,
  AdminRoleCatalogItem,
} from "../types/admin-roles.types";

export interface RoleBannerMessage {
  kind: "success" | "error";
  text: string;
}

export function useAdminRoles(
  accessToken: string | null,
  onForbidden: (message?: string) => void
) {
  const router = useRouter();

  const [catalog, setCatalog] = useState<AdminRoleCatalogItem[]>([]);
  const [catalogLoadedKey, setCatalogLoadedKey] = useState("");
  const [catalogError, setCatalogError] = useState<string | null>(null);
  const [catalogTick, setCatalogTick] = useState(0);

  const [accountSearchInput, setAccountSearchInput] = useState("");
  const [appliedAccountSearch, setAppliedAccountSearch] = useState("");
  const [accounts, setAccounts] = useState<AdminAccountSummary[]>([]);
  const [accountsLoadedKey, setAccountsLoadedKey] = useState("");
  const [accountsError, setAccountsError] = useState<string | null>(null);
  const [accountsTick, setAccountsTick] = useState(0);

  const [selectedAccountId, setSelectedAccountId] = useState<string | null>(null);
  const [selectedAssignments, setSelectedAssignments] =
    useState<AccountRoleAssignmentsResponse | null>(null);
  const [detailLoadedKey, setDetailLoadedKey] = useState("");
  const [detailError, setDetailError] = useState<string | null>(null);
  const [detailTick, setDetailTick] = useState(0);

  const [submitting, setSubmitting] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const [banner, setBanner] = useState<RoleBannerMessage | null>(null);

  const handleUnauthorized = useCallback(() => {
    clearAuthSession();
    router.replace("/auth/login");
  }, [router]);

  const catalogQueryKey = `${accessToken ?? ""}|${catalogTick}`;
  const catalogLoading = Boolean(accessToken) && catalogLoadedKey !== catalogQueryKey;

  useEffect(() => {
    if (!accessToken) return;
    let active = true;

    async function loadCatalog() {
      try {
        const res = await fetchAdminRoleCatalog(accessToken!, true);
        if (!active) return;
        setCatalog(res.items);
        setCatalogError(null);
        setCatalogLoadedKey(catalogQueryKey);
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
        setCatalogError(
          err instanceof AuthApiError
            ? err.message
            : "Không thể tải danh mục vai trò từ Backend."
        );
        setCatalogLoadedKey(catalogQueryKey);
      }
    }

    void loadCatalog();
    return () => {
      active = false;
    };
  }, [accessToken, catalogQueryKey, handleUnauthorized, onForbidden]);

  const accountsQueryKey = `${accessToken ?? ""}|${appliedAccountSearch}|${accountsTick}`;
  const accountsLoading = Boolean(accessToken) && accountsLoadedKey !== accountsQueryKey;

  useEffect(() => {
    if (!accessToken) return;
    let active = true;

    async function loadAccounts() {
      try {
        const res = await fetchAdminAccounts(accessToken!, {
          search: appliedAccountSearch,
          page: 1,
          pageSize: 15,
        });
        if (!active) return;
        setAccounts(res.items);
        setAccountsError(null);
        setAccountsLoadedKey(accountsQueryKey);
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
        setAccountsError(
          err instanceof AuthApiError
            ? err.message
            : "Không thể tải danh sách tài khoản."
        );
        setAccountsLoadedKey(accountsQueryKey);
      }
    }

    void loadAccounts();
    return () => {
      active = false;
    };
  }, [accessToken, appliedAccountSearch, accountsQueryKey, handleUnauthorized, onForbidden]);

  const detailQueryKey = `${accessToken ?? ""}|${selectedAccountId ?? ""}|${detailTick}`;
  const detailLoading =
    Boolean(accessToken) &&
    Boolean(selectedAccountId) &&
    detailLoadedKey !== detailQueryKey;

  useEffect(() => {
    if (!accessToken || !selectedAccountId) return;
    let active = true;

    async function loadDetail() {
      try {
        const res = await fetchAccountRoleAssignments(accessToken!, selectedAccountId!, 20);
        if (!active) return;
        setSelectedAssignments(res);
        setDetailError(null);
        setDetailLoadedKey(detailQueryKey);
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
        setDetailError(
          err instanceof AuthApiError
            ? err.message
            : "Không thể tải vai trò và lịch sử của tài khoản."
        );
        setDetailLoadedKey(detailQueryKey);
      }
    }

    void loadDetail();
    return () => {
      active = false;
    };
  }, [accessToken, selectedAccountId, detailQueryKey, handleUnauthorized, onForbidden]);

  const refreshAll = useCallback(() => {
    setCatalogTick((n) => n + 1);
    setAccountsTick((n) => n + 1);
    if (selectedAccountId) {
      setDetailTick((n) => n + 1);
    }
  }, [selectedAccountId]);

  const selectAccount = (accountId: string) => {
    setActionError(null);
    setSelectedAccountId(accountId);
  };

  const applyAccountSearch = () => {
    setAppliedAccountSearch(accountSearchInput.trim());
  };

  const handleAssignRole = async (
    accountId: string,
    roleCode: OfficialRoleCode,
    reason: string
  ): Promise<boolean> => {
    if (!accessToken) return false;
    setSubmitting(true);
    setActionError(null);

    try {
      const res = await assignAccountRole(accessToken, accountId, {
        roleCode,
        reason,
      });
      setBanner({
        kind: "success",
        text: `${res.message} (Mã lịch sử: ${res.roleHistoryId} • Mã nhật ký: ${res.auditLogId})`,
      });
      setCatalogTick((n) => n + 1);
      setAccountsTick((n) => n + 1);
      setDetailTick((n) => n + 1);
      return true;
    } catch (err) {
      if (err instanceof AuthApiError) {
        if (err.status === 401) {
          handleUnauthorized();
          return false;
        }
        if (err.status === 403) {
          onForbidden(err.message);
          return false;
        }
      }
      setActionError(
        err instanceof AuthApiError ? err.message : "Không thể gán vai trò."
      );
      return false;
    } finally {
      setSubmitting(false);
    }
  };

  const handleRevokeRole = async (
    accountId: string,
    roleCode: string,
    reason: string
  ): Promise<boolean> => {
    if (!accessToken) return false;
    setSubmitting(true);
    setActionError(null);

    try {
      const res = await revokeAccountRole(accessToken, accountId, roleCode, {
        reason,
      });
      setBanner({
        kind: "success",
        text: `${res.message} (Mã lịch sử: ${res.roleHistoryId} • Mã nhật ký: ${res.auditLogId})`,
      });
      setCatalogTick((n) => n + 1);
      setAccountsTick((n) => n + 1);
      setDetailTick((n) => n + 1);
      return true;
    } catch (err) {
      if (err instanceof AuthApiError) {
        if (err.status === 401) {
          handleUnauthorized();
          return false;
        }
        if (err.status === 403) {
          onForbidden(err.message);
          return false;
        }
      }
      setActionError(
        err instanceof AuthApiError ? err.message : "Không thể thu hồi vai trò."
      );
      return false;
    } finally {
      setSubmitting(false);
    }
  };

  return {
    catalog,
    catalogLoading,
    catalogError,
    accountSearchInput,
    setAccountSearchInput,
    applyAccountSearch,
    accounts,
    accountsLoading,
    accountsError,
    selectedAccountId,
    selectedAssignments,
    detailLoading,
    detailError,
    selectAccount,
    submitting,
    actionError,
    clearActionError: () => setActionError(null),
    banner,
    dismissBanner: () => setBanner(null),
    refreshAll,
    handleAssignRole,
    handleRevokeRole,
  };
}
