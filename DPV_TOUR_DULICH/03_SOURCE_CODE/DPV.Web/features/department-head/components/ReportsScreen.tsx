"use client";

import { useMemo, useState } from "react";
import { useDepartmentHead } from "./DepartmentHeadContext";
import { StatusBadge } from "./StatusBadge";

type PeriodKey = "6M" | "Q4" | "M12";

const PERIODS: { key: PeriodKey; label: string }[] = [
  { key: "6M", label: "6 tháng gần đây" },
  { key: "Q4", label: "Quý IV/2026" },
  { key: "M12", label: "Tháng 12/2026" },
];

export function ReportsScreen() {
  const { department, monthlyStats, guides, pushToast } = useDepartmentHead();
  const [period, setPeriod] = useState<PeriodKey>("6M");

  const visibleStats = useMemo(() => {
    if (period === "Q4") return monthlyStats.slice(-3);
    if (period === "M12") return monthlyStats.slice(-1);
    return monthlyStats;
  }, [monthlyStats, period]);

  const totalDepartures = visibleStats.reduce((sum, s) => sum + s.departures, 0);
  const totalGuests = visibleStats.reduce((sum, s) => sum + s.guests, 0);
  const avgOnTime =
    visibleStats.length === 0
      ? 0
      : visibleStats.reduce((sum, s) => sum + s.onTimeRate, 0) / visibleStats.length;
  const avgGuideRating =
    guides.length === 0
      ? 0
      : guides.reduce((sum, g) => sum + g.rating, 0) / guides.length;

  const rankedGuides = useMemo(
    () => [...guides].sort((a, b) => b.rating - a.rating || b.toursThisYear - a.toursThisYear),
    [guides]
  );

  const periodLabel = PERIODS.find((p) => p.key === period)?.label ?? "";

  return (
    <div className="space-y-5">
      {/* Period switcher + export */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 rounded-2xl border border-slate-200 bg-white p-4">
        <div className="flex flex-wrap gap-1.5">
          {PERIODS.map((p) => (
            <button
              key={p.key}
              type="button"
              onClick={() => setPeriod(p.key)}
              className={`rounded-full px-3.5 py-1.5 text-xs font-semibold transition-colors ${
                period === p.key
                  ? "bg-blue-600 text-white"
                  : "bg-slate-100 text-slate-700 hover:bg-slate-200"
              }`}
            >
              {p.label}
            </button>
          ))}
        </div>
        <button
          type="button"
          onClick={() =>
            pushToast(
              "Đã tạo bản xem trước báo cáo (Demo)",
              `${department.name} • Kỳ: ${periodLabel} (${totalDepartures} đợt, ${totalGuests.toLocaleString("vi-VN")} khách).`,
              "SUCCESS"
            )
          }
          className="rounded-xl bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700 shrink-0"
        >
          Xuất báo cáo (Demo)
        </button>
      </div>

      {/* KPI Grid */}
      <section className="grid grid-cols-2 lg:grid-cols-4 gap-3">
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Tổng đợt KH</p>
          <p className="text-2xl font-bold text-slate-900 mt-1">{totalDepartures}</p>
          <p className="text-xs text-slate-500 mt-1">{periodLabel}</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Tổng lượt khách</p>
          <p className="text-2xl font-bold text-blue-700 mt-1">
            {totalGuests.toLocaleString("vi-VN")}
          </p>
          <p className="text-xs text-slate-500 mt-1">Phạm vi {department.code}</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Tỷ lệ đúng lịch</p>
          <p className="text-2xl font-bold text-emerald-600 mt-1">{avgOnTime.toFixed(1)}%</p>
          <p className="text-xs text-slate-500 mt-1">Mục tiêu ≥ 92%</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Đánh giá HDV TB</p>
          <p className="text-2xl font-bold text-amber-600 mt-1">★ {avgGuideRating.toFixed(2)}</p>
          <p className="text-xs text-slate-500 mt-1">Dữ liệu phản hồi mẫu</p>
        </div>
      </section>

      <div className="grid grid-cols-1 lg:grid-cols-5 gap-5">
        {/* Monthly activity bars */}
        <section className="lg:col-span-3 rounded-2xl border border-slate-200 bg-white p-5 space-y-4">
          <div>
            <h2 className="text-base font-bold text-slate-900">Hoạt động theo tháng</h2>
            <p className="text-xs text-slate-500">
              Thống kê số đợt khởi hành, lượt khách và tỷ lệ đúng lịch của {department.name}.
            </p>
          </div>
          <div className="space-y-3">
            {visibleStats.map((stat) => (
              <div key={stat.month} className="rounded-xl bg-slate-50 border border-slate-100 p-3.5 space-y-2">
                <div className="flex items-center justify-between text-xs">
                  <span className="font-bold text-blue-700">{stat.month}/2026</span>
                  <span className="font-semibold text-emerald-700">
                    Đúng lịch: {stat.onTimeRate.toFixed(1)}%
                  </span>
                </div>
                <div className="h-2.5 rounded-full bg-slate-200 overflow-hidden">
                  <div
                    className="h-full rounded-full bg-blue-600"
                    style={{ width: `${stat.barPercent}%` }}
                  />
                </div>
                <p className="text-xs text-slate-600">
                  <strong className="text-slate-900">{stat.departures}</strong> đợt khởi hành •{" "}
                  <strong className="text-slate-900">{stat.guests.toLocaleString("vi-VN")}</strong> khách
                </p>
              </div>
            ))}
          </div>
        </section>

        {/* Guide ranking */}
        <section className="lg:col-span-2 rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
          <div>
            <h2 className="text-base font-bold text-slate-900">Hiệu suất HDV</h2>
            <p className="text-xs text-slate-500">Xếp hạng theo điểm đánh giá và số tour trong năm.</p>
          </div>
          <div className="space-y-2.5">
            {rankedGuides.map((g) => (
              <div
                key={g.code}
                className="flex items-center justify-between gap-2 rounded-xl bg-slate-50 border border-slate-100 p-3"
              >
                <div className="min-w-0">
                  <p className="text-sm font-semibold text-slate-900 truncate">{g.fullName}</p>
                  <p className="text-xs text-slate-500 truncate">
                    {g.specialty} • {g.toursThisYear} tour
                  </p>
                </div>
                <div className="text-right shrink-0 space-y-1">
                  <p className="text-xs font-bold text-amber-600">★ {g.rating.toFixed(1)}</p>
                  <StatusBadge text={g.availabilityLabel} tone={g.availabilityTone} />
                </div>
              </div>
            ))}
          </div>
        </section>
      </div>
    </div>
  );
}
