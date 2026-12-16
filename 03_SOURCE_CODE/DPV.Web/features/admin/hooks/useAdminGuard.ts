"use client";

import { useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import {
  AuthApiError,
  OFFICIAL_ROLE_ROUTES,
  clearAuthSession,
  fetchCurrentUser,
  fetchRoleWorkspaceAccess,
  getStoredAccessToken,
  getValidOfficialRoles,
  type OfficialRoleCode,
  type RoleWorkspaceAccessResponse,
} from "@/lib/api/auth-client";

export type AdminGuardState =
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

export function useAdminGuard() {
  const router = useRouter();
  const [state, setState] = useState<AdminGuardState>({ kind: "LOADING" });

  useEffect(() => {
    let active = true;

    async function verifyAdminAccess() {
      const token = getStoredAccessToken();
      if (!token) {
        router.replace("/auth/login");
        return;
      }

      try {
        const workspace = await fetchRoleWorkspaceAccess("ADMIN", token);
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
              // Ignore secondary /me failure (e.g., locked account).
            }

            if (!active) return;
            setState({
              kind: "FORBIDDEN",
              message:
                "Tài khoản không có quyền ADMIN để truy cập khu vực quản trị. Backend đã từ chối yêu cầu (HTTP 403).",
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
          message: "Không thể xác minh phiên quản trị với Backend. Vui lòng thử lại.",
        });
      }
    }

    void verifyAdminAccess();

    return () => {
      active = false;
    };
  }, [router]);

  const logout = () => {
    clearAuthSession();
    router.replace("/auth/login");
  };

  return { state, logout };
}
