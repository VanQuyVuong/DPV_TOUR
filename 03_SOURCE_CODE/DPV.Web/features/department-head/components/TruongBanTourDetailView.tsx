"use client";

import Link from "next/link";
import { useCallback, useState } from "react";
import { TourMediaGallery } from "@/components/ui/TourMediaGallery";
import { TourStructuredContentView } from "@/components/ui/TourStructuredContentView";
import { useTruongBanQuery } from "../hooks/useTruongBanQuery";
import { fetchTourReviewDetail } from "../services/truong-ban.service";
import { useTruongBanAuth } from "./TruongBanAuthContext";
import { DepartureStatusBadge, TourStatusBadge, formatUtcDate, formatVnd } from "./TourStatusBadge";
import { TruongBanErrorState, TruongBanLoadingSkeleton } from "./TruongBanStateViews";
import { TruongBanDeparturePassengersModal } from "./TruongBanDeparturePassengersModal";
import { TruongBanProposalModal } from "./TruongBanProposalModal";

export function TruongBanTourDetailView({ tourId }: { tourId: string }) {
  const { accessToken } = useTruongBanAuth();
  const fetcher = useCallback((token: string) => fetchTourReviewDetail(token, tourId), [tourId]);
  const { data: detail, loading, error, reload: loadDetail } = useTruongBanQuery(
    fetcher,
    "Không thể tải thông tin chi tiết tour."
  );

  const [selectedDepartureId, setSelectedDepartureId] = useState<string | null>(null);
  const [proposalOpen, setProposalOpen] = useState(false);

  if (loading) return <TruongBanLoadingSkeleton label="Đang tải hồ sơ tour..." />;
  if (error) return <TruongBanErrorState code={error.code} message={error.message} onRetry={loadDetail} />;
  if (!detail) return null;

  return (
    <div className="dpv-fade-up space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <Link
          href="/role/truong-ban/tours"
          className="dpv-btn inline-flex items-center gap-1 rounded-xl border border-slate-200 bg-white px-3.5 py-2 text-sm font-semibold text-slate-600 hover:bg-slate-50 hover:text-slate-900"
        >
          ← Quay lại Tour & Đợt khởi hành
        </Link>
        <button
          type="button"
          onClick={() => setProposalOpen(true)}
          className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 cursor-pointer"
        >
          + Đề xuất thêm đợt khởi hành
        </button>
      </div>

      {/* Role notice */}
      <div className="rounded-2xl border border-blue-200 bg-blue-50/70 px-5 py-3 text-xs text-blue-900">
        <strong>Quy trình phê duyệt:</strong> Chỉ <strong>ADMIN</strong> và <strong>QUAN_LY_TONG</strong> được phép duyệt mở bán tour. Trưởng ban quản lý vận hành phòng ban, theo dõi khách đặt từng đợt và gửi đề xuất mở thêm suất/đợt mới.
      </div>

      {/* General Tour Header */}
      <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-6 space-y-4">
        <div className="flex flex-wrap items-start justify-between gap-3">
          <div>
            <div className="flex flex-wrap items-center gap-2">
              <span className="rounded bg-slate-100 px-2.5 py-0.5 font-mono text-xs font-bold text-slate-700">
                {detail.code}
              </span>
              <TourStatusBadge status={detail.status} />
            </div>
            <h1 className="mt-2 text-2xl font-bold text-slate-900">{detail.name}</h1>
            <p className="mt-1 text-xs text-slate-500">
              {detail.departmentName} • {detail.tourTypeName} • {detail.days} ngày {detail.nights} đêm • Tạo bởi{" "}
              <strong>{detail.createdByName || "—"}</strong> ({formatUtcDate(detail.createdAtUtc)})
            </p>
          </div>
          <div className="text-right">
            <p className="text-xs text-slate-500">Giá tham khảo gốc</p>
            <p className="text-xl font-bold text-slate-900">{formatVnd(detail.adultPrice)}</p>
            <p className="text-[11px] text-slate-400">Giá thực tế thay đổi theo từng đợt lễ/thường</p>
          </div>
        </div>

        {detail.shortDescription ? (
          <p className="text-sm text-slate-700 leading-relaxed">{detail.shortDescription}</p>
        ) : null}

        {detail.description ? (
          <div className="border-t border-slate-100 pt-4 space-y-2">
            <p className="text-xs font-semibold uppercase tracking-wider text-slate-500">Mô tả chi tiết &amp; Lịch trình</p>
            <TourStructuredContentView description={detail.description} />
          </div>
        ) : null}

        {detail.lastReview.rejectionReason ? (
          <div className="rounded-xl border border-rose-200 bg-rose-50 p-4 text-sm text-rose-900">
            <p className="font-semibold">Lý do yêu cầu chỉnh sửa gần nhất</p>
            <p className="mt-1">{detail.lastReview.rejectionReason}</p>
            <p className="mt-1 text-xs opacity-80">
              {detail.lastReview.reviewerName ?? "Quản lý tổng / Admin"} ·{" "}
              {formatUtcDate(detail.lastReview.reviewedAtUtc, true)}
            </p>
          </div>
        ) : null}
      </section>

      {/* Departures of this Tour */}
      <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
        <div className="flex flex-wrap items-center justify-between gap-2">
          <div>
            <h2 className="text-base font-bold text-slate-900">
              Danh sách đợt khởi hành ({detail.departuresSummary.length})
            </h2>
            <p className="text-xs text-slate-500">
              Bấm vào từng đợt để xem chi tiết số lượng khách, người lớn / trẻ em và giá vé từng người
            </p>
          </div>
        </div>
        {detail.departuresSummary.length === 0 ? (
          <p className="text-sm text-slate-500">Tour này chưa có đợt khởi hành nào.</p>
        ) : (
          <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
            {detail.departuresSummary.map((dep) => (
              <div
                key={dep.departureId}
                className="dpv-row-hover flex flex-wrap items-center justify-between gap-3 rounded-xl border border-slate-200 bg-slate-50/70 p-4"
              >
                <div className="space-y-1">
                  <div className="flex items-center gap-2">
                    <span className="font-mono text-xs font-bold text-blue-700">{dep.code}</span>
                    <DepartureStatusBadge status={dep.status} />
                  </div>
                  <p className="text-xs font-semibold text-slate-800">
                    {formatUtcDate(dep.startDateUtc)} → {formatUtcDate(dep.endDateUtc)}
                  </p>
                  <p className="text-xs text-slate-600">
                    Giá người lớn: <strong>{formatVnd(dep.adultPrice)}</strong> • Chỗ:{" "}
                    <strong>{dep.bookedSeats}/{dep.maxCapacity}</strong>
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
      </section>

      {/* Media Gallery */}
      <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
        <h3 className="text-base font-bold text-slate-900">Hình ảnh minh họa & ảnh bìa tour</h3>
        <TourMediaGallery
          title={detail.name}
          coverImageUrl={detail.coverImageUrl}
          images={detail.images}
          emptyLabel="Chưa đính kèm ảnh bìa hoặc bộ ảnh cho tour này."
        />
      </section>

      {/* Places & History */}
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
            Lịch sử xử lý ({detail.reviewHistory.length})
          </h3>
          {detail.reviewHistory.length === 0 ? (
            <p className="text-sm text-slate-500">Chưa có nhật ký xử lý nào cho tour này.</p>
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

      <TruongBanDeparturePassengersModal
        open={Boolean(selectedDepartureId)}
        departureId={selectedDepartureId}
        accessToken={accessToken}
        onClose={() => setSelectedDepartureId(null)}
      />

      <TruongBanProposalModal
        open={proposalOpen}
        accessToken={accessToken}
        existingTours={[
          {
            tourId: detail.tourId,
            code: detail.code,
            name: detail.name,
            departmentId: detail.departmentId,
            departmentName: detail.departmentName,
            tourTypeName: detail.tourTypeName,
            days: detail.days,
            nights: detail.nights,
            adultPrice: detail.adultPrice,
            createdByName: detail.createdByName,
            createdAtUtc: detail.createdAtUtc,
            status: detail.status,
            activeDepartureCount: detail.departuresSummary.length,
          },
        ]}
        initialTourId={detail.tourId}
        onClose={() => setProposalOpen(false)}
        onSuccess={loadDetail}
      />
    </div>
  );
}
