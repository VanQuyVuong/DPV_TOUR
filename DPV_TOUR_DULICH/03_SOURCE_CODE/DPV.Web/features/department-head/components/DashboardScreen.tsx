"use client";

import Link from "next/link";
import { useState } from "react";
import type { RequestTypeKey } from "../types/department-head.types";
import { useDepartmentHead } from "./DepartmentHeadContext";
import { StatusBadge } from "./StatusBadge";

const FILTER_OPTIONS: { key: "ALL" | RequestTypeKey; label: string }[] = [
  { key: "ALL", label: "Tất cả" },
  { key: "PHAN_CONG_HDV", label: "Phân công HDV" },
  { key: "NGHI_PHEP", label: "Nghỉ phép" },
  { key: "SU_CO", label: "Sự cố" },
  { key: "DIEU_CHINH", label: "Điều chỉnh" },
];

export function DashboardScreen() {
  const { department, staff, guides, departures, requests, handleRequest, pushToast } =
    useDepartmentHead();
  const [filter, setFilter] = useState<"ALL" | RequestTypeKey>("ALL");

  const activeStaff = staff.filter((s) => s.statusKey === "HOAT_DONG").length;
  const readyGuides = guides.filter((g) => g.availabilityKey === "SAN_SANG");
  const missingDepartures = departures.filter((d) => d.assignmentKey === "THIEU_HDV");
  const pendingRequests = requests.filter((r) => r.statusKey === "CHO_XU_LY").length;

  const visibleRequests =
    filter === "ALL" ? requests : requests.filter((r) => r.typeKey === filter);

  return (
    <div className="space-y-5">
      {/* Scope Banner */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3 rounded-2xl border border-blue-200 bg-blue-50 px-4 py-3.5">
        <div>
          <p className="text-xs font-semibold uppercase tracking-wide text-blue-700">
            Phạm vi dữ liệu phòng ban
          </p>
          <p className="text-sm font-bold text-slate-900 mt-0.5">
            {department.name} ({department.code})
          </p>
          <p className="text-xs text-slate-600">
            Chỉ hiển thị nhân sự, HDV, Tour và đợt khởi hành thuộc ban được phân công.
          </p>
        </div>
        <div className="flex items-center gap-2 shrink-0">
          <Link
            href="/department-head/departures"
            className="rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700 transition-colors"
          >
            Phân công HDV
          </Link>
          <button
            type="button"
            onClick={() =>
              pushToast("Đã làm mới dữ liệu mẫu", "Tổng quan hoạt động ban đã được cập nhật.", "SUCCESS")
            }
            className="rounded-xl border border-blue-200 bg-white px-3 py-2 text-xs font-semibold text-blue-700 hover:bg-blue-100/60"
          >
            Làm mới
          </button>
        </div>
      </div>

      {/* KPI Grid */}
      <section className="grid grid-cols-2 lg:grid-cols-4 gap-3 lg:gap-4">
        <div className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs">
          <p className="text-xs font-semibold text-slate-500 uppercase">Nhân sự ban</p>
          <p className="text-2xl font-bold text-slate-900 mt-1">{staff.length}</p>
          <p className="text-xs text-emerald-700 mt-1">{activeStaff} đang làm việc</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs">
          <p className="text-xs font-semibold text-slate-500 uppercase">Hướng dẫn viên</p>
          <p className="text-2xl font-bold text-slate-900 mt-1">{guides.length}</p>
          <p className="text-xs text-blue-700 mt-1">{readyGuides.length} sẵn sàng nhận tour</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs">
          <p className="text-xs font-semibold text-slate-500 uppercase">Đợt thiếu HDV</p>
          <p className="text-2xl font-bold text-red-600 mt-1">{missingDepartures.length}</p>
          <p className="text-xs text-slate-500 mt-1">Trên {departures.length} đợt đang theo dõi</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs">
          <p className="text-xs font-semibold text-slate-500 uppercase">Yêu cầu chờ xử lý</p>
          <p className="text-2xl font-bold text-amber-600 mt-1">{pendingRequests}</p>
          <p className="text-xs text-slate-500 mt-1">Cần kiểm tra trong ngày</p>
        </div>
      </section>

      {/* Main 2-column responsive layout */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-5">
        {/* Requests queue */}
        <section className="lg:col-span-2 rounded-2xl border border-slate-200 bg-white shadow-xs overflow-hidden">
          <div className="p-4 border-b border-slate-100 space-y-3">
            <div>
              <h2 className="text-base font-bold text-slate-900">Yêu cầu cần xử lý</h2>
              <p className="text-xs text-slate-500">
                Yêu cầu vượt quyền sẽ chuyển trạng thái Chờ phê duyệt lên Quản lý tổng.
              </p>
            </div>
            <div className="flex flex-wrap gap-1.5">
              {FILTER_OPTIONS.map((opt) => (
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
          </div>

          <div className="divide-y divide-slate-100">
            {visibleRequests.length === 0 ? (
              <p className="p-6 text-center text-sm text-slate-500">
                Không có yêu cầu nào thuộc bộ lọc này.
              </p>
            ) : (
              visibleRequests.map((req) => (
                <div key={req.code} className="p-4 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
                  <div className="space-y-1 min-w-0">
                    <div className="flex flex-wrap items-center gap-1.5">
                      <span className="text-xs font-bold text-blue-700">{req.code}</span>
                      <StatusBadge text={req.typeLabel} tone="INFO" />
                      <StatusBadge text={req.priorityLabel} tone={req.priorityTone} />
                      <StatusBadge text={req.statusLabel} tone={req.statusTone} />
                    </div>
                    <p className="text-sm font-semibold text-slate-900">{req.title}</p>
                    <p className="text-xs text-slate-600">{req.detail}</p>
                    <p className="text-[11px] text-slate-400">
                      {req.requestedBy} • {req.createdAt}
                    </p>
                  </div>

                  {req.statusKey === "CHO_XU_LY" && (
                    <div className="shrink-0">
                      {req.typeKey === "PHAN_CONG_HDV" ? (
                        <Link
                          href="/department-head/departures"
                          className="inline-flex items-center justify-center rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700 w-full sm:w-auto"
                        >
                          Chọn HDV
                        </Link>
                      ) : (
                        <button
                          type="button"
                          onClick={() => handleRequest(req.code)}
                          className="inline-flex items-center justify-center rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700 w-full sm:w-auto"
                        >
                          {req.requiresUpperApproval ? "Gửi phê duyệt" : "Xác nhận xử lý"}
                        </button>
                      )}
                    </div>
                  )}
                </div>
              ))
            )}
          </div>
        </section>

        {/* Right rail: Missing guide departures & ready guides */}
        <div className="space-y-5">
          <section className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs space-y-3">
            <div className="flex items-center justify-between">
              <h2 className="text-sm font-bold text-slate-900">Đợt sắp chạy thiếu HDV</h2>
              <Link href="/department-head/departures" className="text-xs font-semibold text-blue-600 hover:underline">
                Xem tất cả
              </Link>
            </div>
            {missingDepartures.length === 0 ? (
              <p className="text-xs text-emerald-700 bg-emerald-50 rounded-xl p-3">
                Tất cả đợt khởi hành đã có đề xuất hoặc HDV phụ trách.
              </p>
            ) : (
              <div className="space-y-2.5">
                {missingDepartures.map((dep) => (
                  <div key={dep.code} className="rounded-xl border border-slate-100 bg-slate-50 p-3">
                    <div className="flex items-center justify-between gap-2">
                      <span className="text-xs font-bold text-blue-700">{dep.code}</span>
                      <StatusBadge text={dep.assignmentLabel} tone={dep.assignmentTone} />
                    </div>
                    <p className="text-sm font-semibold text-slate-900 mt-1">{dep.tourName}</p>
                    <p className="text-xs text-slate-500 mt-0.5">
                      {dep.startDate} • Còn {dep.daysUntilStart} ngày • {dep.booked}/{dep.capacity} khách
                    </p>
                  </div>
                ))}
              </div>
            )}
          </section>

          <section className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs space-y-3">
            <div className="flex items-center justify-between">
              <h2 className="text-sm font-bold text-slate-900">HDV sẵn sàng</h2>
              <Link href="/department-head/guides" className="text-xs font-semibold text-blue-600 hover:underline">
                Danh sách HDV
              </Link>
            </div>
            <div className="space-y-2">
              {readyGuides.map((g) => (
                <div key={g.code} className="flex items-center justify-between rounded-xl border border-slate-100 bg-slate-50 p-3">
                  <div className="min-w-0">
                    <p className="text-sm font-semibold text-slate-900 truncate">{g.fullName}</p>
                    <p className="text-xs text-slate-500 truncate">
                      {g.languages} • {g.specialty}
                    </p>
                  </div>
                  <span className="text-xs font-bold text-amber-600 shrink-0 ml-2">
                    ★ {g.rating.toFixed(1)}
                  </span>
                </div>
              ))}
            </div>
          </section>
        </div>
      </div>
    </div>
  );
}
