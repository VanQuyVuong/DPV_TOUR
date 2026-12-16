import type { Metadata } from "next";
import { RolePlaceholderView } from "@/features/auth/components/RolePlaceholderView";

export const metadata: Metadata = {
  title: "QUAN_LY_TONG — DPV TOUR",
};

export default function ManagerRolePage() {
  return <RolePlaceholderView expectedRole="QUAN_LY_TONG" />;
}
