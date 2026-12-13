"use client";

import Link from "next/link";
import type { ReactNode } from "react";

export function AuthShell({ children }: { children: ReactNode }) {
  return (
    <div className="min-h-screen flex flex-col bg-gradient-to-b from-slate-50 via-blue-50/35 to-slate-50 text-slate-900">
      {/* Shared Web Auth Header */}
      <header className="sticky top-0 z-20 bg-white/95 backdrop-blur border-b border-slate-200">
        <div className="max-w-6xl mx-auto px-4 sm:px-6 h-16 flex items-center justify-between gap-3">
          <Link href="/auth/login" className="flex items-center gap-2.5 min-w-0">
            <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-blue-600 text-white font-bold text-sm shadow-xs">
              DPV
            </div>
            <div className="min-w-0">
              <p className="text-sm sm:text-base font-bold text-blue-700 leading-tight truncate">
                DPV TourDuLich
              </p>
              <p className="text-[11px] text-slate-500 hidden sm:block truncate">
                Hệ thống xác thực dùng chung • Web (Khách hàng / HDV / Trưởng ban)
              </p>
            </div>
          </Link>

          <div className="flex items-center gap-2 sm:gap-3">
            <span className="hidden md:inline-flex items-center gap-1.5 rounded-full border border-blue-100 bg-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-800">
              Hotline 24/7: 1900 6868
            </span>
            <Link
              href="/customer/home"
              className="rounded-xl border border-slate-200 bg-white px-3 py-1.5 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50 transition-colors whitespace-nowrap"
            >
              Trang chủ Tour
            </Link>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="flex-1 flex items-center justify-center px-4 py-7 sm:py-11">
        <div className="w-full max-w-5xl">{children}</div>
      </main>

      {/* Footer */}
      <footer className="border-t border-slate-200 bg-white py-4 px-4">
        <div className="max-w-6xl mx-auto flex flex-col sm:flex-row items-center justify-between gap-2 text-xs text-slate-500">
          <p>
            © 2026 DPV TourDuLich. Shared Auth UI Template — Xác thực &amp; OTP chạy mô phỏng cục bộ (không kết nối Backend).
          </p>
          <div className="flex flex-wrap items-center justify-center gap-4">
            <Link href="/auth/login" className="hover:text-blue-700">
              Đăng nhập
            </Link>
            <Link href="/auth/register" className="hover:text-blue-700">
              Đăng ký
            </Link>
            <Link href="/auth/forgot-password" className="hover:text-blue-700">
              Quên mật khẩu
            </Link>
            <Link href="/customer/tours" className="hover:text-blue-700">
              Khám phá Tour
            </Link>
          </div>
        </div>
      </footer>
    </div>
  );
}
