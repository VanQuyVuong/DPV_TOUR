import type { Metadata } from "next";
import { Suspense } from "react";
import { CustomerToursScreen } from "@/features/customer/components/CustomerToursScreen";

export const metadata: Metadata = {
  title: "Danh sách Tour (DPVWEBUserDanhSachTour) — DPV TourDuLich",
};

export default function CustomerToursPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-7xl mx-auto px-4 py-10 text-sm text-slate-500">
          Đang tải danh sách Tour mở bán...
        </div>
      }
    >
      <CustomerToursScreen />
    </Suspense>
  );
}
