import type { Metadata } from "next";
import { Suspense, type ReactNode } from "react";
import { CustomerProvider } from "@/features/customer/components/CustomerContext";
import { CustomerShell } from "@/features/customer/components/CustomerShell";

export const metadata: Metadata = {
  title: "DPV TourDuLich — Khám phá & Đặt Tour Trực Tuyến",
  description:
    "Cổng giao diện Web responsive dành cho Khách hàng (KHACH_HANG) tìm kiếm Tour, đặt chỗ, thanh toán mô phỏng và theo dõi đơn đặt.",
};

export default function CustomerLayout({ children }: { children: ReactNode }) {
  return (
    <CustomerProvider>
      <Suspense
        fallback={
          <div className="min-h-screen bg-slate-50 flex items-center justify-center p-6 text-sm text-slate-500">
            Đang tải cổng khách hàng DPV TourDuLich...
          </div>
        }
      >
        <CustomerShell>{children}</CustomerShell>
      </Suspense>
    </CustomerProvider>
  );
}
