/*
 * Sidebar interaction & layout adapted from Lucian UX/UI Prompt #417
 * MIT License (c) 2026 Seokwoooo · https://lucianlabs.dev/uxui-prompt/#417
 */
"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useState, type ReactNode } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { useAdminGuard } from "../hooks/useAdminGuard";
import { AdminAuthProvider } from "./AdminAuthContext";

interface AdminNavItem {
  href: string;
  label: string;
  code: string;
  exact?: boolean;
  icon: ReactNode;
}

const ADMIN_NAV_ITEMS: AdminNavItem[] = [
  {
    href: "/role/admin",
    label: "Khu vực quản trị",
    code: "HOME",
    exact: true,
    icon: (
      <svg viewBox="0 0 18 18" aria-hidden="true">
        <path d="M3 8.2 9 3.2l6 5V15h-3.8v-3.8H6.8V15H3z" />
      </svg>
    ),
  },
  {
    href: "/role/admin/tours",
    label: "Quản lý tour",
    code: "ADM-06",
    icon: (
      <svg viewBox="0 0 18 18" aria-hidden="true">
        <path d="M2.5 10.2 15.5 3.5l-3.2 11.2-3.4-3-2.6 2.3v-3.1z" />
      </svg>
    ),
  },
  {
    href: "/role/admin/accounts",
    label: "Tài khoản & nhân sự",
    code: "ADM-01/02",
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
    href: "/role/admin/audit-logs",
    label: "Nhật ký hệ thống",
    code: "ADM-03",
    icon: (
      <svg viewBox="0 0 18 18" aria-hidden="true">
        <rect x="3.2" y="2.6" width="11.6" height="12.8" rx="2" />
        <path d="M6 6.4h6M6 9.4h6M6 12.4h3.8" />
      </svg>
    ),
  },
  {
    href: "/role/admin/profile",
    label: "Hồ sơ quản trị",
    code: "ADM-04",
    icon: (
      <svg viewBox="0 0 18 18" aria-hidden="true">
        <rect x="2.4" y="3.8" width="13.2" height="10.4" rx="2" />
        <circle cx="6.5" cy="8.4" r="1.5" />
        <path d="M4.5 12c.4-1.1 1.1-1.6 2-1.6s1.6.5 2 1.6M10.5 7.5h3.2M10.5 10.5h2.5" />
      </svg>
    ),
  },
  {
    href: "/role/admin/catalogs",
    label: "Quốc gia & Danh mục",
    code: "ADM-05",
    icon: (
      <svg viewBox="0 0 18 18" aria-hidden="true">
        <circle cx="9" cy="9" r="6.2" />
        <path d="M2.8 9h12.4M9 2.8c1.8 1.8 2.6 4 2.6 6.2S10.8 13.4 9 15.2C7.2 13.4 6.4 11.2 6.4 9S7.2 4.6 9 2.8z" />
      </svg>
    ),
  },
];

const ADMIN_SIDEBAR_CSS = `
.dpv-fade-up {
  animation-fill-mode: backwards !important;
}
.dpv-u417-sb {
  width: 248px;
}
.dpv-u417-nav {
  position: relative;
  margin: 0;
  padding: 0;
  list-style: none;
}
.dpv-u417-pl {
  position: absolute;
  left: 0;
  right: 0;
  top: 0;
  height: 42px;
  border-radius: 12px;
  background: linear-gradient(90deg, #0ea5e9, #2563eb);
  box-shadow: 0 8px 18px -8px rgba(37, 99, 235, 0.55);
  transform: translateY(var(--py, 0px));
  transition: transform 0.5s cubic-bezier(0.3, 1.4, 0.5, 1);
  pointer-events: none;
}
.dpv-u417-it {
  position: relative;
  z-index: 1;
  display: flex;
  align-items: center;
  gap: 11px;
  height: 42px;
  padding: 0 10px 0 14px;
  border-radius: 12px;
  color: #475569;
  text-decoration: none;
  font-size: 13.5px;
  font-weight: 600;
  transition: color 0.2s ease, background-color 0.2s ease;
}
.dpv-u417-it:hover:not([aria-current="page"]) {
  color: #0369a1;
  background-color: rgba(224, 242, 254, 0.65);
}
.dpv-u417-it[aria-current="page"] {
  color: #ffffff;
}
.dpv-u417-it svg {
  width: 18px;
  height: 18px;
  flex: none;
  fill: none;
  stroke: currentColor;
  stroke-width: 1.75;
  stroke-linecap: round;
  stroke-linejoin: round;
  transition: transform 0.4s cubic-bezier(0.34, 1.45, 0.64, 1), color 0.2s ease;
}
.dpv-u417-it:active svg {
  transform: scale(0.85);
}
@media (prefers-reduced-motion: reduce) {
  .dpv-u417-pl {
    transition: none !important;
  }
}
`;

