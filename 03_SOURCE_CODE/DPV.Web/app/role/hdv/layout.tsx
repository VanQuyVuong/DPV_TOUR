import type { Metadata } from "next";
import { Suspense, type ReactNode } from "react";
import { GuidePortalShell } from "@/features/guide/components/GuidePortalShell";

export const metadata: Metadata = {
  title: "HDV — DPV TOUR",
  description: "Khu vực làm việc của Hướng dẫn viên (HDV) trên hệ thống DPV TOUR.",
};

export default function GuideRoleLayout({ children }: { children: ReactNode }) {
  return (
    <Suspense
      fallback={
        <main className="min-h-screen bg-slate-50 text-slate-900 flex items-center justify-center p-6">
          <div className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-8 text-center shadow-xs space-y-3">
            <div className="mx-auto h-8 w-8 animate-spin rounded-full border-2 border-slate-200 border-t-blue-600" />
            <p className="text-sm font-medium text-slate-600">
              Đang tải cổng Hướng dẫn viên (HDV)...
            </p>
          </div>
        </main>
      }
    >
      <GuidePortalShell>{children}</GuidePortalShell>
    </Suspense>
  );
}
