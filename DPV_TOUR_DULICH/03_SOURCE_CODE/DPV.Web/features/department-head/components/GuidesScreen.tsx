"use client";

import Link from "next/link";
import { useMemo, useState } from "react";
import type { GuideAvailabilityKey } from "../types/department-head.types";
import { useDepartmentHead } from "./DepartmentHeadContext";
import { StatusBadge } from "./StatusBadge";

const AVAILABILITY_FILTERS: { key: "ALL" | GuideAvailabilityKey; label: string }[] = [
  { key: "ALL", label: "Tất cả" },
  { key: "SAN_SANG", label: "Sẵn sàng" },
  { key: "DANG_DI_TOUR", label: "Đang đi tour" },
  { key: "NGHI_PHEP", label: "Nghỉ phép" },
];

export function GuidesScreen() {
  const { guides, pushToast } = useDepartmentHead();
  const [search, setSearch] = useState("");
  const [filter, setFilter] = useState<"ALL" | GuideAvailabilityKey>("ALL");

  const visibleGuides = useMemo(() => {
    const q = search.trim().toLowerCase();
    return guides.filter((g) => {
      const matchFilter = filter === "ALL" || g.availabilityKey === filter;
      const matchText =
        q.length === 0 ||
        g.fullName.toLowerCase().includes(q) ||
        g.code.toLowerCase().includes(q) ||
        g.languages.toLowerCase().includes(q) ||
        g.specialty.toLowerCase().includes(q);
      return matchFilter && matchText;
    });
  }, [guides, search, filter]);

  return (
    <div className="space-y-5">
      <section className="grid grid-cols-2 lg:grid-cols-4 gap-3">
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Tổng HDV</p>
          <p className="text-2xl font-bold text-slate-900 mt-1">{guides.length}</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Sẵn sàng</p>
          <p className="text-2xl font-bold text-emerald-600 mt-1">
            {guides.filter((g) => g.availabilityKey === "SAN_SANG").length}
          </p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Đang đi tour</p>
          <p className="text-2xl font-bold text-blue-600 mt-1">
            {guides.filter((g) => g.availabilityKey === "DANG_DI_TOUR").length}
          </p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Nghỉ phép</p>
          <p className="text-2xl font-bold text-amber-600 mt-1">
            {guides.filter((g) => g.availabilityKey === "NGHI_PHEP").length}
          </p>
        </div>
      </section>

      <section className="rounded-2xl border border-slate-200 bg-white p-4 space-y-3">
        <div className="flex flex-col sm:flex-row gap-3">
          <input
            type="search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Tìm HDV theo tên, ngôn ngữ, chuyên môn..."
            className="flex-1 rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2 text-sm outline-none focus:border-blue-500 focus:bg-white"
          />
          {(search || filter !== "ALL") && (
            <button
              type="button"
              onClick={() => {
                setSearch("");
                setFilter("ALL");
              }}
              className="rounded-xl border border-slate-200 px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
            >
              Xóa bộ lọc
            </button>
          )}
        </div>
        <div className="flex flex-wrap gap-1.5">
          {AVAILABILITY_FILTERS.map((opt) => (
            <button
              key={opt.key}
              type="button"
              onClick={() => setFilter(opt.key)}
              className={`rounded-full px-3 py-1 text-xs font-semibold transition-colors ${
                filter === opt.key
                  ? "bg-blue-600 text-white"
                  : "bg-slate-100 text-slate-700 hover:bg-slate-200"
              }`}
            >
              {opt.label}
            </button>
          ))}
        </div>
      </section>

      {visibleGuides.length === 0 ? (
        <div className="rounded-2xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
          Không tìm thấy hướng dẫn viên phù hợp.
        </div>
      ) : (
        <section className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {visibleGuides.map((guide) => (
            <article
              key={guide.code}
              className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs flex flex-col justify-between gap-4"
            >
              <div className="space-y-3">
                <div className="flex items-start justify-between gap-2">
                  <div className="flex items-center gap-3 min-w-0">
                    <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-teal-100 text-xs font-bold text-teal-800">
                      {guide.initials}
                    </div>
                    <div className="min-w-0">
                      <p className="text-sm font-bold text-slate-900 truncate">{guide.fullName}</p>
                      <p className="text-xs text-slate-500">
                        {guide.code} • ★ {guide.rating.toFixed(1)} ({guide.toursThisYear} tour/năm)
                      </p>
                    </div>
                  </div>
                  <StatusBadge text={guide.availabilityLabel} tone={guide.availabilityTone} />
                </div>

                <dl className="space-y-1.5 text-xs">
                  <div className="flex justify-between gap-2">
                    <dt className="text-slate-500">Ngôn ngữ</dt>
                    <dd className="font-medium text-slate-900">{guide.languages}</dd>
                  </div>
                  <div className="flex justify-between gap-2">
                    <dt className="text-slate-500">Chuyên môn</dt>
                    <dd className="font-medium text-slate-900">{guide.specialty}</dd>
                  </div>
                  <div className="flex justify-between gap-2">
                    <dt className="text-slate-500">Điện thoại</dt>
                    <dd className="font-medium text-slate-900">{guide.phone}</dd>
                  </div>
                  <div className="flex justify-between gap-2">
                    <dt className="text-slate-500">Lịch hiện tại</dt>
                    <dd className="font-medium text-slate-900 text-right">{guide.currentAssignment}</dd>
                  </div>
                </dl>
              </div>

              <div className="flex items-center gap-2 pt-3 border-t border-slate-100">
                <button
                  type="button"
                  onClick={() =>
                    pushToast("Đã gửi thông báo (mô phỏng)", `Liên hệ đã gửi tới ${guide.fullName} (${guide.phone}).`, "SUCCESS")
                  }
                  className="flex-1 rounded-xl border border-slate-200 px-3 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                >
                  Liên hệ
                </button>
                {guide.availabilityKey === "SAN_SANG" ? (
                  <Link
                    href="/department-head/departures"
                    className="flex-1 text-center rounded-xl bg-blue-600 px-3 py-2 text-xs font-semibold text-white hover:bg-blue-700"
                  >
                    Phân công
                  </Link>
                ) : (
                  <button
                    type="button"
                    disabled
                    className="flex-1 rounded-xl bg-slate-100 px-3 py-2 text-xs font-semibold text-slate-400 cursor-not-allowed"
                  >
                    Chưa sẵn sàng
                  </button>
                )}
              </div>
            </article>
          ))}
        </section>
      )}
    </div>
  );
}
