import type { Metadata } from "next";
import { TruongBanToursView } from "@/features/department-head/components/TruongBanToursView";

export const metadata: Metadata = {
  title: "Tour của ban (TRUONG_BAN) — DPV TOUR",
};

export default function TruongBanToursPage() {
  return <TruongBanToursView />;
}
