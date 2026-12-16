import type { Metadata } from "next";
import { AdminRolesView } from "@/features/admin/components/AdminRolesView";

export const metadata: Metadata = {
  title: "ADM-02: Quản lý vai trò — DPV TOUR",
};

export default function AdminRolesPage() {
  return <AdminRolesView />;
}
