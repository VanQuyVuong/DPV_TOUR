"use client";

import Link from "next/link";
import { useParams, useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { TourMediaGallery, TourPlacementGallery } from "@/components/ui/TourMediaGallery";
import { WishlistButton } from "@/components/ui/WishlistButton";
import {
  addWishlistApi,
  fetchPublicTourDeparturesApi,
  fetchPublicTourDetailApi,
  fetchWishlistApi,
  formatVnd,
  removeWishlistApi,
} from "@/features/customer/services/customer-api.service";
import { addOrUpdateCartItem } from "@/features/customer/services/customer-cart.storage";
import type { PublicDepartureDto, PublicTourDto } from "@/features/customer/types/customer-api.types";

export default function KhachHangTourDetailPage() {
  const params = useParams<{ tourId: string }>();
  const router = useRouter();
  const { showToast } = useToast();
  const tourId = params?.tourId ?? "";

  const [tour, setTour] = useState<PublicTourDto | null>(null);
  const [departures, setDepartures] = useState<PublicDepartureDto[]>([]);
  const [liked, setLiked] = useState(false);
  const [busyWishlist, setBusyWishlist] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!tourId) return;
    let active = true;
    Promise.all([
      fetchPublicTourDetailApi(tourId),
      fetchPublicTourDeparturesApi(tourId),
      fetchWishlistApi().catch(() => []),
    ])
      .then(([t, deps, wishlist]) => {
        if (!active) return;
        setTour(t);
        setDepartures(deps);
        setLiked(wishlist.some((w) => w.tourId === t.id));
      })
      .catch((err: unknown) => {
        if (active) setError(err instanceof Error ? err.message : "Không thể tải chi tiết tour.");
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, [tourId]);

  if (loading) {
    return (
      <div className="space-y-4">
        <div className="dpv-skeleton h-72 w-full rounded-2xl" />
        <div className="dpv-skeleton h-36 w-full rounded-2xl" />
      </div>
    );
  }
  if (error || !tour) {
    return (
      <div className="p-6 rounded-2xl bg-white border border-red-200 text-red-700 space-y-3">
        <p>{error ?? "Không tìm thấy tour công khai."}</p>
        <Link href="/role/khach-hang" className="inline-block text-sm underline text-slate-700">
          ← Quay lại danh sách chuyến đi
        </Link>
      </div>
    );
  }

  async function handleToggleWishlist() {
    if (!tour) return;
    setBusyWishlist(true);
    try {
      if (liked) {
        await removeWishlistApi(tour.id);
        setLiked(false);
        showToast({ variant: "info", title: "Đã bỏ khỏi Yêu thích", description: tour.name });
      } else {
        await addWishlistApi(tour.id);
        setLiked(true);
        showToast({ variant: "wishlist", title: "Đã thêm vào Yêu thích ♥", description: tour.name });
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

  function handleAddToCart(dep: PublicDepartureDto) {
    if (!tour) return;
    addOrUpdateCartItem({
      tourId: tour.id,
      tourCode: tour.code,
      tourName: tour.name,
      departureId: dep.id,
      departureCode: dep.code,
      startDateUtc: dep.startDateUtc,
      endDateUtc: dep.endDateUtc,
      coverImageUrl: tour.coverImageUrl,
      adultPrice: dep.adultPrice > 0 ? dep.adultPrice : tour.adultPrice,
      childPrice: dep.childPrice ?? tour.childPrice ?? tour.adultPrice,
      infantPrice: dep.infantPrice ?? tour.infantPrice ?? 0,
      adultCount: 1,
      childCount: 0,
      infantCount: 0,
    });
    showToast({
      variant: "success",
      title: "Đã thêm vào Giỏ hàng",
      description: `Đợt ${dep.code} • ${tour.name}`,
    });
  }

  return (
    <div className="space-y-6 dpv-fade-up">
      <Link href="/role/khach-hang" className="text-sm font-semibold text-emerald-700 hover:underline">
        ← Quay lại khám phá chuyến đi
      </Link>

      <div className="bg-white rounded-2xl border border-slate-200 p-6 space-y-5 shadow-2xs">
        <div className="flex flex-wrap items-start justify-between gap-4">
          <div>
            <span className="text-xs font-semibold text-emerald-700 bg-emerald-50 px-2.5 py-0.5 rounded-full">
              {tour.code}
            </span>
            <h1 className="text-2xl font-bold text-slate-900 mt-1.5">{tour.name}</h1>
            <p className="text-sm text-slate-500 mt-1">
              {tour.days} ngày {tour.nights} đêm • {tour.tourTypeName ?? "Tour tiêu chuẩn"}
            </p>
          </div>
          <WishlistButton
            variant="pill"
            liked={liked}
            busy={busyWishlist}
            labelWhenLiked="Đã yêu thích"
            labelWhenUnliked="Thêm vào Yêu thích"
            onToggle={handleToggleWishlist}
          />
        </div>

        <TourMediaGallery
          title={tour.name}
          coverImageUrl={tour.coverImageUrl}
          images={tour.images}
        />

        <div className="grid grid-cols-1 sm:grid-cols-3 gap-3 bg-slate-50 p-4 rounded-xl text-sm">
          <div>
            <div className="text-slate-500">Người lớn</div>
            <div className="font-bold text-emerald-700">{formatVnd(tour.adultPrice)}</div>
          </div>
          <div>
            <div className="text-slate-500">Trẻ em</div>
            <div className="font-semibold">{formatVnd(tour.childPrice ?? tour.adultPrice)}</div>
          </div>
          <div>
            <div className="text-slate-500">Em bé</div>
            <div className="font-semibold">{formatVnd(tour.infantPrice ?? 0)}</div>
          </div>
        </div>

        {tour.description ? <p className="text-sm text-slate-700 whitespace-pre-line">{tour.description}</p> : null}

        {tour.images && tour.images.length > 0 ? (
          <TourPlacementGallery
            title="Hình ảnh giới thiệu & Điểm đến"
            images={tour.images}
            placement="GIOI_THIEU"
          />
        ) : null}

        {tour.destinations.length > 0 ? (
          <div className="space-y-2">
            <h2 className="font-semibold text-slate-900">Điểm đến trong hành trình</h2>
            <ul className="list-disc pl-5 text-sm text-slate-700 space-y-1">
              {tour.destinations.map((d) => (
                <li key={`${d.placeId}-${d.order}`}>
                  {d.placeName}
                  {d.provinceName ? ` (${d.provinceName})` : ""}
                  {d.note ? ` — ${d.note}` : ""}
                </li>
              ))}
            </ul>
          </div>
        ) : null}
      </div>

      <div className="bg-white rounded-2xl border border-slate-200 p-6 space-y-4 shadow-2xs">
        <h2 className="text-lg font-semibold text-slate-900">
          Các chuyến khởi hành đang mở đăng ký ({departures.length})
        </h2>
        {departures.length === 0 ? (
          <p className="text-sm text-slate-500">Hiện chưa có đợt khởi hành nào đang mở bán cho tour này.</p>
        ) : (
          <div className="space-y-3">
            {departures.map((dep) => (
              <div
                key={dep.id}
                className="dpv-card flex flex-col sm:flex-row sm:items-center justify-between gap-4 p-4 rounded-xl border border-slate-200"
              >
                <div className="space-y-1 text-sm">
                  <div className="font-semibold text-slate-900">
                    {dep.code} • {new Date(dep.startDateUtc).toLocaleDateString("vi-VN")} →{" "}
                    {new Date(dep.endDateUtc).toLocaleDateString("vi-VN")}
                  </div>
                  <div className="text-slate-600">
                    Còn trống: <strong>{dep.remainingSeats}</strong> / {dep.maxSeats} chỗ • Giá NL:{" "}
                    <strong className="text-emerald-700">{formatVnd(dep.adultPrice)}</strong>
                  </div>
                </div>
                <div className="flex flex-wrap items-center gap-2">
                  <Link
                    href={`/role/khach-hang/departures/${dep.id}`}
                    className="dpv-btn px-3.5 py-2 rounded-xl border border-slate-300 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                  >
                    Xem lịch trình
                  </Link>
                  <button
                    type="button"
                    onClick={() => handleAddToCart(dep)}
                    className="dpv-btn px-3.5 py-2 rounded-xl border border-slate-300 text-xs font-semibold hover:bg-slate-50"
                  >
                    + Giỏ hàng
                  </button>
                  <button
                    type="button"
                    disabled={dep.remainingSeats <= 0}
                    onClick={() => {
                      handleAddToCart(dep);
                      router.push(`/role/khach-hang/checkout?departureId=${encodeURIComponent(dep.id)}`);
                    }}
                    className="dpv-btn px-4 py-2 rounded-xl bg-emerald-600 text-white text-xs font-semibold hover:bg-emerald-700 disabled:opacity-40"
                  >
                    Đặt ngay
                  </button>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
