import type { Metadata } from "next";
import { RoleSelectView } from "@/features/auth/components/RoleSelectView";

export const metadata: Metadata = {
  title: "Chọn vai trò — DPV TOUR",
};

export default function RoleSelectPage() {
  return <RoleSelectView />;
}
