import type { Metadata } from "next";
import { AdminHomeView } from "@/features/admin/components/AdminHomeView";

export const metadata: Metadata = {
  title: "Khu vực Quản trị (ADMIN) — DPV TOUR",
};

export default function AdminRolePage() {
  return <AdminHomeView />;
}
