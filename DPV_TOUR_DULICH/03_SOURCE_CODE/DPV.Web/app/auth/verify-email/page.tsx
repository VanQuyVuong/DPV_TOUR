import type { Metadata } from "next";
import { Suspense } from "react";
import { VerifyEmailOtpScreen } from "@/features/auth/components/VerifyEmailOtpScreen";

export const metadata: Metadata = {
  title: "Xác thực Email OTP (DPVWEBAuthXacThucOTP) — DPV TourDuLich",
};

export default function AuthVerifyEmailPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-md mx-auto rounded-3xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
          Đang tải màn hình xác thực Email OTP...
        </div>
      }
    >
      <VerifyEmailOtpScreen />
    </Suspense>
  );
}
