import type { Metadata } from "next";
import { RolePlaceholderView } from "@/features/auth/components/RolePlaceholderView";

export const metadata: Metadata = {
  title: "KHACH_HANG — DPV TOUR",
};

export default function CustomerRolePage() {
  return <RolePlaceholderView expectedRole="KHACH_HANG" />;
}
