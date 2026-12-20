import type { Metadata } from "next";
import Link from "next/link";

export const metadata: Metadata = {
  title: "Điều khoản sử dụng — DPV TourDuLich",
};

export default function TermsPage() {
  return (
    <main className="min-h-screen bg-slate-50 px-4 py-10 text-slate-900">
      <div className="mx-auto max-w-3xl rounded-2xl border border-slate-200 bg-white p-6 sm:p-8 shadow-xs space-y-4">
        <div className="flex items-center justify-between gap-4 border-b border-slate-200 pb-4">
          <h1 className="text-xl sm:text-2xl font-bold text-slate-900">
            Điều khoản sử dụng
          </h1>
          <Link
            href="/auth/register"
            className="dpv-btn rounded-xl border border-slate-200 bg-white px-3.5 py-1.5 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50"
          >
            Quay lại đăng ký
          </Link>
        </div>

        <p className="text-sm text-slate-500">
          Nội dung điều khoản sử dụng hiện đang được cập nhật.
        </p>
      </div>
    </main>
  );
}
