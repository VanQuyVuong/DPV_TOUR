"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useState, type ReactNode } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { useGuideGuard } from "../hooks/useGuideGuard";
import { GuideAuthProvider } from "./GuideAuthContext";

interface GuideNavItem {
  href: string;
  label: string;
  code: string;
  exact?: boolean;
}

const GUIDE_NAV_ITEMS: GuideNavItem[] = [
  {
    href: "/role/hdv",
    label: "Lịch phân công của tôi",
    code: "HDV-01",
    exact: true,
  },
];

export function GuidePortalShell({ children }: { children: ReactNode }) {
  const pathname = usePathname();
  const { showToast } = useToast();
  const { state, logout, reportForbidden } = useGuideGuard();
  const [mobileNavOpen, setMobileNavOpen] = useState(false);

  const handleLogout = () => {
    showToast({ variant: "info", title: "Đã đăng xuất khỏi cổng Hướng dẫn viên" });
    logout();
  };

  if (state.kind === "LOADING") {
    return (
      <main className="min-h-screen bg-slate-50 text-slate-900 flex items-center justify-center p-6">
        <div className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-8 text-center shadow-xs space-y-3">
          <div className="mx-auto h-8 w-8 animate-spin rounded-full border-2 border-slate-200 border-t-blue-600" />
          <p className="text-sm font-medium text-slate-600">
            Đang xác thực phiên đăng nhập và quyền Hướng dẫn viên (HDV)...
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
            <h1 className="text-xl font-bold text-slate-900">
              Không thể xác minh phiên HDV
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

  const isDetailRoute = pathname?.startsWith("/role/hdv/departures/") ?? false;
  const pageTitle = isDetailRoute
    ? "Chi tiết đợt khởi hành & Hành khách"
    : "Lịch phân công của tôi";

  const isNavActive = (item: GuideNavItem) =>
    item.exact ? pathname === item.href : pathname?.startsWith(item.href);

  const renderNav = (onSelect?: () => void) => (
    <nav className="flex flex-col gap-1.5 px-3 py-4" aria-label="Điều hướng Hướng dẫn viên">
      <p className="px-3 pb-1 text-[11px] font-semibold tracking-wider text-slate-400 uppercase">
        Nghiệp vụ HDV
      </p>
      {GUIDE_NAV_ITEMS.map((item) => {
        const active = isNavActive(item);
        return (
          <Link
            key={item.href}
            href={item.href}
            onClick={onSelect}
            className={`dpv-nav-item flex items-center justify-between rounded-xl px-3 py-2.5 text-sm font-medium ${
              active
                ? "bg-blue-600 text-white shadow-xs"
                : "text-slate-700 hover:bg-slate-100 hover:text-slate-900"
            }`}
          >
            <span>{item.label}</span>
            <span
              className={`rounded-md px-1.5 py-0.5 text-[10px] font-bold tracking-wide ${
                active
                  ? "bg-white/20 text-white"
                  : "bg-slate-100 text-slate-500"
              }`}
            >
              {item.code}
            </span>
          </Link>
        );
      })}

      {isDetailRoute ? (
        <div className="mt-2 rounded-xl border border-cyan-200 bg-cyan-50/70 px-3 py-2.5 text-xs text-cyan-900">
          <div className="flex items-center justify-between gap-2">
            <span className="font-bold">Đang xem chi tiết đoàn</span>
            <span className="rounded-md bg-cyan-100 px-1.5 py-0.5 text-[10px] font-bold text-cyan-800">
              HDV-02/03
            </span>
          </div>
          <p className="mt-1 text-[11px] text-cyan-800">
            Dữ liệu chỉ hiển thị theo phân công và lọc tối thiểu thông tin hành khách.
          </p>
        </div>
      ) : null}

      <div className="mt-4 rounded-xl border border-slate-200 bg-slate-50 px-3 py-2.5 text-[11px] text-slate-600 leading-relaxed">
        <p className="font-bold text-slate-700 uppercase">Phạm vi quyền HDV</p>
        <p className="mt-1">
          Chỉ hiển thị các đợt khởi hành được phân công cho tài khoản đang đăng nhập và manifest hành khách tối thiểu.
        </p>
      </div>
    </nav>
  );

  const renderAccountFooter = (onAction?: () => void) => (
    <div className="shrink-0 border-t border-slate-200 bg-white p-4 space-y-2.5">
      <div className="rounded-xl bg-slate-50 border border-slate-200 px-3 py-2.5">
        <p className="text-[11px] font-semibold uppercase tracking-wide text-slate-500">
          Đang đăng nhập
        </p>
        <p className="text-sm font-bold text-slate-900 truncate">
          {state.workspace.username}
        </p>
        <p className="text-xs text-cyan-700 font-medium">
          {state.workspace.roleCode}
        </p>
      </div>

      {state.validRoles.length > 1 ? (
        <Link
          href="/role/select"
          onClick={onAction}
          className="dpv-btn block w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-center text-xs font-semibold text-slate-700 hover:bg-slate-50"
        >
          Đổi vai trò làm việc
        </Link>
      ) : null}

      <button
        type="button"
        onClick={() => {
          onAction?.();
          handleLogout();
        }}
        className="dpv-btn w-full rounded-xl bg-slate-900 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-800 cursor-pointer"
      >
        Đăng xuất
      </button>
    </div>
  );

  return (
    <GuideAuthProvider
      value={{
        accessToken: state.accessToken,
        workspace: state.workspace,
        validRoles: state.validRoles,
        logout,
        reportForbidden,
      }}
    >
      <div className="min-h-screen bg-slate-50 text-slate-900 flex items-start">
        {/* Desktop Sidebar pinned to viewport height */}
        <aside className="hidden lg:sticky lg:top-0 lg:flex lg:h-screen lg:w-64 lg:shrink-0 lg:flex-col border-r border-slate-200 bg-white">
          <div className="shrink-0 flex items-center gap-3 border-b border-slate-200 px-5 py-4">
            <div className="flex h-9 w-9 items-center justify-center rounded-xl bg-cyan-700 text-sm font-extrabold text-white">
              DPV
            </div>
            <div>
              <p className="text-sm font-bold text-slate-900 leading-tight">
                DPV TOUR
              </p>
              <p className="text-xs font-medium text-slate-500">
                Cổng Hướng dẫn viên
              </p>
            </div>
          </div>

          <div className="flex-1 min-h-0 overflow-y-auto">{renderNav()}</div>

          {renderAccountFooter()}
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
                  DPV TOUR — HDV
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
              {renderAccountFooter(() => setMobileNavOpen(false))}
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
                  <span>HDV</span>
                  <span>/</span>
                  <span className="font-medium text-slate-700 truncate">
                    {pageTitle}
                  </span>
                </div>
                <h1 className="text-base sm:text-lg font-bold text-slate-900 truncate">
                  {pageTitle}
                </h1>
              </div>
            </div>

            <div className="flex items-center gap-2.5">
              <span className="hidden sm:inline-flex items-center rounded-full bg-cyan-50 border border-cyan-200 px-2.5 py-1 text-xs font-semibold text-cyan-800">
                {state.workspace.username} • HDV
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
    </GuideAuthProvider>
  );
}
