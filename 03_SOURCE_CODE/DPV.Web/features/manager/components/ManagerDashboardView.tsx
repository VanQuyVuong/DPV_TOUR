"use client";

import Link from "next/link";
import { useCallback } from "react";
import { useManagerQuery } from "../hooks/useManagerQuery";
import { fetchManagerDashboard } from "../services/manager.service";
import { ManagerStatusBadge, formatUtcDate, formatVnd } from "./ManagerStatusBadge";
import {
  ManagerEmptyState,
  ManagerErrorState,
  ManagerLoadingSkeleton,
} from "./ManagerStateViews";

export function ManagerDashboardView() {
  const fetcher = useCallback((token: string) => fetchManagerDashboard(token), []);
  const { data, loading, error, reload } = useManagerQuery(
    fetcher,
    "Không thể tải tổng quan Quản lý tổng."
  );

  if (loading) return <ManagerLoadingSkeleton />;
  if (error) return <ManagerErrorState message={error.message} onRetry={reload} />;
  if (!data) return null;

  const pendingReview = data.tourCountsByStatus.CHO_DUYET ?? 0;
  const approvedAndPublished =
    (data.tourCountsByStatus.DA_DUYET ?? 0) + (data.tourCountsByStatus.CONG_KHAI ?? 0);
  const draftOrRejected =
    (data.tourCountsByStatus.NHAP ?? 0) + (data.tourCountsByStatus.TU_CHOI ?? 0);

  return (
    <div className="dpv-fade-up space-y-6">
      {!data.hasStaffProfile ? (
        <div className="dpv-fade-up rounded-2xl border border-amber-200 bg-amber-50 px-5 py-4 text-amber-950">
          <p className="text-xs font-bold uppercase tracking-wider">Lưu ý hồ sơ nhân sự</p>
          <p className="mt-1 text-sm leading-relaxed">
            Tài khoản hiện tại chưa được liên kết với <strong>HO_SO_NHAN_SU</strong> đang hoạt động.
            Bạn vẫn xem được danh mục phòng ban, tour và đợt khởi hành, nhưng cần tạo hồ sơ nhân sự trước khi tạo mới sản phẩm tour (để ghi đúng <code>TOUR.nguoi_tao_id</code> theo Schema V2).
          </p>
        </div>
      ) : null}

      <div className="dpv-card flex flex-wrap items-center justify-between gap-3 rounded-2xl border border-slate-200 bg-white px-5 py-4">
        <div>
          <p className="text-xs font-semibold uppercase tracking-wider text-slate-500">
            Không gian điều hành
          </p>
          <p className="mt-0.5 text-sm font-semibold text-slate-900">
            {data.staffFullName ? `Xin chào, ${data.staffFullName}` : "Chào mừng Quản lý tổng"} —
            Quản lý phòng ban (MGR-01), sản phẩm tour (MGR-02) và đợt khởi hành (MGR-03)
          </p>
        </div>
        <div className="flex flex-wrap gap-2">
          <Link
            href="/role/quan-ly-tong/tours"
            className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 shadow-xs"
          >
            Quản lý tour ({data.totalTours})
          </Link>
          <Link
            href="/role/quan-ly-tong/departures"
            className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50"
          >
            Đợt khởi hành ({data.upcomingDepartureCount})
          </Link>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <div className="dpv-card dpv-fade-up dpv-stagger-1 rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Phòng ban hoạt động / Tổng</p>
          <p className="mt-2 text-2xl font-bold text-slate-900">
            {data.activeDepartments} / {data.totalDepartments}
          </p>
        </div>
        <div className="dpv-card dpv-fade-up dpv-stagger-2 rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Nháp / Cần chỉnh sửa</p>
          <p className="mt-2 text-2xl font-bold text-rose-700">{draftOrRejected}</p>
          <p className="mt-1 text-xs text-slate-500">Chờ Trưởng ban duyệt: {pendingReview}</p>
        </div>
        <div className="dpv-card dpv-fade-up dpv-stagger-3 rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Đã duyệt / Công khai</p>
          <p className="mt-2 text-2xl font-bold text-emerald-700">{approvedAndPublished}</p>
          <p className="mt-1 text-xs text-slate-500">Tổng tour: {data.totalTours}</p>
        </div>
        <div className="dpv-card dpv-fade-up dpv-stagger-4 rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Chỗ đã đặt / Sức chứa sắp tới</p>
          <p className="mt-2 text-2xl font-bold text-blue-700">
            {data.seatsBooked} / {data.seatsCapacity}
          </p>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-6 xl:grid-cols-2">
        <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-base font-bold text-slate-900">Sản phẩm tour mới nhất</h2>
            <Link
              href="/role/quan-ly-tong/tours"
              className="text-xs font-semibold text-blue-600 hover:underline"
            >
              Xem tất cả
            </Link>
          </div>
          {data.recentTours.length === 0 ? (
            <ManagerEmptyState
              title="Chưa có sản phẩm tour"
              description="Tạo tour mới tại mục Sản phẩm tour (MGR-02) để bắt đầu gửi duyệt."
            />
          ) : (
            <div className="divide-y divide-slate-100">
              {data.recentTours.map((tour) => (
                <div
                  key={tour.tourId}
                  className="dpv-row-hover py-3 px-2 -mx-2 rounded-xl flex items-center justify-between gap-3"
                >
                  <div className="min-w-0">
                    <Link
                      href={`/role/quan-ly-tong/tours/${tour.tourId}`}
                      className="text-sm font-semibold text-slate-900 hover:text-blue-600 truncate block transition"
                    >
                      {tour.code} — {tour.name}
                    </Link>
                    <p className="text-xs text-slate-500 mt-0.5 truncate">
                      {tour.departmentName} · {tour.days}N{tour.nights}Đ · {formatVnd(tour.adultPrice)}
                    </p>
                  </div>
                  <ManagerStatusBadge status={tour.status} kind="tour" />
                </div>
              ))}
            </div>
          )}
        </section>

        <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-base font-bold text-slate-900">Đợt khởi hành sắp tới</h2>
            <Link
              href="/role/quan-ly-tong/departures"
              className="text-xs font-semibold text-blue-600 hover:underline"
            >
              Xem tất cả
            </Link>
          </div>
          {data.upcomingDepartures.length === 0 ? (
            <ManagerEmptyState
              title="Chưa có đợt khởi hành sắp tới"
              description="Mở đợt khởi hành mới tại mục Đợt khởi hành (MGR-03) và phân công HDV."
            />
          ) : (
            <div className="divide-y divide-slate-100">
              {data.upcomingDepartures.map((dep) => (
                <div
                  key={dep.departureId}
                  className="dpv-row-hover py-3 px-2 -mx-2 rounded-xl flex items-center justify-between gap-3"
                >
                  <div className="min-w-0">
                    <Link
                      href={`/role/quan-ly-tong/departures/${dep.departureId}`}
                      className="text-sm font-semibold text-slate-900 hover:text-blue-600 truncate block transition"
                    >
                      {dep.code} · {dep.tourName}
                    </Link>
                    <p className="text-xs text-slate-500 mt-0.5">
                      Khởi hành: {formatUtcDate(dep.startDateUtc)} · Chỗ: {dep.bookedSeats}/{dep.maxCapacity} · HDV: {dep.activeGuideCount}
                    </p>
                  </div>
                  <ManagerStatusBadge status={dep.status} kind="departure" />
                </div>
              ))}
            </div>
          )}
        </section>
      </div>
    </div>
  );
}
