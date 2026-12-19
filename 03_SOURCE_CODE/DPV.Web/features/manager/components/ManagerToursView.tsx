"use client";

import Link from "next/link";
import { useCallback, useState } from "react";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { useToast } from "@/components/ui/DpvToast";
import { AuthApiError } from "@/lib/api/auth-client";
import { useDebouncedValue, useManagerQuery } from "../hooks/useManagerQuery";
import { useManagerAuth } from "./ManagerAuthContext";
import {
  createManagerTour,
  fetchManagerLookups,
  fetchManagerTours,
  uploadManagerTourImage,
} from "../services/manager.service";
import { ManagerStatusBadge, formatVnd } from "./ManagerStatusBadge";
import {
  ManagerCoverImageField,
  TOUR_IMAGE_ACCEPT,
  validateTourImageFile,
} from "./ManagerCoverImageField";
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
  const [coverUploading, setCoverUploading] = useState(false);
  const [uploadingGalleryIdx, setUploadingGalleryIdx] = useState<number | null>(null);
  const [imageDrafts, setImageDrafts] = useState<
    Array<{ url: string; title: string; caption: string; placement: string }>
  >([]);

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

  const handleGalleryUpload = async (idx: number, file: File | null) => {
    if (!file) return;
    const validationError = validateTourImageFile(file);
    if (validationError) {
      showToast({ variant: "error", title: validationError });
      return;
    }
    setUploadingGalleryIdx(idx);
    try {
      const uploadedUrl = await uploadManagerTourImage(accessToken, file);
      setImageDrafts((prev) =>
        prev.map((item, i) => (i === idx ? { ...item, url: uploadedUrl } : item))
      );
      showToast({ variant: "success", title: "Đã tải ảnh minh họa lên thành công." });
    } catch (err) {
      if (err instanceof AuthApiError && err.status === 403) {
        reportForbidden(err.message);
        return;
      }
      showToast({
        variant: "error",
        title: err instanceof AuthApiError ? err.message : "Không thể tải ảnh minh họa.",
      });
    } finally {
      setUploadingGalleryIdx(null);
    }
  };

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    try {
      const uploadedImages = imageDrafts
        .map((item, idx) => ({
          url: item.url.trim(),
          title: item.title.trim() || null,
          caption: item.caption.trim() || null,
          placement: item.placement,
          order: idx + 1,
        }))
        .filter((item) => item.url);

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
        coverImageUrl: coverImageUrl.trim() || null,
        images: uploadedImages,
        places: [],
      });
      showToast({ variant: "success", title: "Đã tạo tour nháp mới." });
      setCreateOpen(false);
      setCode("");
      setName("");
      setShortDescription("");
      setCoverImageUrl("");
      setImageDrafts([]);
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
                      <div className="flex items-center gap-3">
                        <div className="h-12 w-18 shrink-0 overflow-hidden rounded-lg">
                          <TourMediaImage
                            src={tour.coverImageUrl}
                            alt={tour.name}
                            fallbackTitle={tour.name}
                          />
                        </div>
                        <div>
                          <Link
                            href={`/role/quan-ly-tong/tours/${tour.tourId}`}
                            className="font-semibold text-slate-900 hover:text-blue-600 transition"
                          >
                            {tour.name}
                          </Link>
                          <p className="text-xs text-slate-500">
                            {tour.code} · {tour.tourTypeName}
                          </p>
                        </div>
                      </div>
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
            <ManagerCoverImageField
              value={coverImageUrl}
              onChange={setCoverImageUrl}
              previewAlt={name || "Ảnh bìa tour mới"}
              onUploadingChange={setCoverUploading}
            />
            <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-3.5 space-y-2.5">
              <div className="flex items-center justify-between gap-2">
                <div>
                  <p className="text-xs font-bold text-slate-800">Bộ ảnh minh họa nhiều vị trí</p>
                  <p className="text-[11px] text-slate-500">Hỗ trợ tải ảnh trực tiếp lên Backend hoặc dán URL theo vị trí hiển thị.</p>
                </div>
                <button
                  type="button"
                  onClick={() =>
                    setImageDrafts((prev) => [
                      ...prev,
                      { url: "", title: "", caption: "", placement: "GALLERY" },
                    ])
                  }
                  className="dpv-btn rounded-lg border border-slate-300 bg-white px-2.5 py-1 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
                >
                  + Thêm ảnh
                </button>
              </div>
              {imageDrafts.map((img, idx) => (
                <div key={`mgr-img-${idx}`} className="grid gap-2 rounded-lg border border-slate-200 bg-white p-2.5 sm:grid-cols-[1fr_1fr_140px_auto]">
                  <input
                    placeholder="URL ảnh (hoặc tải file bên dưới)"
                    value={img.url}
                    onChange={(e) =>
                      setImageDrafts((prev) =>
                        prev.map((item, i) => (i === idx ? { ...item, url: e.target.value } : item))
                      )
                    }
                    className="rounded-lg border border-slate-300 px-2.5 py-1.5 text-xs"
                  />
                  <input
                    placeholder="Tiêu đề ảnh"
                    value={img.title}
                    onChange={(e) =>
                      setImageDrafts((prev) =>
                        prev.map((item, i) => (i === idx ? { ...item, title: e.target.value } : item))
                      )
                    }
                    className="rounded-lg border border-slate-300 px-2.5 py-1.5 text-xs"
                  />
                  <select
                    value={img.placement}
                    onChange={(e) =>
                      setImageDrafts((prev) =>
                        prev.map((item, i) => (i === idx ? { ...item, placement: e.target.value } : item))
                      )
                    }
                    className="rounded-lg border border-slate-300 bg-white px-2 py-1.5 text-xs"
                  >
                    <option value="GALLERY">Thư viện</option>
                    <option value="GIOI_THIEU">Giới thiệu</option>
                    <option value="DIEM_DEN">Điểm đến</option>
                    <option value="LICH_TRINH">Lịch trình</option>
                  </select>
                  <button
                    type="button"
                    onClick={() => setImageDrafts((prev) => prev.filter((_, i) => i !== idx))}
                    className="dpv-btn text-xs font-semibold text-rose-700 cursor-pointer"
                  >
                    Gỡ
                  </button>
                  <div className="flex flex-wrap items-center gap-2 sm:col-span-4">
                    <label className="dpv-btn inline-flex items-center gap-1.5 rounded-lg border border-blue-200 bg-blue-50 px-2.5 py-1 text-[11px] font-semibold text-blue-700 hover:bg-blue-100 cursor-pointer">
                      {uploadingGalleryIdx === idx ? "Đang tải lên..." : "Tải file ảnh lên"}
                      <input
                        type="file"
                        accept={TOUR_IMAGE_ACCEPT}
                        disabled={uploadingGalleryIdx !== null}
                        onChange={(e) => {
                          const file = e.target.files?.[0] ?? null;
                          e.target.value = "";
                          void handleGalleryUpload(idx, file);
                        }}
                        className="hidden"
                      />
                    </label>
                    {img.url ? (
                      <span className="truncate text-[11px] text-emerald-700 max-w-xs" title={img.url}>
                        {img.url}
                      </span>
                    ) : null}
                  </div>
                </div>
              ))}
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
                disabled={submitting || coverUploading || uploadingGalleryIdx !== null}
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
