import type { Metadata } from "next";
import { Suspense } from "react";
import { CustomerBookingDetailScreen } from "@/features/customer/components/CustomerBookingDetailScreen";
import { INITIAL_CUSTOMER_BOOKINGS } from "@/features/customer/services/customer.mock";

export const metadata: Metadata = {
  title: "Chi tiết đơn đặt (DPVWEBUserChiTietDonDat) — DPV TourDuLich",
};

export function generateStaticParams() {
  return INITIAL_CUSTOMER_BOOKINGS.map((b) => ({ id: b.bookingCode }));
}

async function BookingDetailContent({ params }: { params: Promise<{ id: string }> }) {
  const { id } = await params;
  return <CustomerBookingDetailScreen bookingCode={id} />;
}

export default function CustomerBookingDetailPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  return (
    <Suspense
      fallback={
        <div className="max-w-7xl mx-auto px-4 py-10 text-sm text-slate-500">
          Đang tải thông tin chi tiết đơn đặt...
        </div>
      }
    >
      <BookingDetailContent params={params} />
    </Suspense>
  );
}
