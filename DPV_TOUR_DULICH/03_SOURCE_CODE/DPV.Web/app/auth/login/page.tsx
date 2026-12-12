import type { Metadata } from "next";
import { Suspense } from "react";
import { LoginScreen } from "@/features/auth/components/LoginScreen";

export const metadata: Metadata = {
  title: "Đăng nhập (DPVWEBAUTHDangNhap) — DPV TourDuLich",
};

export default function LoginPage() {
  return (
    <Suspense
      fallback={
        <div className="rounded-3xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
          Đang tải trang đăng nhập...
        </div>
      }
    >
      <LoginScreen />
    </Suspense>
  );
}
