import { Suspense, type ReactNode } from "react";
import { CustomerPortalShell } from "@/features/customer/components/CustomerPortalShell";

export default function KhachHangRoleLayout({ children }: { children: ReactNode }) {
  return (
    <Suspense
      fallback={
        <div className="min-h-screen flex items-center justify-center bg-slate-50 text-slate-600">
          Đang tải không gian Khách hàng...
        </div>
      }
    >
      <CustomerPortalShell>{children}</CustomerPortalShell>
    </Suspense>
  );
}
