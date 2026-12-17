import type { Metadata } from "next";
import { AdminCatalogsView } from "@/features/admin/components/AdminCatalogsView";

export const metadata: Metadata = {
  title: "ADM-05: Danh mục quản trị — DPV TOUR",
};

export default function AdminCatalogsPage() {
  return <AdminCatalogsView />;
}
