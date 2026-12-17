import type { Metadata } from "next";
import { TruongBanDeparturesView } from "@/features/department-head/components/TruongBanDeparturesView";

export const metadata: Metadata = {
  title: "Đợt khởi hành (TRUONG_BAN) — DPV TOUR",
};

export default function TruongBanDeparturesPage() {
  return <TruongBanDeparturesView />;
}
