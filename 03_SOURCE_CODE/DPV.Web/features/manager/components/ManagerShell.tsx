"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useCallback, useMemo, useState, type ReactNode } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { useManagerGuard } from "../hooks/useManagerGuard";
import { invalidateManagerCache } from "../services/manager-cache";
import { ManagerAuthProvider } from "./ManagerAuthContext";

interface ManagerNavItem {
  href: string;
  label: string;
  exact?: boolean;
  icon: ReactNode;
}

const MANAGER_NAV_ITEMS: ManagerNavItem[] = [
  {
    href: "/role/quan-ly-tong",
    label: "Tổng quan quản lý",
    exact: true,
    icon: (
      <svg viewBox="0 0 18 18" aria-hidden="true">
        <path d="M3 8.2 9 3.2l6 5V15h-3.8v-3.8H6.8V15H3z" />
      </svg>
    ),
  },
  {
    href: "/role/quan-ly-tong/departments",
    label: "Phòng ban & Phân công",
    icon: (
      <svg viewBox="0 0 18 18" aria-hidden="true">
        <circle cx="7" cy="6.2" r="2.4" />
        <path d="M2.5 14.5c.5-2.4 2.2-3.7 4.5-3.7s4 1.3 4.5 3.7" />
        <circle cx="12.6" cy="6.8" r="1.8" />
        <path d="M12.6 10.8c1.5.2 2.6 1.2 3 3.2" />
      </svg>
    ),
  },
  {
    href: "/role/quan-ly-tong/tours",
    label: "Sản phẩm tour",
    icon: (
      <svg viewBox="0 0 18 18" aria-hidden="true">
        <path d="M2.5 10.2 15.5 3.5l-3.2 11.2-3.4-3-2.6 2.3v-3.1z" />
      </svg>
    ),
  },
  {
    href: "/role/quan-ly-tong/departures",
    label: "Đợt khởi hành",
    icon: (
      <svg viewBox="0 0 18 18" aria-hidden="true">
        <rect x="2.8" y="3.8" width="12.4" height="11.4" rx="2" />
        <path d="M2.8 7.5h12.4M6.2 2.5v2.6M11.8 2.5v2.6" />
      </svg>
    ),
  },
];

const MANAGER_SIDEBAR_CSS = `
.dpv-fade-up { animation-fill-mode: backwards !important; }
.dpv-mgr-sb { width: 248px; }
.dpv-mgr-nav { position: relative; margin: 0; padding: 0; list-style: none; }
.dpv-mgr-pl {
  position: absolute; left: 0; right: 0; top: 0; height: 42px; border-radius: 12px;
  background: linear-gradient(90deg, #0ea5e9, #2563eb);
  box-shadow: 0 8px 18px -8px rgba(37, 99, 235, 0.55);
  transform: translateY(var(--py, 0px));
  transition: transform 0.5s cubic-bezier(0.3, 1.4, 0.5, 1);
  pointer-events: none;
}
.dpv-mgr-it {
  position: relative; z-index: 1; display: flex; align-items: center; gap: 11px;
  height: 42px; padding: 0 10px 0 14px; border-radius: 12px; color: #475569;
  text-decoration: none; font-size: 13.5px; font-weight: 600;
  transition: color 0.2s ease, background-color 0.2s ease;
}
.dpv-mgr-it:hover:not([aria-current="page"]) { color: #0369a1; background-color: rgba(224, 242, 254, 0.65); }
.dpv-mgr-it[aria-current="page"] { color: #ffffff; }
.dpv-mgr-it svg {
  width: 18px; height: 18px; flex: none; fill: none; stroke: currentColor;
  stroke-width: 1.75; stroke-linecap: round; stroke-linejoin: round;
  transition: transform 0.4s cubic-bezier(0.34, 1.45, 0.64, 1);
}
.dpv-mgr-it:active svg { transform: scale(0.85); }
`;

