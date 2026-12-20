import type { Metadata } from "next";
import { AdminAccountsView } from "@/features/admin/components/AdminAccountsView";

export const metadata: Metadata = {
  title: "ADM-01: Quản lý tài khoản — DPV TOUR",
};

export default function AdminAccountsPage() {
  return <AdminAccountsView />;
}
