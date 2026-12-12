import type { Metadata } from "next";
import { GuideAssignedToursScreen } from "@/features/guide/components/GuideAssignedToursScreen";

export const metadata: Metadata = {
  title: "Tour được phân công (DPVWEBGuideTourDuocPhanCong) — DPV Tour",
};

export default function GuideAssignedToursPage() {
  return <GuideAssignedToursScreen />;
}
