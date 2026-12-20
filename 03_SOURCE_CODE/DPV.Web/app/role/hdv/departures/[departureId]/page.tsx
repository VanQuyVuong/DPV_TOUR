import type { Metadata } from "next";
import { Suspense } from "react";
import { GuideDepartureDetailView } from "@/features/guide/components/GuideDepartureDetailView";

export const metadata: Metadata = {
  title: "HDV-02/03: Chi tiết đợt khởi hành & Hành khách — DPV TOUR",
};

async function GuideDepartureDetailContent({
  params,
}: {
  params: Promise<{ departureId: string }>;
}) {
  const { departureId } = await params;
  return <GuideDepartureDetailView departureId={departureId} />;
}

export default function GuideDepartureDetailPage({
  params,
}: {
  params: Promise<{ departureId: string }>;
}) {
  return (
    <Suspense
      fallback={
        <div className="rounded-2xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
          Đang tải chi tiết đợt khởi hành...
        </div>
      }
    >
      <GuideDepartureDetailContent params={params} />
    </Suspense>
  );
}
