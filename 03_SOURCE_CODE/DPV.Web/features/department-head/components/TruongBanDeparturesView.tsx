"use client";

import { useCallback, useState } from "react";
import { useTruongBanQuery } from "../hooks/useTruongBanQuery";
import { fetchDepartmentDepartures } from "../services/truong-ban.service";
import { TourStatusBadge, formatUtcDate } from "./TourStatusBadge";
import {
  TruongBanEmptyState,
  TruongBanErrorState,
  TruongBanLoadingSkeleton,
} from "./TruongBanStateViews";

const DEPARTURE_STATUS_OPTIONS = [
  { value: "", label: "Tất cả trạng thái" },
  { value: "MOI_TAO", label: "Mới tạo" },
  { value: "MO_DANG_KY", label: "Mở đăng ký" },
  { value: "DA_DAY", label: "Đã đầy" },
  { value: "DONG_DANG_KY", label: "Đóng đăng ký" },
  { value: "DA_KHOI_HANH", label: "Đã khởi hành" },
  { value: "DANG_DI", label: "Đang đi" },
  { value: "DA_HOAN_THANH", label: "Đã hoàn thành" },
  { value: "DA_HUY", label: "Đã hủy" },
];

export function TruongBanDeparturesView() {
  const [status, setStatus] = useState("");
  const [page, setPage] = useState(1);

  const fetcher = useCallback(
    (token: string) =>
      fetchDepartmentDepartures(token, {
        status: status || undefined,
        page,
        pageSize: 20,
      }),
    [page, status]
  );
  const { data, loading, error, reload } = useTruongBanQuery(
    fetcher,
    "Không thể tải danh sách đợt khởi hành."
  );

  return (
    <div className="dpv-fade-up space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-3 rounded-2xl border border-slate-200 bg-white p-4 shadow-2xs">
        <p className="text-sm text-slate-600">
          Tổng quan lịch khởi hành, sức chứa và tổng số booking trong phòng ban.
        </p>
        <select
          value={status}
          onChange={(e) => {
            setPage(1);
            setStatus(e.target.value);
          }}
          className="rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-sm text-slate-900 transition focus:border-blue-600 focus:outline-none"
        >
          {DEPARTURE_STATUS_OPTIONS.map((opt) => (
            <option key={opt.value} value={opt.value}>
              {opt.label}
            </option>
          ))}
        </select>
      </div>

      {loading ? (
        <TruongBanLoadingSkeleton label="Đang tải đợt khởi hành..." />
      ) : error ? (
        <TruongBanErrorState code={error.code} message={error.message} onRetry={reload} />
      ) : !data || data.items.length === 0 ? (
        <TruongBanEmptyState
          title="Chưa có đợt khởi hành nào"
          description="Chưa có đợt khởi hành nào thuộc các tour trong phạm vi phòng ban của bạn."
        />
      ) : (
        <div className="dpv-fade-up rounded-2xl border border-slate-200 bg-white overflow-hidden shadow-2xs">
          <div className="overflow-x-auto">
            <table className="min-w-full divide-y divide-slate-200 text-sm">
              <thead className="bg-slate-50 text-left text-xs font-semibold uppercase tracking-wider text-slate-500">
                <tr>
                  <th className="px-4 py-3">Mã đợt / Tour</th>
                  <th className="px-4 py-3">Thời gian</th>
                  <th className="px-4 py-3">Đã đặt / Sức chứa</th>
                  <th className="px-4 py-3">Còn trống</th>
                  <th className="px-4 py-3">Tổng Booking / Khách</th>
                  <th className="px-4 py-3">Trạng thái</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {data.items.map((dep) => (
                  <tr key={dep.departureId} className="dpv-row-hover">
                    <td className="px-4 py-3.5">
                      <p className="font-semibold text-slate-900">{dep.code}</p>
                      <p className="text-xs text-slate-500">
                        {dep.tourCode} — {dep.tourName}
                      </p>
                    </td>
                    <td className="px-4 py-3.5 text-slate-700">
                      {formatUtcDate(dep.startDateUtc)} → {formatUtcDate(dep.endDateUtc)}
                    </td>
                    <td className="px-4 py-3.5 font-medium text-slate-900">
                      {dep.bookedSeats} / {dep.capacity}
                    </td>
                    <td className="px-4 py-3.5 text-slate-700">{dep.availableSeats}</td>
                    <td className="px-4 py-3.5 text-slate-700">
                      {dep.bookingCount} booking ({dep.guestCount} khách)
                    </td>
                    <td className="px-4 py-3.5">
                      <TourStatusBadge status={dep.status} kind="departure" />
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
