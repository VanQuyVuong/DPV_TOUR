import type { Metadata } from "next";
import { TruongBanOverviewView } from "@/features/department-head/components/TruongBanOverviewView";

export const metadata: Metadata = {
  title: "Tổng quan ban (TRUONG_BAN) — DPV TOUR",
};

export default function TruongBanHomePage() {
  return <TruongBanOverviewView />;
}
