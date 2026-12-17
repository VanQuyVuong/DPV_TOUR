"use client";

import Link from "next/link";
import { useParams, useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import {
  addWishlistApi,
  fetchPublicTourDeparturesApi,
  fetchPublicTourDetailApi,
  formatVnd,
} from "@/features/customer/services/customer-api.service";
import { addOrUpdateCartItem } from "@/features/customer/services/customer-cart.storage";
import type { PublicDepartureDto, PublicTourDto } from "@/features/customer/types/customer-api.types";

export default function KhachHangTourDetailPage() {
  const params = useParams<{ tourId: string }>();
  const router = useRouter();
  const tourId = params?.tourId ?? "";

  const [tour, setTour] = useState<PublicTourDto | null>(null);
  const [departures, setDepartures] = useState<PublicDepartureDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  useEffect(() => {
    if (!tourId) return;
    let active = true;
    Promise.all([fetchPublicTourDetailApi(tourId), fetchPublicTourDeparturesApi(tourId)])
      .then(([t, deps]) => {
        if (!active) return;
        setTour(t);
        setDepartures(deps);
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

  if (loading) return <div className="py-12 text-center text-slate-500">Đang tải thông tin tour...</div>;
  if (error || !tour) {
    return (
      <div className="p-6 rounded-xl bg-white border border-red-200 text-red-700 space-y-3">
        <p>{error ?? "Không tìm thấy tour công khai."}</p>
        <Link href="/role/khach-hang" className="inline-block text-sm underline text-slate-700">
          ← Quay lại danh sách tour
        </Link>
      </div>
    );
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
      adultPrice: dep.adultPrice > 0 ? dep.adultPrice : tour.adultPrice,
      childPrice: dep.childPrice ?? tour.childPrice ?? tour.adultPrice,
      infantPrice: dep.infantPrice ?? tour.infantPrice ?? 0,
      adultCount: 1,
      childCount: 0,
      infantCount: 0,
    });
    setNotice(`Đã thêm đợt ${dep.code} vào giỏ hàng tạm.`);
  }

  return (
    <div className="space-y-6">
      <Link href="/role/khach-hang" className="text-sm text-emerald-700 hover:underline">
        ← Quay lại khám phá tour
      </Link>

      {notice ? (
        <div className="p-3 rounded-lg bg-emerald-50 border border-emerald-200 text-emerald-800 text-sm">
          {notice}
        </div>
      ) : null}

      <div className="bg-white rounded-xl border border-slate-200 p-6 space-y-4">
        <div className="flex flex-wrap items-start justify-between gap-4">
          <div>
            <span className="text-xs font-semibold text-emerald-700 bg-emerald-50 px-2 py-0.5 rounded">
              {tour.code}
            </span>
            <h1 className="text-2xl font-bold text-slate-900 mt-1">{tour.name}</h1>
            <p className="text-sm text-slate-500 mt-1">
              {tour.days} ngày {tour.nights} đêm • {tour.tourTypeName ?? "Tour tiêu chuẩn"}
            </p>
          </div>
          <button
            type="button"
            onClick={() =>
              void addWishlistApi(tour.id).then(() => setNotice("Đã lưu tour vào danh sách yêu thích."))
            }
            className="px-4 py-2 rounded-lg border border-rose-200 text-rose-600 text-sm font-medium hover:bg-rose-50"
          >
            ♥ Thêm vào Yêu thích
          </button>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-3 gap-3 bg-slate-50 p-4 rounded-lg text-sm">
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

      <div className="bg-white rounded-xl border border-slate-200 p-6 space-y-4">
        <h2 className="text-lg font-semibold text-slate-900">Đợt khởi hành đang mở đăng ký (MO_DANG_KY)</h2>
        {departures.length === 0 ? (
          <p className="text-sm text-slate-500">Hiện chưa có đợt khởi hành nào đang mở bán cho tour này.</p>
        ) : (
          <div className="space-y-3">
            {departures.map((dep) => (
              <div
                key={dep.id}
                className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 p-4 rounded-lg border border-slate-200"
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
                <div className="flex items-center gap-2">
                  <button
                    type="button"
                    onClick={() => handleAddToCart(dep)}
                    className="px-3.5 py-2 rounded-lg border border-slate-300 text-sm font-medium hover:bg-slate-50"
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
                    className="px-4 py-2 rounded-lg bg-emerald-600 text-white text-sm font-medium hover:bg-emerald-700 disabled:opacity-40"
                  >
                    Đặt tour ngay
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
