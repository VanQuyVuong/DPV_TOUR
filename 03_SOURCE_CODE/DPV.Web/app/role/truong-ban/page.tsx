import type { Metadata } from "next";
import { RolePlaceholderView } from "@/features/auth/components/RolePlaceholderView";

export const metadata: Metadata = {
  title: "TRUONG_BAN — DPV TOUR",
};

export default function DepartmentHeadRolePage() {
  return <RolePlaceholderView expectedRole="TRUONG_BAN" />;
}
