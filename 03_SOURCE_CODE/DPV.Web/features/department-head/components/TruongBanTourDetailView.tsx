"use client";

import Link from "next/link";
import { useCallback, useState } from "react";
import { useRouter } from "next/navigation";
import { TourMediaGallery } from "@/components/ui/TourMediaGallery";
import { useToast } from "@/components/ui/DpvToast";
import { AuthApiError, clearAuthSession } from "@/lib/api/auth-client";
import { useTruongBanQuery } from "../hooks/useTruongBanQuery";
import {
  approveTourReview,
  fetchTourReviewDetail,
  requestTourChanges,
} from "../services/truong-ban.service";
import { RequestTourChangesDialog } from "./RequestTourChangesDialog";
import { useTruongBanAuth } from "./TruongBanAuthContext";
import { TourStatusBadge, formatUtcDate, formatVnd } from "./TourStatusBadge";
import { TruongBanErrorState, TruongBanLoadingSkeleton } from "./TruongBanStateViews";

export function TruongBanTourDetailView({ tourId }: { tourId: string }) {
  const router = useRouter();
  const { showToast } = useToast();
  const { accessToken, reportForbidden } = useTruongBanAuth();
  const fetcher = useCallback((token: string) => fetchTourReviewDetail(token, tourId), [tourId]);
  const { data: detail, loading, error, reload: loadDetail } = useTruongBanQuery(
    fetcher,
    "Không thể tải thông tin chi tiết tour."
  );

  const [actionBusy, setActionBusy] = useState(false);
  const [banner, setBanner] = useState<{ tone: "success" | "error"; text: string } | null>(null);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [dialogServerError, setDialogServerError] = useState<string | null>(null);
  const [dialogFieldError, setDialogFieldError] = useState<string | null>(null);

  const handleApprove = async () => {
    if (!detail) return;
    setActionBusy(true);
    setBanner(null);
    try {
      const res = await approveTourReview(accessToken, detail.tourId);
      setBanner({ tone: "success", text: res.message });
      showToast({
        variant: "success",
        title: "Đã duyệt chương trình tour",
        description: res.message,
      });
      loadDetail();
    } catch (err) {
      if (err instanceof AuthApiError) {
        if (err.status === 401) {
          clearAuthSession();
          router.replace("/auth/login");
          return;
        }
        if (err.status === 403 && err.code !== "DEPARTMENT_SCOPE_NOT_ASSIGNED") {
          reportForbidden(err.message);
          return;
        }
        setBanner({ tone: "error", text: err.message });
        showToast({ variant: "error", title: "Không thể duyệt tour", description: err.message });
        if (err.status === 409) {
          loadDetail();
        }
      } else {
        setBanner({ tone: "error", text: "Không thể duyệt tour. Vui lòng thử lại." });
        showToast({ variant: "error", title: "Không thể duyệt tour" });
      }
    } finally {
      setActionBusy(false);
    }
  };

  const handleRequestChanges = async (reason: string) => {
    if (!detail) return;
    setActionBusy(true);
    setDialogServerError(null);
    setDialogFieldError(null);
    try {
      const res = await requestTourChanges(accessToken, detail.tourId, reason);
      setDialogOpen(false);
      setBanner({ tone: "success", text: res.message });
      showToast({
        variant: "info",
        title: "Đã gửi yêu cầu chỉnh sửa",
        description: res.message,
      });
      loadDetail();
    } catch (err) {
      if (err instanceof AuthApiError) {
        if (err.status === 401) {
          clearAuthSession();
          router.replace("/auth/login");
          return;
        }
        if (err.status === 403 && err.code !== "DEPARTMENT_SCOPE_NOT_ASSIGNED") {
          setDialogOpen(false);
          reportForbidden(err.message);
          return;
        }
        const reasonErr = err.fieldErrors?.reason?.[0] ?? null;
        setDialogFieldError(reasonErr);
        setDialogServerError(err.message);
        if (err.status === 409) {
          loadDetail();
        }
      } else {
        setDialogServerError("Không thể gửi yêu cầu chỉnh sửa.");
      }
    } finally {
      setActionBusy(false);
    }
  };

  if (loading) return <TruongBanLoadingSkeleton label="Đang tải chi tiết tour..." />;
  if (error) return <TruongBanErrorState code={error.code} message={error.message} onRetry={loadDetail} />;
  if (!detail) return null;

  const canApprove = detail.allowedActions.includes("APPROVE");
  const canRequestChanges = detail.allowedActions.includes("REQUEST_CHANGES");

  return (
    <div className="dpv-fade-up space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <Link
          href="/role/truong-ban/review-queue"
          className="dpv-btn inline-flex items-center gap-1 rounded-xl border border-slate-200 bg-white px-3.5 py-2 text-sm font-semibold text-slate-600 hover:bg-slate-50 hover:text-slate-900"
        >
          ← Quay lại hàng chờ duyệt
        </Link>
        <div className="flex flex-wrap items-center gap-2.5">
          {canRequestChanges ? (
            <button
              type="button"
              disabled={actionBusy}
              onClick={() => {
                setDialogServerError(null);
                setDialogFieldError(null);
                setDialogOpen(true);
              }}
              className="dpv-btn rounded-xl border border-rose-300 bg-white px-4 py-2 text-sm font-semibold text-rose-700 hover:bg-rose-50 cursor-pointer disabled:opacity-50"
            >
              Yêu cầu chỉnh sửa
            </button>
          ) : null}
          {canApprove ? (
            <button
              type="button"
              disabled={actionBusy}
              onClick={handleApprove}
              className="dpv-btn rounded-xl bg-emerald-600 px-4 py-2 text-sm font-semibold text-white hover:bg-emerald-700 shadow-xs cursor-pointer disabled:opacity-50"
            >
              {actionBusy ? "Đang xử lý..." : "Duyệt tour"}
            </button>
          ) : null}
        </div>
      </div>

      {banner ? (
        <div
          className={`dpv-fade-in rounded-2xl border px-4 py-3 text-sm font-medium ${
            banner.tone === "success"
              ? "border-emerald-200 bg-emerald-50 text-emerald-900"
              : "border-rose-200 bg-rose-50 text-rose-900"
          }`}
        >
          {banner.text}
        </div>
      ) : null}

      <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-6 space-y-4">
        <div className="flex flex-wrap items-start justify-between gap-4">
          <div>
            <p className="text-xs font-semibold uppercase tracking-wider text-slate-500">
              {detail.code} · {detail.departmentName}
            </p>
            <h2 className="mt-1 text-xl font-bold text-slate-900">{detail.name}</h2>
          </div>
          <TourStatusBadge status={detail.status} />
        </div>

        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4 border-t border-slate-100 pt-4 text-sm">
          <div>
            <p className="text-xs text-slate-500">Loại tour</p>
            <p className="font-semibold text-slate-900">{detail.tourTypeName}</p>
          </div>
          <div>
            <p className="text-xs text-slate-500">Thời lượng</p>
            <p className="font-semibold text-slate-900">
              {detail.days} ngày {detail.nights} đêm
            </p>
          </div>
          <div>
            <p className="text-xs text-slate-500">Số khách</p>
            <p className="font-semibold text-slate-900">
              Tối thiểu {detail.minGuests}
              {detail.maxGuests ? ` · Tối đa ${detail.maxGuests}` : ""}
            </p>
          </div>
          <div>
            <p className="text-xs text-slate-500">Người tạo / Ngày tạo</p>
            <p className="font-semibold text-slate-900">{detail.createdByName || "—"}</p>
            <p className="text-xs text-slate-500">{formatUtcDate(detail.createdAtUtc, true)}</p>
          </div>
        </div>

        <div className="grid grid-cols-1 gap-4 sm:grid-cols-3 border-t border-slate-100 pt-4 text-sm">
          <div>
            <p className="text-xs text-slate-500">Giá người lớn</p>
            <p className="font-semibold text-slate-900">{formatVnd(detail.adultPrice)}</p>
          </div>
          <div>
            <p className="text-xs text-slate-500">Giá trẻ em</p>
            <p className="font-semibold text-slate-900">{formatVnd(detail.childPrice)}</p>
          </div>
          <div>
            <p className="text-xs text-slate-500">Giá em bé</p>
            <p className="font-semibold text-slate-900">{formatVnd(detail.infantPrice)}</p>
          </div>
        </div>

        {detail.shortDescription ? (
          <div className="border-t border-slate-100 pt-4">
            <p className="text-xs font-semibold uppercase tracking-wider text-slate-500">Mô tả ngắn</p>
            <p className="mt-1 text-sm text-slate-700 leading-relaxed">{detail.shortDescription}</p>
          </div>
        ) : null}

        {detail.description ? (
          <div className="border-t border-slate-100 pt-4">
            <p className="text-xs font-semibold uppercase tracking-wider text-slate-500">Mô tả chi tiết</p>
            <p className="mt-1 whitespace-pre-line text-sm text-slate-700 leading-relaxed">
              {detail.description}
            </p>
          </div>
        ) : null}

        {detail.lastReview.rejectionReason ? (
          <div className="rounded-xl border border-rose-200 bg-rose-50 p-4 text-sm text-rose-900">
            <p className="font-semibold">Lý do yêu cầu chỉnh sửa gần nhất</p>
            <p className="mt-1">{detail.lastReview.rejectionReason}</p>
            <p className="mt-1 text-xs opacity-80">
              {detail.lastReview.reviewerName ?? "Trưởng ban"} ·{" "}
              {formatUtcDate(detail.lastReview.reviewedAtUtc, true)}
            </p>
          </div>
        ) : null}
      </section>

      <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
        <div className="flex flex-wrap items-center justify-between gap-2">
          <h3 className="text-base font-bold text-slate-900">
            Hình ảnh minh họa & ảnh bìa tour
          </h3>
          <span className="text-xs text-slate-500">
            Nhấn vào ảnh bất kỳ để phóng to kiểm tra trước khi duyệt
          </span>
        </div>
        <TourMediaGallery
          title={detail.name}
          coverImageUrl={detail.coverImageUrl}
          images={detail.images}
          emptyLabel="Quản lý tổng chưa đính kèm ảnh bìa hoặc bộ ảnh cho tour này."
        />
      </section>

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-2">
        <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
          <h3 className="text-base font-bold text-slate-900">Điểm đến ({detail.places.length})</h3>
          {detail.places.length === 0 ? (
            <p className="text-sm text-slate-500">Chưa có điểm đến nào được gắn cho tour này.</p>
          ) : (
            <ol className="space-y-2 text-sm">
              {detail.places.map((place) => (
                <li key={`${place.placeId}-${place.order}`} className="dpv-row-hover rounded-xl bg-slate-50 px-3.5 py-2.5">
                  <p className="font-semibold text-slate-900">
                    {place.order}. {place.placeName}
                    {place.provinceName ? ` (${place.provinceName})` : ""}
                  </p>
                  {place.note ? <p className="text-xs text-slate-600 mt-0.5">{place.note}</p> : null}
                </li>
              ))}
            </ol>
          )}
        </section>

        <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
          <h3 className="text-base font-bold text-slate-900">
            Lịch sử duyệt ({detail.reviewHistory.length})
          </h3>
          {detail.reviewHistory.length === 0 ? (
            <p className="text-sm text-slate-500">Chưa có nhật ký duyệt nào cho tour này.</p>
          ) : (
            <ul className="space-y-2 text-sm">
              {detail.reviewHistory.map((item) => (
                <li key={item.auditLogId} className="dpv-row-hover rounded-xl bg-slate-50 px-3.5 py-2.5">
                  <div className="flex items-center justify-between gap-2">
                    <span className="font-semibold text-slate-900">{item.action}</span>
                    <span className="text-xs text-slate-500">{formatUtcDate(item.occurredAtUtc, true)}</span>
                  </div>
                  <p className="text-xs text-slate-600 mt-0.5">
                    {item.actorName ?? "Hệ thống"}: {item.previousStatus ?? "?"} → {item.newStatus ?? "?"}
                  </p>
                  {item.reason ? <p className="text-xs text-rose-700 mt-1">Lý do: {item.reason}</p> : null}
                </li>
              ))}
            </ul>
          )}
        </section>
      </div>

      <RequestTourChangesDialog
        open={dialogOpen}
        tourCode={detail.code}
        tourName={detail.name}
        submitting={actionBusy}
        serverError={dialogServerError}
        fieldError={dialogFieldError}
        onClose={() => setDialogOpen(false)}
        onSubmit={handleRequestChanges}
      />
    </div>
  );
}
