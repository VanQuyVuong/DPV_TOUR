import type { Metadata } from "next";
import { GuideDashboardScreen } from "@/features/guide/components/GuideDashboardScreen";

export const metadata: Metadata = {
  title: "Tổng quan HDV (DPVWEBGuideTongQuan) — DPV Tour",
};

export default function GuideDashboardPage() {
  return <GuideDashboardScreen />;
}
