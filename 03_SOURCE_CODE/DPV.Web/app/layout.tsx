import type { Metadata } from "next";
import { Geist, Geist_Mono } from "next/font/google";
import { DpvToastProvider } from "@/components/ui/DpvToast";
import "./globals.css";

const geistSans = Geist({
  variable: "--font-geist-sans",
  subsets: ["latin"],
});

const geistMono = Geist_Mono({
  variable: "--font-geist-mono",
  subsets: ["latin"],
});

export const metadata: Metadata = {
  title: "DPV TourDuLich — Hành trình an tâm & Điều hành Tour chuyên nghiệp",
  description: "Hệ thống đặt tour du lịch, quản lý hành trình và điều phối đoàn DPV TourDuLich.",
};

export default function RootLayout({ children }: LayoutProps<"/">) {
  return (
    <html
      lang="vi"
      className={`${geistSans.variable} ${geistMono.variable} h-full antialiased`}
    >
      <body className="min-h-full flex flex-col">
        <DpvToastProvider>{children}</DpvToastProvider>
      </body>
    </html>
  );
}
