import type { Metadata } from "next";
import { Suspense } from "react";
import { LoginScreen } from "@/features/auth/components/LoginScreen";

export const metadata: Metadata = {
  title: "Đăng nhập (DPVWEBAuthDangNhap) — DPV TourDuLich",
};

export default function AuthLoginPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-md mx-auto rounded-3xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
          Đang tải giao diện đăng nhập...
        </div>
      }
    >
      <LoginScreen />
    </Suspense>
  );
}
