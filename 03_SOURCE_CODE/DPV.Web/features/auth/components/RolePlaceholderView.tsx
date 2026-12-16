"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import {
  AuthApiError,
  OFFICIAL_ROLE_LABELS,
  OFFICIAL_ROLE_ROUTES,
  clearAuthSession,
  fetchCurrentUser,
  fetchRoleWorkspaceAccess,
  getStoredAccessToken,
  getValidOfficialRoles,
  type OfficialRoleCode,
  type RoleWorkspaceAccessResponse,
} from "@/lib/api/auth-client";

interface RolePlaceholderViewProps {
  expectedRole: OfficialRoleCode;
}

type ViewState =
  | { kind: "LOADING" }
  | { kind: "AUTHORIZED"; data: RoleWorkspaceAccessResponse; validRoles: OfficialRoleCode[] }
  | { kind: "FORBIDDEN"; message: string; fallbackRoute: string | null; username: string | null }
  | { kind: "ERROR"; message: string };

export function RolePlaceholderView({ expectedRole }: RolePlaceholderViewProps) {
  const router = useRouter();
  const [state, setState] = useState<ViewState>({ kind: "LOADING" });

  useEffect(() => {
    let active = true;

    async function verifyAccess() {
      const token = getStoredAccessToken();
      if (!token) {
        router.replace("/auth/login");
        return;
      }

      try {
        // Gọi trực tiếp endpoint Backend có [Authorize(Policy = ...)] bảo vệ theo vai trò.
        const workspace = await fetchRoleWorkspaceAccess(expectedRole, token);
        if (!active) return;
        const validRoles = getValidOfficialRoles(workspace.activeRoles);
        setState({ kind: "AUTHORIZED", data: workspace, validRoles });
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
              // Ignore secondary /me error.
            }

            if (!active) return;
            setState({
              kind: "FORBIDDEN",
              message: `Tài khoản không có quyền truy cập khu vực ${expectedRole}. Backend đã từ chối yêu cầu (HTTP 403).`,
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
          message: "Không thể xác minh quyền truy cập với Backend. Vui lòng thử lại.",
        });
      }
    }

    void verifyAccess();

    return () => {
      active = false;
    };
  }, [expectedRole, router]);

  const handleLogout = () => {
    clearAuthSession();
    router.replace("/auth/login");
  };

  return (
    <main className="min-h-screen bg-white text-slate-900 flex items-center justify-center p-6">
      <div className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-8 text-center shadow-xs space-y-5">
        {state.kind === "LOADING" ? (
          <div className="space-y-2 py-4">
            <p className="text-sm font-medium text-slate-600">
              Đang xác thực phiên đăng nhập và quyền vai trò {expectedRole}...
            </p>
          </div>
        ) : null}

        {state.kind === "AUTHORIZED" ? (
          <>
            <div className="space-y-1.5">
              <p className="text-xs font-semibold uppercase tracking-widest text-slate-500">
                DPV TOUR • Vai trò đang đăng nhập
              </p>
              <h1 className="text-3xl font-extrabold tracking-tight text-slate-900">
                {state.data.roleCode}
              </h1>
              <p className="text-sm text-slate-600">
                {state.data.roleDisplayName || OFFICIAL_ROLE_LABELS[expectedRole]}
              </p>
            </div>

            <div className="rounded-xl border border-slate-200 bg-slate-50 px-4 py-3 text-sm text-slate-700">
              Tên đăng nhập: <strong className="text-slate-900">{state.data.username}</strong>
            </div>

            <div className="flex flex-col gap-2.5 pt-2">
              {state.validRoles.length > 1 ? (
                <Link
                  href="/role/select"
                  className="w-full rounded-xl border border-slate-300 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
                >
                  Đổi vai trò làm việc
                </Link>
              ) : null}

              <button
                type="button"
                onClick={handleLogout}
                className="w-full rounded-xl bg-slate-900 px-4 py-2.5 text-sm font-semibold text-white hover:bg-slate-800 cursor-pointer"
              >
                Đăng xuất
              </button>
            </div>
          </>
        ) : null}

        {state.kind === "FORBIDDEN" ? (
          <>
            <div className="space-y-1.5">
              <p className="text-xs font-bold uppercase tracking-widest text-red-600">HTTP 403</p>
              <h1 className="text-2xl font-bold text-slate-900">Không có quyền truy cập</h1>
              <p className="text-sm text-slate-600 leading-relaxed">{state.message}</p>
            </div>

            {state.username ? (
              <p className="text-xs text-slate-500">
                Đang đăng nhập với tài khoản: <strong>{state.username}</strong>
              </p>
            ) : null}

            <div className="flex flex-col gap-2.5 pt-2">
              {state.fallbackRoute ? (
                <Link
                  href={state.fallbackRoute}
                  className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-blue-700"
                >
                  Quay về trang vai trò của bạn
                </Link>
              ) : null}

              <button
                type="button"
                onClick={handleLogout}
                className="w-full rounded-xl border border-slate-300 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
              >
                Đăng xuất
              </button>
            </div>
          </>
        ) : null}

        {state.kind === "ERROR" ? (
          <>
            <div className="space-y-1.5">
              <h1 className="text-xl font-bold text-slate-900">Không thể xác minh phiên</h1>
              <p className="text-sm text-slate-600">{state.message}</p>
            </div>

            <div className="flex flex-col gap-2.5 pt-2">
              <button
                type="button"
                onClick={handleLogout}
                className="w-full rounded-xl bg-slate-900 px-4 py-2.5 text-sm font-semibold text-white hover:bg-slate-800 cursor-pointer"
              >
                Quay về trang Đăng nhập
              </button>
            </div>
          </>
        ) : null}
      </div>
    </main>
  );
}
