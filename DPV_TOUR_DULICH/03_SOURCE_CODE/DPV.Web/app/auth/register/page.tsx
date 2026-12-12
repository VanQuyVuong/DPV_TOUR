import type { Metadata } from "next";
import { RegisterScreen } from "@/features/auth/components/RegisterScreen";

export const metadata: Metadata = {
  title: "Đăng ký tài khoản (DPVWEBAuthDangKy) — DPV TourDuLich",
};

export default function AuthRegisterPage() {
  return <RegisterScreen />;
}
