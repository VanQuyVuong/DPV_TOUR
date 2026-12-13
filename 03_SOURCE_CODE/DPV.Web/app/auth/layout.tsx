import type { Metadata } from "next";
import type { ReactNode } from "react";
import { AuthShell } from "@/features/auth/components/AuthShell";

export const metadata: Metadata = {
  title: "Xác thực tài khoản dùng chung — DPV TourDuLich",
  description:
    "Hệ thống giao diện xác thực dùng chung trên Web cho Khách hàng, Hướng dẫn viên và Trưởng ban (UI Template mô phỏng).",
};

export default function AuthLayout({ children }: { children: ReactNode }) {
  return <AuthShell>{children}</AuthShell>;
}
