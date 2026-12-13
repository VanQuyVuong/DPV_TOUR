"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useState, type ReactNode } from "react";
import { MOCK_NOTIFICATIONS } from "../services/department-head.mock";
import { useDepartmentHead } from "./DepartmentHeadContext";

interface NavItem {
  href: string;
  label: string;
  shortLabel: string;
  group: string;
  badgeKey?: "pendingRequests" | "missingGuides";
}

const NAV_ITEMS: NavItem[] = [
  { href: "/department-head/dashboard", label: "Tổng quan ban", shortLabel: "Tổng quan", group: "Điều hành", badgeKey: "pendingRequests" },
  { href: "/department-head/department", label: "Phòng ban", shortLabel: "Phòng ban", group: "Điều hành" },
  { href: "/department-head/staff", label: "Nhân sự ban", shortLabel: "Nhân sự", group: "Nhân sự" },
  { href: "/department-head/guides", label: "Hướng dẫn viên", shortLabel: "HDV", group: "Nhân sự" },
  { href: "/department-head/tours", label: "Tour phụ trách", shortLabel: "Tour", group: "Nghiệp vụ" },
  { href: "/department-head/departures", label: "Đợt khởi hành", shortLabel: "Khởi hành", group: "Nghiệp vụ", badgeKey: "missingGuides" },
  { href: "/department-head/reports", label: "Báo cáo ban", shortLabel: "Báo cáo", group: "Báo cáo" },
];

const MOBILE_BOTTOM_NAV = [
  NAV_ITEMS[0],
  NAV_ITEMS[5],
  NAV_ITEMS[3],
  NAV_ITEMS[2],
  NAV_ITEMS[6],
];

