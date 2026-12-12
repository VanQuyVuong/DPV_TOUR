import type { Metadata } from "next";
import { Suspense } from "react";
import { GuideProgressScreen } from "@/features/guide/components/GuideProgressScreen";

export const metadata: Metadata = {
  title: "Cập nhật tiến độ (DPVWEBGuideCapNhatTienDo) — DPV Tour",
};

export default function GuideProgressPage() {
  return (
    <Suspense
      fallback={
        <div className="rounded-2xl border border-slate-200 bg-white p-6 text-sm text-slate-500">
          Đang tải tiến độ hành trình...
        </div>
      }
    >
      <GuideProgressScreen />
    </Suspense>
  );
}
