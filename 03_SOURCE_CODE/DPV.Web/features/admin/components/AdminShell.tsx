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
}

const ADMIN_NAV_ITEMS: (AdminNavItem & { icon: string; accent: string })[] = [
  { href: "/role/admin", label: "Khu vực quản trị", code: "HOME", icon: "🧭", accent: "from-sky-500 to-blue-600", exact: true },
  { href: "/role/admin/tours", label: "Quản lý tour", code: "ADM-06", icon: "✈️", accent: "from-cyan-500 to-sky-600" },
  { href: "/role/admin/accounts", label: "Tài khoản & nhân sự", code: "ADM-01/02", icon: "👥", accent: "from-indigo-500 to-violet-600" },
  { href: "/role/admin/audit-logs", label: "Nhật ký hệ thống", code: "ADM-03", icon: "📜", accent: "from-amber-500 to-orange-500" },
  { href: "/role/admin/profile", label: "Hồ sơ quản trị", code: "ADM-04", icon: "🪪", accent: "from-emerald-500 to-teal-600" },
  { href: "/role/admin/catalogs", label: "Quốc gia & Danh mục", code: "ADM-05", icon: "🌏", accent: "from-fuchsia-500 to-pink-600" },
];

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

  const currentNav =
    ADMIN_NAV_ITEMS.find((item) => isNavActive(item)) ?? ADMIN_NAV_ITEMS[0];

  const renderNav = (onSelect?: () => void) => (
    <nav className="flex flex-col gap-1.5 px-3 py-4" aria-label="Điều hướng Quản trị viên">
      <p className="px-3 pb-1 text-[11px] font-semibold tracking-wider text-slate-400 uppercase">
        Quản trị hệ thống
      </p>
      {ADMIN_NAV_ITEMS.map((item) => {
        const active = isNavActive(item);
        return (
          <Link
            key={item.href}
            href={item.href}
            onClick={onSelect}
            className={`dpv-nav-item group flex items-center justify-between rounded-xl px-3 py-2.5 text-sm font-medium transition-all duration-200 ${
              active
                ? `bg-gradient-to-r ${item.accent} text-white shadow-md shadow-sky-500/20 scale-[1.01]`
                : "text-slate-700 hover:bg-sky-50/90 hover:text-sky-900 hover:translate-x-0.5"
            }`}
          >
            <span className="flex items-center gap-2.5 min-w-0">
              <span className={`text-base transition-transform duration-200 ${active ? "scale-110" : "group-hover:scale-110"}`}>
                {item.icon}
              </span>
              <span className="truncate">{item.label}</span>
            </span>
            <span
              className={`rounded-md px-1.5 py-0.5 text-[10px] font-bold tracking-wide shrink-0 ${
                active
                  ? "bg-white/25 text-white"
                  : "bg-slate-100 text-slate-500 group-hover:bg-sky-100 group-hover:text-sky-700"
              }`}
            >
              {item.code}
            </span>
          </Link>
        );
      })}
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
      <div className="min-h-screen bg-gradient-to-br from-sky-50/75 via-slate-50 to-indigo-50/45 text-slate-900 flex items-start">
        {/* Desktop Sidebar */}
        <aside className="hidden lg:sticky lg:top-0 lg:flex lg:h-screen lg:w-64 lg:shrink-0 lg:flex-col border-r border-sky-100 bg-white/95 backdrop-blur shadow-sm">
          <div className="shrink-0 relative overflow-hidden bg-gradient-to-r from-sky-600 via-blue-600 to-indigo-600 px-5 py-4 text-white">
            <div className="pointer-events-none absolute -right-4 -top-4 h-16 w-16 rounded-full bg-white/15 blur-md" />
            <div className="relative flex items-center gap-3">
              <div className="dpv-float-slow flex h-10 w-10 items-center justify-center rounded-xl bg-white/20 backdrop-blur-sm text-lg font-extrabold text-white shadow-inner border border-white/30">
                ✈️
              </div>
              <div>
                <p className="text-sm font-extrabold tracking-wide text-white leading-tight">
                  DPV TOUR
                </p>
                <p className="text-[11px] font-medium text-sky-100">
                  Cổng Quản trị (ADMIN)
                </p>
              </div>
            </div>
          </div>

          <div className="flex-1 min-h-0 overflow-y-auto">{renderNav()}</div>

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
          <header className="sticky top-0 z-20 flex items-center justify-between gap-4 border-b border-slate-200 bg-white/95 backdrop-blur px-4 py-3.5 sm:px-6 lg:px-8">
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
              <span className="hidden sm:inline-flex items-center rounded-full bg-emerald-50 border border-emerald-200 px-2.5 py-1 text-xs font-semibold text-emerald-700">
                {state.workspace.username} • ADMIN
              </span>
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
