"use client";

import Link from "next/link";
import { useCallback, useMemo, useState } from "react";
import { useTruongBanAuth } from "./TruongBanAuthContext";
import { useTruongBanQuery } from "../hooks/useTruongBanQuery";
import {
  fetchDepartmentDepartures,
  fetchDepartmentTours,
} from "../services/truong-ban.service";
import type { DepartmentDepartureSummary } from "../types/truong-ban.types";
import { DepartureStatusBadge, TourStatusBadge, formatUtcDate, formatVnd } from "./TourStatusBadge";
import {
  TruongBanEmptyState,
  TruongBanErrorState,
  TruongBanLoadingSkeleton,
} from "./TruongBanStateViews";
import { TruongBanDeparturePassengersModal } from "./TruongBanDeparturePassengersModal";
import { TruongBanProposalModal } from "./TruongBanProposalModal";

const STATUS_TABS = [
  { value: "", label: "Tất cả tour" },
  { value: "CONG_KHAI", label: "Đang mở bán" },
  { value: "CHO_DUYET", label: "Đang xin duyệt" },
  { value: "DA_DUYET", label: "Đã duyệt" },
  { value: "TU_CHOI", label: "Cần chỉnh sửa" },
  { value: "NGUNG_BAN", label: "Ngừng bán" },
];

function isTourApprovedForDepartures(status: string): boolean {
  return status === "DA_DUYET" || status === "CONG_KHAI";
}

function summarizeDeparturesByStatus(deps: DepartmentDepartureSummary[]) {
  const counts = {
    pending: 0,
    open: 0,
    running: 0,
    completed: 0,
    cancelled: 0,
  };
  for (const d of deps) {
    if (d.status === "MOI_TAO") counts.pending++;
    else if (d.status === "MO_DANG_KY" || d.status === "DA_DAY" || d.status === "DONG_DANG_KY") counts.open++;
    else if (d.status === "DA_KHOI_HANH" || d.status === "DANG_DI") counts.running++;
    else if (d.status === "DA_HOAN_THANH") counts.completed++;
    else if (d.status === "DA_HUY") counts.cancelled++;
  }
  return counts;
}

