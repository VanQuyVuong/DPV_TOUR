"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useState, type ReactNode } from "react";
import { useGuideWorkspace } from "../hooks/useGuideWorkspace";
import { OPS_HOTLINE_LABEL } from "../services/guide.mock";
import { GuideIcon, GuideStatusBadge } from "./GuideUiPrimitives";

interface GuideNavItem {
  href: string;
  matchPrefix: string;
  label: string;
  shortLabel: string;
  icon: "dashboard" | "tours" | "detail" | "progress" | "incident";
  badgeKey?: "unconfirmed" | "openIncidents";
}

export function GuideShell({ children }: { children: ReactNode }) {
  const pathname = usePathname();
  const {
    profile,
    activeDeparture,
    departures,
    openIncidents,
    notifications,
    unreadNotificationsCount,
    markAllNotificationsRead,
    markNotificationRead,
    toasts,
    dismissToast,
    pushToast,
  } = useGuideWorkspace();

  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
  const [notifOpen, setNotifOpen] = useState(false);

  const unconfirmedCount = departures.filter((d) => d.assignmentStatus === "CHO_XAC_NHAN").length;
  const activeDetailHref = `/guide/assigned-tours/${activeDeparture.id}`;

  const navItems: GuideNavItem[] = [
    {
      href: "/guide/dashboard",
      matchPrefix: "/guide/dashboard",
      label: "Tổng quan HDV",
      shortLabel: "Tổng quan",
      icon: "dashboard",
    },
    {
      href: "/guide/assigned-tours",
      matchPrefix: "/guide/assigned-tours",
      label: "Tour được phân công",
      shortLabel: "Tour của tôi",
      icon: "tours",
      badgeKey: "unconfirmed",
    },
    {
      href: activeDetailHref,
      matchPrefix: "/guide/assigned-tours/",
      label: "Chi tiết đoàn đang chạy",
      shortLabel: "Chi tiết",
      icon: "detail",
    },
    {
      href: "/guide/progress",
      matchPrefix: "/guide/progress",
      label: "Cập nhật tiến độ",
      shortLabel: "Tiến độ",
      icon: "progress",
    },
    {
      href: "/guide/incidents",
      matchPrefix: "/guide/incidents",
      label: "Báo cáo sự cố",
      shortLabel: "Sự cố SOS",
      icon: "incident",
      badgeKey: "openIncidents",
    },
  ];

  const mobileBottomNav: GuideNavItem[] = [navItems[0], navItems[1], navItems[3], navItems[4]];

  const isNavItemActive = (item: GuideNavItem) => {
    if (!pathname) return false;
    if (item.href === "/guide/assigned-tours") {
      return pathname === "/guide/assigned-tours";
    }
    if (item.matchPrefix === "/guide/assigned-tours/") {
      return pathname.startsWith("/guide/assigned-tours/");
    }
    return pathname === item.href || pathname.startsWith(`${item.href}/`);
  };

  const getBadgeCount = (key?: GuideNavItem["badgeKey"]) => {
    if (key === "unconfirmed") return unconfirmedCount;
    if (key === "openIncidents") return openIncidents.length;
    return 0;
  };

  const currentNav = navItems.find(isNavItemActive) ?? navItems[0];

  const renderNavigation = (onSelect?: () => void) => (
    <nav className="flex flex-col gap-1.5 px-3 py-4" aria-label="Điều hướng Hướng dẫn viên">
      <p className="px-3 pb-1 text-[11px] font-bold tracking-wider text-slate-400 uppercase">
        Tác nghiệp hiện trường
      </p>
      {navItems.map((item) => {
        const active = isNavItemActive(item);
        const badge = getBadgeCount(item.badgeKey);
        const isIncident = item.icon === "incident";
        return (
          <Link
            key={item.href}
            href={item.href}
            onClick={onSelect}
            className={`flex items-center justify-between gap-2 rounded-xl px-3 py-2.5 text-sm font-medium transition-colors ${
              active
                ? isIncident
                  ? "bg-red-600 text-white shadow-xs"
                  : "bg-blue-600 text-white shadow-xs"
                : "text-slate-700 hover:bg-slate-100 hover:text-slate-900"
            }`}
          >
            <span className="flex items-center gap-2.5 min-w-0">
              <GuideIcon name={item.icon} className="h-4 w-4 shrink-0" />
              <span className="truncate">{item.label}</span>
            </span>
            {badge > 0 ? (
              <span
                className={`rounded-full px-2 py-0.5 text-[11px] font-bold ${
                  active
                    ? "bg-white/20 text-white"
                    : isIncident
                      ? "bg-red-100 text-red-700"
                      : "bg-amber-100 text-amber-800"
                }`}
              >
                {badge}
              </span>
            ) : null}
          </Link>
        );
      })}
    </nav>
  );

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900 flex flex-col lg:flex-row">
      {/* Desktop fixed sidebar */}
      <aside className="hidden lg:flex lg:w-64 lg:flex-col lg:fixed lg:inset-y-0 bg-white border-r border-slate-200 z-30">
        <div className="flex items-center gap-2.5 px-5 h-16 border-b border-slate-200">
          <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-blue-600 text-white font-bold text-sm">
            DPV
          </div>
          <div className="min-w-0">
            <p className="text-sm font-bold text-blue-700 leading-tight truncate">DPV Guide Portal</p>
            <p className="text-[11px] font-semibold text-slate-500 uppercase tracking-wide">
              HDV • Web Responsive
            </p>
          </div>
        </div>

        {/* Assigned scope pill */}
        <div className="mx-3 mt-3 rounded-xl bg-cyan-50/80 border border-cyan-100 p-3">
          <div className="flex items-center justify-between gap-2">
            <p className="text-[11px] font-bold text-cyan-800 uppercase">Đoàn đang dẫn</p>
            <span className="inline-flex h-2 w-2 rounded-full bg-emerald-500" aria-hidden="true" />
          </div>
          <p className="text-xs font-bold text-slate-900 mt-1 truncate">{activeDeparture.departureCode}</p>
          <p className="text-[11px] text-slate-600 truncate">{activeDeparture.tourName}</p>
        </div>

        <div className="flex-1 overflow-y-auto">{renderNavigation()}</div>

        {/* 24/7 Ops hotline card */}
        <div className="mx-3 mb-3 rounded-xl border border-blue-100 bg-blue-50/70 p-3">
          <p className="text-[11px] font-bold text-blue-800 uppercase">Trực ban điều hành 24/7</p>
          <p className="text-xs font-semibold text-slate-700 mt-0.5">{OPS_HOTLINE_LABEL}</p>
          <button
            type="button"
            onClick={() =>
              pushToast(
                "Kết nối trực ban (Demo)",
                "Đang mở kênh gọi nhanh tới Phòng Điều hành DPV — 1900 6868 (Ext 3).",
                "INFO"
              )
            }
            className="mt-2 inline-flex w-full items-center justify-center gap-1.5 rounded-lg bg-white border border-blue-200 px-2.5 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-50 transition-colors"
          >
            <GuideIcon name="phone" className="h-3.5 w-3.5" />
            Gọi Điều hành ngay
          </button>
        </div>

        {/* Guide identity footer */}
        <div className="p-3 border-t border-slate-200">
          <div className="flex items-center gap-2.5 rounded-xl bg-slate-50 px-3 py-2">
            <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-cyan-700 text-xs font-bold text-white">
              {profile.initials}
            </div>
            <div className="min-w-0">
              <p className="text-sm font-semibold text-slate-900 truncate">{profile.fullName}</p>
              <p className="text-[11px] text-slate-500 truncate">
                {profile.code} • {profile.cardType}
              </p>
            </div>
          </div>
        </div>
      </aside>

      {/* Mobile slide-over drawer */}
      {mobileMenuOpen ? (
        <div className="fixed inset-0 z-50 lg:hidden flex">
          <div
            className="fixed inset-0 bg-slate-900/45"
            onClick={() => setMobileMenuOpen(false)}
            aria-hidden="true"
          />
          <div className="relative z-10 flex w-72 max-w-[85vw] flex-col bg-white shadow-xl">
            <div className="flex items-center justify-between px-4 h-14 border-b border-slate-200">
              <div className="min-w-0">
                <p className="text-sm font-bold text-blue-700">DPV Guide Portal</p>
                <p className="text-xs text-slate-500 truncate">
                  {profile.fullName} ({profile.code})
                </p>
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
            <div className="flex-1 overflow-y-auto">
              {renderNavigation(() => setMobileMenuOpen(false))}
            </div>
            <div className="p-3 border-t border-slate-200 bg-slate-50">
              <p className="text-[11px] font-bold text-slate-500 uppercase">Phạm vi quyền HDV</p>
              <p className="text-xs text-slate-600 mt-1">
                Chỉ xem và tác nghiệp trên các đợt khởi hành được phân công cho {profile.code}.
              </p>
            </div>
          </div>
        </div>
      ) : null}

      {/* Main content area */}
      <div className="flex-1 flex flex-col lg:pl-64 min-w-0">
        {/* Sticky top header */}
        <header className="sticky top-0 z-20 flex h-14 lg:h-16 items-center justify-between gap-2 bg-white/95 backdrop-blur border-b border-slate-200 px-3 sm:px-4 lg:px-6">
          <div className="flex items-center gap-2.5 min-w-0">
            <button
              type="button"
              onClick={() => setMobileMenuOpen(true)}
              className="lg:hidden inline-flex h-9 w-9 items-center justify-center rounded-xl border border-slate-200 text-slate-700 hover:bg-slate-100"
              aria-label="Mở menu điều hướng"
            >
              ☰
            </button>
            <div className="min-w-0">
              <h1 className="text-sm sm:text-base lg:text-lg font-bold text-slate-900 truncate">
                {currentNav.label}
              </h1>
              <p className="hidden sm:block text-xs text-slate-500 truncate">
                HDV {profile.fullName} ({profile.code}) • Phạm vi: Tour được phân công • UI Template
              </p>
            </div>
          </div>

          <div className="flex items-center gap-2 relative">
            {/* Quick SOS button always accessible */}
            <Link
              href="/guide/incidents"
              className="inline-flex items-center gap-1.5 rounded-xl bg-red-600 px-2.5 sm:px-3 py-1.5 text-xs font-bold text-white shadow-xs hover:bg-red-700 transition-colors whitespace-nowrap"
            >
              <GuideIcon name="incident" className="h-3.5 w-3.5" />
              <span className="hidden xs:inline sm:inline">Báo sự cố</span>
              <span className="sm:hidden">SOS</span>
            </Link>

            {/* Notification button */}
            <button
              type="button"
              onClick={() => setNotifOpen((prev) => !prev)}
              className="relative inline-flex items-center gap-1.5 rounded-xl border border-slate-200 bg-white px-2.5 sm:px-3 py-1.5 text-xs sm:text-sm font-medium text-slate-700 hover:bg-slate-50"
              aria-label="Thông báo phân công và điều hành"
            >
              <GuideIcon name="bell" className="h-4 w-4" />
              <span className="hidden md:inline">Thông báo</span>
              {unreadNotificationsCount > 0 ? (
                <span className="inline-flex h-5 min-w-5 items-center justify-center rounded-full bg-red-600 px-1 text-[11px] font-bold text-white">
                  {unreadNotificationsCount}
                </span>
              ) : null}
            </button>

            {notifOpen ? (
              <div className="absolute right-0 top-12 w-80 sm:w-96 max-w-[92vw] rounded-2xl border border-slate-200 bg-white p-3.5 shadow-xl z-40">
                <div className="flex items-center justify-between pb-2.5 border-b border-slate-100">
                  <span className="text-xs font-bold text-slate-900 uppercase">Thông báo HDV (Demo)</span>
                  <div className="flex items-center gap-2">
                    <button
                      type="button"
                      onClick={markAllNotificationsRead}
                      className="text-xs font-semibold text-blue-700 hover:underline"
                    >
                      Đọc tất cả
                    </button>
                    <button
                      type="button"
                      onClick={() => setNotifOpen(false)}
                      className="text-xs text-slate-500 hover:text-slate-900"
                    >
                      Đóng
                    </button>
                  </div>
                </div>
                <ul className="divide-y divide-slate-100 max-h-80 overflow-y-auto mt-1">
                  {notifications.map((n) => (
                    <li key={n.id} className="py-2.5">
                      <Link
                        href={n.href}
                        onClick={() => {
                          markNotificationRead(n.id);
                          setNotifOpen(false);
                        }}
                        className="block rounded-lg p-1.5 hover:bg-slate-50 transition-colors"
                      >
                        <div className="flex items-center justify-between gap-2">
                          <span className={`text-xs font-bold ${n.isRead ? "text-slate-700" : "text-slate-900"}`}>
                            {n.title}
                          </span>
                          {!n.isRead ? <GuideStatusBadge label="Mới" tone={n.tone} showDot={false} /> : null}
                        </div>
                        <p className="mt-1 text-xs text-slate-600 leading-relaxed">{n.body}</p>
                        <p className="mt-1 text-[11px] text-slate-400">{n.timeLabel}</p>
                      </Link>
                    </li>
                  ))}
                </ul>
              </div>
            ) : null}
          </div>
        </header>

        {/* Page container */}
        <main className="flex-1 p-3.5 sm:p-5 lg:p-6 pb-24 lg:pb-8 max-w-7xl w-full mx-auto">
          {children}
        </main>
      </div>

      {/* Mobile bottom tab bar (thumb-friendly field navigation) */}
      <nav
        aria-label="Điều hướng nhanh di động HDV"
        className="lg:hidden fixed bottom-0 inset-x-0 z-30 bg-white/95 backdrop-blur border-t border-slate-200 grid grid-cols-4 px-1.5 py-1.5"
      >
        {mobileBottomNav.map((item) => {
          const active = isNavItemActive(item);
          const badge = getBadgeCount(item.badgeKey);
          const isIncident = item.icon === "incident";
          return (
            <Link
              key={item.href}
              href={item.href}
              className={`relative flex flex-col items-center justify-center gap-0.5 rounded-xl py-1.5 text-[11px] font-semibold transition-colors ${
                active
                  ? isIncident
                    ? "text-red-700 bg-red-50"
                    : "text-blue-700 bg-blue-50"
                  : "text-slate-600"
              }`}
            >
              <GuideIcon name={item.icon} className="h-4 w-4" />
              <span>{item.shortLabel}</span>
              {badge > 0 ? (
                <span className="absolute top-0.5 right-3 rounded-full bg-red-600 px-1.5 text-[10px] font-bold text-white">
                  {badge}
                </span>
              ) : null}
            </Link>
          );
        })}
      </nav>

      {/* Toast stack */}
      {toasts.length > 0 ? (
        <div className="fixed bottom-20 lg:bottom-5 right-3 sm:right-5 z-50 flex flex-col gap-2 w-80 max-w-[92vw]">
          {toasts.map((toast) => (
            <div
              key={toast.id}
              className="rounded-xl border border-slate-700 bg-slate-900 text-white p-3.5 shadow-xl flex items-start justify-between gap-3"
              role="status"
            >
              <div className="min-w-0">
                <p className="text-xs font-bold">{toast.title}</p>
                <p className="text-xs text-slate-300 mt-0.5 leading-relaxed">{toast.message}</p>
              </div>
              <button
                type="button"
                onClick={() => dismissToast(toast.id)}
                className="text-xs text-slate-400 hover:text-white shrink-0"
                aria-label="Đóng thông báo"
              >
                ✕
              </button>
            </div>
          ))}
        </div>
      ) : null}
    </div>
  );
}
