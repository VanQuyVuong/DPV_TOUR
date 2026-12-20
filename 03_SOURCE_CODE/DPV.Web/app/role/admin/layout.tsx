import type { Metadata } from "next";
import type { ReactNode } from "react";
import { AdminShell } from "@/features/admin/components/AdminShell";

export const metadata: Metadata = {
  title: "ADMIN — DPV TOUR",
  description: "Khu vực quản trị hệ thống DPV TOUR (Web ADMIN).",
};

export default function AdminRoleLayout({ children }: { children: ReactNode }) {
  return <AdminShell>{children}</AdminShell>;
}
