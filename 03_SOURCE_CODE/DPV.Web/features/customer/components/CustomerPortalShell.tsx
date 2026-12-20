"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useEffect, useState, type ReactNode } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { clearAuthSession } from "@/lib/api/auth-client";
import { useCustomerGuard } from "../hooks/useCustomerGuard";
import { readCustomerCart } from "../services/customer-cart.storage";

const NAV_ITEMS = [
  { href: "/role/khach-hang", label: "Khám phá", icon: "🧭" },
  { href: "/role/khach-hang/wishlist", label: "Yêu thích", icon: "💖" },
  { href: "/role/khach-hang/cart", label: "Giỏ hàng", icon: "🛒" },
  { href: "/role/khach-hang/bookings", label: "Booking của tôi", icon: "🎫" },
  { href: "/role/khach-hang/profile", label: "Hồ sơ", icon: "👤" },
];

export function CustomerPortalShell({ children }: { children: ReactNode }) {
  const pathname = usePathname();
  const router = useRouter();
  const { showToast } = useToast();
  const { loading, error, workspace } = useCustomerGuard();
  const [cartCount, setCartCount] = useState(0);

  useEffect(() => {
    const sync = () => setCartCount(readCustomerCart().length);
    const id = window.setTimeout(sync, 0);
    window.addEventListener("dpv-cart-updated", sync);
    return () => {
      window.clearTimeout(id);
      window.removeEventListener("dpv-cart-updated", sync);
    };
  }, []);

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-slate-50 text-slate-600 p-6">
        <div className="dpv-fade-up w-full max-w-sm rounded-2xl border border-slate-200 bg-white p-7 text-center shadow-xs space-y-3">
          <div className="mx-auto h-8 w-8 animate-spin rounded-full border-2 border-emerald-100 border-t-emerald-600" />
          <p className="text-sm font-medium text-slate-600">Đang xác thực phiên Khách hàng...</p>
        </div>
      </div>
    );
  }

  if (error || !workspace) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-slate-50 p-6">
        <div className="dpv-fade-up max-w-md w-full rounded-2xl border border-red-200 bg-white p-6 shadow-sm space-y-4">
          <h1 className="text-lg font-semibold text-red-700">Không thể truy cập phân hệ Khách hàng</h1>
          <p className="text-sm text-slate-600">{error ?? "Vui lòng đăng nhập lại."}</p>
          <div className="flex gap-3">
            <Link
              href="/auth/login"
              className="dpv-btn px-4 py-2 rounded-xl bg-emerald-600 text-white text-sm font-medium hover:bg-emerald-700"
            >
              Đăng nhập
            </Link>
            <Link
              href="/role/select"
              className="dpv-btn px-4 py-2 rounded-xl border border-slate-300 text-sm font-medium hover:bg-slate-50"
            >
              Chọn vai trò
            </Link>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gradient-to-br from-amber-50/45 via-sky-50/40 to-emerald-50/45 text-slate-900">
      <div className="h-1 w-full bg-gradient-to-r from-amber-400 via-rose-500 via-sky-500 to-emerald-500 print:hidden" />
      <header className="sticky top-0 z-30 border-b border-amber-100/80 bg-white/92 backdrop-blur-md shadow-xs print:hidden">
        <div className="max-w-7xl mx-auto px-4 h-16 flex items-center justify-between gap-4">
          <Link href="/role/khach-hang" className="group flex items-center gap-2.5 shrink-0">
            <span className="dpv-float-slow flex h-9 w-9 items-center justify-center rounded-xl bg-gradient-to-br from-amber-400 via-orange-500 to-rose-500 text-base text-white shadow-sm transition-transform duration-200 group-hover:scale-110 group-hover:rotate-6">
              ✈️
            </span>
            <div>
              <span className="block font-extrabold text-transparent bg-clip-text bg-gradient-to-r from-sky-700 via-blue-600 to-emerald-600 tracking-tight leading-none">
                DPV TOUR
              </span>
              <span className="text-[10px] font-semibold text-amber-600 tracking-wide">
                KHÁM PHÁ &amp; NGHỈ DƯỠNG
              </span>
            </div>
          </Link>

          <nav className="flex items-center gap-1.5 overflow-x-auto">
            {NAV_ITEMS.map((item) => {
              const active =
                item.href === "/role/khach-hang"
                  ? pathname === item.href ||
                    pathname.startsWith("/role/khach-hang/departures/") ||
                    pathname.startsWith("/role/khach-hang/tours/")
                  : pathname.startsWith(item.href);
              return (
                <Link
                  key={item.href}
                  href={item.href}
                  className={`dpv-nav-item flex items-center gap-1.5 px-3.5 py-2 rounded-xl text-xs sm:text-sm font-semibold whitespace-nowrap transition-all ${
                    active
                      ? "bg-gradient-to-r from-sky-600 to-blue-600 text-white shadow-sm shadow-sky-500/25"
                      : "text-slate-700 hover:bg-amber-50 hover:text-amber-800"
                  }`}
                >
                  <span>{item.icon}</span>
                  <span>{item.label}</span>
                  {item.href === "/role/khach-hang/cart" && cartCount > 0 ? (
                    <span className="dpv-scale-in ml-1 inline-flex items-center justify-center rounded-full bg-rose-500 text-white text-[11px] font-bold px-1.5 py-0.5">
                      {cartCount}
                    </span>
                  ) : null}
                </Link>
              );
            })}
          </nav>

          <div className="flex items-center gap-2 text-sm shrink-0">
            <div className="hidden sm:block rounded-xl bg-slate-50 border border-slate-200 px-2.5 py-1 text-right leading-tight">
              <p className="text-[9px] font-semibold uppercase tracking-wide text-slate-500">
                Đang đăng nhập
              </p>
              <p className="text-xs font-bold text-slate-900 truncate max-w-[130px]">
                {workspace.username}
              </p>
            </div>
            <Link
              href="/role/select"
              className="dpv-btn px-2.5 py-1.5 rounded-xl border border-slate-300 text-xs font-semibold text-slate-700 hover:bg-slate-100"
            >
              Đổi vai trò
            </Link>
            <button
              type="button"
              onClick={() => {
                clearAuthSession();
                showToast({ variant: "info", title: "Đã đăng xuất" });
                router.replace("/auth/login");
              }}
              className="dpv-btn px-3 py-1.5 rounded-xl bg-slate-900 text-xs font-semibold text-white hover:bg-slate-800"
            >
              Đăng xuất
            </button>
          </div>
        </div>
      </header>
      <main className="max-w-6xl mx-auto px-4 py-6">{children}</main>
    </div>
  );
}
