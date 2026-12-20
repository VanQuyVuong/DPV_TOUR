"use client";

import Link from "next/link";
import { useCallback, useState } from "react";
import { useTruongBanAuth } from "./TruongBanAuthContext";
import { useTruongBanQuery } from "../hooks/useTruongBanQuery";
import {
  fetchDepartmentHeadAnalytics,
  fetchDepartmentHeadDashboard,
} from "../services/truong-ban.service";
import { DepartureStatusBadge, TourStatusBadge, formatUtcDate, formatVnd } from "./TourStatusBadge";
import {
  TruongBanEmptyState,
  TruongBanErrorState,
  TruongBanLoadingSkeleton,
} from "./TruongBanStateViews";
import { TruongBanDeparturePassengersModal } from "./TruongBanDeparturePassengersModal";

function formatShortVnd(amount: number): string {
  if (amount >= 1_000_000_000) return `${(amount / 1_000_000_000).toFixed(1)} tỷ`;
  if (amount >= 1_000_000) return `${(amount / 1_000_000).toFixed(1)} tr`;
  if (amount >= 1_000) return `${Math.round(amount / 1_000)}k`;
  return `${amount}₫`;
}

export function TruongBanOverviewView() {
  const { accessToken } = useTruongBanAuth();
  const [chartMetric, setChartMetric] = useState<"revenue" | "bookings">("revenue");
  const [selectedDepartureId, setSelectedDepartureId] = useState<string | null>(null);

  const fetcher = useCallback(async (token: string) => {
    const [dashboard, analytics] = await Promise.all([
      fetchDepartmentHeadDashboard(token),
      fetchDepartmentHeadAnalytics(token),
    ]);
    return { dashboard, analytics };
  }, []);

  const { data, loading, error, reload } = useTruongBanQuery(
    fetcher,
    "Không thể tải tổng quan và biểu đồ phòng ban."
  );

  if (loading) return <TruongBanLoadingSkeleton />;
  if (error) return <TruongBanErrorState message={error.message} onRetry={reload} />;
  if (!data) return null;

  const { dashboard, analytics } = data;
  const totalTours = Object.values(dashboard.tourCountsByStatus).reduce((sum, n) => sum + n, 0);
  const publishedTours = dashboard.tourCountsByStatus.CONG_KHAI ?? 0;

  const maxMonthlyVal = Math.max(
    1,
    ...analytics.monthlyStats.map((m) => (chartMetric === "revenue" ? m.revenue : m.bookingCount))
  );
  const maxTopTourGuests = Math.max(1, ...analytics.topTours.map((t) => Math.max(t.guestCount, t.bookingCount)));

  return (
    <div className="dpv-fade-up space-y-6">
      {/* Department Banner */}
      <div className="dpv-card flex flex-wrap items-center justify-between gap-4 rounded-2xl border border-slate-200 bg-white px-5 py-4">
        <div>
          <p className="text-xs font-bold uppercase tracking-wider text-blue-600">
            Phòng ban phụ trách
          </p>
          <div className="mt-1 flex flex-wrap items-center gap-2">
            {dashboard.departments.map((d) => (
              <span
                key={d.departmentId}
                className="inline-flex items-center gap-1.5 rounded-full border border-blue-200 bg-blue-50 px-3 py-1 text-xs font-semibold text-blue-800"
              >
                <span className="font-mono">{d.code}</span> — {d.name}
              </span>
            ))}
          </div>
        </div>
        <div className="flex flex-wrap gap-2">
          <Link
            href="/role/truong-ban/tours"
            className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700"
          >
            Quản lý Tour & Đề xuất đợt
          </Link>
          <Link
            href="/role/truong-ban/team"
            className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
          >
            Thành viên & Lịch ban
          </Link>
        </div>
      </div>

      {/* KPI Row */}
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <div className="dpv-card rounded-2xl border border-emerald-200 bg-gradient-to-br from-emerald-50/70 to-white p-5">
          <p className="text-xs font-semibold text-emerald-700">Tổng doanh thu phòng ban</p>
          <p className="mt-2 text-2xl font-bold text-emerald-900">{formatVnd(analytics.totalRevenue)}</p>
          <p className="mt-1 text-xs text-emerald-700">
            {analytics.totalBookings} booking • {analytics.totalGuests} lượt khách
          </p>
        </div>
        <div className="dpv-card rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-semibold text-slate-500">Tổng sản phẩm tour của ban</p>
          <p className="mt-2 text-2xl font-bold text-slate-900">{totalTours}</p>
          <p className="mt-1 text-xs text-slate-500">
            Đang mở bán: <strong className="text-emerald-700">{publishedTours}</strong>
          </p>
        </div>
        <div className="dpv-card rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-semibold text-slate-500">Đề xuất đang chờ duyệt</p>
          <p className="mt-2 text-2xl font-bold text-amber-600">{dashboard.pendingReviewCount}</p>
          <p className="mt-1 text-xs text-slate-500">Chờ Quản lý tổng / Admin duyệt</p>
        </div>
        <div className="dpv-card rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-semibold text-slate-500">Chỗ đã đặt / Sức chứa sắp tới</p>
          <p className="mt-2 text-2xl font-bold text-blue-700">
            {dashboard.seatsBooked} / {dashboard.seatsCapacity}
          </p>
          <p className="mt-1 text-xs text-slate-500">
            Tỉ lệ lấp đầy:{" "}
            {dashboard.seatsCapacity > 0
              ? `${Math.round((dashboard.seatsBooked / dashboard.seatsCapacity) * 100)}%`
              : "0%"}
          </p>
        </div>
      </div>

      {/* Charts Row: Vertical Bar Chart (Monthly) + Horizontal Bar Chart (Top Tours) */}
      <div className="grid grid-cols-1 gap-6 xl:grid-cols-12">
        {/* Monthly Revenue / Tour Sales Bar Chart */}
        <section className="dpv-card xl:col-span-7 rounded-2xl border border-slate-200 bg-white p-5 space-y-4">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <div>
              <h2 className="text-base font-bold text-slate-900">
                Biểu đồ bán hàng theo tháng (6 tháng gần nhất)
              </h2>
              <p className="text-xs text-slate-500">
                Theo dõi doanh thu và số lượng booking bán ra theo từng tháng của phòng ban
              </p>
            </div>
            <div className="inline-flex rounded-xl bg-slate-100 p-1 text-xs font-semibold">
              <button
                type="button"
                onClick={() => setChartMetric("revenue")}
                className={`rounded-lg px-3 py-1.5 transition cursor-pointer ${
                  chartMetric === "revenue" ? "bg-white text-blue-700 shadow-xs" : "text-slate-600"
                }`}
              >
                Doanh thu
              </button>
              <button
                type="button"
                onClick={() => setChartMetric("bookings")}
                className={`rounded-lg px-3 py-1.5 transition cursor-pointer ${
                  chartMetric === "bookings" ? "bg-white text-blue-700 shadow-xs" : "text-slate-600"
                }`}
              >
                Số tour bán
              </button>
            </div>
          </div>

          <div className="flex h-60 items-end justify-between gap-3 rounded-xl border border-slate-100 bg-slate-50/70 px-4 pt-8 pb-3">
            {analytics.monthlyStats.map((m) => {
              const rawVal = chartMetric === "revenue" ? m.revenue : m.bookingCount;
              const pct = rawVal > 0 ? Math.max(10, Math.round((rawVal / maxMonthlyVal) * 100)) : 4;
              return (
                <div key={`${m.year}-${m.month}`} className="group flex h-full flex-1 flex-col items-center justify-end gap-2">
                  <div className="text-[11px] font-bold text-slate-700 text-center">
                    {chartMetric === "revenue"
                      ? m.revenue > 0
                        ? formatShortVnd(m.revenue)
                        : "0"
                      : `${m.bookingCount} đơn`}
                  </div>
                  <div className="relative flex w-full max-w-[52px] flex-1 items-end">
                    <div
                      style={{ height: `${pct}%` }}
                      className={`w-full rounded-t-xl transition-all duration-300 ${
                        rawVal > 0
                          ? chartMetric === "revenue"
                            ? "bg-gradient-to-t from-blue-600 to-sky-400 group-hover:from-blue-700 group-hover:to-sky-500 shadow-sm"
                            : "bg-gradient-to-t from-emerald-600 to-teal-400 group-hover:from-emerald-700 group-hover:to-teal-500 shadow-sm"
                          : "bg-slate-200"
                      }`}
                      title={`${m.label}: ${m.bookingCount} booking, ${m.guestCount} khách, ${formatVnd(m.revenue)}`}
                    />
                  </div>
                  <div className="text-center">
                    <p className="text-xs font-semibold text-slate-700">{m.label}</p>
                    <p className="text-[10px] text-slate-400">{m.guestCount} khách</p>
                  </div>
                </div>
              );
            })}
          </div>
        </section>

        {/* Top Purchased Tours Horizontal Bar Chart */}
        <section className="dpv-card xl:col-span-5 rounded-2xl border border-slate-200 bg-white p-5 space-y-4">
          <div>
            <h2 className="text-base font-bold text-slate-900">Top tour được mua nhiều nhất</h2>
            <p className="text-xs text-slate-500">Xếp hạng từ nhiều đến ít theo lượng khách & booking</p>
          </div>

          {analytics.topTours.length === 0 ? (
            <TruongBanEmptyState
              title="Chưa có dữ liệu mua tour"
              description="Khi có booking thuộc phòng ban, bảng xếp hạng tour bán chạy sẽ hiển thị tại đây."
            />
          ) : (
            <div className="space-y-3.5">
              {analytics.topTours.map((tour, index) => {
                const metric = Math.max(tour.guestCount, tour.bookingCount);
                const widthPct = metric > 0 ? Math.max(12, Math.round((metric / maxTopTourGuests) * 100)) : 6;
                return (
                  <div key={tour.tourId} className="space-y-1.5">
                    <div className="flex items-center justify-between gap-2 text-xs">
                      <Link
                        href={`/role/truong-ban/tours/${tour.tourId}`}
                        className="font-semibold text-slate-900 hover:text-blue-600 truncate"
                      >
                        <span className="mr-1.5 inline-flex h-5 w-5 items-center justify-center rounded-full bg-blue-50 text-[11px] font-bold text-blue-700">
                          {index + 1}
                        </span>
                        {tour.tourName}
                      </Link>
                      <span className="shrink-0 font-bold text-slate-700">
                        {tour.guestCount} khách ({tour.bookingCount} đơn)
                      </span>
                    </div>
                    <div className="h-3 w-full overflow-hidden rounded-full bg-slate-100">
                      <div
                        style={{ width: `${widthPct}%` }}
                        className="h-full rounded-full bg-gradient-to-r from-indigo-600 via-blue-500 to-cyan-400 transition-all duration-300"
                      />
                    </div>
                    <p className="text-right text-[11px] font-medium text-emerald-700">
                      Doanh thu: {formatVnd(tour.revenue)}
                    </p>
                  </div>
                );
              })}
            </div>
          )}
        </section>
      </div>

      {/* Compact Tag Lists for Pending Proposals & Upcoming Departures */}
      <div className="grid grid-cols-1 gap-6 xl:grid-cols-2">
        <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
          <div className="flex items-center justify-between">
            <h2 className="text-base font-bold text-slate-900">Tour đang chờ duyệt mở bán</h2>
            <Link href="/role/truong-ban/tours" className="text-xs font-semibold text-blue-600 hover:underline">
              Xem tất cả →
            </Link>
          </div>
          {dashboard.pendingReviews.length === 0 ? (
            <p className="text-xs text-slate-500 py-3">Không có đề xuất tour nào đang chờ duyệt.</p>
          ) : (
            <div className="flex flex-wrap gap-2">
              {dashboard.pendingReviews.map((t) => (
                <Link
                  key={t.tourId}
                  href={`/role/truong-ban/tours/${t.tourId}`}
                  className="dpv-row-hover inline-flex items-center gap-2 rounded-xl border border-amber-200 bg-amber-50/70 px-3 py-2 text-xs text-slate-800"
                >
                  <span className="font-mono font-bold text-amber-800">{t.code}</span>
                  <span className="font-semibold">{t.name}</span>
                  <TourStatusBadge status={t.status} />
                </Link>
              ))}
            </div>
          )}
        </section>

        <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
          <div className="flex items-center justify-between">
            <h2 className="text-base font-bold text-slate-900">Đợt khởi hành sắp tới</h2>
            <Link href="/role/truong-ban/tours" className="text-xs font-semibold text-blue-600 hover:underline">
              Quản lý đợt →
            </Link>
          </div>
          {dashboard.upcomingDepartures.length === 0 ? (
            <p className="text-xs text-slate-500 py-3">Chưa có đợt khởi hành sắp tới.</p>
          ) : (
            <div className="flex flex-wrap gap-2">
              {dashboard.upcomingDepartures.map((d) => (
                <button
                  key={d.departureId}
                  type="button"
                  onClick={() => setSelectedDepartureId(d.departureId)}
                  className="dpv-row-hover inline-flex items-center gap-2 rounded-xl border border-slate-200 bg-slate-50 px-3 py-2 text-left text-xs text-slate-800 cursor-pointer"
                >
                  <span className="font-mono font-bold text-blue-700">{d.code}</span>
                  <span className="font-semibold">{d.tourName}</span>
                  <span className="text-slate-500">({formatUtcDate(d.startDateUtc)})</span>
                  <span className="font-semibold text-emerald-700">
                    {d.bookedSeats}/{d.capacity}
                  </span>
                  <DepartureStatusBadge status={d.status} />
                </button>
              ))}
            </div>
          )}
        </section>
      </div>

      <TruongBanDeparturePassengersModal
        open={Boolean(selectedDepartureId)}
        departureId={selectedDepartureId}
        accessToken={accessToken}
        onClose={() => setSelectedDepartureId(null)}
      />
    </div>
  );
}
