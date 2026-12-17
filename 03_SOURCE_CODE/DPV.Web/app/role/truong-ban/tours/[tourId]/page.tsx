import type { Metadata } from "next";
import { TruongBanTourDetailView } from "@/features/department-head/components/TruongBanTourDetailView";

export const metadata: Metadata = {
  title: "Chi tiết duyệt tour (TRUONG_BAN) — DPV TOUR",
};

export default async function TruongBanTourDetailPage({
  params,
}: {
  params: Promise<{ tourId: string }>;
}) {
  const { tourId } = await params;
  return <TruongBanTourDetailView tourId={tourId} />;
}