export function ManagerShell({ children }: { children: ReactNode }) {
  const pathname = usePathname();
  const { showToast } = useToast();
  const { state, logout, reportForbidden } = useManagerGuard();
  const [mobileNavOpen, setMobileNavOpen] = useState(false);

  const handleLogout = useCallback(() => {
    invalidateManagerCache();
    showToast({ variant: "info", title: "Đã đăng xuất khỏi khu vực Quản lý tổng" });
    logout();
  }, [logout, showToast]);

  const authorizedAccessToken = state.kind === "AUTHORIZED" ? state.accessToken : "";
  const authorizedWorkspace = state.kind === "AUTHORIZED" ? state.workspace : null;
  const authorizedValidRoles = state.kind === "AUTHORIZED" ? state.validRoles : null;

  const authContextValue = useMemo(() => {
    if (!authorizedWorkspace || !authorizedValidRoles) return null;
    return {
      accessToken: authorizedAccessToken,
      workspace: authorizedWorkspace,
      validRoles: authorizedValidRoles,
      logout,
      reportForbidden,
    };
  }, [authorizedAccessToken, authorizedWorkspace, authorizedValidRoles, logout, reportForbidden]);

  if (state.kind === "LOADING") {
    return (
      <main className="min-h-screen bg-slate-50 text-slate-900 flex items-center justify-center p-6">
        <div className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-8 text-center shadow-xs space-y-3">
          <div className="mx-auto h-8 w-8 animate-spin rounded-full border-2 border-slate-200 border-t-blue-600" />
          <p className="text-sm font-medium text-slate-600">
            Đang xác thực phiên đăng nhập và quyền Quản lý tổng (QUAN_LY_TONG)...
          </p>
        </div>
      </main>
    );
  }

  if (state.kind === "FORBIDDEN") {
    return (
      <main className="min-h-screen bg-slate-50 text-slate-900 flex items-center justify-center p-6">
        <div className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-8 text-center shadow-xs space-y-5">
          <div className="space-y-1.5">
            <p className="text-xs font-bold uppercase tracking-widest text-red-600">HTTP 403</p>
            <h1 className="text-2xl font-bold text-slate-900">Không có quyền truy cập</h1>
            <p className="text-sm text-slate-600 leading-relaxed">{state.message}</p>
          </div>
          {state.username ? (
            <p className="text-xs text-slate-500">
              Tài khoản hiện tại: <strong>{state.username}</strong>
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
              className="dpv-btn w-full rounded-xl border border-slate-300 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
            >
              Đăng xuất
            </button>
          </div>
        </div>
      </main>
    );
  }

  if (state.kind === "ERROR") {
    return (
      <main className="min-h-screen bg-slate-50 text-slate-900 flex items-center justify-center p-6">
        <div className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-8 text-center shadow-xs space-y-5">
          <div className="space-y-1.5">
            <h1 className="text-xl font-bold text-slate-900">Không thể xác minh phiên Quản lý tổng</h1>
            <p className="text-sm text-slate-600">{state.message}</p>
          </div>
          <button
            type="button"
            onClick={handleLogout}
            className="dpv-btn w-full rounded-xl bg-slate-900 px-4 py-2.5 text-sm font-semibold text-white hover:bg-slate-800 cursor-pointer"
          >
            Quay về trang Đăng nhập
          </button>
        </div>
      </main>
    );
  }

  const isNavActive = (item: ManagerNavItem) =>
    item.exact ? pathname === item.href : pathname?.startsWith(item.href);

  const activeIndex = Math.max(
    0,
    MANAGER_NAV_ITEMS.findIndex((item) => isNavActive(item))
  );
  const currentNav = MANAGER_NAV_ITEMS[activeIndex] ?? MANAGER_NAV_ITEMS[0];

  const renderNav = (onSelect?: () => void) => (
    <nav className="px-3 py-4" aria-label="Điều hướng Quản lý tổng">
      <p className="px-3 pb-2 text-[11px] font-semibold tracking-wider text-slate-400 uppercase">
        Điều hành sản phẩm
      </p>
      <ul className="dpv-mgr-nav space-y-1">
        <li
          className="dpv-mgr-pl"
          aria-hidden="true"
          style={{ ["--py" as string]: `${activeIndex * 46}px` }}
        />
        {MANAGER_NAV_ITEMS.map((item) => {
          const active = isNavActive(item);
          return (
            <li key={item.href}>
              <Link
                href={item.href}
                onClick={onSelect}
                title={item.label}
                aria-current={active ? "page" : undefined}
                className="dpv-mgr-it"
              >
                {item.icon}
                <span className="flex-1 truncate">{item.label}</span>
              </Link>
            </li>
          );
        })}
      </ul>
    </nav>
  );

  const renderFooter = (onNavigate?: () => void) => (
    <div className="shrink-0 border-t border-slate-200 bg-white p-3 space-y-2">
      {state.validRoles.length > 1 ? (
        <Link
          href="/role/select"
          onClick={onNavigate}
          className="dpv-btn block w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-center text-xs font-semibold text-slate-700 hover:bg-slate-50"
        >
          Đổi vai trò làm việc
        </Link>
      ) : null}

      <button
        type="button"
        onClick={handleLogout}
        className="dpv-btn flex w-full items-center justify-center gap-2 rounded-xl bg-slate-900 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-800 cursor-pointer"
      >
        <svg viewBox="0 0 18 18" className="h-4 w-4 shrink-0 fill-none stroke-current stroke-[1.8]" aria-hidden="true">
          <path strokeLinecap="round" strokeLinejoin="round" d="M7 3.2H4.2A1.4 1.4 0 0 0 2.8 4.6v8.8a1.4 1.4 0 0 0 1.4 1.4H7M11.6 12.2 15 9l-3.4-3.2M14.8 9H7.2" />
        </svg>
        <span>Đăng xuất</span>
      </button>
    </div>
  );

  return (
    <ManagerAuthProvider value={authContextValue!}>
      <style>{MANAGER_SIDEBAR_CSS}</style>
      <div className="min-h-screen bg-gradient-to-br from-sky-50/75 via-slate-50 to-indigo-50/45 text-slate-900 flex items-start">
        <aside className="dpv-mgr-sb hidden lg:sticky lg:top-0 lg:z-30 lg:flex lg:h-screen lg:shrink-0 lg:flex-col border-r border-sky-100 bg-white/95 backdrop-blur shadow-sm">
          <div className="shrink-0 h-[76px] relative overflow-hidden bg-gradient-to-r from-sky-600 via-blue-600 to-indigo-600 px-4 flex items-center text-white border-b border-blue-700/30">
            <div className="pointer-events-none absolute -right-4 -top-4 h-16 w-16 rounded-full bg-white/15 blur-md" />
            <div className="relative flex items-center gap-3">
              <div className="dpv-float-slow flex h-10 w-10 shrink-0 items-center justify-center rounded-xl bg-white/20 backdrop-blur-sm text-lg font-extrabold text-white shadow-inner border border-white/30">
                ✈️
              </div>
              <div className="min-w-0">
                <p className="text-sm font-extrabold tracking-wide text-white leading-tight truncate">DPV TOUR</p>
                <p className="text-[11px] font-medium text-sky-100 truncate">Quản lý tổng (MANAGER)</p>
              </div>
            </div>
          </div>
          <div className="flex-1 min-h-0 overflow-y-auto overflow-x-hidden">{renderNav()}</div>
          {renderFooter()}
        </aside>

        {mobileNavOpen ? (
          <div className="dpv-fade-in fixed inset-0 z-50 flex lg:hidden">
            <div
              className="fixed inset-0 bg-slate-900/40 backdrop-blur-xs"
              onClick={() => setMobileNavOpen(false)}
            />
            <div className="dpv-scale-in relative z-10 flex h-dvh w-72 max-w-[85vw] flex-col bg-white shadow-xl">
              <div className="shrink-0 flex items-center justify-between border-b border-slate-200 px-5 py-4">
                <span className="text-sm font-bold text-slate-900">DPV TOUR — Quản lý</span>
                <button
                  type="button"
                  onClick={() => setMobileNavOpen(false)}
                  className="dpv-btn rounded-lg px-2 py-1 text-sm font-semibold text-slate-500 hover:bg-slate-100 cursor-pointer"
                >
                  Đóng
                </button>
              </div>
              <div className="flex-1 min-h-0 overflow-y-auto">
                {renderNav(() => setMobileNavOpen(false))}
              </div>
              {renderFooter(() => setMobileNavOpen(false))}
            </div>
          </div>
        ) : null}

        <div className="flex flex-1 min-h-screen flex-col min-w-0">
          <header className="sticky top-0 z-20 h-[76px] flex items-center justify-between gap-4 border-b border-slate-200 bg-white/95 backdrop-blur px-4 sm:px-6 lg:px-8">
            <div className="flex items-center gap-3 min-w-0">
              <button
                type="button"
                onClick={() => setMobileNavOpen(true)}
                className="dpv-btn inline-flex lg:hidden items-center justify-center rounded-lg border border-slate-200 px-2.5 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-100 cursor-pointer"
              >
                Menu
              </button>
              <div className="min-w-0">
                <div className="flex items-center gap-1.5 text-xs text-slate-500">
                  <span>QUAN_LY_TONG</span>
                  <span>/</span>
                  <span className="font-medium text-slate-700 truncate">{currentNav.label}</span>
                </div>
                <h1 className="text-base sm:text-lg font-bold text-slate-900 truncate">
                  {currentNav.label}
                </h1>
              </div>
            </div>
            <div className="flex items-center gap-2.5">
              <div className="hidden sm:block rounded-xl bg-slate-50 border border-slate-200 px-3 py-1.5 text-right leading-tight">
                <p className="text-[10px] font-semibold uppercase tracking-wide text-slate-500">
                  Đang đăng nhập
                </p>
                <p className="text-xs font-bold text-slate-900 truncate max-w-[160px]">
                  {state.workspace.username}
                </p>
                <p className="text-[11px] text-blue-700 font-semibold">
                  {state.workspace.roleCode}
                </p>
              </div>
              <button
                type="button"
                onClick={handleLogout}
                className="dpv-btn lg:hidden rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
              >
                Đăng xuất
              </button>
            </div>
          </header>

          <main className="flex-1 p-4 sm:p-6 lg:p-8">{children}</main>
        </div>
      </div>
    </ManagerAuthProvider>
  );
}
