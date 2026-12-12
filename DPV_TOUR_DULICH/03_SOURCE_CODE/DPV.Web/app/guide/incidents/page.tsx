import type { Metadata } from "next";
import { Suspense } from "react";
import { GuideIncidentsScreen } from "@/features/guide/components/GuideIncidentsScreen";

export const metadata: Metadata = {
  title: "Báo cáo sự cố (DPVWEBGuideBaoCaoSuCo) — DPV Tour",
};

export default function GuideIncidentsPage() {
  return (
    <Suspense
      fallback={
        <div className="rounded-2xl border border-slate-200 bg-white p-6 text-sm text-slate-500">
          Đang tải trang báo cáo sự cố...
        </div>
      }
    >
      <GuideIncidentsScreen />
    </Suspense>
  );
}
