import type { Metadata } from "next";
import type { ReactNode } from "react";
import { AuthShell } from "@/features/auth/components/AuthShell";

export const metadata: Metadata = {
  title: "Xác thực tài khoản — DPV TourDuLich",
  description: "Đăng nhập, đăng ký và khôi phục mật khẩu với xác thực Email OTP mô phỏng cho khách hàng DPV Tour.",
};

export default function AuthLayout({ children }: { children: ReactNode }) {
  return <AuthShell>{children}</AuthShell>;
}
