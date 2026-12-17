"use client";

import { useCallback, useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import {
  AuthApiError,
  clearAuthSession,
  fetchCurrentUser,
  fetchRoleWorkspaceAccess,
  getStoredAccessToken,
  getValidOfficialRoles,
  OFFICIAL_ROLE_ROUTES,
  type OfficialRoleCode,
  type RoleWorkspaceAccessResponse,
} from "@/lib/api/auth-client";

export type TruongBanGuardState =
  | { kind: "LOADING" }
  | {
      kind: "AUTHORIZED";
      accessToken: string;
      workspace: RoleWorkspaceAccessResponse;
      validRoles: OfficialRoleCode[];
    }
  | {
      kind: "FORBIDDEN";
      message: string;
      fallbackRoute: string | null;
      username: string | null;
    }
  | { kind: "ERROR"; message: string };

export function useTruongBanGuard() {
  const router = useRouter();
  const [state, setState] = useState<TruongBanGuardState>({ kind: "LOADING" });

  useEffect(() => {
    let active = true;

    async function verifyAccess() {
      const token = getStoredAccessToken();
      if (!token) {
        router.replace("/auth/login");
        return;
      }

      try {
        const workspace = await fetchRoleWorkspaceAccess("TRUONG_BAN", token);
        if (!active) return;

        setState({
          kind: "AUTHORIZED",
          accessToken: token,
          workspace,
          validRoles: getValidOfficialRoles(workspace.activeRoles),
        });
      } catch (err) {
        if (!active) return;

        if (err instanceof AuthApiError) {
          if (err.status === 401) {
            clearAuthSession();
            router.replace("/auth/login");
            return;
          }

          if (err.status === 403) {
            let fallbackRoute: string | null = null;
            let username: string | null = null;

            try {
              const me = await fetchCurrentUser(token);
              username = me.username;
              const myRoles = getValidOfficialRoles(me.roles);
              if (myRoles.length === 1) {
                fallbackRoute = OFFICIAL_ROLE_ROUTES[myRoles[0]];
              } else if (myRoles.length > 1) {
                fallbackRoute = "/role/select";
              }
            } catch {
              // Account may be locked (403 ACCOUNT_NOT_ACTIVE).
            }

            if (!active) return;

            setState({
              kind: "FORBIDDEN",
              message:
                "Tài khoản không có quyền TRUONG_BAN để truy cập khu vực này. Backend đã từ chối yêu cầu (HTTP 403).",
              fallbackRoute,
              username,
            });
            return;
          }

          setState({ kind: "ERROR", message: err.message });
          return;
        }

        setState({
          kind: "ERROR",
          message: "Không thể xác minh phiên Trưởng ban với Backend. Vui lòng thử lại.",
        });
      }
    }

    void verifyAccess();
    return () => {
      active = false;
    };
  }, [router]);

  const logout = useCallback(() => {
    clearAuthSession();
    router.replace("/auth/login");
  }, [router]);

  const reportForbidden = useCallback((customMessage?: string) => {
    const token = getStoredAccessToken();
    const defaultMessage =
      "Phiên Trưởng ban không còn hợp lệ hoặc tài khoản đã bị khóa. Backend đã từ chối yêu cầu (HTTP 403).";

    setState((prev) => ({
      kind: "FORBIDDEN",
      message: customMessage?.trim() || defaultMessage,
      fallbackRoute: null,
      username: prev.kind === "AUTHORIZED" ? prev.workspace.username : null,
    }));

    if (!token) return;

    void fetchCurrentUser(token)
      .then((me) => {
        const myRoles = getValidOfficialRoles(me.roles);
        const fallbackRoute =
          myRoles.length === 1
            ? OFFICIAL_ROLE_ROUTES[myRoles[0]]
            : myRoles.length > 1
              ? "/role/select"
              : null;

        setState((prev) =>
          prev.kind === "FORBIDDEN"
            ? { ...prev, username: me.username, fallbackRoute }
            : prev
        );
      })
      .catch(() => {});
  }, []);

  return { state, logout, reportForbidden };
}
