"use client";

import Link from "next/link";
import { useCallback, useState, type FormEvent } from "react";
import { useTruongBanQuery } from "../hooks/useTruongBanQuery";
import { fetchTourReviewQueue } from "../services/truong-ban.service";
import { TourStatusBadge, formatUtcDate, formatVnd } from "./TourStatusBadge";
import {
  TruongBanEmptyState,
  TruongBanErrorState,
  TruongBanLoadingSkeleton,
} from "./TruongBanStateViews";

export function TruongBanReviewQueueView() {
  const [searchInput, setSearchInput] = useState("");
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);

  const fetcher = useCallback(
    (token: string) => fetchTourReviewQueue(token, { search, page, pageSize: 20 }),
    [page, search]
  );
  const { data, loading, error, reload } = useTruongBanQuery(
    fetcher,
    "Không thể tải hàng chờ duyệt tour."
  );

  const handleSearchSubmit = (e: FormEvent) => {
    e.preventDefault();
    setPage(1);
    setSearch(searchInput.trim());
  };

  return (
    <div className="dpv-fade-up space-y-5">
      <form
        onSubmit={handleSearchSubmit}
        className="flex flex-wrap items-center gap-3 rounded-2xl border border-slate-200 bg-white p-4 shadow-2xs"
      >
        <input
          type="search"
          value={searchInput}
          onChange={(e) => setSearchInput(e.target.value)}
          placeholder="Tìm theo mã tour hoặc tên tour..."
          className="flex-1 min-w-[220px] rounded-xl border border-slate-300 px-3.5 py-2 text-sm text-slate-900 transition focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-100"
        />
        <button
          type="submit"
          className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 cursor-pointer"
        >
          Tìm kiếm
        </button>
        {search ? (
          <button
            type="button"
            onClick={() => {
              setSearchInput("");
              setSearch("");
              setPage(1);
            }}
            className="dpv-btn rounded-xl border border-slate-300 px-3.5 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50 cursor-pointer"
          >
            Xóa lọc
          </button>
        ) : null}
      </form>

      {loading ? (
        <TruongBanLoadingSkeleton label="Đang tải hàng chờ duyệt..." />
      ) : error ? (
        <TruongBanErrorState code={error.code} message={error.message} onRetry={reload} />
      ) : !data || data.items.length === 0 ? (
        <TruongBanEmptyState
          title="Hàng chờ duyệt đang trống"
          description="Không có sản phẩm tour nào đang chờ duyệt trong phạm vi phòng ban của bạn."
        />
      ) : (
        <div className="dpv-fade-up rounded-2xl border border-slate-200 bg-white overflow-hidden shadow-2xs">
          <div className="overflow-x-auto">
            <table className="min-w-full divide-y divide-slate-200 text-sm">
              <thead className="bg-slate-50 text-left text-xs font-semibold uppercase tracking-wider text-slate-500">
                <tr>
                  <th className="px-4 py-3">Mã / Tên tour</th>
                  <th className="px-4 py-3">Loại / Thời lượng</th>
                  <th className="px-4 py-3">Giá người lớn</th>
                  <th className="px-4 py-3">Người tạo / Ngày tạo</th>
                  <th className="px-4 py-3">Trạng thái</th>
                  <th className="px-4 py-3 text-right">Thao tác</th>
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
                      <p>{tour.tourTypeName}</p>
                      <p className="text-xs text-slate-500">
                        {tour.days} ngày {tour.nights} đêm
                      </p>
                    </td>
                    <td className="px-4 py-3.5 font-medium text-slate-900">
                      {formatVnd(tour.adultPrice)}
                    </td>
                    <td className="px-4 py-3.5 text-slate-700">
                      <p>{tour.createdByName || "—"}</p>
                      <p className="text-xs text-slate-500">{formatUtcDate(tour.createdAtUtc, true)}</p>
                    </td>
                    <td className="px-4 py-3.5">
                      <TourStatusBadge status={tour.status} />
                    </td>
                    <td className="px-4 py-3.5 text-right">
                      <Link
                        href={`/role/truong-ban/tours/${tour.tourId}`}
                        className="dpv-btn inline-flex items-center rounded-lg bg-blue-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-blue-700"
                      >
                        Xem chi tiết
                      </Link>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {data.totalPages > 1 ? (
            <div className="flex items-center justify-between border-t border-slate-200 px-4 py-3 text-xs text-slate-600">
              <span>
                Trang {data.page} / {data.totalPages} (Tổng {data.totalCount} tour)
              </span>
              <div className="flex gap-2">
                <button
                  type="button"
                  disabled={page <= 1}
                  onClick={() => setPage((p) => Math.max(1, p - 1))}
                  className="dpv-btn rounded-lg border border-slate-300 px-3 py-1 font-medium hover:bg-slate-50 disabled:opacity-40 cursor-pointer"
                >
                  Trước
                </button>
                <button
                  type="button"
                  disabled={page >= data.totalPages}
                  onClick={() => setPage((p) => p + 1)}
                  className="dpv-btn rounded-lg border border-slate-300 px-3 py-1 font-medium hover:bg-slate-50 disabled:opacity-40 cursor-pointer"
                >
                  Sau
                </button>
              </div>
            </div>
          ) : null}
        </div>
      )}
    </div>
  );
}
