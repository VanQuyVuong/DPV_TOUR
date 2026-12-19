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
  getStoredAccessToken,
  getValidOfficialRoles,
  type OfficialRoleCode,
} from "@/lib/api/auth-client";

type SelectState =
  | { kind: "LOADING" }
  | { kind: "READY"; username: string; validRoles: OfficialRoleCode[] }
  | { kind: "NO_VALID_ROLE"; username: string }
  | { kind: "ERROR"; message: string };

export function RoleSelectView() {
  const router = useRouter();
  const [state, setState] = useState<SelectState>({ kind: "LOADING" });

  useEffect(() => {
    let active = true;

    async function loadCurrentUser() {
      const token = getStoredAccessToken();
      if (!token) {
        router.replace("/auth/login");
        return;
      }

      try {
        const me = await fetchCurrentUser(token);
        if (!active) return;

        const validRoles = getValidOfficialRoles(me.roles);
        if (validRoles.length === 0) {
          setState({ kind: "NO_VALID_ROLE", username: me.username });
          return;
        }

        if (validRoles.length === 1) {
          router.replace(OFFICIAL_ROLE_ROUTES[validRoles[0]]);
          return;
        }

        setState({ kind: "READY", username: me.username, validRoles });
      } catch (err) {
        if (!active) return;

        if (err instanceof AuthApiError && err.status === 401) {
          clearAuthSession();
          router.replace("/auth/login");
          return;
        }

        setState({
          kind: "ERROR",
          message:
            err instanceof AuthApiError
              ? err.message
              : "Không thể tải danh sách vai trò từ Backend.",
        });
      }
    }

    void loadCurrentUser();

    return () => {
      active = false;
    };
  }, [router]);

  const handleLogout = () => {
    clearAuthSession();
    router.replace("/auth/login");
  };

  return (
    <main className="min-h-screen bg-gradient-to-b from-slate-50 to-blue-50/40 text-slate-900 flex items-center justify-center p-6">
      <div className="dpv-fade-up w-full max-w-md rounded-3xl border border-slate-200 bg-white p-8 text-center shadow-sm space-y-5">
        {state.kind === "LOADING" ? (
          <p className="text-sm text-slate-600 py-4">Đang tải thông tin vai trò của tài khoản...</p>
        ) : null}

        {state.kind === "READY" ? (
          <>
            <div className="space-y-1.5">
              <p className="text-xs font-semibold uppercase tracking-widest text-slate-500">
                DPV TOUR • Chọn vai trò
              </p>
              <h1 className="text-2xl font-bold text-slate-900">Chọn vai trò làm việc</h1>
              <p className="text-sm text-slate-600">
                Tài khoản <strong>{state.username}</strong> hiện có nhiều vai trò hợp lệ.
              </p>
            </div>

            <div className="space-y-2.5 text-left">
              {state.validRoles.map((roleCode) => (
                <Link
                  key={roleCode}
                  href={OFFICIAL_ROLE_ROUTES[roleCode]}
                  className="dpv-card dpv-card-press flex items-center justify-between rounded-xl border border-slate-200 bg-white px-4 py-3 hover:border-blue-600 hover:bg-blue-50/40"
                >
                  <div>
                    <p className="text-sm font-bold text-slate-900">{roleCode}</p>
                    <p className="text-xs text-slate-500">{OFFICIAL_ROLE_LABELS[roleCode]}</p>
                  </div>
                  <span className="text-sm font-semibold text-slate-700">→</span>
                </Link>
              ))}
            </div>

            <button
              type="button"
              onClick={handleLogout}
              className="w-full rounded-xl border border-slate-300 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
            >
              Đăng xuất
            </button>
          </>
        ) : null}

        {state.kind === "NO_VALID_ROLE" ? (
          <>
            <div className="space-y-1.5">
              <h1 className="text-xl font-bold text-slate-900">Không có vai trò hợp lệ</h1>
              <p className="text-sm text-slate-600">
                Tài khoản <strong>{state.username}</strong> không được gán vai trò hợp lệ nào trong
                hệ thống.
              </p>
            </div>
            <button
              type="button"
              onClick={handleLogout}
              className="w-full rounded-xl bg-slate-900 px-4 py-2.5 text-sm font-semibold text-white hover:bg-slate-800 cursor-pointer"
            >
              Đăng xuất
            </button>
          </>
        ) : null}

        {state.kind === "ERROR" ? (
          <>
            <div className="space-y-1.5">
              <h1 className="text-xl font-bold text-slate-900">Lỗi tải vai trò</h1>
              <p className="text-sm text-slate-600">{state.message}</p>
            </div>
            <button
              type="button"
              onClick={handleLogout}
              className="w-full rounded-xl bg-slate-900 px-4 py-2.5 text-sm font-semibold text-white hover:bg-slate-800 cursor-pointer"
            >
              Quay về trang Đăng nhập
            </button>
          </>
        ) : null}
      </div>
    </main>
  );
}
