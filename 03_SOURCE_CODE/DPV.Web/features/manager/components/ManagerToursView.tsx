"use client";

import Link from "next/link";
import { useCallback, useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { AuthApiError } from "@/lib/api/auth-client";
import { useDebouncedValue, useManagerQuery } from "../hooks/useManagerQuery";
import { useManagerAuth } from "./ManagerAuthContext";
import {
  createManagerTour,
  fetchManagerLookups,
  fetchManagerTours,
} from "../services/manager.service";
import { ManagerStatusBadge, formatVnd } from "./ManagerStatusBadge";
import {
  ManagerEmptyState,
  ManagerErrorState,
  ManagerLoadingSkeleton,
  ManagerModalOverlay,
  ManagerPaginationBar,
} from "./ManagerStateViews";

export function ManagerToursView() {
  const { accessToken, reportForbidden } = useManagerAuth();
  const { showToast } = useToast();

  const [search, setSearch] = useState("");
  const debouncedSearch = useDebouncedValue(search, 250);
  const [statusFilter, setStatusFilter] = useState("");
  const [departmentFilter, setDepartmentFilter] = useState("");
  const [tourTypeFilter, setTourTypeFilter] = useState("");
  const [page, setPage] = useState(1);
  const [createOpen, setCreateOpen] = useState(false);
  const [submitting, setSubmitting] = useState(false);

  const [code, setCode] = useState("");
  const [name, setName] = useState("");
  const [shortDescription, setShortDescription] = useState("");
  const [days, setDays] = useState(3);
  const [nights, setNights] = useState(2);
  const [adultPrice, setAdultPrice] = useState("2990000");
  const [childPrice, setChildPrice] = useState("1990000");
  const [minGuests, setMinGuests] = useState(1);
  const [maxGuests, setMaxGuests] = useState("20");
  const [departmentId, setDepartmentId] = useState("");
  const [tourTypeId, setTourTypeId] = useState("");
  const [coverImageUrl, setCoverImageUrl] = useState("");

  const fetcher = useCallback(
    (token: string) =>
      fetchManagerTours(token, {
        search: debouncedSearch.trim(),
        status: statusFilter,
        departmentId: departmentFilter,
        tourTypeId: tourTypeFilter,
        page,
        pageSize: 20,
      }),
    [debouncedSearch, statusFilter, departmentFilter, tourTypeFilter, page]
  );
  const { data, loading, isFetching, error, reload } = useManagerQuery(fetcher, "Không thể tải danh sách tour.");

  const lookupsFetcher = useCallback((token: string) => fetchManagerLookups(token), []);
  const { data: lookups } = useManagerQuery(lookupsFetcher, "Không thể tải danh mục.");

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    try {
      await createManagerTour(accessToken, {
        code,
        name,
        shortDescription: shortDescription || null,
        description: null,
        days: Number(days),
        nights: Number(nights),
        adultPrice: Number(adultPrice),
        childPrice: childPrice ? Number(childPrice) : null,
        infantPrice: null,
        minGuests: Number(minGuests),
        maxGuests: maxGuests ? Number(maxGuests) : null,
        departmentId,
        tourTypeId,
        coverImageUrl: coverImageUrl || null,
        images: [],
        places: [],
      });
      showToast({ variant: "success", title: "Đã tạo tour nháp mới." });
      setCreateOpen(false);
      setCode("");
      setName("");
      setShortDescription("");
      setCoverImageUrl("");
      reload();
    } catch (err) {
      if (err instanceof AuthApiError && err.status === 403) {
        reportForbidden(err.message);
        return;
      }
      showToast({
        variant: "error",
        title: err instanceof AuthApiError ? err.message : "Không thể tạo tour mới.",
      });
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="dpv-fade-up space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <p className="text-sm text-slate-600">
          Tạo, chỉnh sửa và gửi duyệt sản phẩm tour sang Trưởng ban (<strong>NHAP → CHO_DUYET → DA_DUYET → CONG_KHAI</strong>).
        </p>
        <button
          type="button"
          onClick={() => setCreateOpen(true)}
          className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 shadow-xs cursor-pointer"
        >
          + Tạo tour mới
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
          placeholder="Tìm theo mã tour, tên tour hoặc mô tả..."
          className="flex-1 min-w-[200px] rounded-xl border border-slate-300 px-3.5 py-2 text-sm outline-none focus:border-blue-500"
        />
        <select
          value={departmentFilter}
          onChange={(e) => {
            setDepartmentFilter(e.target.value);
            setPage(1);
          }}
          className="rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-sm"
        >
          <option value="">Tất cả phòng ban</option>
          {(lookups?.departments ?? []).map((d) => (
            <option key={d.id} value={d.id}>
              {d.name}
            </option>
          ))}
        </select>
        <select
          value={tourTypeFilter}
          onChange={(e) => {
            setTourTypeFilter(e.target.value);
            setPage(1);
          }}
          className="rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-sm"
        >
          <option value="">Tất cả loại tour</option>
          {(lookups?.tourTypes ?? []).map((t) => (
            <option key={t.id} value={t.id}>
              {t.name}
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
          <option value="NHAP">Nháp</option>
          <option value="CHO_DUYET">Chờ duyệt</option>
          <option value="DA_DUYET">Đã duyệt</option>
          <option value="TU_CHOI">Yêu cầu sửa</option>
          <option value="CONG_KHAI">Công khai</option>
          <option value="NGUNG_BAN">Ngừng bán</option>
        </select>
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
          title="Chưa có sản phẩm tour phù hợp"
          description="Thay đổi bộ lọc hoặc nhấn “+ Tạo tour mới”."
        />
      ) : (
        <div className={`overflow-hidden rounded-2xl border border-slate-200 bg-white transition-opacity ${isFetching ? "opacity-70" : ""}`}>
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="border-b border-slate-200 bg-slate-50 text-xs font-semibold uppercase tracking-wide text-slate-500">
                <tr>
                  <th className="px-4 py-3">Mã / Tên tour</th>
                  <th className="px-4 py-3">Phòng ban</th>
                  <th className="px-4 py-3">Thời lượng</th>
                  <th className="px-4 py-3">Giá người lớn</th>
                  <th className="px-4 py-3">Đợt</th>
                  <th className="px-4 py-3">Trạng thái</th>
                  <th className="px-4 py-3 text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {data.items.map((tour) => (
                  <tr key={tour.tourId} className="dpv-row-hover">
                    <td className="px-4 py-3.5">
                      <Link
                        href={`/role/quan-ly-tong/tours/${tour.tourId}`}
                        className="font-semibold text-slate-900 hover:text-blue-600 transition"
                      >
                        {tour.name}
                      </Link>
                      <p className="text-xs text-slate-500">
                        {tour.code} · {tour.tourTypeName}
                      </p>
                    </td>
                    <td className="px-4 py-3.5 text-slate-700">{tour.departmentName}</td>
                    <td className="px-4 py-3.5 text-slate-700 whitespace-nowrap">
                      {tour.days}N{tour.nights}Đ
                    </td>
                    <td className="px-4 py-3.5 font-medium text-slate-900 whitespace-nowrap">
                      {formatVnd(tour.adultPrice)}
                    </td>
                    <td className="px-4 py-3.5 text-slate-700">{tour.departureCount}</td>
                    <td className="px-4 py-3.5">
                      <ManagerStatusBadge status={tour.status} kind="tour" />
                    </td>
                    <td className="px-4 py-3.5 text-right whitespace-nowrap">
                      <Link
                        href={`/role/quan-ly-tong/tours/${tour.tourId}`}
                        className="dpv-btn inline-block rounded-lg border border-blue-200 bg-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-100"
                      >
                        Chi tiết & Thao tác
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
            itemLabel="sản phẩm tour"
            onPageChange={setPage}
          />
        </div>
      )}

      {createOpen ? (
        <ManagerModalOverlay>
          <form
            onSubmit={handleCreate}
            className="dpv-scale-in my-auto w-full max-w-2xl max-h-[calc(100dvh-2rem)] overflow-y-auto rounded-2xl border border-slate-200 bg-white p-6 shadow-xl space-y-4"
          >
            <h2 className="text-lg font-bold text-slate-900">Tạo sản phẩm tour mới (NHAP)</h2>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Mã tour *</label>
                <input
                  required
                  value={code}
                  onChange={(e) => setCode(e.target.value)}
                  placeholder="VD: TOUR-DANANG-3N2D"
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Tên tour *</label>
                <input
                  required
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                  placeholder="VD: Đà Nẵng - Hội An - Bà Nà Hills"
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Phòng ban phụ trách *</label>
                <select
                  required
                  value={departmentId}
                  onChange={(e) => setDepartmentId(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                >
                  <option value="">-- Chọn phòng ban --</option>
                  {(lookups?.departments ?? []).map((d) => (
                    <option key={d.id} value={d.id}>
                      {d.name} ({d.code})
                    </option>
                  ))}
                </select>
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Loại tour *</label>
                <select
                  required
                  value={tourTypeId}
                  onChange={(e) => setTourTypeId(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                >
                  <option value="">-- Chọn loại tour --</option>
                  {(lookups?.tourTypes ?? []).map((t) => (
                    <option key={t.id} value={t.id}>
                      {t.name}
                    </option>
                  ))}
                </select>
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Số ngày *</label>
                <input
                  required
                  type="number"
                  min={1}
                  max={60}
                  value={days}
                  onChange={(e) => setDays(Number(e.target.value))}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Số đêm *</label>
                <input
                  required
                  type="number"
                  min={0}
                  max={60}
                  value={nights}
                  onChange={(e) => setNights(Number(e.target.value))}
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
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Giá trẻ em (VND)</label>
                <input
                  type="number"
                  min={0}
                  value={childPrice}
                  onChange={(e) => setChildPrice(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Khách tối thiểu *</label>
                <input
                  required
                  type="number"
                  min={1}
                  value={minGuests}
                  onChange={(e) => setMinGuests(Number(e.target.value))}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Khách tối đa</label>
                <input
                  type="number"
                  min={1}
                  value={maxGuests}
                  onChange={(e) => setMaxGuests(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Mô tả ngắn</label>
              <textarea
                rows={2}
                value={shortDescription}
                onChange={(e) => setShortDescription(e.target.value)}
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">URL ảnh bìa (tùy chọn)</label>
              <input
                value={coverImageUrl}
                onChange={(e) => setCoverImageUrl(e.target.value)}
                placeholder="https://... hoặc /media/..."
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div className="flex justify-end gap-2 pt-2">
              <button
                type="button"
                onClick={() => setCreateOpen(false)}
                className="dpv-btn rounded-xl border border-slate-300 px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
              >
                Hủy
              </button>
              <button
                type="submit"
                disabled={submitting}
                className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer"
              >
                {submitting ? "Đang tạo..." : "Tạo tour nháp"}
              </button>
            </div>
          </form>
        </ManagerModalOverlay>
      ) : null}
    </div>
  );
}
