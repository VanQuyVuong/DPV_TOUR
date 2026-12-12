import type { Metadata } from "next";
import { RegisterScreen } from "@/features/auth/components/RegisterScreen";

export const metadata: Metadata = {
  title: "Đăng ký tài khoản (DPVWEBAUTHDangKy) — DPV TourDuLich",
};

export default function RegisterPage() {
  return <RegisterScreen />;
}
