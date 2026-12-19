import type { Metadata } from "next";
import { PublicHomeView } from "@/features/auth/components/PublicHomeView";

export const metadata: Metadata = {
  title: "DPV TourDuLich — Khám phá & Đặt tour du lịch",
  description: "Hệ thống đặt tour du lịch và điều hành hành trình DPV TourDuLich.",
};

export default function HomePage() {
  return <PublicHomeView />;
}
