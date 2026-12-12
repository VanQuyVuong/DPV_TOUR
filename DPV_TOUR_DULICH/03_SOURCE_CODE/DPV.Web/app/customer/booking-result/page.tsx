import type { Metadata } from "next";
import { Suspense } from "react";
import { CustomerBookingResultScreen } from "@/features/customer/components/CustomerBookingResultScreen";

export const metadata: Metadata = {
  title: "Kết quả đặt Tour (DPVWEBUserKetQuaDatTour) — DPV TourDuLich",
};

export default function CustomerBookingResultPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-5xl mx-auto px-4 py-10 text-sm text-slate-500">
          Đang tải kết quả đơn đặt Tour...
        </div>
      }
    >
      <CustomerBookingResultScreen />
    </Suspense>
  );
}
