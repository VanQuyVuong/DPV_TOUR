import type { Metadata } from "next";
import { AdminToursView } from "@/features/admin/components/AdminToursView";

export const metadata: Metadata = { title: "ADM-06: Quản lý tour — DPV TOUR" };

export default function AdminToursPage() {
  return <AdminToursView />;
}
