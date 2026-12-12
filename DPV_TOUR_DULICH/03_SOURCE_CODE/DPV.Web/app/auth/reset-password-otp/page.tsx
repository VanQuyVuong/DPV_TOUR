import type { Metadata } from "next";
import { Suspense } from "react";
import { ResetPasswordOtpScreen } from "@/features/auth/components/ResetPasswordOtpScreen";

export const metadata: Metadata = {
  title: "Xác thực OTP đặt lại mật khẩu (DPVWEBAuthXacThucOTPDatLaiMatKhau) — DPV TourDuLich",
};

export default function AuthResetPasswordOtpPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-md mx-auto rounded-3xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
          Đang tải màn hình xác thực OTP đặt lại mật khẩu...
        </div>
      }
    >
      <ResetPasswordOtpScreen />
    </Suspense>
  );
}
