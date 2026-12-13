import type { Metadata } from "next";
import { Suspense } from "react";
import { GuideTourDetailScreen } from "@/features/guide/components/GuideTourDetailScreen";
import { INITIAL_ASSIGNED_DEPARTURES } from "@/features/guide/services/guide.mock";

export const metadata: Metadata = {
  title: "Chi tiết Tour được phân công (DPVWEBGuideChiTietTourDuocPhanCong) — DPV Tour",
};

export function generateStaticParams() {
  return INITIAL_ASSIGNED_DEPARTURES.map((dep) => ({ id: dep.id }));
}

async function GuideTourDetailContent({ params }: { params: Promise<{ id: string }> }) {
  const { id } = await params;
  return <GuideTourDetailScreen departureId={id} />;
}

export default function GuideAssignedTourDetailPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  return (
    <Suspense
      fallback={
        <div className="rounded-2xl border border-slate-200 bg-white p-6 text-sm text-slate-500">
          Đang tải thông tin đợt khởi hành...
        </div>
      }
    >
      <GuideTourDetailContent params={params} />
    </Suspense>
  );
}
