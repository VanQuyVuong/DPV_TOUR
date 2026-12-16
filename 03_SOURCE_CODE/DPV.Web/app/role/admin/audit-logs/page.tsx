import type { Metadata } from "next";
import { AdminAuditLogsView } from "@/features/admin/components/AdminAuditLogsView";

export const metadata: Metadata = {
  title: "ADM-03: Nhật ký hệ thống — DPV TOUR",
};

export default function AdminAuditLogsPage() {
  return <AdminAuditLogsView />;
}
