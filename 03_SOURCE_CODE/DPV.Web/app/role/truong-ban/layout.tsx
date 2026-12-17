import type { Metadata } from "next";
import { Suspense, type ReactNode } from "react";
import { TruongBanShell } from "@/features/department-head/components/TruongBanShell";

export const metadata: Metadata = {
  title: "TRUONG_BAN — DPV TOUR",
  description: "Khu vực Trưởng ban phụ trách duyệt tour và theo dõi đợt khởi hành (DPV TOUR).",
};

export default function TruongBanRoleLayout({ children }: { children: ReactNode }) {
  return (
    <Suspense
      fallback={
        <main className="min-h-screen bg-slate-50 flex items-center justify-center p-6 text-sm text-slate-600">
          Đang tải không gian Trưởng ban...
        </main>
      }
    >
      <TruongBanShell>{children}</TruongBanShell>
    </Suspense>
  );
}