export function DepartmentHeadShell({ children }: { children: ReactNode }) {
  const pathname = usePathname();
  const {
    department,
    requests,
    departures,
    toasts,
    dismissToast,
    unreadNotifications,
    markNotificationsRead,
  } = useDepartmentHead();

  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
  const [notifOpen, setNotifOpen] = useState(false);

  const pendingRequests = requests.filter((r) => r.statusKey === "CHO_XU_LY").length;
  const missingGuides = departures.filter((d) => d.assignmentKey === "THIEU_HDV").length;

  const getBadge = (key?: NavItem["badgeKey"]) => {
    if (key === "pendingRequests") return pendingRequests;
    if (key === "missingGuides") return missingGuides;
    return 0;
  };

  const currentItem = NAV_ITEMS.find((n) => pathname?.startsWith(n.href)) ?? NAV_ITEMS[0];

  const renderNavLinks = (onSelect?: () => void) => {
    const groups = Array.from(new Set(NAV_ITEMS.map((i) => i.group)));
    return (
      <nav className="flex flex-col gap-5 px-3 py-4" aria-label="Điều hướng Trưởng ban">
        {groups.map((group) => (
          <div key={group}>
            <p className="px-3 pb-1.5 text-[11px] font-semibold tracking-wider text-slate-400 uppercase">
              {group}
            </p>
            <div className="flex flex-col gap-1">
              {NAV_ITEMS.filter((i) => i.group === group).map((item) => {
                const active = pathname === item.href || pathname?.startsWith(`${item.href}/`);
                const badge = getBadge(item.badgeKey);
                return (
                  <Link
                    key={item.href}
                    href={item.href}
                    onClick={onSelect}
                    className={`flex items-center justify-between rounded-xl px-3 py-2.5 text-sm font-medium transition-colors ${
                      active
                        ? "bg-blue-600 text-white shadow-sm"
                        : "text-slate-700 hover:bg-slate-100 hover:text-slate-900"
                    }`}
                  >
                    <span>{item.label}</span>
                    {badge > 0 && (
                      <span
                        className={`rounded-full px-2 py-0.5 text-xs font-bold ${
                          active ? "bg-white/20 text-white" : "bg-amber-100 text-amber-800"
                        }`}
                      >
                        {badge}
                      </span>
                    )}
                  </Link>
                );
              })}
            </div>
          </div>
        ))}
      </nav>
    );
  };

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900 flex flex-col lg:flex-row">
      {/* Desktop sidebar */}
      <aside className="hidden lg:flex lg:w-64 lg:flex-col lg:fixed lg:inset-y-0 bg-white border-r border-slate-200 z-30">
        <div className="flex items-center justify-between px-5 h-16 border-b border-slate-200">
          <div>
            <p className="text-base font-bold text-blue-700 tracking-tight">DPV Tour Portal</p>
            <p className="text-[11px] font-semibold text-slate-500 uppercase tracking-wide">
              TRUONG_BAN • Web Mobile
            </p>
          </div>
        </div>

        <div className="mx-3 mt-3 rounded-xl bg-blue-50 border border-blue-100 p-3">
          <p className="text-[11px] font-semibold text-blue-700 uppercase">Phạm vi phụ trách</p>
          <p className="text-sm font-bold text-slate-900 truncate mt-0.5">{department.name}</p>
          <p className="text-xs text-slate-600">{department.code}</p>
        </div>

        <div className="flex-1 overflow-y-auto">{renderNavLinks()}</div>

        <div className="p-3 border-t border-slate-200">
          <div className="flex items-center gap-3 rounded-xl bg-slate-50 px-3 py-2.5">
            <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-blue-600 text-xs font-bold text-white">
              {department.headInitials}
            </div>
            <div className="min-w-0">
              <p className="text-sm font-semibold text-slate-900 truncate">{department.headName}</p>
              <p className="text-xs text-slate-500 truncate">Trưởng ban</p>
            </div>
          </div>
        </div>
      </aside>

      {/* Mobile slide-over drawer */}
      {mobileMenuOpen && (
        <div className="fixed inset-0 z-50 lg:hidden flex">
          <div
            className="fixed inset-0 bg-slate-900/40"
            onClick={() => setMobileMenuOpen(false)}
            aria-hidden="true"
          />
          <div className="relative z-10 flex w-72 max-w-[82vw] flex-col bg-white shadow-xl">
            <div className="flex items-center justify-between px-4 h-14 border-b border-slate-200">
              <div>
                <p className="text-sm font-bold text-blue-700">DPV Tour • Trưởng Ban</p>
                <p className="text-xs text-slate-500 truncate">{department.name}</p>
              </div>
              <button
                type="button"
                onClick={() => setMobileMenuOpen(false)}
                className="rounded-lg p-2 text-slate-500 hover:bg-slate-100"
                aria-label="Đóng menu"
              >
                ✕
              </button>
            </div>
            <div className="flex-1 overflow-y-auto">{renderNavLinks(() => setMobileMenuOpen(false))}</div>
          </div>
        </div>
      )}

      {/* Main content column */}
      <div className="flex-1 flex flex-col lg:pl-64 min-w-0">
        {/* Top bar */}
        <header className="sticky top-0 z-20 flex h-14 lg:h-16 items-center justify-between gap-3 bg-white/95 backdrop-blur border-b border-slate-200 px-4 lg:px-6">
          <div className="flex items-center gap-3 min-w-0">
            <button
              type="button"
              onClick={() => setMobileMenuOpen(true)}
              className="lg:hidden rounded-lg border border-slate-200 px-2.5 py-1.5 text-sm font-semibold text-slate-700 hover:bg-slate-100"
              aria-label="Mở menu"
            >
              ☰
            </button>
            <div className="min-w-0">
              <h1 className="text-base lg:text-lg font-bold text-slate-900 truncate">
                {currentItem.label}
              </h1>
              <p className="hidden sm:block text-xs text-slate-500 truncate">
                {department.name} • Dữ liệu mẫu (UI Template)
              </p>
            </div>
          </div>

          <div className="flex items-center gap-2 relative">
            <button
              type="button"
              onClick={() => {
                setNotifOpen((prev) => !prev);
                markNotificationsRead();
              }}
              className="relative rounded-xl border border-slate-200 bg-white px-3 py-1.5 text-sm font-medium text-slate-700 hover:bg-slate-50"
            >
              Thông báo
              {unreadNotifications > 0 && (
                <span className="ml-1.5 inline-flex h-5 min-w-5 items-center justify-center rounded-full bg-red-600 px-1 text-[11px] font-bold text-white">
                  {unreadNotifications}
                </span>
              )}
            </button>

            {notifOpen && (
              <div className="absolute right-0 top-12 w-80 max-w-[90vw] rounded-2xl border border-slate-200 bg-white p-3 shadow-lg z-40">
                <div className="flex items-center justify-between pb-2 border-b border-slate-100">
                  <span className="text-xs font-bold text-slate-900 uppercase">Thông báo ban (Demo)</span>
                  <button
                    type="button"
                    onClick={() => setNotifOpen(false)}
                    className="text-xs text-slate-500 hover:text-slate-900"
                  >
                    Đóng
                  </button>
                </div>
                <ul className="divide-y divide-slate-100 mt-1">
                  {MOCK_NOTIFICATIONS.map((n) => (
                    <li key={n.id} className="py-2.5 text-xs">
                      <span className="font-semibold text-blue-700">[{n.time}]</span>{" "}
                      <span className="text-slate-700">{n.text}</span>
                    </li>
                  ))}
                </ul>
              </div>
            )}
          </div>
        </header>

        {/* Page body */}
        <main className="flex-1 p-4 lg:p-6 pb-24 lg:pb-8 max-w-7xl w-full mx-auto">
          {children}
        </main>
      </div>

      {/* Mobile bottom quick navigation */}
      <nav
        aria-label="Điều hướng nhanh di động"
        className="lg:hidden fixed bottom-0 inset-x-0 z-30 bg-white border-t border-slate-200 grid grid-cols-5 px-1 py-1.5"
      >
        {MOBILE_BOTTOM_NAV.map((item) => {
          const active = pathname === item.href || pathname?.startsWith(`${item.href}/`);
          const badge = getBadge(item.badgeKey);
          return (
            <Link
              key={item.href}
              href={item.href}
              className={`relative flex flex-col items-center justify-center rounded-lg py-1.5 text-[11px] font-semibold ${
                active ? "text-blue-700 bg-blue-50" : "text-slate-600"
              }`}
            >
              <span>{item.shortLabel}</span>
              {badge > 0 && (
                <span className="absolute top-0.5 right-2 rounded-full bg-red-600 px-1.5 text-[10px] font-bold text-white">
                  {badge}
                </span>
              )}
            </Link>
          );
        })}
      </nav>

      {/* Toast notifications */}
      {toasts.length > 0 && (
        <div className="fixed bottom-20 lg:bottom-5 right-4 z-50 flex flex-col gap-2 w-80 max-w-[92vw]">
          {toasts.map((toast) => (
            <div
              key={toast.id}
              className="rounded-xl border border-slate-200 bg-slate-900 text-white p-3.5 shadow-lg flex items-start justify-between gap-3"
            >
              <div className="min-w-0">
                <p className="text-xs font-bold">{toast.title}</p>
                <p className="text-xs text-slate-300 mt-0.5">{toast.message}</p>
              </div>
              <button
                type="button"
                onClick={() => dismissToast(toast.id)}
                className="text-xs text-slate-400 hover:text-white"
                aria-label="Đóng thông báo"
              >
                ✕
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
