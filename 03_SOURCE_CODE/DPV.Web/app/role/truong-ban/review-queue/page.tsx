import type { Metadata } from "next";
import { TruongBanReviewQueueView } from "@/features/department-head/components/TruongBanReviewQueueView";

export const metadata: Metadata = {
  title: "Hàng chờ duyệt tour (TRUONG_BAN) — DPV TOUR",
};

export default function TruongBanReviewQueuePage() {
  return <TruongBanReviewQueueView />;
}