export function AdminShell({ children }: { children: ReactNode }) {
  const pathname = usePathname();
  const { showToast } = useToast();
  const { state, logout, reportForbidden } = useAdminGuard();
  const [mobileNavOpen, setMobileNavOpen] = useState(false);

  const handleLogout = () => {
    showToast({ variant: "info", title: "Đã đăng xuất khỏi khu vực Quản trị" });
    logout();
  };

  if (state.kind === "LOADING") {
    return (
      <main className="min-h-screen bg-slate-50 text-slate-900 flex items-center justify-center p-6">
        <div className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-8 text-center shadow-xs space-y-3">
          <div className="mx-auto h-8 w-8 animate-spin rounded-full border-2 border-slate-200 border-t-blue-600" />
          <p className="text-sm font-medium text-slate-600">
            Đang xác thực phiên đăng nhập và quyền quản trị (ADMIN)...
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
            <p className="text-xs font-bold uppercase tracking-widest text-red-600">
              HTTP 403
            </p>
            <h1 className="text-2xl font-bold text-slate-900">
              Không có quyền truy cập
            </h1>
            <p className="text-sm text-slate-600 leading-relaxed">
              {state.message}
            </p>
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
              onClick={logout}
              className="w-full rounded-xl border border-slate-300 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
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
            <h1 className="text-xl font-bold text-slate-900">
              Không thể xác minh phiên quản trị
            </h1>
            <p className="text-sm text-slate-600">{state.message}</p>
          </div>
          <button
            type="button"
            onClick={logout}
            className="w-full rounded-xl bg-slate-900 px-4 py-2.5 text-sm font-semibold text-white hover:bg-slate-800 cursor-pointer"
          >
            Quay về trang Đăng nhập
          </button>
        </div>
      </main>
    );
  }

  const isNavActive = (item: AdminNavItem) =>
    item.exact ? pathname === item.href : pathname?.startsWith(item.href);

  const activeIndex = Math.max(
    0,
    ADMIN_NAV_ITEMS.findIndex((item) => isNavActive(item))
  );
  const currentNav = ADMIN_NAV_ITEMS[activeIndex] ?? ADMIN_NAV_ITEMS[0];

  const renderNav = (onSelect?: () => void) => (
    <nav className="px-3 py-4" aria-label="Điều hướng Quản trị viên">
      <p className="dpv-u417-lb px-3 pb-2 text-[11px] font-semibold tracking-wider text-slate-400 uppercase">
        Quản trị hệ thống
      </p>
      <ul className="dpv-u417-nav space-y-1">
        <li
          className="dpv-u417-pl"
          aria-hidden="true"
          style={{ ["--py" as string]: `${activeIndex * 46}px` }}
        />
        {ADMIN_NAV_ITEMS.map((item) => {
          const active = isNavActive(item);
          return (
            <li key={item.href}>
              <Link
                href={item.href}
                onClick={onSelect}
                title={item.label}
                aria-current={active ? "page" : undefined}
                className="dpv-u417-it"
              >
                {item.icon}
                <span className="dpv-u417-lb flex-1 truncate">{item.label}</span>
              </Link>
            </li>
          );
        })}
      </ul>
    </nav>
  );

  return (
    <AdminAuthProvider
      value={{
        accessToken: state.accessToken,
        workspace: state.workspace,
        validRoles: state.validRoles,
        logout,
        reportForbidden,
      }}
    >
      <style>{ADMIN_SIDEBAR_CSS}</style>
      <div className="min-h-screen bg-gradient-to-br from-sky-50/75 via-slate-50 to-indigo-50/45 text-slate-900 flex items-start">
        {/* Desktop Sidebar (cố định mở) */}
        <aside
          className="dpv-u417-sb hidden lg:sticky lg:top-0 lg:z-30 lg:flex lg:h-screen lg:shrink-0 lg:flex-col relative border-r border-sky-100 bg-white/95 backdrop-blur shadow-sm"
          aria-label="Thanh điều hướng Quản trị"
        >
          <div className="shrink-0 h-[76px] relative overflow-hidden bg-gradient-to-r from-sky-600 via-blue-600 to-indigo-600 px-4 flex items-center text-white border-b border-blue-700/30">
            <div className="pointer-events-none absolute -right-4 -top-4 h-16 w-16 rounded-full bg-white/15 blur-md" />
            <div className="relative flex items-center gap-3">
              <div className="dpv-float-slow flex h-10 w-10 shrink-0 items-center justify-center rounded-xl bg-white/20 backdrop-blur-sm text-lg font-extrabold text-white shadow-inner border border-white/30">
                ✈️
              </div>
              <div className="min-w-0">
                <p className="text-sm font-extrabold tracking-wide text-white leading-tight truncate">
                  DPV TOUR
                </p>
                <p className="text-[11px] font-medium text-sky-100 truncate">
                  Cổng Quản trị (ADMIN)
                </p>
              </div>
            </div>
          </div>

          <div className="flex-1 min-h-0 overflow-y-auto overflow-x-hidden">
            {renderNav()}
          </div>

          <div className="shrink-0 border-t border-slate-200 bg-white p-3 space-y-2">
            {state.validRoles.length > 1 ? (
              <Link
                href="/role/select"
                className="dpv-btn block w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-center text-xs font-semibold text-slate-700 hover:bg-slate-50"
              >
                Đổi vai trò làm việc
              </Link>
            ) : null}

            <button
              type="button"
              onClick={handleLogout}
              title="Đăng xuất"
              className="dpv-btn flex w-full items-center justify-center gap-2 rounded-xl bg-slate-900 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-800 cursor-pointer"
            >
              <svg
                viewBox="0 0 18 18"
                className="h-4 w-4 shrink-0 fill-none stroke-current stroke-[1.8]"
                aria-hidden="true"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  d="M7 3.2H4.2A1.4 1.4 0 0 0 2.8 4.6v8.8a1.4 1.4 0 0 0 1.4 1.4H7M11.6 12.2 15 9l-3.4-3.2M14.8 9H7.2"
                />
              </svg>
              <span>Đăng xuất</span>
            </button>
          </div>
        </aside>

        {/* Mobile Drawer */}
        {mobileNavOpen ? (
          <div className="dpv-fade-in fixed inset-0 z-50 flex lg:hidden">
            <div
              className="fixed inset-0 bg-slate-900/40 backdrop-blur-xs"
              onClick={() => setMobileNavOpen(false)}
            />
            <div className="dpv-scale-in relative z-10 flex h-dvh w-72 max-w-[85vw] flex-col bg-white shadow-xl">
              <div className="shrink-0 flex items-center justify-between border-b border-slate-200 px-5 py-4">
                <span className="text-sm font-bold text-slate-900">
                  DPV TOUR — ADMIN
                </span>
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
              <div className="shrink-0 border-t border-slate-200 bg-white p-4 space-y-2.5">
                <div className="rounded-xl bg-slate-50 border border-slate-200 px-3 py-2.5">
                  <p className="text-[11px] font-semibold uppercase tracking-wide text-slate-500">
                    Đang đăng nhập
                  </p>
                  <p className="text-sm font-bold text-slate-900 truncate">
                    {state.workspace.username}
                  </p>
                  <p className="text-xs text-blue-700 font-medium">
                    {state.workspace.roleCode}
                  </p>
                </div>

                {state.validRoles.length > 1 ? (
                  <Link
                    href="/role/select"
                    onClick={() => setMobileNavOpen(false)}
                    className="dpv-btn block w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-center text-xs font-semibold text-slate-700 hover:bg-slate-50"
                  >
                    Đổi vai trò làm việc
                  </Link>
                ) : null}

                <button
                  type="button"
                  onClick={handleLogout}
                  className="dpv-btn w-full rounded-xl bg-slate-900 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-800 cursor-pointer"
                >
                  Đăng xuất
                </button>
              </div>
            </div>
          </div>
        ) : null}

        {/* Main Column */}
        <div className="flex flex-1 min-h-screen flex-col min-w-0">
          <header className="sticky top-0 z-20 h-[76px] flex items-center justify-between gap-4 border-b border-slate-200 bg-white/95 backdrop-blur px-4 sm:px-6 lg:px-8">
            <div className="flex items-center gap-3 min-w-0">
              <button
                type="button"
                onClick={() => setMobileNavOpen(true)}
                className="inline-flex lg:hidden items-center justify-center rounded-lg border border-slate-200 px-2.5 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-100"
              >
                Menu
              </button>
              <div className="min-w-0">
                <div className="flex items-center gap-1.5 text-xs text-slate-500">
                  <span>ADMIN</span>
                  <span>/</span>
                  <span className="font-medium text-slate-700 truncate">
                    {currentNav.label}
                  </span>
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
    </AdminAuthProvider>
  );
}
