"use client";

import Link from "next/link";
import { useCallback, useEffect, useState } from "react";
import {
  fetchWishlistApi,
  formatVnd,
  removeWishlistApi,
} from "@/features/customer/services/customer-api.service";
import type { WishlistItemDto } from "@/features/customer/types/customer-api.types";

export default function KhachHangWishlistPage() {
  const [items, setItems] = useState<WishlistItemDto[]>([]);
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

  return (
    <div className="space-y-5">
      <h1 className="text-2xl font-bold text-slate-900">Tour yêu thích (TOUR_YEU_THICH)</h1>
      {error ? <div className="p-4 rounded-xl bg-red-50 text-red-700 text-sm">{error}</div> : null}
      {loading ? (
        <div className="py-12 text-center text-slate-500">Đang tải danh sách yêu thích...</div>
      ) : items.length === 0 ? (
        <div className="p-8 text-center bg-white rounded-xl border border-slate-200 text-slate-500 space-y-3">
          <p>Bạn chưa lưu tour yêu thích nào.</p>
          <Link href="/role/khach-hang" className="inline-block px-4 py-2 rounded-lg bg-emerald-600 text-white text-sm">
            Khám phá tour ngay
          </Link>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {items.map((item) => (
            <div key={item.id} className="bg-white rounded-xl border border-slate-200 p-5 flex items-center justify-between gap-4">
              <div className="space-y-1">
                <div className="text-xs font-semibold text-emerald-700">{item.tour?.code ?? item.tourId}</div>
                <div className="font-semibold text-slate-900">{item.tour?.name ?? "Tour không còn công khai"}</div>
                {item.tour ? (
                  <div className="text-sm text-emerald-700 font-medium">{formatVnd(item.tour.adultPrice)}</div>
                ) : null}
              </div>
              <div className="flex items-center gap-2">
                {item.tour ? (
                  <Link
                    href={`/role/khach-hang/tours/${item.tourId}`}
                    className="px-3 py-1.5 rounded-lg bg-slate-900 text-white text-xs font-medium"
                  >
                    Xem tour
                  </Link>
                ) : null}
                <button
                  type="button"
                  onClick={() => void removeWishlistApi(item.tourId).then(load)}
                  className="px-3 py-1.5 rounded-lg border border-red-200 text-red-600 text-xs font-medium hover:bg-red-50"
                >
                  Bỏ thích
                </button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
