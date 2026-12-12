import type { Metadata } from "next";
import { Suspense } from "react";
import { CustomerPaymentScreen } from "@/features/customer/components/CustomerPaymentScreen";

export const metadata: Metadata = {
  title: "Thanh toán (DPVWEBUserThanhToan) — DPV TourDuLich",
};

export default function CustomerPaymentPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-7xl mx-auto px-4 py-10 text-sm text-slate-500">
          Đang tải thông tin thanh toán đơn đặt...
        </div>
      }
    >
      <CustomerPaymentScreen />
    </Suspense>
  );
}
