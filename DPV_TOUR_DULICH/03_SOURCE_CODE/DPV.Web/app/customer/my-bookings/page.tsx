import type { Metadata } from "next";
import { CustomerMyBookingsScreen } from "@/features/customer/components/CustomerMyBookingsScreen";

export const metadata: Metadata = {
  title: "Đơn đặt của tôi (DPVWEBUserDonDatCuaToi) — DPV TourDuLich",
};

export default function CustomerMyBookingsPage() {
  return <CustomerMyBookingsScreen />;
}
