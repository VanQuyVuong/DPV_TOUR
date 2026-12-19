import type { Metadata } from "next";
import { Suspense, type ReactNode } from "react";
import { ManagerShell } from "@/features/manager/components/ManagerShell";

// Client-side sessionStorage auth guard intentionally gates {children} until verified.
// Opt out of Next.js 16 instant static-shell validation on this layout boundary.
export const instant = false;

export const metadata: Metadata = {
  title: "QUAN_LY_TONG — DPV TOUR",
  description: "Khu vực Quản lý tổng: phòng ban (MGR-01), sản phẩm tour (MGR-02) và đợt khởi hành (MGR-03).",
};

export default function ManagerRoleLayout({ children }: { children: ReactNode }) {
  return (
    <Suspense
      fallback={
        <main className="min-h-screen bg-slate-50 flex items-center justify-center p-6 text-sm text-slate-600">
          Đang tải không gian Quản lý tổng...
        </main>
      }
    >
      <ManagerShell>{children}</ManagerShell>
    </Suspense>
  );
}
