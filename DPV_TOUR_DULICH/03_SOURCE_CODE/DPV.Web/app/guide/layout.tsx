import type { Metadata } from "next";
import type { ReactNode } from "react";
import { GuideProvider } from "@/features/guide/components/GuideContext";
import { GuideShell } from "@/features/guide/components/GuideShell";

export const metadata: Metadata = {
  title: "DPV Tour — Cổng Hướng Dẫn Viên (HDV)",
  description:
    "Giao diện Web responsive dành cho Hướng dẫn viên (HDV) theo dõi tour được phân công, cập nhật tiến độ và báo cáo sự cố hiện trường.",
};

export default function GuideLayout({ children }: { children: ReactNode }) {
  return (
    <GuideProvider>
      <GuideShell>{children}</GuideShell>
    </GuideProvider>
  );
}
