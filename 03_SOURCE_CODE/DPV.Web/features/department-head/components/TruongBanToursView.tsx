"use client";

import Link from "next/link";
import { useCallback, useState, type FormEvent } from "react";
import { useTruongBanQuery } from "../hooks/useTruongBanQuery";
import { fetchDepartmentTours } from "../services/truong-ban.service";
import { TourStatusBadge, formatUtcDate, formatVnd } from "./TourStatusBadge";
import {
  TruongBanEmptyState,
  TruongBanErrorState,
  TruongBanLoadingSkeleton,
} from "./TruongBanStateViews";

const FILTER_STATUSES = [
  { value: "", label: "Tất cả trạng thái" },
  { value: "CHO_DUYET", label: "Chờ duyệt" },
  { value: "DA_DUYET", label: "Đã duyệt" },
  { value: "TU_CHOI", label: "Yêu cầu chỉnh sửa" },
  { value: "CONG_KHAI", label: "Công khai" },
  { value: "NGUNG_BAN", label: "Ngừng bán" },
];

export function TruongBanToursView() {
  const [status, setStatus] = useState("");
  const [searchInput, setSearchInput] = useState("");
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);

  const fetcher = useCallback(
    (token: string) =>
      fetchDepartmentTours(token, {
        status: status || undefined,
        search: search || undefined,
        page,
        pageSize: 20,
      }),
    [page, search, status]
  );
  const { data, loading, error, reload } = useTruongBanQuery(
    fetcher,
    "Không thể tải danh sách tour phòng ban."
  );

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    setPage(1);
    setSearch(searchInput.trim());
  };

  return (
    <div className="dpv-fade-up space-y-5">
      <form
        onSubmit={handleSubmit}
        className="flex flex-wrap items-center gap-3 rounded-2xl border border-slate-200 bg-white p-4 shadow-2xs"
      >
        <input
          type="search"
          value={searchInput}
          onChange={(e) => setSearchInput(e.target.value)}
          placeholder="Tìm theo mã hoặc tên tour..."
          className="flex-1 min-w-[200px] rounded-xl border border-slate-300 px-3.5 py-2 text-sm text-slate-900 transition focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-100"
        />
        <select
          value={status}
          onChange={(e) => {
            setPage(1);
            setStatus(e.target.value);
          }}
          className="rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-sm text-slate-900 transition focus:border-blue-600 focus:outline-none"
        >
          {FILTER_STATUSES.map((opt) => (
            <option key={opt.value} value={opt.value}>
              {opt.label}
            </option>
          ))}
        </select>
        <button
          type="submit"
          className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 cursor-pointer"
        >
          Lọc
        </button>
      </form>

      {loading ? (
        <TruongBanLoadingSkeleton label="Đang tải danh sách tour..." />
      ) : error ? (
        <TruongBanErrorState code={error.code} message={error.message} onRetry={reload} />
      ) : !data || data.items.length === 0 ? (
        <TruongBanEmptyState
          title="Chưa có tour nào phù hợp"
          description="Không tìm thấy tour nào trong phạm vi phòng ban với bộ lọc hiện tại."
        />
      ) : (
        <div className="dpv-fade-up rounded-2xl border border-slate-200 bg-white overflow-hidden shadow-2xs">
          <div className="overflow-x-auto">
            <table className="min-w-full divide-y divide-slate-200 text-sm">
              <thead className="bg-slate-50 text-left text-xs font-semibold uppercase tracking-wider text-slate-500">
                <tr>
                  <th className="px-4 py-3">Mã / Tên tour</th>
                  <th className="px-4 py-3">Thời lượng</th>
                  <th className="px-4 py-3">Giá người lớn</th>
                  <th className="px-4 py-3">Số đợt</th>
                  <th className="px-4 py-3">Ngày tạo</th>
                  <th className="px-4 py-3">Trạng thái</th>
                  <th className="px-4 py-3 text-right">Chi tiết</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {data.items.map((tour) => (
                  <tr key={tour.tourId} className="dpv-row-hover">
                    <td className="px-4 py-3.5">
                      <p className="font-semibold text-slate-900">{tour.name}</p>
                      <p className="text-xs text-slate-500">
                        {tour.code} · {tour.departmentName}
                      </p>
                    </td>
                    <td className="px-4 py-3.5 text-slate-700">
                      {tour.days}N{tour.nights}Đ
                    </td>
                    <td className="px-4 py-3.5 font-medium text-slate-900">
                      {formatVnd(tour.adultPrice)}
                    </td>
                    <td className="px-4 py-3.5 text-slate-700">{tour.activeDepartureCount}</td>
                    <td className="px-4 py-3.5 text-slate-600">{formatUtcDate(tour.createdAtUtc)}</td>
                    <td className="px-4 py-3.5">
                      <TourStatusBadge status={tour.status} />
                    </td>
                    <td className="px-4 py-3.5 text-right">
                      <Link
                        href={`/role/truong-ban/tours/${tour.tourId}`}
                        className="dpv-btn inline-flex items-center rounded-lg border border-blue-200 bg-blue-50 px-2.5 py-1 text-xs font-semibold text-blue-700 hover:bg-blue-100"
                      >
                        Mở
                      </Link>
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
