"use client";

import Link from "next/link";
import type { ReactNode } from "react";

export function AuthShell({ children }: { children: ReactNode }) {
  return (
    <div className="dpv-sky-animated min-h-screen lg:h-dvh lg:overflow-hidden flex flex-col bg-gradient-to-br from-sky-100 via-indigo-50 to-amber-50 text-slate-900">
      {/* Shared Web Auth Header */}
      <header className="sticky top-0 z-20 shrink-0 bg-white/95 backdrop-blur border-b border-slate-200">
        <div className="max-w-6xl mx-auto px-4 sm:px-6 h-13 flex items-center justify-between gap-3">
          <Link href="/" className="group flex items-center gap-2.5 min-w-0">
            <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-gradient-to-br from-blue-600 to-cyan-600 text-white font-bold text-sm shadow-xs transition-transform duration-200 group-hover:scale-105">
              DPV
            </div>
            <div className="min-w-0">
              <p className="text-sm sm:text-base font-bold text-blue-700 leading-tight truncate group-hover:text-blue-800 transition-colors">
                DPV TourDuLich
              </p>
              <p className="text-[11px] text-slate-500 hidden sm:block truncate">
                Nền tảng đặt tour &amp; điều hành hành trình
              </p>
            </div>
          </Link>

          <div className="flex items-center gap-2 sm:gap-3">
            <span className="hidden md:inline-flex items-center gap-1.5 rounded-full border border-blue-100 bg-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-800">
              Hotline 24/7: 1900 6868
            </span>
            <Link
              href="/"
              className="dpv-btn rounded-xl border border-slate-200 bg-white px-3 py-1.5 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50 whitespace-nowrap"
            >
              Trang chủ
            </Link>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="flex-1 min-h-0 flex items-center justify-center px-4 py-2 overflow-hidden">
        <div className="w-full max-w-5xl lg:scale-[0.88] origin-center">{children}</div>
      </main>

      {/* Footer */}
      <footer className="shrink-0 border-t border-slate-200 bg-white/90 py-2.5 px-4">
        <div className="max-w-6xl mx-auto flex flex-col sm:flex-row items-center justify-between gap-2 text-xs text-slate-500">
          <p>© 2026 DPV TourDuLich. Bảo lưu mọi quyền.</p>
          <div className="flex flex-wrap items-center justify-center gap-4">
            <Link href="/" className="hover:text-blue-700">
              Trang chủ
            </Link>
            <Link href="/auth/login" className="hover:text-blue-700">
              Đăng nhập
            </Link>
            <Link href="/auth/register" className="hover:text-blue-700">
              Đăng ký
            </Link>
          </div>
        </div>
      </footer>
    </div>
  );
}
