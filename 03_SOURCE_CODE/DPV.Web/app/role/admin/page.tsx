import type { Metadata } from "next";
import { RolePlaceholderView } from "@/features/auth/components/RolePlaceholderView";

export const metadata: Metadata = {
  title: "ADMIN — DPV TOUR",
};

export default function AdminRolePage() {
  return <RolePlaceholderView expectedRole="ADMIN" />;
}
