"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { fetchMyBookingsApi, formatVnd } from "@/features/customer/services/customer-api.service";
import type { BookingDto } from "@/features/customer/types/customer-api.types";

const STATUS_OPTIONS = ["ALL", "CHO_THANH_TOAN", "DA_THANH_TOAN", "DA_XAC_NHAN", "HOAN_THANH", "DA_HUY", "HET_HAN"];

export default function KhachHangBookingsPage() {
  const [bookings, setBookings] = useState<BookingDto[]>([]);
  const [statusFilter, setStatusFilter] = useState("ALL");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    fetchMyBookingsApi()
      .then((data) => {
        if (active) setBookings(data);
      })
      .catch((err: unknown) => {
        if (active) setError(err instanceof Error ? err.message : "Không thể tải danh sách booking.");
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);

  const filtered = statusFilter === "ALL" ? bookings : bookings.filter((b) => b.status === statusFilter);

  return (
    <div className="space-y-5 dpv-fade-up">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-2xl font-bold text-slate-900">Booking của tôi</h1>
        <select
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value)}
          className="px-3 py-2 rounded-lg border border-slate-300 bg-white text-sm"
        >
          {STATUS_OPTIONS.map((st) => (
            <option key={st} value={st}>
              {st === "ALL" ? "Tất cả trạng thái" : st}
            </option>
          ))}
        </select>
      </div>

      {error ? <div className="p-4 rounded-xl bg-red-50 text-red-700 text-sm">{error}</div> : null}

      {loading ? (
        <div className="space-y-3">
          {[0, 1].map((idx) => (
            <div key={idx} className="dpv-skeleton h-20 rounded-2xl border border-slate-200" />
          ))}
        </div>
      ) : filtered.length === 0 ? (
        <div className="p-8 text-center bg-white rounded-2xl border border-slate-200 text-slate-500">
          Chưa có đơn đặt tour nào.
        </div>
      ) : (
        <div className="space-y-3">
          {filtered.map((b) => (
            <div
              key={b.id}
              className="dpv-card bg-white rounded-2xl border border-slate-200 p-5 flex flex-wrap items-center justify-between gap-4"
            >
              <div className="space-y-1">
                <div className="flex items-center gap-2">
                  <span className="font-bold text-slate-900">{b.code}</span>
                  <span className="text-xs px-2 py-0.5 rounded bg-slate-100 text-slate-700 font-medium">
                    {b.status}
                  </span>
                  <span className="text-xs px-2 py-0.5 rounded bg-emerald-50 text-emerald-700 font-medium">
                    TT: {b.paymentStatus}
                  </span>
                </div>
                <div className="text-xs text-slate-500">
                  Ngày đặt: {new Date(b.bookedAtUtc).toLocaleString("vi-VN")} • {b.totalGuests} hành khách
                </div>
              </div>
              <div className="flex items-center gap-4">
                <div className="text-right">
                  <div className="text-xs text-slate-500">Tổng tiền</div>
                  <div className="font-bold text-emerald-700">{formatVnd(b.totalAmount)}</div>
                </div>
                <Link
                  href={`/role/khach-hang/bookings/${b.id}`}
                  className="dpv-btn px-4 py-2 rounded-xl bg-emerald-600 text-white text-xs font-semibold hover:bg-emerald-700"
                >
                  {b.status === "CHO_THANH_TOAN" ? "Thanh toán ngay" : "Chi tiết / Hóa đơn"}
                </Link>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
