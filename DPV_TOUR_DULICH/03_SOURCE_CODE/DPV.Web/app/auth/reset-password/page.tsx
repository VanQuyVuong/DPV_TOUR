import type { Metadata } from "next";
import { Suspense } from "react";
import { ResetPasswordScreen } from "@/features/auth/components/ResetPasswordScreen";

export const metadata: Metadata = {
  title: "Đặt lại mật khẩu (DPVWEBAuthDatLaiMatKhau) — DPV TourDuLich",
};

export default function AuthResetPasswordPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-md mx-auto rounded-3xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
          Đang tải giao diện đặt lại mật khẩu...
        </div>
      }
    >
      <ResetPasswordScreen />
    </Suspense>
  );
}
