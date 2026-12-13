"use client";

import Link from "next/link";
import { useMemo, useState } from "react";
import type { DepartmentTour, TourStatusKey } from "../types/department-head.types";
import { useDepartmentHead } from "./DepartmentHeadContext";
import { StatusBadge } from "./StatusBadge";

const TOUR_FILTERS: { key: "ALL" | TourStatusKey; label: string }[] = [
  { key: "ALL", label: "Tất cả" },
  { key: "DANG_BAN", label: "Đang bán" },
  { key: "TAM_DUNG", label: "Tạm dừng" },
  { key: "CHO_DUYET", label: "Chờ duyệt" },
];

export function ToursScreen() {
  const { tours, departures, pushToast } = useDepartmentHead();
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState<"ALL" | TourStatusKey>("ALL");
  const [selected, setSelected] = useState<DepartmentTour | null>(null);

  const visibleTours = useMemo(() => {
    const q = search.trim().toLowerCase();
    return tours.filter((t) => {
      const matchStatus = statusFilter === "ALL" || t.statusKey === statusFilter;
      const matchText =
        q.length === 0 ||
        t.name.toLowerCase().includes(q) ||
        t.code.toLowerCase().includes(q) ||
        t.destination.toLowerCase().includes(q);
      return matchStatus && matchText;
    });
  }, [tours, search, statusFilter]);

  const handleSuggest = (tour: DepartmentTour) => {
    if (tour.statusKey === "CHO_DUYET") {
      pushToast("Tour đang chờ phê duyệt", `${tour.code} đang được cấp trên xem xét.`, "WARNING");
      return;
    }
    pushToast(
      "Đã gửi đề xuất điều chỉnh",
      `Đề xuất cho ${tour.code} đã gửi Quản lý tổng (trạng thái Chờ phê duyệt — mô phỏng).`,
      "INFO"
    );
  };

  return (
    <div className="space-y-5">
      <div className="rounded-2xl border border-slate-200 bg-white p-4 text-xs text-slate-600">
        <span className="font-semibold text-slate-900">Lưu ý quyền hạn:</span> Trưởng ban theo dõi các Tour được giao cho ban và gửi đề xuất điều chỉnh; quyền tạo hoặc sửa Tour thuộc{" "}
        <span className="font-semibold text-slate-900">QUAN_LY_TONG</span>.
      </div>

      <section className="grid grid-cols-2 lg:grid-cols-4 gap-3">
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Tổng Tour</p>
          <p className="text-2xl font-bold text-slate-900 mt-1">{tours.length}</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Đang bán</p>
          <p className="text-2xl font-bold text-emerald-600 mt-1">
            {tours.filter((t) => t.statusKey === "DANG_BAN").length}
          </p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Tạm dừng</p>
          <p className="text-2xl font-bold text-slate-600 mt-1">
            {tours.filter((t) => t.statusKey === "TAM_DUNG").length}
          </p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Chờ phê duyệt</p>
          <p className="text-2xl font-bold text-amber-600 mt-1">
            {tours.filter((t) => t.statusKey === "CHO_DUYET").length}
          </p>
        </div>
      </section>

      <section className="rounded-2xl border border-slate-200 bg-white p-4 space-y-3">
        <div className="flex flex-col sm:flex-row gap-3">
          <input
            type="search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Tìm Tour theo tên, mã, điểm đến..."
            className="flex-1 rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2 text-sm outline-none focus:border-blue-500 focus:bg-white"
          />
          {(search || statusFilter !== "ALL") && (
            <button
              type="button"
              onClick={() => {
                setSearch("");
                setStatusFilter("ALL");
              }}
              className="rounded-xl border border-slate-200 px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
            >
              Xóa bộ lọc
            </button>
          )}
        </div>
        <div className="flex flex-wrap gap-1.5">
          {TOUR_FILTERS.map((opt) => (
            <button
              key={opt.key}
              type="button"
              onClick={() => setStatusFilter(opt.key)}
              className={`rounded-full px-3 py-1 text-xs font-semibold transition-colors ${
                statusFilter === opt.key
                  ? "bg-blue-600 text-white"
                  : "bg-slate-100 text-slate-700 hover:bg-slate-200"
              }`}
            >
              {opt.label}
            </button>
          ))}
        </div>
      </section>

      {visibleTours.length === 0 ? (
        <div className="rounded-2xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
          Không tìm thấy Tour phù hợp.
        </div>
      ) : (
        <section className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {visibleTours.map((tour) => (
            <article
              key={tour.code}
              className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs flex flex-col justify-between gap-4"
            >
              <div className="space-y-2.5">
                <div className="flex items-start justify-between gap-2">
                  <div className="min-w-0">
                    <p className="text-xs font-bold text-blue-700">{tour.code}</p>
                    <h3 className="text-sm font-bold text-slate-900 mt-0.5">{tour.name}</h3>
                  </div>
                  <StatusBadge text={tour.statusLabel} tone={tour.statusTone} />
                </div>

                <p className="text-xs text-slate-600">{tour.highlights}</p>

                <div className="flex flex-wrap gap-x-4 gap-y-1 text-xs text-slate-600 pt-1">
                  <span>
                    Điểm đến: <strong className="text-slate-900">{tour.destination}</strong>
                  </span>
                  <span>
                    Thời lượng: <strong className="text-slate-900">{tour.duration}</strong>
                  </span>
                  <span>
                    Giá từ: <strong className="text-blue-700">{tour.price}</strong>
                  </span>
                  <span>
                    Đợt KH: <strong className="text-slate-900">{tour.activeDepartures}</strong>
                  </span>
                </div>
              </div>

              <div className="flex flex-wrap gap-2 pt-3 border-t border-slate-100">
                <button
                  type="button"
                  onClick={() => setSelected(tour)}
                  className="rounded-xl border border-slate-200 px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                >
                  Chi tiết
                </button>
                {tour.activeDepartures > 0 && (
                  <Link
                    href="/department-head/departures"
                    className="rounded-xl bg-blue-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-blue-700"
                  >
                    Xem đợt khởi hành
                  </Link>
                )}
                <button
                  type="button"
                  onClick={() => handleSuggest(tour)}
                  className="rounded-xl border border-amber-200 bg-amber-50 px-3 py-1.5 text-xs font-semibold text-amber-800 hover:bg-amber-100"
                >
                  Đề xuất điều chỉnh
                </button>
              </div>
            </article>
          ))}
        </section>
      )}

      {selected && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/40 p-4">
          <div className="w-full max-w-lg rounded-2xl bg-white p-5 shadow-xl space-y-4">
            <div className="flex items-start justify-between gap-2">
              <div>
                <p className="text-xs font-bold text-blue-700">{selected.code}</p>
                <h3 className="text-lg font-bold text-slate-900">{selected.name}</h3>
              </div>
              <StatusBadge text={selected.statusLabel} tone={selected.statusTone} />
            </div>
            <p className="text-sm text-slate-600">{selected.highlights}</p>
            <div className="space-y-2 border-t border-b border-slate-100 py-3">
              <p className="text-xs font-bold uppercase text-slate-500">Đợt khởi hành liên quan</p>
              {departures.filter((d) => d.tourCode === selected.code).length === 0 ? (
                <p className="text-xs text-slate-500">Chưa có đợt khởi hành.</p>
              ) : (
                departures
                  .filter((d) => d.tourCode === selected.code)
                  .map((d) => (
                    <div key={d.code} className="flex items-center justify-between text-xs bg-slate-50 rounded-lg px-3 py-2">
                      <div>
                        <span className="font-bold text-blue-700">{d.code}</span> • {d.startDate} ({d.booked}/{d.capacity})
                      </div>
                      <StatusBadge text={d.assignmentLabel} tone={d.assignmentTone} />
                    </div>
                  ))
              )}
            </div>
            <div className="flex justify-end">
              <button
                type="button"
                onClick={() => setSelected(null)}
                className="rounded-xl bg-slate-900 px-4 py-2 text-xs font-semibold text-white hover:bg-slate-800"
              >
                Đóng
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
