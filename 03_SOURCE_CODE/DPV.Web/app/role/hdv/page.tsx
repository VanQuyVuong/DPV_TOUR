import type { Metadata } from "next";
import { GuideScheduleView } from "@/features/guide/components/GuideScheduleView";

export const metadata: Metadata = {
  title: "HDV-01: Lịch phân công của tôi — DPV TOUR",
};

export default function GuideRolePage() {
  return <GuideScheduleView />;
}
