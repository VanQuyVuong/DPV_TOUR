import type { Metadata } from "next";
import type { ReactNode } from "react";
import { DepartmentHeadProvider } from "@/features/department-head/components/DepartmentHeadContext";
import { DepartmentHeadShell } from "@/features/department-head/components/DepartmentHeadShell";

export const metadata: Metadata = {
  title: "DPV Tour — Trưởng Ban (Web)",
  description: "Giao diện Web responsive dành cho Trưởng ban (TRUONG_BAN) trong hệ thống DPV Tour.",
};

export default function DepartmentHeadLayout({ children }: { children: ReactNode }) {
  return (
    <DepartmentHeadProvider>
      <DepartmentHeadShell>{children}</DepartmentHeadShell>
    </DepartmentHeadProvider>
  );
}
