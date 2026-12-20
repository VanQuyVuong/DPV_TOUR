"use client";

import Link from "next/link";
import { useCallback, useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { AuthApiError } from "@/lib/api/auth-client";
import { useDebouncedValue, useManagerQuery } from "../hooks/useManagerQuery";
import { useManagerAuth } from "./ManagerAuthContext";
import {
  createManagerDeparture,
  fetchManagerDepartures,
  fetchManagerTours,
} from "../services/manager.service";
import { ManagerStatusBadge, formatUtcDate, formatVnd } from "./ManagerStatusBadge";
import {
  ManagerEmptyState,
  ManagerErrorState,
  ManagerLoadingSkeleton,
  ManagerModalOverlay,
  ManagerPaginationBar,
} from "./ManagerStateViews";

export function ManagerDeparturesView() {
  const { accessToken, reportForbidden } = useManagerAuth();
  const { showToast } = useToast();

  const [search, setSearch] = useState("");
  const debouncedSearch = useDebouncedValue(search, 250);
  const [statusFilter, setStatusFilter] = useState("");
  const [tourFilter, setTourFilter] = useState("");
  const [fromDateFilter, setFromDateFilter] = useState("");
  const [toDateFilter, setToDateFilter] = useState("");
  const [page, setPage] = useState(1);
  const [createOpen, setCreateOpen] = useState(false);
  const [submitting, setSubmitting] = useState(false);

  const [tourId, setTourId] = useState("");
  const [code, setCode] = useState("");
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [maxCapacity, setMaxCapacity] = useState(20);
  const [adultPrice, setAdultPrice] = useState("2990000");
  const [childPrice, setChildPrice] = useState("1990000");
  const [initialStatus, setInitialStatus] = useState<"MOI_TAO" | "MO_DANG_KY">("MO_DANG_KY");

  const fetcher = useCallback(
    (token: string) =>
      fetchManagerDepartures(token, {
        search: debouncedSearch.trim(),
        status: statusFilter,
        tourId: tourFilter,
        fromDate: fromDateFilter ? `${fromDateFilter}T00:00:00Z` : undefined,
        toDate: toDateFilter ? `${toDateFilter}T23:59:59Z` : undefined,
        page,
        pageSize: 20,
      }),
    [debouncedSearch, statusFilter, tourFilter, fromDateFilter, toDateFilter, page]
  );
  const { data, loading, isFetching, error, reload } = useManagerQuery(
    fetcher,
    "Không thể tải danh sách đợt khởi hành."
  );

  const toursFetcher = useCallback(
    (token: string) => fetchManagerTours(token, { page: 1, pageSize: 100 }),
    []
  );
  const { data: toursData } = useManagerQuery(toursFetcher, "Không thể tải danh sách tour.");

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    try {
      await createManagerDeparture(accessToken, {
        tourId,
        code,
        startDateUtc: new Date(`${startDate}T00:00:00Z`).toISOString(),
        endDateUtc: new Date(`${endDate}T23:59:59Z`).toISOString(),
        maxCapacity: Number(maxCapacity),
        adultPrice: Number(adultPrice),
        childPrice: childPrice ? Number(childPrice) : null,
        infantPrice: null,
        status: initialStatus,
      });
      showToast({ variant: "success", title: "Đã tạo đợt khởi hành mới." });
      setCreateOpen(false);
      setCode("");
      reload();
    } catch (err) {
      if (err instanceof AuthApiError && err.status === 403) {
        reportForbidden(err.message);
        return;
      }
      showToast({
        variant: "error",
        title: err instanceof AuthApiError ? err.message : "Không thể tạo đợt khởi hành.",
      });
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="dpv-fade-up space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <p className="text-sm text-slate-600">
          Quản lý lịch khởi hành, giá, sức chứa (<strong>so_cho_da_dat</strong> do Backend quản lý nguyên tử),{" "}
          <strong>LICH_TRINH</strong> và phân công <strong>HDV</strong>.
        </p>
        <button
          type="button"
          onClick={() => setCreateOpen(true)}
          className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 shadow-xs cursor-pointer"
        >
          + Tạo đợt khởi hành
        </button>
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-4 flex flex-wrap gap-3">
        <input
          type="text"
          value={search}
          onChange={(e) => {
            setSearch(e.target.value);
            setPage(1);
          }}
          placeholder="Tìm theo mã đợt, mã tour hoặc tên tour..."
          className="flex-1 min-w-[200px] rounded-xl border border-slate-300 px-3.5 py-2 text-sm outline-none focus:border-blue-500"
        />
        <select
          value={tourFilter}
          onChange={(e) => {
            setTourFilter(e.target.value);
            setPage(1);
          }}
          className="rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-sm max-w-[260px]"
        >
          <option value="">Tất cả tour</option>
          {(toursData?.items ?? []).map((t) => (
            <option key={t.tourId} value={t.tourId}>
              {t.code} — {t.name}
            </option>
          ))}
        </select>
        <select
          value={statusFilter}
          onChange={(e) => {
            setStatusFilter(e.target.value);
            setPage(1);
          }}
          className="rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-sm"
        >
          <option value="">Tất cả trạng thái</option>
          <option value="MOI_TAO">Mới tạo</option>
          <option value="MO_DANG_KY">Mở đăng ký</option>
          <option value="DA_DAY">Đã đầy</option>
          <option value="DONG_DANG_KY">Đóng đăng ký</option>
          <option value="DA_KHOI_HANH">Đã khởi hành</option>
          <option value="DANG_DI">Đang đi</option>
          <option value="DA_HOAN_THANH">Đã hoàn thành</option>
          <option value="DA_HUY">Đã hủy</option>
        </select>
        <input
          type="date"
          value={fromDateFilter}
          onChange={(e) => {
            setFromDateFilter(e.target.value);
            setPage(1);
          }}
          title="Khởi hành từ ngày"
          className="rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
        />
        <input
          type="date"
          value={toDateFilter}
          onChange={(e) => {
            setToDateFilter(e.target.value);
            setPage(1);
          }}
          title="Khởi hành đến ngày"
          className="rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
        />
        <button
          type="button"
          onClick={reload}
          className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50 cursor-pointer"
        >
          Làm mới
        </button>
      </div>

      {loading ? (
        <ManagerLoadingSkeleton />
      ) : error ? (
        <ManagerErrorState message={error.message} onRetry={reload} />
      ) : !data || data.items.length === 0 ? (
        <ManagerEmptyState
          title="Chưa có đợt khởi hành nào"
          description="Nhấn “+ Tạo đợt khởi hành” để mở lịch bán tour."
        />
      ) : (
        <div className={`overflow-hidden rounded-2xl border border-slate-200 bg-white transition-opacity ${isFetching ? "opacity-70" : ""}`}>
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="border-b border-slate-200 bg-slate-50 text-xs font-semibold uppercase tracking-wide text-slate-500">
                <tr>
                  <th className="px-4 py-3">Mã đợt / Tour</th>
                  <th className="px-4 py-3">Thời gian</th>
                  <th className="px-4 py-3">Chỗ (Đã đặt / Tối đa)</th>
                  <th className="px-4 py-3">Giá người lớn</th>
                  <th className="px-4 py-3">HDV</th>
                  <th className="px-4 py-3">Trạng thái</th>
                  <th className="px-4 py-3 text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {data.items.map((dep) => (
                  <tr key={dep.departureId} className="dpv-row-hover">
                    <td className="px-4 py-3.5">
                      <Link
                        href={`/role/quan-ly-tong/departures/${dep.departureId}`}
                        className="font-semibold text-slate-900 hover:text-blue-600 transition"
                      >
                        {dep.code}
                      </Link>
                      <p className="text-xs text-slate-500">
                        {dep.tourCode} — {dep.tourName}
                      </p>
                    </td>
                    <td className="px-4 py-3.5 text-slate-700 whitespace-nowrap">
                      {formatUtcDate(dep.startDateUtc)} → {formatUtcDate(dep.endDateUtc)}
                    </td>
                    <td className="px-4 py-3.5 font-medium text-slate-900 whitespace-nowrap">
                      {dep.bookedSeats} / {dep.maxCapacity}
                    </td>
                    <td className="px-4 py-3.5 text-slate-700 whitespace-nowrap">
                      {formatVnd(dep.adultPrice)}
                    </td>
                    <td className="px-4 py-3.5 text-slate-700">{dep.activeGuideCount}</td>
                    <td className="px-4 py-3.5">
                      <ManagerStatusBadge status={dep.status} kind="departure" />
                    </td>
                    <td className="px-4 py-3.5 text-right whitespace-nowrap">
                      <Link
                        href={`/role/quan-ly-tong/departures/${dep.departureId}`}
                        className="dpv-btn inline-block rounded-lg border border-blue-200 bg-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-100"
                      >
                        Điều phối
                      </Link>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <ManagerPaginationBar
            page={data.page}
            totalPages={data.totalPages}
            totalCount={data.totalCount}
            itemLabel="đợt khởi hành"
            onPageChange={setPage}
          />
        </div>
      )}

      {createOpen ? (
        <ManagerModalOverlay>
          <form
            onSubmit={handleCreate}
            className="dpv-scale-in my-auto w-full max-w-xl max-h-[calc(100dvh-2rem)] overflow-y-auto rounded-2xl border border-slate-200 bg-white p-6 shadow-xl space-y-4"
          >
            <h2 className="text-lg font-bold text-slate-900">Tạo đợt khởi hành mới</h2>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <div className="sm:col-span-2">
                <label className="block text-xs font-semibold text-slate-700 mb-1">Tour *</label>
                <select
                  required
                  value={tourId}
                  onChange={(e) => setTourId(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                >
                  <option value="">-- Chọn sản phẩm tour --</option>
                  {(toursData?.items ?? []).map((t) => (
                    <option key={t.tourId} value={t.tourId}>
                      {t.code} — {t.name} ({t.status})
                    </option>
                  ))}
                </select>
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Mã đợt *</label>
                <input
                  required
                  value={code}
                  onChange={(e) => setCode(e.target.value)}
                  placeholder="VD: DOT-2026-DN01"
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Trạng thái ban đầu</label>
                <select
                  value={initialStatus}
                  onChange={(e) => setInitialStatus(e.target.value as "MOI_TAO" | "MO_DANG_KY")}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                >
                  <option value="MOI_TAO">Mới tạo (MOI_TAO)</option>
                  <option value="MO_DANG_KY">Mở đăng ký (MO_DANG_KY)</option>
                </select>
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Ngày khởi hành *</label>
                <input
                  required
                  type="date"
                  value={startDate}
                  onChange={(e) => setStartDate(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Ngày kết thúc *</label>
                <input
                  required
                  type="date"
                  value={endDate}
                  onChange={(e) => setEndDate(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Sức chứa tối đa *</label>
                <input
                  required
                  type="number"
                  min={1}
                  max={500}
                  value={maxCapacity}
                  onChange={(e) => setMaxCapacity(Number(e.target.value))}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Giá người lớn (VND) *</label>
                <input
                  required
                  type="number"
                  min={1}
                  value={adultPrice}
                  onChange={(e) => setAdultPrice(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div className="sm:col-span-2">
                <label className="block text-xs font-semibold text-slate-700 mb-1">Giá trẻ em (VND)</label>
                <input
                  type="number"
                  min={0}
                  value={childPrice}
                  onChange={(e) => setChildPrice(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
            </div>
            <div className="flex justify-end gap-2 pt-2">
              <button
                type="button"
                onClick={() => setCreateOpen(false)}
                className="dpv-btn rounded-xl border border-slate-300 px-4 py-2 text-sm font-semibold text-slate-700 cursor-pointer"
              >
                Hủy
              </button>
              <button
                type="submit"
                disabled={submitting}
                className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer"
              >
                {submitting ? "Đang tạo..." : "Tạo đợt khởi hành"}
              </button>
            </div>
          </form>
        </ManagerModalOverlay>
      ) : null}
    </div>
  );
}
