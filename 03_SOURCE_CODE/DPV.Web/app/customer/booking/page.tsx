import type { Metadata } from "next";
import { Suspense } from "react";
import { CustomerBookingScreen } from "@/features/customer/components/CustomerBookingScreen";

export const metadata: Metadata = {
  title: "Đặt Tour (DPVWEBUserDatTour) — DPV TourDuLich",
};

export default function CustomerBookingPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-7xl mx-auto px-4 py-10 text-sm text-slate-500">
          Đang tải biểu mẫu đặt Tour...
        </div>
      }
    >
      <CustomerBookingScreen />
    </Suspense>
  );
}
