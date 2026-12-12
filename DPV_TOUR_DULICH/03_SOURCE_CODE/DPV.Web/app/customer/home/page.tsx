import type { Metadata } from "next";
import { CustomerHomeScreen } from "@/features/customer/components/CustomerHomeScreen";

export const metadata: Metadata = {
  title: "Trang chủ Khách hàng (DPVWEBUserTrangChu) — DPV TourDuLich",
};

export default function CustomerHomePage() {
  return <CustomerHomeScreen />;
}
