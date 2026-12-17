import type { Metadata } from "next";
import { AdminProfileView } from "@/features/admin/components/AdminProfileView";

export const metadata: Metadata = {
  title: "ADM-04: Hồ sơ quản trị — DPV TOUR",
};

export default function AdminProfilePage() {
  return <AdminProfileView />;
}
