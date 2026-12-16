import type { Metadata } from "next";
import { RolePlaceholderView } from "@/features/auth/components/RolePlaceholderView";

export const metadata: Metadata = {
  title: "HDV — DPV TOUR",
};

export default function GuideRolePage() {
  return <RolePlaceholderView expectedRole="HDV" />;
}
