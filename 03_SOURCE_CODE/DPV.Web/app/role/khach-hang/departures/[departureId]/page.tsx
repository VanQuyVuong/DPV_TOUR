"use client";

import Link from "next/link";
import { useParams, useRouter } from "next/navigation";
import { useEffect, useMemo, useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { TourMediaGallery, TourPlacementGallery } from "@/components/ui/TourMediaGallery";
import { TourStructuredContentView } from "@/components/ui/TourStructuredContentView";
import { WishlistButton } from "@/components/ui/WishlistButton";
import {
  addWishlistApi,
  fetchPublicDepartureDetailApi,
  fetchWishlistApi,
  formatVnd,
  removeWishlistApi,
} from "@/features/customer/services/customer-api.service";
import { addOrUpdateCartItem } from "@/features/customer/services/customer-cart.storage";
import type {
  PublicDepartureDetailDto,
  PublicDepartureItineraryDto,
} from "@/features/customer/types/customer-api.types";

function formatDateVi(iso: string): string {
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return "—";
  return d.toLocaleDateString("vi-VN", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
}

export default function KhachHangDepartureDetailPage() {
  const params = useParams<{ departureId: string }>();
  const router = useRouter();
  const { showToast } = useToast();
  const departureId = params?.departureId ? decodeURIComponent(params.departureId) : "";

  const [detail, setDetail] = useState<PublicDepartureDetailDto | null>(null);
  const [liked, setLiked] = useState(false);
  const [busyWishlist, setBusyWishlist] = useState(false);
  const [adultCount, setAdultCount] = useState(1);
  const [childCount, setChildCount] = useState(0);
  const [infantCount, setInfantCount] = useState(0);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!departureId) return;
    let active = true;

    async function load() {
      try {
        const [depDetail, wishlist] = await Promise.all([
          fetchPublicDepartureDetailApi(departureId),
          fetchWishlistApi().catch(() => []),
        ]);
        if (!active) return;
        setDetail(depDetail);
        setLiked(wishlist.some((w) => w.tourId === depDetail.tourId));
        setError(null);
      } catch (err: unknown) {
        if (active) {
          setError(err instanceof Error ? err.message : "Không thể tải chi tiết chuyến khởi hành.");
        }
      } finally {
        if (active) setLoading(false);
      }
    }

    void load();
    return () => {
      active = false;
    };
  }, [departureId]);

  const itineraryByDay = useMemo(() => {
    if (!detail) return [];
    const groups = new Map<number, PublicDepartureItineraryDto[]>();
    for (const item of detail.itinerary) {
      const arr = groups.get(item.dayNumber);
      if (arr) {
        arr.push(item);
      } else {
        groups.set(item.dayNumber, [item]);
      }
    }
    return Array.from(groups.entries()).sort((a, b) => a[0] - b[0]);
  }, [detail]);

  if (loading) {
    return (
      <div className="space-y-5">
        <div className="dpv-skeleton h-8 w-56 rounded-xl" />
        <div className="dpv-skeleton h-80 w-full rounded-2xl" />
        <div className="dpv-skeleton h-48 w-full rounded-2xl" />
      </div>
    );
  }

  if (error || !detail) {
    return (
      <div className="dpv-fade-up p-8 rounded-2xl bg-white border border-red-200 text-red-700 space-y-3">
        <p className="font-semibold">{error ?? "Không tìm thấy chuyến khởi hành."}</p>
        <Link href="/role/khach-hang" className="inline-block text-sm font-semibold underline text-slate-700">
          ← Quay lại danh sách chuyến đi
        </Link>
      </div>
    );
  }

  const effectiveChildPrice = detail.childPrice ?? detail.adultPrice;
  const effectiveInfantPrice = detail.infantPrice ?? 0;
  const totalSelectedGuests = adultCount + childCount + infantCount;
  const estimatedTotal =
    adultCount * detail.adultPrice +
    childCount * effectiveChildPrice +
    infantCount * effectiveInfantPrice;

  const canBook =
    detail.status === "MO_DANG_KY" &&
    detail.remainingSeats > 0 &&
    totalSelectedGuests <= detail.remainingSeats;

  async function handleToggleWishlist() {
    if (!detail) return;
    setBusyWishlist(true);
    try {
      if (liked) {
        await removeWishlistApi(detail.tourId);
        setLiked(false);
        showToast({
          variant: "info",
          title: "Đã bỏ khỏi Yêu thích",
          description: detail.tourName,
        });
      } else {
        await addWishlistApi(detail.tourId);
        setLiked(true);
        showToast({
          variant: "wishlist",
          title: "Đã lưu vào Yêu thích ♥",
          description: detail.tourName,
        });
      }
    } catch (err: unknown) {
      showToast({
        variant: "error",
        title: "Không thể cập nhật Yêu thích",
        description: err instanceof Error ? err.message : undefined,
      });
    } finally {
      setBusyWishlist(false);
    }
  }

  function handleSaveCart(goCheckout: boolean) {
    if (!detail) return;
    addOrUpdateCartItem({
      tourId: detail.tourId,
      tourCode: detail.tourCode,
      tourName: detail.tourName,
      departureId: detail.departureId,
      departureCode: detail.departureCode,
      startDateUtc: detail.startDateUtc,
      endDateUtc: detail.endDateUtc,
      coverImageUrl: detail.coverImageUrl,
      adultPrice: detail.adultPrice,
      childPrice: effectiveChildPrice,
      infantPrice: effectiveInfantPrice,
      adultCount,
      childCount,
      infantCount,
    });

    if (goCheckout) {
      router.push(`/role/khach-hang/checkout?departureId=${encodeURIComponent(detail.departureId)}`);
      return;
    }

    showToast({
      variant: "success",
      title: "Đã lưu chuyến đi vào Giỏ hàng",
      description: `${detail.departureCode} • ${totalSelectedGuests} hành khách`,
    });
  }

  return (
    <div className="space-y-6 dpv-fade-up">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <Link href="/role/khach-hang" className="text-sm font-semibold text-emerald-700 hover:underline">
          ← Quay lại danh sách chuyến đi
        </Link>
        <div className="flex items-center gap-2">
          <span className="rounded-lg bg-slate-100 px-2.5 py-1 text-xs font-bold text-slate-700">
            {detail.tourCode}
          </span>
          <span className="rounded-lg bg-emerald-50 px-2.5 py-1 text-xs font-bold text-emerald-700">
            {detail.departureCode}
          </span>
        </div>
      </div>

      {/* Main Split: Media + Description vs Sticky Booking Sidebar */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
        <div className="lg:col-span-8 space-y-6">
          {/* Header Card */}
          <section className="rounded-2xl border border-slate-200 bg-white p-6 space-y-4 shadow-2xs">
            <div className="flex flex-wrap items-start justify-between gap-4">
              <div className="space-y-1.5">
                <div className="flex flex-wrap items-center gap-2 text-xs">
                  <span className="rounded-full bg-emerald-50 px-2.5 py-0.5 font-semibold text-emerald-700 border border-emerald-200">
                    {detail.tourTypeName ?? "Tour tiêu chuẩn"}
                  </span>
                  <span className="rounded-full bg-blue-50 px-2.5 py-0.5 font-semibold text-blue-700">
                    {detail.days} ngày {detail.nights} đêm
                  </span>
                  <span className="rounded-full bg-slate-100 px-2.5 py-0.5 font-semibold text-slate-700">
                    Còn {detail.remainingSeats} / {detail.maxSeats} chỗ
                  </span>
                </div>
                <h1 className="text-2xl sm:text-3xl font-bold text-slate-900">{detail.tourName}</h1>
                <p className="text-sm font-medium text-slate-600">
                  Khởi hành: <strong className="text-slate-900">{formatDateVi(detail.startDateUtc)}</strong> → Kết thúc:{" "}
                  <strong className="text-slate-900">{formatDateVi(detail.endDateUtc)}</strong>
                </p>
              </div>
              <WishlistButton
                variant="pill"
                liked={liked}
                busy={busyWishlist}
                labelWhenLiked="Đã yêu thích"
                labelWhenUnliked="Lưu yêu thích"
                onToggle={handleToggleWishlist}
              />
            </div>

            <TourMediaGallery
              title={detail.tourName}
              coverImageUrl={detail.coverImageUrl}
              images={detail.images}
            />
          </section>

          {/* Description + Slot: GIOI_THIEU */}
          <section className="rounded-2xl border border-slate-200 bg-white p-6 space-y-4 shadow-2xs">
            <h2 className="text-lg font-bold text-slate-900">Giới thiệu hành trình</h2>
            {detail.shortDescription ? (
              <p className="text-sm font-medium text-slate-700 leading-relaxed">{detail.shortDescription}</p>
            ) : null}
            {detail.description ? (
              <TourStructuredContentView description={detail.description} />
            ) : null}
            <TourPlacementGallery
              title="Hình ảnh giới thiệu nổi bật"
              subtitle="Không gian và trải nghiệm đặc trưng của chương trình"
              images={detail.images}
              placement="GIOI_THIEU"
            />
          </section>

          {/* Destinations + Slot: DIEM_DEN */}
          <section className="rounded-2xl border border-slate-200 bg-white p-6 space-y-4 shadow-2xs">
            <h2 className="text-lg font-bold text-slate-900">
              Điểm đến trong hành trình ({detail.destinations.length})
            </h2>
            {detail.destinations.length === 0 ? (
              <p className="text-sm text-slate-500">Đang cập nhật danh sách điểm tham quan.</p>
            ) : (
              <ol className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                {detail.destinations.map((d) => (
                  <li
                    key={`${d.placeId}-${d.order}`}
                    className="dpv-card rounded-xl border border-slate-200 bg-slate-50/70 p-3.5 text-sm"
                  >
                    <p className="font-bold text-slate-900">
                      {d.order}. {d.placeName}
                      {d.provinceName ? ` (${d.provinceName})` : ""}
                    </p>
                    {d.note ? <p className="text-xs text-slate-600 mt-1">{d.note}</p> : null}
                  </li>
                ))}
              </ol>
            )}
            <TourPlacementGallery
              title="Hình ảnh các điểm tham quan"
              images={detail.images}
              placement="DIEM_DEN"
            />
          </section>

          {/* Day-by-Day Itinerary + Slot: LICH_TRINH */}
          <section className="rounded-2xl border border-slate-200 bg-white p-6 space-y-4 shadow-2xs">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <h2 className="text-lg font-bold text-slate-900">
                Lịch trình chi tiết từng ngày ({detail.departureCode})
              </h2>
              <span className="rounded-full bg-slate-100 px-3 py-1 text-xs font-semibold text-slate-600">
                {detail.itinerary.length} hoạt động
              </span>
            </div>

            <TourPlacementGallery
              title="Khoảnh khắc nổi bật theo lịch trình"
              images={detail.images}
              placement="LICH_TRINH"
            />

            {itineraryByDay.length === 0 ? (
              <p className="text-sm text-slate-500">
                Lịch trình chi tiết cho chuyến khởi hành này đang được cập nhật.
              </p>
            ) : (
              <div className="space-y-4">
                {itineraryByDay.map(([dayNumber, steps]) => (
                  <div
                    key={dayNumber}
                    className="rounded-2xl border border-slate-200 bg-slate-50/60 p-4 space-y-3"
                  >
                    <span className="inline-block rounded-lg bg-emerald-600 px-3 py-1 text-xs font-bold text-white">
                      Ngày {dayNumber}
                    </span>
                    <ol className="space-y-2.5">
                      {steps.map((act) => (
                        <li
                          key={act.id}
                          className="rounded-xl border border-slate-200 bg-white p-3.5 space-y-1"
                        >
                          <div className="flex flex-wrap items-center justify-between gap-2">
                            <p className="text-sm font-bold text-slate-900">{act.title}</p>
                            {act.startTime || act.endTime ? (
                              <span className="rounded-md bg-emerald-50 px-2 py-0.5 text-xs font-semibold text-emerald-700">
                                {act.startTime ?? "--:--"}
                                {act.endTime ? ` – ${act.endTime}` : ""}
                              </span>
                            ) : null}
                          </div>
                          {act.placeName ? (
                            <p className="text-xs font-medium text-emerald-700">📍 {act.placeName}</p>
                          ) : null}
                          {act.content ? (
                            <p className="text-xs sm:text-sm text-slate-600 leading-relaxed pt-1">
                              {act.content}
                            </p>
                          ) : null}
                        </li>
                      ))}
                    </ol>
                  </div>
                ))}
              </div>
            )}
          </section>
        </div>

        {/* Sticky Booking Box */}
        <aside className="lg:col-span-4 lg:sticky lg:top-20 space-y-5">
          <div className="rounded-2xl border border-emerald-200 bg-white p-6 space-y-5 shadow-sm">
            <div>
              <p className="text-xs font-semibold uppercase tracking-wider text-slate-500">
                Thông tin giữ chỗ chuyến {detail.departureCode}
              </p>
              <p className="mt-1 text-2xl font-extrabold text-emerald-700">
                {formatVnd(detail.adultPrice)}
                <span className="text-xs font-medium text-slate-500"> / người lớn</span>
              </p>
            </div>

            <div className="rounded-xl bg-slate-50 border border-slate-200 p-3.5 space-y-1.5 text-xs">
              <div className="flex justify-between">
                <span className="text-slate-500">Ngày đi:</span>
                <strong className="text-slate-900">{formatDateVi(detail.startDateUtc)}</strong>
              </div>
              <div className="flex justify-between">
                <span className="text-slate-500">Ngày về:</span>
                <strong className="text-slate-900">{formatDateVi(detail.endDateUtc)}</strong>
              </div>
              <div className="flex justify-between">
                <span className="text-slate-500">Chỗ còn trống:</span>
                <strong className="text-emerald-700">
                  {detail.remainingSeats} / {detail.maxSeats} chỗ
                </strong>
              </div>
            </div>

            {/* Guest Counters */}
            <div className="space-y-3 text-sm">
              <div className="flex items-center justify-between">
                <div>
                  <p className="font-semibold text-slate-900">Người lớn</p>
                  <p className="text-xs text-slate-500">{formatVnd(detail.adultPrice)}</p>
                </div>
                <div className="flex items-center gap-2">
                  <button
                    type="button"
                    onClick={() => setAdultCount((c) => Math.max(1, c - 1))}
                    className="dpv-btn h-8 w-8 rounded-lg border border-slate-300 font-bold"
                  >
                    -
                  </button>
                  <span className="w-6 text-center font-bold">{adultCount}</span>
                  <button
                    type="button"
                    onClick={() => setAdultCount((c) => c + 1)}
                    className="dpv-btn h-8 w-8 rounded-lg border border-slate-300 font-bold"
                  >
                    +
                  </button>
                </div>
              </div>

              <div className="flex items-center justify-between">
                <div>
                  <p className="font-semibold text-slate-900">Trẻ em</p>
                  <p className="text-xs text-slate-500">{formatVnd(effectiveChildPrice)}</p>
                </div>
                <div className="flex items-center gap-2">
                  <button
                    type="button"
                    onClick={() => setChildCount((c) => Math.max(0, c - 1))}
                    className="dpv-btn h-8 w-8 rounded-lg border border-slate-300 font-bold"
                  >
                    -
                  </button>
                  <span className="w-6 text-center font-bold">{childCount}</span>
                  <button
                    type="button"
                    onClick={() => setChildCount((c) => c + 1)}
                    className="dpv-btn h-8 w-8 rounded-lg border border-slate-300 font-bold"
                  >
                    +
                  </button>
                </div>
              </div>

              <div className="flex items-center justify-between">
                <div>
                  <p className="font-semibold text-slate-900">Em bé</p>
                  <p className="text-xs text-slate-500">{formatVnd(effectiveInfantPrice)}</p>
                </div>
                <div className="flex items-center gap-2">
                  <button
                    type="button"
                    onClick={() => setInfantCount((c) => Math.max(0, c - 1))}
                    className="dpv-btn h-8 w-8 rounded-lg border border-slate-300 font-bold"
                  >
                    -
                  </button>
                  <span className="w-6 text-center font-bold">{infantCount}</span>
                  <button
                    type="button"
                    onClick={() => setInfantCount((c) => c + 1)}
                    className="dpv-btn h-8 w-8 rounded-lg border border-slate-300 font-bold"
                  >
                    +
                  </button>
                </div>
              </div>
            </div>

            <div className="border-t border-slate-100 pt-3 flex items-center justify-between">
              <span className="text-xs text-slate-500">Tạm tính ({totalSelectedGuests} khách)</span>
              <span className="text-xl font-extrabold text-emerald-700">{formatVnd(estimatedTotal)}</span>
            </div>

            {totalSelectedGuests > detail.remainingSeats ? (
              <p className="rounded-xl bg-red-50 border border-red-200 px-3 py-2 text-xs text-red-700">
                Số khách vượt quá số chỗ còn trống ({detail.remainingSeats} chỗ).
              </p>
            ) : null}

            <div className="space-y-2.5">
              <button
                type="button"
                disabled={!canBook}
                onClick={() => handleSaveCart(true)}
                className="dpv-btn w-full rounded-xl bg-emerald-600 px-4 py-3 text-sm font-bold text-white hover:bg-emerald-700 disabled:opacity-45 shadow-xs"
              >
                Đặt chuyến này ngay →
              </button>
              <button
                type="button"
                onClick={() => handleSaveCart(false)}
                className="dpv-btn w-full rounded-xl border border-slate-300 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
              >
                + Thêm vào Giỏ hàng
              </button>
            </div>
          </div>

          {/* Other Departures */}
          {detail.otherDepartures.length > 0 ? (
            <div className="rounded-2xl border border-slate-200 bg-white p-5 space-y-3 shadow-2xs">
              <h3 className="text-sm font-bold text-slate-900">
                Ngày khởi hành khác của cùng tour ({detail.otherDepartures.length})
              </h3>
              <div className="space-y-2">
                {detail.otherDepartures.map((other) => (
                  <Link
                    key={other.id}
                    href={`/role/khach-hang/departures/${other.id}`}
                    className="dpv-card block rounded-xl border border-slate-200 p-3 hover:border-emerald-300 hover:bg-emerald-50/40"
                  >
                    <div className="flex items-center justify-between text-xs font-bold text-slate-900">
                      <span>{other.code}</span>
                      <span className="text-emerald-700">{formatVnd(other.adultPrice)}</span>
                    </div>
                    <p className="mt-1 text-[11px] text-slate-600">
                      {formatDateVi(other.startDateUtc)} → {formatDateVi(other.endDateUtc)} • Còn{" "}
                      {other.remainingSeats} chỗ
                    </p>
                  </Link>
                ))}
              </div>
            </div>
          ) : null}
        </aside>
      </div>
    </div>
  );
}
