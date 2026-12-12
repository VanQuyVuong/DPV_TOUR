import type { Metadata } from "next";
import { ForgotPasswordScreen } from "@/features/auth/components/ForgotPasswordScreen";

export const metadata: Metadata = {
  title: "Quên mật khẩu (DPVWEBAuthQuenMatKhau) — DPV TourDuLich",
};

export default function AuthForgotPasswordPage() {
  return <ForgotPasswordScreen />;
}
