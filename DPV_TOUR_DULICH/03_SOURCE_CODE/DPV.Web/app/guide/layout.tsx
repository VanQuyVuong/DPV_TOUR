import type { Metadata } from "next";
import { Suspense, type ReactNode } from "react";
import { GuideProvider } from "@/features/guide/components/GuideContext";
import { GuideShell } from "@/features/guide/components/GuideShell";

export const metadata: Metadata = {
  title: "DPV Tour — Cổng Hướng Dẫn Viên (HDV)",
  description:
    "Giao diện Web responsive dành cho Hướng dẫn viên (HDV) theo dõi tour được phân công, cập nhật tiến độ và báo cáo sự cố hiện trường.",
};

export default function GuideLayout({ children }: { children: ReactNode }) {
  return (
    <GuideProvider>
      <Suspense
        fallback={
          <div className="min-h-screen bg-slate-50 flex items-center justify-center p-6 text-sm text-slate-500">
            Đang tải không gian tác nghiệp HDV...
          </div>
        }
      >
        <GuideShell>{children}</GuideShell>
      </Suspense>
    </GuideProvider>
  );
}
