"use client";

import Link from "next/link";
import { useCallback, useEffect, useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { WishlistButton } from "@/components/ui/WishlistButton";
import {
  fetchWishlistApi,
  formatVnd,
  removeWishlistApi,
} from "@/features/customer/services/customer-api.service";
import type { WishlistItemDto } from "@/features/customer/types/customer-api.types";

export default function KhachHangWishlistPage() {
  const { showToast } = useToast();
  const [items, setItems] = useState<WishlistItemDto[]>([]);
  const [removingTourId, setRemovingTourId] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      setItems(await fetchWishlistApi());
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Không thể tải danh sách yêu thích.");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    let active = true;
    fetchWishlistApi()
      .then((data) => {
        if (active) setItems(data);
      })
      .catch((err: unknown) => {
        if (active) setError(err instanceof Error ? err.message : "Không thể tải danh sách yêu thích.");
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);

  async function handleRemove(item: WishlistItemDto) {
    setRemovingTourId(item.tourId);
    try {
      await removeWishlistApi(item.tourId);
      setItems((prev) => prev.filter((x) => x.tourId !== item.tourId));
      showToast({
        variant: "info",
        title: "Đã bỏ khỏi Yêu thích",
        description: item.tour?.name ?? item.tourId,
      });
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : "Không thể xóa khỏi yêu thích.";
      showToast({ variant: "error", title: "Thao tác thất bại", description: msg });
      await load();
    } finally {
      setRemovingTourId(null);
    }
  }

  return (
    <div className="space-y-5 dpv-fade-up">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">Tour yêu thích</h1>
          <p className="text-sm text-slate-500">
            Các hành trình bạn đã đánh dấu để tiện theo dõi và đặt chỗ nhanh.
          </p>
        </div>
        <span className="rounded-full bg-rose-50 border border-rose-200 px-3 py-1 text-xs font-bold text-rose-600">
          ♥ {items.length} tour đã lưu
        </span>
      </div>

      {error ? <div className="p-4 rounded-xl bg-red-50 text-red-700 text-sm">{error}</div> : null}

      {loading ? (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {[0, 1].map((idx) => (
            <div key={idx} className="dpv-skeleton h-32 rounded-2xl border border-slate-200" />
          ))}
        </div>
      ) : items.length === 0 ? (
        <div className="p-10 text-center bg-white rounded-2xl border border-slate-200 text-slate-500 space-y-3">
          <p className="font-medium text-slate-700">Bạn chưa lưu tour yêu thích nào.</p>
          <Link
            href="/role/khach-hang"
            className="dpv-btn inline-block px-5 py-2.5 rounded-xl bg-emerald-600 text-white text-sm font-semibold hover:bg-emerald-700"
          >
            Khám phá chuyến đi ngay
          </Link>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {items.map((item) => (
            <div
              key={item.id}
              className="dpv-card bg-white rounded-2xl border border-slate-200 p-4 flex items-center gap-4"
            >
              <div className="h-24 w-28 shrink-0 overflow-hidden rounded-xl bg-slate-100">
                <TourMediaImage
                  src={item.tour?.coverImageUrl}
                  alt={item.tour?.name ?? item.tourId}
                  fallbackTitle={item.tour?.code ?? "DPV"}
                  className="h-full w-full object-cover"
                />
              </div>

              <div className="flex-1 min-w-0 space-y-1">
                <div className="text-xs font-semibold text-emerald-700">
                  {item.tour?.code ?? item.tourId}
                </div>
                <div className="font-bold text-slate-900 line-clamp-2">
                  {item.tour?.name ?? "Tour không còn công khai"}
                </div>
                {item.tour ? (
                  <div className="text-sm text-emerald-700 font-bold">
                    {formatVnd(item.tour.adultPrice)}
                  </div>
                ) : null}
              </div>

              <div className="flex flex-col items-end gap-2 shrink-0">
                <WishlistButton
                  variant="icon"
                  liked
                  busy={removingTourId === item.tourId}
                  onToggle={() => handleRemove(item)}
                />
                {item.tour ? (
                  <Link
                    href={`/role/khach-hang/tours/${item.tourId}`}
                    className="dpv-btn px-3 py-1.5 rounded-xl bg-slate-900 text-white text-xs font-semibold hover:bg-slate-800"
                  >
                    Xem lịch đi
                  </Link>
                ) : null}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
