import type { Metadata } from "next";
import type { ReactNode } from "react";
import { AuthShell } from "@/features/auth/components/AuthShell";

export const metadata: Metadata = {
  title: "Đăng nhập & Tài khoản — DPV TourDuLich",
  description:
    "Cổng đăng nhập và đăng ký tài khoản hệ thống DPV TourDuLich.",
};

export default function AuthLayout({ children }: { children: ReactNode }) {
  return <AuthShell>{children}</AuthShell>;
}
