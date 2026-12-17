"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useEffect, useState, type ReactNode } from "react";
import { clearAuthSession } from "@/lib/api/auth-client";
import { useCustomerGuard } from "../hooks/useCustomerGuard";
import { readCustomerCart } from "../services/customer-cart.storage";

const NAV_ITEMS = [
  { href: "/role/khach-hang", label: "Khám phá Tour" },
  { href: "/role/khach-hang/wishlist", label: "Yêu thích" },
  { href: "/role/khach-hang/cart", label: "Giỏ hàng" },
  { href: "/role/khach-hang/bookings", label: "Booking của tôi" },
  { href: "/role/khach-hang/profile", label: "Hồ sơ cá nhân" },
];

export function CustomerPortalShell({ children }: { children: ReactNode }) {
  const pathname = usePathname();
  const router = useRouter();
  const { loading, error, workspace } = useCustomerGuard();
  const [cartCount, setCartCount] = useState(0);

  useEffect(() => {
    const sync = () => setCartCount(readCustomerCart().length);
    sync();
    window.addEventListener("dpv-cart-updated", sync);
    return () => window.removeEventListener("dpv-cart-updated", sync);
  }, []);

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-slate-50 text-slate-600">
        Đang xác thực phiên Khách hàng...
      </div>
    );
  }

  if (error || !workspace) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-slate-50 p-6">
        <div className="max-w-md w-full rounded-xl border border-red-200 bg-white p-6 shadow-sm space-y-4">
          <h1 className="text-lg font-semibold text-red-700">Không thể truy cập phân hệ Khách hàng</h1>
          <p className="text-sm text-slate-600">{error ?? "Vui lòng đăng nhập lại."}</p>
          <div className="flex gap-3">
            <Link href="/auth/login" className="px-4 py-2 rounded-lg bg-emerald-600 text-white text-sm font-medium">
              Đăng nhập
            </Link>
            <Link href="/role/select" className="px-4 py-2 rounded-lg border border-slate-300 text-sm font-medium">
              Chọn vai trò
            </Link>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="sticky top-0 z-20 border-b border-slate-200 bg-white/95 backdrop-blur print:hidden">
        <div className="max-w-6xl mx-auto px-4 h-16 flex items-center justify-between gap-4">
          <Link href="/role/khach-hang" className="font-bold text-emerald-700 tracking-tight">
            DPV TOUR • Khách hàng
          </Link>
          <nav className="flex items-center gap-1 overflow-x-auto">
            {NAV_ITEMS.map((item) => {
              const active =
                item.href === "/role/khach-hang"
                  ? pathname === item.href
                  : pathname.startsWith(item.href);
              return (
                <Link
                  key={item.href}
                  href={item.href}
                  className={`px-3 py-1.5 rounded-lg text-sm font-medium whitespace-nowrap transition ${
                    active
                      ? "bg-emerald-50 text-emerald-700"
                      : "text-slate-600 hover:bg-slate-100"
                  }`}
                >
                  {item.label}
                  {item.href === "/role/khach-hang/cart" && cartCount > 0 ? (
                    <span className="ml-1.5 inline-flex items-center justify-center rounded-full bg-emerald-600 text-white text-xs px-1.5 py-0.5">
                      {cartCount}
                    </span>
                  ) : null}
                </Link>
              );
            })}
          </nav>
          <div className="flex items-center gap-2 text-sm">
            <span className="hidden sm:inline text-slate-600">{workspace.username}</span>
            <Link
              href="/role/select"
              className="px-2.5 py-1.5 rounded-lg border border-slate-300 text-slate-700 hover:bg-slate-100"
            >
              Đổi vai trò
            </Link>
            <button
              type="button"
              onClick={() => {
                clearAuthSession();
                router.replace("/auth/login");
              }}
              className="px-2.5 py-1.5 rounded-lg bg-slate-900 text-white hover:bg-slate-800"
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
