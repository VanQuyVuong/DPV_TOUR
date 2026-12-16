"use client";

import Link from "next/link";
import { useCallback } from "react";
import { useTruongBanQuery } from "../hooks/useTruongBanQuery";
import { fetchDepartmentHeadDashboard } from "../services/truong-ban.service";
import { TourStatusBadge, formatUtcDate, formatVnd } from "./TourStatusBadge";
import {
  TruongBanEmptyState,
  TruongBanErrorState,
  TruongBanLoadingSkeleton,
} from "./TruongBanStateViews";

export function TruongBanOverviewView() {
  const fetcher = useCallback((token: string) => fetchDepartmentHeadDashboard(token), []);
  const { data, loading, error, reload } = useTruongBanQuery(
    fetcher,
    "Không thể tải tổng quan phòng ban."
  );

  if (loading) return <TruongBanLoadingSkeleton />;
  if (error) return <TruongBanErrorState code={error.code} message={error.message} onRetry={reload} />;
  if (!data) return null;

  const totalTours = Object.values(data.tourCountsByStatus).reduce((sum, n) => sum + n, 0);

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3 rounded-2xl border border-slate-200 bg-white px-5 py-4">
        <div>
          <p className="text-xs font-semibold uppercase tracking-wider text-slate-500">
            Phòng ban phụ trách
          </p>
          <div className="mt-1 flex flex-wrap gap-2">
            {data.departments.map((dept) => (
              <span
                key={dept.departmentId}
                className="inline-flex items-center rounded-lg bg-blue-50 px-2.5 py-1 text-xs font-semibold text-blue-700 border border-blue-200"
              >
                {dept.name} ({dept.code})
              </span>
            ))}
          </div>
        </div>
        <Link
          href="/role/truong-ban/review-queue"
          className="rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700"
        >
          Mở hàng chờ duyệt ({data.pendingReviewCount})
        </Link>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <div className="rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Chờ duyệt (CHO_DUYET)</p>
          <p className="mt-2 text-2xl font-bold text-amber-700">{data.pendingReviewCount}</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Đã duyệt / Công khai</p>
          <p className="mt-2 text-2xl font-bold text-emerald-700">
            {(data.tourCountsByStatus.DA_DUYET ?? 0) + (data.tourCountsByStatus.CONG_KHAI ?? 0)}
          </p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Tổng sản phẩm tour</p>
          <p className="mt-2 text-2xl font-bold text-slate-900">{totalTours}</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Chỗ đã đặt / Sức chứa sắp tới</p>
          <p className="mt-2 text-2xl font-bold text-blue-700">
            {data.seatsBooked} / {data.seatsCapacity}
          </p>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-6 xl:grid-cols-2">
        <section className="rounded-2xl border border-slate-200 bg-white p-5 space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-base font-bold text-slate-900">Tour chờ duyệt gần nhất</h2>
            <Link href="/role/truong-ban/review-queue" className="text-xs font-semibold text-blue-600 hover:underline">
              Xem tất cả
            </Link>
          </div>
          {data.pendingReviews.length === 0 ? (
            <TruongBanEmptyState
              title="Không có tour nào đang chờ duyệt"
              description="Khi Quản lý tổng gửi tour mới thuộc phòng ban của bạn, tour sẽ xuất hiện tại đây."
            />
          ) : (
            <div className="divide-y divide-slate-100">
              {data.pendingReviews.map((tour) => (
                <div key={tour.tourId} className="py-3 flex items-center justify-between gap-3">
                  <div className="min-w-0">
                    <Link
                      href={`/role/truong-ban/tours/${tour.tourId}`}
                      className="text-sm font-semibold text-slate-900 hover:text-blue-600 truncate block"
                    >
                      {tour.code} — {tour.name}
                    </Link>
                    <p className="text-xs text-slate-500 mt-0.5">
                      {tour.tourTypeName} · {tour.days}N{tour.nights}Đ · {formatVnd(tour.adultPrice)}
                    </p>
                  </div>
                  <Link
                    href={`/role/truong-ban/tours/${tour.tourId}`}
                    className="shrink-0 rounded-lg border border-slate-200 px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                  >
                    Xem & Duyệt
                  </Link>
                </div>
              ))}
            </div>
          )}
        </section>

        <section className="rounded-2xl border border-slate-200 bg-white p-5 space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-base font-bold text-slate-900">Đợt khởi hành sắp tới</h2>
            <Link href="/role/truong-ban/departures" className="text-xs font-semibold text-blue-600 hover:underline">
              Xem tất cả
            </Link>
          </div>
          {data.upcomingDepartures.length === 0 ? (
            <TruongBanEmptyState
              title="Chưa có đợt khởi hành sắp tới"
              description="Chưa có đợt khởi hành nào trong thời gian tới cho các tour thuộc phòng ban."
            />
          ) : (
            <div className="divide-y divide-slate-100">
              {data.upcomingDepartures.map((dep) => (
                <div key={dep.departureId} className="py-3 flex items-center justify-between gap-3">
                  <div className="min-w-0">
                    <p className="text-sm font-semibold text-slate-900 truncate">
                      {dep.code} · {dep.tourName}
                    </p>
                    <p className="text-xs text-slate-500 mt-0.5">
                      Khởi hành: {formatUtcDate(dep.startDateUtc)} · Chỗ: {dep.bookedSeats}/{dep.capacity} · Booking: {dep.bookingCount}
                    </p>
                  </div>
                  <TourStatusBadge status={dep.status} kind="departure" />
                </div>
              ))}
            </div>
          )}
        </section>
      </div>
    </div>
  );
}
