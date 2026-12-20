"use client";

import Link from "next/link";
import { useCallback, useState } from "react";
import { TourMediaGallery } from "@/components/ui/TourMediaGallery";
import { TourStructuredContentView } from "@/components/ui/TourStructuredContentView";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { useToast } from "@/components/ui/DpvToast";
import { AuthApiError } from "@/lib/api/auth-client";
import { useManagerQuery } from "../hooks/useManagerQuery";
import { useManagerAuth } from "./ManagerAuthContext";
import {
  fetchManagerLookups,
  fetchManagerTourDetail,
  triggerManagerTourAction,
  updateManagerTour,
  uploadManagerTourImage,
} from "../services/manager.service";
import {
  ManagerStatusBadge,
  formatUtcDate,
  formatVnd,
  translateAuditAction,
} from "./ManagerStatusBadge";
import { ManagerErrorState, ManagerLoadingSkeleton } from "./ManagerStateViews";

export function ManagerTourDetailView({ tourId }: { tourId: string }) {
  const { accessToken, reportForbidden } = useManagerAuth();
  const { showToast } = useToast();

  const [busyAction, setBusyAction] = useState<string | null>(null);
  const [editMode, setEditMode] = useState(false);

  const [name, setName] = useState("");
  const [shortDescription, setShortDescription] = useState("");
  const [description, setDescription] = useState("");
  const [days, setDays] = useState(1);
  const [nights, setNights] = useState(0);
  const [adultPrice, setAdultPrice] = useState("");
  const [childPrice, setChildPrice] = useState("");
  const [infantPrice, setInfantPrice] = useState("");
  const [minGuests, setMinGuests] = useState(1);
  const [maxGuests, setMaxGuests] = useState("");
  const [departmentId, setDepartmentId] = useState("");
  const [tourTypeId, setTourTypeId] = useState("");
  const [coverImageUrl, setCoverImageUrl] = useState("");
  const [coverFile, setCoverFile] = useState<File | null>(null);
  const [imageDrafts, setImageDrafts] = useState<
    Array<{ url: string; title: string; caption: string; placement: string; file: File | null }>
  >([]);
  const [selectedPlaceIds, setSelectedPlaceIds] = useState<string[]>([]);

  const fetcher = useCallback(
    (token: string) => fetchManagerTourDetail(token, tourId),
    [tourId]
  );
  const { data: tour, loading, error, reload } = useManagerQuery(
    fetcher,
    "Không thể tải chi tiết sản phẩm tour."
  );

  const lookupsFetcher = useCallback((token: string) => fetchManagerLookups(token), []);
  const { data: lookups } = useManagerQuery(lookupsFetcher, "Không thể tải danh mục.");

  const toggleEditMode = () => {
    if (!editMode && tour) {
      setName(tour.name);
      setShortDescription(tour.shortDescription ?? "");
      setDescription(tour.description ?? "");
      setDays(tour.days);
      setNights(tour.nights);
      setAdultPrice(String(tour.adultPrice));
      setChildPrice(tour.childPrice != null ? String(tour.childPrice) : "");
      setInfantPrice(tour.infantPrice != null ? String(tour.infantPrice) : "");
      setMinGuests(tour.minGuests);
      setMaxGuests(tour.maxGuests != null ? String(tour.maxGuests) : "");
      setDepartmentId(tour.departmentId);
      setTourTypeId(tour.tourTypeId);
      setCoverImageUrl(tour.coverImageUrl ?? "");
      setCoverFile(null);
      setImageDrafts(
        (tour.images ?? []).map((img) => ({
          url: img.url,
          title: img.title ?? "",
          caption: img.caption ?? "",
          placement: img.placement || "GALLERY",
          file: null,
        }))
      );
      setSelectedPlaceIds(tour.places.map((p) => p.placeId));
    }
    setEditMode((v) => !v);
  };

  const handleAction = async (
    action: "submit" | "approve" | "reject" | "publish" | "discontinue" | "return-to-draft"
  ) => {
    let reason: string | undefined;
    if (action === "reject") {
      const entered = window.prompt(
        "Nhập lý do từ chối / yêu cầu chỉnh sửa tour (tối thiểu 10 ký tự):",
        ""
      );
      if (entered === null) return;
      if (entered.trim().length < 10) {
        showToast({ variant: "error", title: "Lý do từ chối phải có ít nhất 10 ký tự." });
        return;
      }
      reason = entered.trim();
    }
    setBusyAction(action);
    try {
      const res = await triggerManagerTourAction(accessToken, tourId, action, reason);
      showToast({ variant: "success", title: res.message });
      reload();
    } catch (err) {
      if (err instanceof AuthApiError && err.status === 403) {
        reportForbidden(err.message);
        return;
      }
      showToast({
        variant: "error",
        title: err instanceof AuthApiError ? err.message : "Thao tác không thành công.",
      });
    } finally {
      setBusyAction(null);
    }
  };

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!tour) return;
    setBusyAction("save");
    try {
      const resolvedCoverUrl = coverFile
        ? await uploadManagerTourImage(accessToken, coverFile)
        : coverImageUrl.trim() || null;
      const uploadedImages = (
        await Promise.all(
          imageDrafts.map(async (item, idx) => ({
            url: item.file
              ? await uploadManagerTourImage(accessToken, item.file)
              : item.url.trim(),
            title: item.title.trim() || null,
            caption: item.caption.trim() || null,
            placement: item.placement,
            order: idx + 1,
          }))
        )
      ).filter((item) => item.url);

      await updateManagerTour(accessToken, tour.tourId, {
        name,
        shortDescription: shortDescription || null,
        description: description || null,
        days: Number(days),
        nights: Number(nights),
        adultPrice: Number(adultPrice),
        childPrice: childPrice ? Number(childPrice) : null,
        infantPrice: infantPrice ? Number(infantPrice) : null,
        minGuests: Number(minGuests),
        maxGuests: maxGuests ? Number(maxGuests) : null,
        departmentId,
        tourTypeId,
        coverImageUrl: resolvedCoverUrl,
        images: uploadedImages,
        places: selectedPlaceIds.map((pid, idx) => ({
          placeId: pid,
          order: idx + 1,
          note: null,
        })),
      });
      showToast({ variant: "success", title: "Đã cập nhật sản phẩm tour." });
      setEditMode(false);
      setCoverFile(null);
      reload();
    } catch (err) {
      if (err instanceof AuthApiError && err.status === 403) {
        reportForbidden(err.message);
        return;
      }
      showToast({
        variant: "error",
        title: err instanceof AuthApiError ? err.message : "Không thể cập nhật tour.",
      });
    } finally {
      setBusyAction(null);
    }
  };

  const togglePlace = (placeId: string) => {
    setSelectedPlaceIds((prev) =>
      prev.includes(placeId) ? prev.filter((id) => id !== placeId) : [...prev, placeId]
    );
  };

  if (loading) return <ManagerLoadingSkeleton />;
  if (error) return <ManagerErrorState message={error.message} onRetry={reload} />;
  if (!tour) return null;

  const canEdit = tour.allowedActions.includes("EDIT");
  const canSubmit = tour.allowedActions.includes("SUBMIT_FOR_REVIEW");
  const canApprove = tour.allowedActions.includes("APPROVE");
  const canReject = tour.allowedActions.includes("REJECT");
  const canReturnDraft = tour.allowedActions.includes("RETURN_TO_DRAFT");
  const canPublish = tour.allowedActions.includes("PUBLISH");
  const canDiscontinue = tour.allowedActions.includes("DISCONTINUE");

  return (
    <div className="dpv-fade-up space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="space-y-1">
          <Link
            href="/role/quan-ly-tong/tours"
            className="text-xs font-semibold text-blue-600 hover:underline"
          >
            ← Quay lại danh sách tour
          </Link>
          <div className="flex flex-wrap items-center gap-2.5">
            <h2 className="text-xl font-bold text-slate-900">
              {tour.code} — {tour.name}
            </h2>
            <ManagerStatusBadge status={tour.status} kind="tour" />
          </div>
          <p className="text-xs text-slate-500">
            {tour.departmentName} · {tour.tourTypeName} · Tạo bởi {tour.createdByName} ngày{" "}
            {formatUtcDate(tour.createdAtUtc)}
          </p>
        </div>

        <div className="flex flex-wrap gap-2">
          {canEdit ? (
            <button
              type="button"
              onClick={toggleEditMode}
              className="dpv-btn rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
            >
              {editMode ? "Hủy chỉnh sửa" : "Chỉnh sửa nội dung"}
            </button>
          ) : null}
          {canReturnDraft ? (
            <button
              type="button"
              disabled={busyAction !== null}
              onClick={() => void handleAction("return-to-draft")}
              className="dpv-btn rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-60 cursor-pointer"
            >
              Đưa về Nháp
            </button>
          ) : null}
          {canSubmit ? (
            <button
              type="button"
              disabled={busyAction !== null}
              onClick={() => void handleAction("submit")}
              className="dpv-btn rounded-xl bg-amber-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-amber-700 disabled:opacity-60 cursor-pointer"
            >
              {busyAction === "submit" ? "Đang gửi..." : "Gửi chờ duyệt"}
            </button>
          ) : null}
          {canApprove ? (
            <button
              type="button"
              disabled={busyAction !== null}
              onClick={() => void handleAction("approve")}
              className="dpv-btn rounded-xl bg-emerald-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-emerald-700 disabled:opacity-60 cursor-pointer"
            >
              {busyAction === "approve" ? "Đang duyệt..." : "Duyệt tour"}
            </button>
          ) : null}
          {canReject ? (
            <button
              type="button"
              disabled={busyAction !== null}
              onClick={() => void handleAction("reject")}
              className="dpv-btn rounded-xl border border-rose-300 bg-rose-50 px-3.5 py-2 text-xs font-semibold text-rose-700 hover:bg-rose-100 disabled:opacity-60 cursor-pointer"
            >
              {busyAction === "reject" ? "Đang xử lý..." : "Từ chối / Yêu cầu sửa"}
            </button>
          ) : null}
          {canPublish ? (
            <button
              type="button"
              disabled={busyAction !== null}
              onClick={() => void handleAction("publish")}
              className="dpv-btn rounded-xl bg-emerald-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-emerald-700 disabled:opacity-60 cursor-pointer"
            >
              Công khai tour
            </button>
          ) : null}
          {canDiscontinue ? (
            <button
              type="button"
              disabled={busyAction !== null}
              onClick={() => void handleAction("discontinue")}
              className="dpv-btn rounded-xl bg-rose-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-rose-700 disabled:opacity-60 cursor-pointer"
            >
              Ngừng bán
            </button>
          ) : null}
        </div>
      </div>

      {tour.status === "TU_CHOI" && tour.rejectionReason ? (
        <div className="rounded-2xl border border-rose-200 bg-rose-50 px-5 py-4 text-rose-950">
          <p className="text-xs font-bold uppercase tracking-wider">
            Yêu cầu chỉnh sửa từ Trưởng ban {tour.reviewerName ? `(${tour.reviewerName})` : ""}
          </p>
          <p className="mt-1 text-sm">{tour.rejectionReason}</p>
        </div>
      ) : null}

      {tour.status === "CHO_DUYET" ? (
        <div className="rounded-2xl border border-amber-200 bg-amber-50 px-5 py-4 text-amber-950">
          <p className="text-sm font-medium">
            Tour đang chờ <strong>Trưởng ban</strong> phê duyệt (TB-04). Bạn không thể chỉnh sửa nội dung khi ở trạng thái <code>CHO_DUYET</code>.
          </p>
        </div>
      ) : null}

      {editMode ? (
        <form
          onSubmit={handleSave}
          className="dpv-scale-in rounded-2xl border border-slate-200 bg-white p-6 space-y-4"
        >
          <h3 className="text-base font-bold text-slate-900">Cập nhật thông tin tour</h3>
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
            <div className="sm:col-span-2">
              <label className="block text-xs font-semibold text-slate-700 mb-1">Tên tour *</label>
              <input
                required
                value={name}
                onChange={(e) => setName(e.target.value)}
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Phòng ban *</label>
              <select
                required
                value={departmentId}
                onChange={(e) => setDepartmentId(e.target.value)}
                className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
              >
                {(lookups?.departments ?? []).map((d) => (
                  <option key={d.id} value={d.id}>
                    {d.name}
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
                value={nights}
                onChange={(e) => setNights(Number(e.target.value))}
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Giá người lớn *</label>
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
              <label className="block text-xs font-semibold text-slate-700 mb-1">Giá trẻ em</label>
              <input
                type="number"
                min={0}
                value={childPrice}
                onChange={(e) => setChildPrice(e.target.value)}
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Giá em bé</label>
              <input
                type="number"
                min={0}
                value={infantPrice}
                onChange={(e) => setInfantPrice(e.target.value)}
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
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">URL ảnh bìa</label>
              <input
                value={coverImageUrl}
                onChange={(e) => setCoverImageUrl(e.target.value)}
                placeholder="https://... hoặc /uploads/tours/..."
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Hoặc tải ảnh bìa mới (≤ 5MB)</label>
              <input
                type="file"
                accept="image/*"
                onChange={(e) => setCoverFile(e.target.files?.[0] ?? null)}
                className="w-full rounded-xl border border-slate-300 bg-white px-3 py-1.5 text-sm"
              />
              {coverFile ? (
                <p className="mt-1 text-xs text-emerald-700">Sẽ tải lên: {coverFile.name}</p>
              ) : null}
            </div>
          </div>

          {coverImageUrl && !coverFile ? (
            <div className="flex items-center gap-3 rounded-xl border border-slate-200 bg-slate-50 p-2.5">
              <div className="h-14 w-22 shrink-0 overflow-hidden rounded-lg">
                <TourMediaImage src={coverImageUrl} alt={name || "Ảnh bìa"} fallbackTitle={name || "Ảnh bìa"} />
              </div>
              <p className="text-xs text-slate-600 break-all">
                Ảnh bìa hiện tại: <strong className="text-slate-800">{coverImageUrl}</strong>
              </p>
            </div>
          ) : null}

          <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-4 space-y-3">
            <div className="flex items-center justify-between gap-2">
              <div>
                <p className="text-xs font-bold text-slate-800">Bộ ảnh minh họa ({imageDrafts.length})</p>
                <p className="text-[11px] text-slate-500">Chọn file tải lên Backend hoặc nhập URL và chọn vị trí hiển thị.</p>
              </div>
              <button
                type="button"
                onClick={() =>
                  setImageDrafts((prev) => [
                    ...prev,
                    { url: "", title: "", caption: "", placement: "GALLERY", file: null },
                  ])
                }
                className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
              >
                + Thêm ảnh
              </button>
            </div>
            {imageDrafts.map((img, idx) => (
              <div key={`mgr-edit-img-${idx}`} className="grid gap-2 rounded-lg border border-slate-200 bg-white p-3 sm:grid-cols-[1fr_1fr_150px_auto]">
                <input
                  placeholder="URL ảnh"
                  value={img.url}
                  onChange={(e) =>
                    setImageDrafts((prev) =>
                      prev.map((item, i) => (i === idx ? { ...item, url: e.target.value } : item))
                    )
                  }
                  className="rounded-lg border border-slate-300 px-2.5 py-1.5 text-xs"
                />
                <input
                  placeholder="Tiêu đề"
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
                <input
                  type="file"
                  accept="image/*"
                  onChange={(e) =>
                    setImageDrafts((prev) =>
                      prev.map((item, i) =>
                        i === idx ? { ...item, file: e.target.files?.[0] ?? null } : item
                      )
                    )
                  }
                  className="text-xs sm:col-span-4"
                />
                {img.file ? (
                  <p className="text-[11px] text-emerald-700 sm:col-span-4">Sẽ tải lên: {img.file.name}</p>
                ) : null}
              </div>
            ))}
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
            <label className="block text-xs font-semibold text-slate-700 mb-1">Mô tả chi tiết</label>
            <textarea
              rows={4}
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
            />
          </div>

          {(lookups?.places ?? []).length > 0 ? (
            <div>
              <p className="text-xs font-semibold text-slate-700 mb-2">
                Địa điểm trong tour ({selectedPlaceIds.length} đã chọn)
              </p>
              <div className="flex flex-wrap gap-2">
                {(lookups?.places ?? []).map((p) => {
                  const selected = selectedPlaceIds.includes(p.placeId);
                  return (
                    <button
                      key={p.placeId}
                      type="button"
                      onClick={() => togglePlace(p.placeId)}
                      className={`dpv-btn rounded-full border px-3 py-1 text-xs font-medium cursor-pointer ${
                        selected
                          ? "border-blue-600 bg-blue-600 text-white"
                          : "border-slate-300 bg-white text-slate-700 hover:bg-slate-50"
                      }`}
                    >
                      {p.placeName} {p.provinceName ? `(${p.provinceName})` : ""}
                    </button>
                  );
                })}
              </div>
            </div>
          ) : null}

          <div className="flex justify-end gap-2 pt-2">
            <button
              type="button"
              onClick={() => setEditMode(false)}
              className="dpv-btn rounded-xl border border-slate-300 px-4 py-2 text-sm font-semibold text-slate-700 cursor-pointer"
            >
              Hủy
            </button>
            <button
              type="submit"
              disabled={busyAction === "save"}
              className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer"
            >
              {busyAction === "save" ? "Đang lưu..." : "Lưu thay đổi"}
            </button>
          </div>
        </form>
      ) : null}

      <div className="grid grid-cols-1 gap-6 xl:grid-cols-3">
        <div className="xl:col-span-2 space-y-6">
          {(tour.coverImageUrl || tour.images.length > 0) ? (
            <section className="rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
              <h3 className="text-sm font-bold text-slate-900">Hình ảnh tour</h3>
              <TourMediaGallery
                title={tour.name}
                coverImageUrl={tour.coverImageUrl}
                images={tour.images}
              />
            </section>
          ) : null}

          <section className="rounded-2xl border border-slate-200 bg-white p-5 space-y-4">
            <h3 className="text-sm font-bold text-slate-900">Thông tin giá & quy mô</h3>
            <div className="grid grid-cols-2 sm:grid-cols-4 gap-4 text-sm">
              <div>
                <p className="text-xs text-slate-500">Thời lượng</p>
                <p className="font-semibold text-slate-900">{tour.days} ngày {tour.nights} đêm</p>
              </div>
              <div>
                <p className="text-xs text-slate-500">Người lớn</p>
                <p className="font-semibold text-slate-900">{formatVnd(tour.adultPrice)}</p>
              </div>
              <div>
                <p className="text-xs text-slate-500">Trẻ em</p>
                <p className="font-semibold text-slate-900">{formatVnd(tour.childPrice)}</p>
              </div>
              <div>
                <p className="text-xs text-slate-500">Số khách</p>
                <p className="font-semibold text-slate-900">
                  {tour.minGuests} – {tour.maxGuests ?? "Không giới hạn"}
                </p>
              </div>
            </div>
            {tour.shortDescription ? (
              <p className="text-sm text-slate-700">{tour.shortDescription}</p>
            ) : null}
            {tour.description ? (
              <TourStructuredContentView description={tour.description} />
            ) : null}
          </section>

          <section className="rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
            <div className="flex items-center justify-between">
              <h3 className="text-sm font-bold text-slate-900">
                Các đợt khởi hành ({tour.departures.length})
              </h3>
              <Link
                href="/role/quan-ly-tong/departures"
                className="text-xs font-semibold text-blue-600 hover:underline"
              >
                Quản lý đợt khởi hành
              </Link>
            </div>
            {tour.departures.length === 0 ? (
              <p className="text-sm text-slate-500">Chưa có đợt khởi hành nào cho tour này.</p>
            ) : (
              <div className="divide-y divide-slate-100">
                {tour.departures.map((d) => (
                  <div key={d.departureId} className="py-2.5 flex items-center justify-between gap-3">
                    <div>
                      <Link
                        href={`/role/quan-ly-tong/departures/${d.departureId}`}
                        className="text-sm font-semibold text-slate-900 hover:text-blue-600"
                      >
                        {d.code}
                      </Link>
                      <p className="text-xs text-slate-500">
                        {formatUtcDate(d.startDateUtc)} → {formatUtcDate(d.endDateUtc)} · Chỗ:{" "}
                        {d.bookedSeats}/{d.maxCapacity} · {formatVnd(d.adultPrice)}
                      </p>
                    </div>
                    <ManagerStatusBadge status={d.status} kind="departure" />
                  </div>
                ))}
              </div>
            )}
          </section>
        </div>

        <div className="space-y-6">
          <section className="rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
            <h3 className="text-sm font-bold text-slate-900">Địa điểm ({tour.places.length})</h3>
            {tour.places.length === 0 ? (
              <p className="text-sm text-slate-500">Chưa gắn địa điểm.</p>
            ) : (
              <ol className="space-y-2 text-sm">
                {tour.places.map((p) => (
                  <li key={p.placeId} className="rounded-xl bg-slate-50 border border-slate-200 px-3 py-2">
                    <span className="font-semibold text-blue-700 mr-1.5">#{p.order}</span>
                    <span className="font-medium text-slate-900">{p.placeName}</span>
                    {p.provinceName ? (
                      <span className="text-xs text-slate-500 ml-1">({p.provinceName})</span>
                    ) : null}
                  </li>
                ))}
              </ol>
            )}
          </section>

          <section className="rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
            <h3 className="text-sm font-bold text-slate-900">Lịch sử duyệt & thao tác</h3>
            {tour.history.length === 0 ? (
              <p className="text-sm text-slate-500">Chưa có nhật ký.</p>
            ) : (
              <div className="space-y-3">
                {tour.history.map((h) => (
                  <div key={h.auditLogId} className="border-l-2 border-blue-200 pl-3 text-xs space-y-0.5">
                    <p className="font-semibold text-slate-900">{translateAuditAction(h.action)}</p>
                    <p className="text-slate-500">
                      {h.actorName || "Hệ thống"} · {formatUtcDate(h.occurredAtUtc, true)}
                    </p>
                    {h.previousStatus || h.newStatus ? (
                      <p className="text-slate-600">
                        {h.previousStatus ?? "—"} → <strong>{h.newStatus ?? "—"}</strong>
                      </p>
                    ) : null}
                    {h.reason ? <p className="text-rose-700">Lý do: {h.reason}</p> : null}
                  </div>
                ))}
              </div>
            )}
          </section>
        </div>
      </div>
    </div>
  );
}
