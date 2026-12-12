import type { Metadata } from "next";
import { ForgotPasswordScreen } from "@/features/auth/components/ForgotPasswordScreen";

export const metadata: Metadata = {
  title: "Quên mật khẩu (DPVWEBAUTHQuenMatKhau) — DPV TourDuLich",
};

export default function ForgotPasswordPage() {
  return <ForgotPasswordScreen />;
}