export function TruongBanToursView() {
  const { accessToken } = useTruongBanAuth();
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("");
  const [expandedTourIds, setExpandedTourIds] = useState<Record<string, boolean>>({});
  const [selectedDepartureId, setSelectedDepartureId] = useState<string | null>(null);
  const [proposalOpen, setProposalOpen] = useState(false);
  const [proposalTourId, setProposalTourId] = useState<string | null>(null);

  const fetcher = useCallback(
    async (token: string) => {
      const [toursRes, departuresRes] = await Promise.all([
        fetchDepartmentTours(token, {
          status: statusFilter || undefined,
          search: search.trim() || undefined,
          page: 1,
          pageSize: 50,
        }),
        fetchDepartmentDepartures(token, { page: 1, pageSize: 100 }),
      ]);
      return { tours: toursRes.items, departures: departuresRes.items };
    },
    [statusFilter, search]
  );

  const { data, loading, error, reload } = useTruongBanQuery(
    fetcher,
    "Không thể tải danh sách tour và đợt khởi hành của phòng ban."
  );

  const departuresByTourId = useMemo(() => {
    const map = new Map<string, DepartmentDepartureSummary[]>();
    for (const dep of data?.departures ?? []) {
      const list = map.get(dep.tourId) ?? [];
      list.push(dep);
      map.set(dep.tourId, list);
    }
    return map;
  }, [data?.departures]);

  const toggleExpand = (tourId: string) => {
    setExpandedTourIds((prev) => ({ ...prev, [tourId]: !prev[tourId] }));
  };

  const openProposalForTour = (tourId: string | null) => {
    setProposalTourId(tourId);
    setProposalOpen(true);
  };

  return (
    <div className="dpv-fade-up space-y-5">
      {/* Header & Proposal CTA */}
      <div className="dpv-card flex flex-wrap items-center justify-between gap-4 rounded-2xl border border-slate-200 bg-white px-5 py-4">
        <div>
          <h1 className="text-lg font-bold text-slate-900">Quản lý Tour & Đợt khởi hành của Ban</h1>
          <p className="mt-0.5 text-xs text-slate-500">
            Tour mới cần gửi Quản lý tổng / Admin duyệt trước. Sau khi tour đã được duyệt, Trưởng ban có quyền tự tạo và mở bán đợt khởi hành ngay mà không cần duyệt lại.
          </p>
        </div>
        <button
          type="button"
          onClick={() => openProposalForTour(null)}
          className="dpv-btn rounded-xl bg-blue-600 px-4 py-2.5 text-xs font-bold text-white shadow-xs hover:bg-blue-700 cursor-pointer"
        >
          + Đề xuất tour mới / Tạo đợt khởi hành
        </button>
      </div>

      {/* Filters */}
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex flex-wrap gap-1.5">
          {STATUS_TABS.map((tab) => (
            <button
              key={tab.value || "ALL"}
              type="button"
              onClick={() => setStatusFilter(tab.value)}
              className={`rounded-xl px-3 py-1.5 text-xs font-semibold transition cursor-pointer ${
                statusFilter === tab.value
                  ? "bg-slate-900 text-white"
                  : "border border-slate-200 bg-white text-slate-600 hover:bg-slate-50"
              }`}
            >
              {tab.label}
            </button>
          ))}
        </div>

        <input
          type="search"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          placeholder="Tìm theo mã hoặc tên tour..."
          className="w-full sm:w-64 rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-xs text-slate-900 focus:border-blue-500 focus:outline-none"
        />
      </div>

      {loading ? (
        <TruongBanLoadingSkeleton />
      ) : error ? (
        <TruongBanErrorState message={error.message} onRetry={reload} />
      ) : !data || data.tours.length === 0 ? (
        <TruongBanEmptyState
          title="Chưa có tour nào phù hợp bộ lọc"
          description="Bạn có thể gửi đề xuất mở tour mới hoặc thêm đợt khởi hành cho phòng ban."
        />
      ) : (
        <div className="space-y-4">
          {data.tours.map((tour) => {
            const deps = departuresByTourId.get(tour.tourId) ?? [];
            const stats = summarizeDeparturesByStatus(deps);
            const isExpanded = Boolean(expandedTourIds[tour.tourId]);

            return (
              <section
                key={tour.tourId}
                className="dpv-card overflow-hidden rounded-2xl border border-slate-200 bg-white"
              >
                {/* Level 1: Tour General Info Row */}
                <div
                  onClick={() => toggleExpand(tour.tourId)}
                  className="flex flex-wrap items-start justify-between gap-4 p-5 cursor-pointer hover:bg-slate-50/70 transition"
                >
                  <div className="min-w-0 flex-1 space-y-2">
                    <div className="flex flex-wrap items-center gap-2">
                      <span className="rounded bg-slate-100 px-2 py-0.5 font-mono text-xs font-bold text-slate-700">
                        {tour.code}
                      </span>
                      <h2 className="text-base font-bold text-slate-900">{tour.name}</h2>
                      <TourStatusBadge status={tour.status} />
                    </div>

                    <div className="flex flex-wrap items-center gap-x-4 gap-y-1 text-xs text-slate-600">
                      <span>Loại: <strong>{tour.tourTypeName}</strong></span>
                      <span>Thời lượng: <strong>{tour.days} ngày {tour.nights} đêm</strong></span>
                      <span>Người tạo: <strong>{tour.createdByName || "—"}</strong></span>
                      <span>
                        Giá tham khảo: <strong className="text-slate-900">{formatVnd(tour.adultPrice)}</strong>{" "}
                        <span className="text-slate-400">(giá thực tế theo từng đợt)</span>
                      </span>
                    </div>

                    {/* Departure status breakdown tags */}
                    <div className="flex flex-wrap items-center gap-1.5 pt-1 text-[11px] font-semibold">
                      <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-slate-700">
                        Tổng {deps.length} đợt
                      </span>
                      {stats.open > 0 ? (
                        <span className="rounded-full bg-emerald-50 border border-emerald-200 px-2.5 py-0.5 text-emerald-700">
                          {stats.open} đang mở bán
                        </span>
                      ) : null}
                      {stats.running > 0 ? (
                        <span className="rounded-full bg-indigo-50 border border-indigo-200 px-2.5 py-0.5 text-indigo-700">
                          {stats.running} đang đi tham quan
                        </span>
                      ) : null}
                      {stats.pending > 0 ? (
                        <span className="rounded-full bg-amber-50 border border-amber-200 px-2.5 py-0.5 text-amber-700">
                          {stats.pending} đang xin duyệt / chuẩn bị
                        </span>
                      ) : null}
                      {stats.completed > 0 ? (
                        <span className="rounded-full bg-slate-100 border border-slate-200 px-2.5 py-0.5 text-slate-600">
                          {stats.completed} đã kết thúc
                        </span>
                      ) : null}
                    </div>
                  </div>

                  <div
                    className="flex flex-wrap items-center gap-2 shrink-0"
                    onClick={(e) => e.stopPropagation()}
                  >
                    {isTourApprovedForDepartures(tour.status) ? (
                      <button
                        type="button"
                        onClick={() => openProposalForTour(tour.tourId)}
                        className="dpv-btn rounded-xl border border-emerald-200 bg-emerald-50 px-3 py-1.5 text-xs font-semibold text-emerald-700 hover:bg-emerald-100 cursor-pointer"
                      >
                        + Tạo đợt khởi hành
                      </button>
                    ) : null}
                    <Link
                      href={`/role/truong-ban/tours/${tour.tourId}`}
                      className="dpv-btn rounded-xl border border-slate-200 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                    >
                      Hồ sơ tour
                    </Link>
                    <button
                      type="button"
                      onClick={() => toggleExpand(tour.tourId)}
                      className="dpv-btn rounded-xl bg-slate-900 px-3 py-1.5 text-xs font-semibold text-white hover:bg-slate-800 cursor-pointer"
                    >
                      {isExpanded ? "Thu gọn đợt ▲" : `Xem ${deps.length} đợt ▼`}
                    </button>
                  </div>
                </div>

                {/* Level 2: Expandable Departures List */}
                {isExpanded ? (
                  <div className="border-t border-slate-200 bg-slate-50/70 px-5 py-4 space-y-3">
                    {deps.length === 0 ? (
                      <div className="flex flex-wrap items-center justify-between gap-2 rounded-xl border border-dashed border-slate-300 bg-white p-4 text-xs text-slate-600">
                        {isTourApprovedForDepartures(tour.status) ? (
                          <>
                            <span>Tour đã được duyệt và sẵn sàng mở bán. Bạn có thể tự tạo đợt khởi hành ngay mà không cần duyệt lại.</span>
                            <button
                              type="button"
                              onClick={() => openProposalForTour(tour.tourId)}
                              className="font-semibold text-emerald-700 hover:underline cursor-pointer"
                            >
                              + Tạo & mở bán đợt đầu tiên
                            </button>
                          </>
                        ) : tour.status === "CHO_DUYET" ? (
                          <span>
                            Tour đang chờ Quản lý tổng / Admin duyệt. Sau khi tour được duyệt, bạn có thể tự tạo đợt khởi hành ngay.
                          </span>
                        ) : (
                          <span>
                            Tour đang ở trạng thái <strong>{tour.status === "NGUNG_BAN" ? "Ngừng bán" : tour.status === "TU_CHOI" ? "Cần chỉnh sửa" : tour.status}</strong>, không thể tạo thêm đợt khởi hành.
                          </span>
                        )}
                      </div>
                    ) : (
                      <div className="grid grid-cols-1 gap-3 lg:grid-cols-2">
                        {deps.map((dep) => (
                          <div
                            key={dep.departureId}
                            className="dpv-row-hover flex flex-wrap items-center justify-between gap-3 rounded-xl border border-slate-200 bg-white p-4"
                          >
                            <div className="space-y-1">
                              <div className="flex items-center gap-2">
                                <span className="font-mono text-xs font-bold text-blue-700">
                                  {dep.code}
                                </span>
                                <DepartureStatusBadge status={dep.status} />
                              </div>
                              <p className="text-xs font-semibold text-slate-800">
                                {formatUtcDate(dep.startDateUtc)} → {formatUtcDate(dep.endDateUtc)}
                              </p>
                              <p className="text-xs text-slate-600">
                                Chỗ đã đặt: <strong>{dep.bookedSeats}/{dep.capacity}</strong> •{" "}
                                {dep.bookingCount} booking • {dep.guestCount} khách
                              </p>
                            </div>
                            <button
                              type="button"
                              onClick={() => setSelectedDepartureId(dep.departureId)}
                              className="dpv-btn rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700 cursor-pointer"
                            >
                              Xem khách & giá vé →
                            </button>
                          </div>
                        ))}
                      </div>
                    )}
                  </div>
                ) : null}
              </section>
            );
          })}
        </div>
      )}

      {/* Level 3: Departure Passengers & Ticket Prices Modal */}
      <TruongBanDeparturePassengersModal
        open={Boolean(selectedDepartureId)}
        departureId={selectedDepartureId}
        accessToken={accessToken}
        onClose={() => setSelectedDepartureId(null)}
      />

      {/* Proposal Modal */}
      <TruongBanProposalModal
        open={proposalOpen}
        accessToken={accessToken}
        existingTours={data?.tours ?? []}
        initialTourId={proposalTourId}
        onClose={() => setProposalOpen(false)}
        onSuccess={reload}
      />
    </div>
  );
}
