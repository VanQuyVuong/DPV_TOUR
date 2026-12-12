import type { Metadata } from "next";
import { Suspense } from "react";
import { CustomerTourDetailScreen } from "@/features/customer/components/CustomerTourDetailScreen";
import { MOCK_TOURS } from "@/features/customer/services/customer.mock";

export const metadata: Metadata = {
  title: "Chi tiết Tour (DPVWEBUserChiTietTour) — DPV TourDuLich",
};

export function generateStaticParams() {
  return MOCK_TOURS.map((tour) => ({ id: tour.id }));
}

async function TourDetailContent({ params }: { params: Promise<{ id: string }> }) {
  const { id } = await params;
  return <CustomerTourDetailScreen tourId={id} />;
}

export default function CustomerTourDetailPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  return (
    <Suspense
      fallback={
        <div className="max-w-7xl mx-auto px-4 py-10 text-sm text-slate-500">
          Đang tải chi tiết chương trình Tour...
        </div>
      }
    >
      <TourDetailContent params={params} />
    </Suspense>
  );
}
