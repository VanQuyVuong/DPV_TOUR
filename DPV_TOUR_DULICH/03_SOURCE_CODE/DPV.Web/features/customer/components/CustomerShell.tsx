"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useState, type ReactNode } from "react";
import { useCustomerContext } from "./CustomerContext";

const NAV_LINKS = [
  { href: "/customer/home", label: "Trang chủ" },
  { href: "/customer/tours", label: "Danh sách Tour" },
  { href: "/customer/my-bookings", label: "Đơn đặt của tôi" },
];

export function CustomerShell({ children }: { children: ReactNode }) {
  const pathname = usePathname();
  const {
    currentUser,
    myBookings,
    toasts,
    dismissToast,
    signInDemoCustomer,
    signOutDemoCustomer,
  } = useCustomerContext();

  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  const pendingPaymentCount = myBookings.filter((b) => b.bookingStatus === "CHO_THANH_TOAN").length;

  const isActive = (href: string) =>
    pathname === href || pathname?.startsWith(`${href}/`);

  return (
    <div className="min-h-screen flex flex-col bg-slate-50 text-slate-900">
      {/* Main E-Commerce Header */}
      <header className="sticky top-0 z-30 bg-white/95 backdrop-blur border-b border-slate-200">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 h-16 flex items-center justify-between gap-3">
          {/* Left: Hamburger (Mobile) + Brand */}
          <div className="flex items-center gap-2.5 min-w-0">
            <button
              type="button"
              onClick={() => setMobileMenuOpen(true)}
              className="lg:hidden inline-flex h-9 w-9 items-center justify-center rounded-xl border border-slate-200 text-slate-700 hover:bg-slate-100"
              aria-label="Mở menu điều hướng"
            >
              ☰
            </button>
            <Link href="/customer/home" className="flex items-center gap-2.5 min-w-0">
              <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-blue-600 text-white font-bold text-sm shadow-xs">
                DPV
              </div>
              <div className="min-w-0">
                <p className="text-sm sm:text-base font-bold text-blue-700 leading-tight truncate">
                  DPV TourDuLich
                </p>
                <p className="text-[11px] text-slate-500 hidden sm:block truncate">
                  Đặt Tour trực tuyến • KHACH_HANG
                </p>
              </div>
            </Link>
          </div>

          {/* Center: Desktop Nav */}
          <nav className="hidden lg:flex items-center gap-1" aria-label="Điều hướng Khách hàng">
            {NAV_LINKS.map((link) => {
              const active = isActive(link.href);
              const showBadge = link.href === "/customer/my-bookings" && pendingPaymentCount > 0;
              return (
                <Link
                  key={link.href}
                  href={link.href}
                  className={`inline-flex items-center gap-1.5 rounded-xl px-3.5 py-2 text-sm font-semibold transition-colors ${
                    active
                      ? "bg-blue-50 text-blue-700"
                      : "text-slate-700 hover:bg-slate-100 hover:text-slate-900"
                  }`}
                >
                  <span>{link.label}</span>
                  {showBadge ? (
                    <span className="rounded-full bg-amber-100 text-amber-800 px-1.5 py-0.5 text-[11px] font-bold">
                      {pendingPaymentCount}
                    </span>
                  ) : null}
                </Link>
              );
            })}
          </nav>

          {/* Right: Hotline + Auth/Account */}
          <div className="flex items-center gap-2">
            <span className="hidden xl:inline-flex items-center rounded-full border border-blue-100 bg-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-800">
              Hotline 24/7: 1900 6868
            </span>

            {currentUser ? (
              <div className="flex items-center gap-2">
                <Link
                  href="/customer/my-bookings"
                  className="hidden sm:inline-flex items-center gap-2 rounded-xl border border-slate-200 bg-slate-50 px-2.5 py-1.5 hover:bg-slate-100 transition-colors"
                >
                  <span className="flex h-6 w-6 items-center justify-center rounded-full bg-blue-600 text-[11px] font-bold text-white">
                    {currentUser.initials}
                  </span>
                  <span className="text-xs font-bold text-slate-800 max-w-28 truncate">
                    {currentUser.fullName}
                  </span>
                </Link>
                <button
                  type="button"
                  onClick={signOutDemoCustomer}
                  className="rounded-xl border border-slate-200 bg-white px-2.5 sm:px-3 py-1.5 text-xs font-semibold text-slate-600 hover:bg-slate-50"
                >
                  Đăng xuất
                </button>
              </div>
            ) : (
              <div className="flex items-center gap-1.5">
                <Link
                  href="/auth/login"
                  className="rounded-xl border border-slate-200 bg-white px-3 py-1.5 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50"
                >
                  Đăng nhập
                </Link>
                <Link
                  href="/auth/register"
                  className="rounded-xl bg-blue-600 px-3 py-1.5 text-xs sm:text-sm font-bold text-white hover:bg-blue-700"
                >
                  Đăng ký
                </Link>
              </div>
            )}
          </div>
        </div>
      </header>

      {/* Mobile Drawer */}
      {mobileMenuOpen ? (
        <div className="fixed inset-0 z-50 lg:hidden flex">
          <div
            className="fixed inset-0 bg-slate-900/45"
            onClick={() => setMobileMenuOpen(false)}
            aria-hidden="true"
          />
          <div className="relative z-10 w-72 max-w-[85vw] bg-white shadow-xl flex flex-col">
            <div className="h-14 px-4 border-b border-slate-200 flex items-center justify-between">
              <p className="text-sm font-bold text-blue-700">DPV TourDuLich</p>
              <button
                type="button"
                onClick={() => setMobileMenuOpen(false)}
                className="rounded-lg p-2 text-slate-500 hover:bg-slate-100"
                aria-label="Đóng menu"
              >
                ✕
              </button>
            </div>
            <nav className="p-3 space-y-1 flex-1" aria-label="Menu di động Khách hàng">
              {NAV_LINKS.map((link) => {
                const active = isActive(link.href);
                return (
                  <Link
                    key={link.href}
                    href={link.href}
                    onClick={() => setMobileMenuOpen(false)}
                    className={`block rounded-xl px-3.5 py-2.5 text-sm font-semibold ${
                      active ? "bg-blue-600 text-white" : "text-slate-700 hover:bg-slate-100"
                    }`}
                  >
                    {link.label}
                  </Link>
                );
              })}

              <div className="pt-3 mt-3 border-t border-slate-100 space-y-1.5">
                <p className="px-3 text-[11px] font-bold text-slate-400 uppercase">Tài khoản</p>
                {currentUser ? (
                  <div className="rounded-xl bg-slate-50 border border-slate-200 p-3 space-y-2">
                    <p className="text-xs font-bold text-slate-900">{currentUser.fullName}</p>
                    <p className="text-[11px] text-slate-500 truncate">{currentUser.email}</p>
                    <button
                      type="button"
                      onClick={() => {
                        signOutDemoCustomer();
                        setMobileMenuOpen(false);
                      }}
                      className="w-full rounded-lg border border-slate-200 bg-white py-1.5 text-xs font-semibold text-slate-700"
                    >
                      Đăng xuất (Demo)
                    </button>
                  </div>
                ) : (
                  <div className="grid grid-cols-2 gap-2 px-1">
                    <Link
                      href="/auth/login"
                      onClick={() => setMobileMenuOpen(false)}
                      className="text-center rounded-xl border border-slate-200 py-2 text-xs font-semibold text-slate-700"
                    >
                      Đăng nhập
                    </Link>
                    <Link
                      href="/auth/register"
                      onClick={() => setMobileMenuOpen(false)}
                      className="text-center rounded-xl bg-blue-600 py-2 text-xs font-bold text-white"
                    >
                      Đăng ký
                    </Link>
                  </div>
                )}
                {!currentUser ? (
                  <button
                    type="button"
                    onClick={() => {
                      signInDemoCustomer();
                      setMobileMenuOpen(false);
                    }}
                    className="w-full rounded-xl bg-blue-50 text-blue-700 py-2 text-xs font-semibold"
                  >
                    Đăng nhập nhanh Khách mẫu
                  </button>
                ) : null}
              </div>
            </nav>
            <div className="p-3 border-t border-slate-200 bg-slate-50 text-xs text-slate-500">
              Hotline hỗ trợ 24/7: <strong className="text-slate-800">1900 6868</strong>
            </div>
          </div>
        </div>
      ) : null}

      {/* Page Body */}
      <main className="flex-1 w-full">{children}</main>

      {/* Footer */}
      <footer className="mt-12 border-t border-slate-200 bg-white">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 py-10 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-8">
          <div className="space-y-2.5">
            <div className="flex items-center gap-2">
              <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-blue-600 text-white font-bold text-xs">
                DPV
              </div>
              <span className="text-base font-bold text-blue-700">DPV TourDuLich</span>
            </div>
            <p className="text-xs text-slate-500 leading-relaxed">
              Nền tảng tìm kiếm và đặt Tour du lịch trực tuyến DPV. Giai đoạn UI Template sử dụng dữ liệu mô phỏng,
              chưa phát sinh giao dịch tài chính thật.
            </p>
          </div>

          <div className="space-y-2 text-xs">
            <p className="font-bold text-slate-900 uppercase">Khám phá</p>
            <ul className="space-y-1.5 text-slate-600">
              <li>
                <Link href="/customer/home" className="hover:text-blue-700">
                  Trang chủ
                </Link>
              </li>
              <li>
                <Link href="/customer/tours" className="hover:text-blue-700">
                  Danh sách Tour mở bán
                </Link>
              </li>
              <li>
                <Link href="/customer/my-bookings" className="hover:text-blue-700">
                  Đơn đặt của tôi
                </Link>
              </li>
            </ul>
          </div>

          <div className="space-y-2 text-xs">
            <p className="font-bold text-slate-900 uppercase">Tài khoản &amp; Xác thực</p>
            <ul className="space-y-1.5 text-slate-600">
              <li>
                <Link href="/auth/login" className="hover:text-blue-700">
                  Đăng nhập
                </Link>
              </li>
              <li>
                <Link href="/auth/register" className="hover:text-blue-700">
                  Đăng ký thành viên (OTP)
                </Link>
              </li>
              <li>
                <Link href="/auth/forgot-password" className="hover:text-blue-700">
                  Quên mật khẩu
                </Link>
              </li>
            </ul>
          </div>

          <div className="space-y-2 text-xs">
            <p className="font-bold text-slate-900 uppercase">Liên hệ &amp; Hỗ trợ</p>
            <p className="text-slate-600">Tổng đài 24/7: <strong className="text-slate-900">1900 6868</strong></p>
            <p className="text-slate-600">Email: hotro@dpvtourdulich.vn</p>
            <p className="text-slate-500">Kênh thanh toán mô phỏng: VNPAY • MoMo • ZaloPay • Chuyển khoản</p>
          </div>
        </div>
        <div className="border-t border-slate-100 py-4 px-4 text-center text-xs text-slate-400">
          © 2026 DPV TourDuLich. Frontend UI Template cho vai trò KHACH_HANG.
        </div>
      </footer>

      {/* Toast Stack */}
      {toasts.length > 0 ? (
        <div className="fixed bottom-4 right-4 z-50 flex flex-col gap-2 w-80 max-w-[92vw]">
          {toasts.map((toast) => (
            <div
              key={toast.id}
              role="status"
              className="rounded-xl border border-slate-700 bg-slate-900 text-white p-3.5 shadow-xl flex items-start justify-between gap-3"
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
