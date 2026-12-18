"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useEffect, useState, type ReactNode } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { clearAuthSession } from "@/lib/api/auth-client";
import { useCustomerGuard } from "../hooks/useCustomerGuard";
import { readCustomerCart } from "../services/customer-cart.storage";

const NAV_ITEMS = [
  { href: "/role/khach-hang", label: "Khám phá Chuyến đi" },
  { href: "/role/khach-hang/wishlist", label: "Yêu thích" },
  { href: "/role/khach-hang/cart", label: "Giỏ hàng" },
  { href: "/role/khach-hang/bookings", label: "Booking của tôi" },
  { href: "/role/khach-hang/profile", label: "Hồ sơ cá nhân" },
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
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="sticky top-0 z-30 border-b border-slate-200/80 bg-white/90 backdrop-blur-md shadow-2xs print:hidden">
        <div className="max-w-6xl mx-auto px-4 h-16 flex items-center justify-between gap-4">
          <Link href="/role/khach-hang" className="group flex items-center gap-2 shrink-0">
            <span className="flex h-8 w-8 items-center justify-center rounded-xl bg-gradient-to-br from-emerald-600 to-teal-600 text-xs font-extrabold text-white transition-transform duration-200 group-hover:scale-105">
              DPV
            </span>
            <span className="font-bold text-emerald-700 tracking-tight group-hover:text-emerald-800 transition-colors">
              DPV TOUR
            </span>
          </Link>

          <nav className="flex items-center gap-1 overflow-x-auto">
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
                  className={`dpv-nav-item px-3 py-1.5 rounded-xl text-sm font-medium whitespace-nowrap ${
                    active
                      ? "bg-emerald-50 text-emerald-700 font-semibold shadow-2xs border border-emerald-200/70"
                      : "text-slate-600 hover:bg-slate-100 hover:text-slate-900"
                  }`}
                >
                  {item.label}
                  {item.href === "/role/khach-hang/cart" && cartCount > 0 ? (
                    <span className="dpv-scale-in ml-1.5 inline-flex items-center justify-center rounded-full bg-emerald-600 text-white text-xs font-bold px-1.5 py-0.5">
                      {cartCount}
                    </span>
                  ) : null}
                </Link>
              );
            })}
          </nav>

          <div className="flex items-center gap-2 text-sm shrink-0">
            <span className="hidden sm:inline rounded-full bg-slate-100 px-3 py-1 text-xs font-semibold text-slate-700">
              {workspace.username}
            </span>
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
