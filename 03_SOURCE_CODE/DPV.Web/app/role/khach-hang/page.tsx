"use client";

import Link from "next/link";
import { useCallback, useEffect, useState } from "react";
import {
  addWishlistApi,
  fetchPublicToursApi,
  fetchWishlistApi,
  formatVnd,
  removeWishlistApi,
} from "@/features/customer/services/customer-api.service";
import type { PublicTourDto } from "@/features/customer/types/customer-api.types";

export default function KhachHangExploreToursPage() {
  const [search, setSearch] = useState("");
  const [minPrice, setMinPrice] = useState("");
  const [maxPrice, setMaxPrice] = useState("");
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [tours, setTours] = useState<PublicTourDto[]>([]);
  const [wishlistIds, setWishlistIds] = useState<Set<string>>(new Set());
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [paged, wishlist] = await Promise.all([
        fetchPublicToursApi({
          search: search || undefined,
          minPrice: minPrice ? Number(minPrice) : undefined,
          maxPrice: maxPrice ? Number(maxPrice) : undefined,
          page,
          pageSize: 9,
        }),
        fetchWishlistApi().catch(() => []),
      ]);
      setTours(paged.items);
      setTotalPages(Math.max(1, paged.totalPages));
      setWishlistIds(new Set(wishlist.map((w) => w.tourId)));
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Không thể tải danh sách tour.");
    } finally {
      setLoading(false);
    }
  }, [maxPrice, minPrice, page, search]);

  useEffect(() => {
    let active = true;
    Promise.all([
      fetchPublicToursApi({
        search: search || undefined,
        minPrice: minPrice ? Number(minPrice) : undefined,
        maxPrice: maxPrice ? Number(maxPrice) : undefined,
        page,
        pageSize: 9,
      }),
      fetchWishlistApi().catch(() => []),
    ])
      .then(([paged, wishlist]) => {
        if (!active) return;
        setTours(paged.items);
        setTotalPages(Math.max(1, paged.totalPages));
        setWishlistIds(new Set(wishlist.map((w) => w.tourId)));
      })
      .catch((err: unknown) => {
        if (active) setError(err instanceof Error ? err.message : "Không thể tải danh sách tour.");
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, [maxPrice, minPrice, page, search]);

  async function handleToggleWishlist(tourId: string) {
    try {
      if (wishlistIds.has(tourId)) {
        await removeWishlistApi(tourId);
        setWishlistIds((prev) => {
          const next = new Set(prev);
          next.delete(tourId);
          return next;
        });
      } else {
        await addWishlistApi(tourId);
        setWishlistIds((prev) => new Set(prev).add(tourId));
      }
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Không thể cập nhật yêu thích.");
    }
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">Khám phá Tour công khai</h1>
          <p className="text-sm text-slate-600">Dữ liệu trực tiếp từ MongoDB Schema V2 (trạng thái CONG_KHAI).</p>
        </div>
      </div>

      <form
        onSubmit={(e) => {
          e.preventDefault();
          setPage(1);
          void loadData();
        }}
        className="grid grid-cols-1 sm:grid-cols-4 gap-3 bg-white p-4 rounded-xl border border-slate-200"
      >
        <input
          type="text"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          placeholder="Tìm theo tên hoặc mã tour..."
          className="px-3 py-2 rounded-lg border border-slate-300 text-sm"
        />
        <input
          type="number"
          min={0}
          value={minPrice}
          onChange={(e) => setMinPrice(e.target.value)}
          placeholder="Giá tối thiểu (VND)"
          className="px-3 py-2 rounded-lg border border-slate-300 text-sm"
        />
        <input
          type="number"
          min={0}
          value={maxPrice}
          onChange={(e) => setMaxPrice(e.target.value)}
          placeholder="Giá tối đa (VND)"
          className="px-3 py-2 rounded-lg border border-slate-300 text-sm"
        />
        <button
          type="submit"
          className="px-4 py-2 rounded-lg bg-emerald-600 text-white text-sm font-medium hover:bg-emerald-700"
        >
          Tìm kiếm & Lọc
        </button>
      </form>

      {error ? (
        <div className="p-4 rounded-xl border border-red-200 bg-red-50 text-red-700 text-sm">{error}</div>
      ) : null}

      {loading ? (
        <div className="py-12 text-center text-slate-500">Đang tải danh sách tour...</div>
      ) : tours.length === 0 ? (
        <div className="py-12 text-center bg-white rounded-xl border border-slate-200 text-slate-500">
          Hiện chưa có tour công khai nào phù hợp bộ lọc.
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-3 gap-5">
          {tours.map((tour) => {
            const liked = wishlistIds.has(tour.id);
            return (
              <div key={tour.id} className="bg-white rounded-xl border border-slate-200 p-5 flex flex-col justify-between gap-4 shadow-sm">
                <div className="space-y-2">
                  <div className="flex items-start justify-between gap-2">
                    <span className="text-xs font-semibold uppercase tracking-wide text-emerald-700 bg-emerald-50 px-2 py-0.5 rounded">
                      {tour.code}
                    </span>
                    <button
                      type="button"
                      onClick={() => void handleToggleWishlist(tour.id)}
                      className={`text-xs px-2.5 py-1 rounded-full border ${
                        liked
                          ? "bg-rose-50 border-rose-200 text-rose-600"
                          : "border-slate-200 text-slate-600 hover:bg-slate-50"
                      }`}
                    >
                      {liked ? "♥ Đã thích" : "♡ Yêu thích"}
                    </button>
                  </div>
                  <h2 className="font-semibold text-slate-900 line-clamp-2">{tour.name}</h2>
                  <p className="text-xs text-slate-500">
                    {tour.days} ngày {tour.nights} đêm • {tour.tourTypeName ?? "Tour tiêu chuẩn"} •{" "}
                    {tour.openDepartureCount} đợt đang mở
                  </p>
                  {tour.shortDescription ? (
                    <p className="text-sm text-slate-600 line-clamp-2">{tour.shortDescription}</p>
                  ) : null}
                </div>
                <div className="pt-3 border-t border-slate-100 flex items-center justify-between">
                  <div>
                    <div className="text-xs text-slate-500">Giá người lớn</div>
                    <div className="text-base font-bold text-emerald-700">{formatVnd(tour.adultPrice)}</div>
                  </div>
                  <Link
                    href={`/role/khach-hang/tours/${tour.id}`}
                    className="px-3.5 py-2 rounded-lg bg-slate-900 text-white text-xs font-medium hover:bg-slate-800"
                  >
                    Xem chi tiết
                  </Link>
                </div>
              </div>
            );
          })}
        </div>
      )}

      {totalPages > 1 ? (
        <div className="flex items-center justify-center gap-3">
          <button
            type="button"
            disabled={page <= 1}
            onClick={() => setPage((p) => Math.max(1, p - 1))}
            className="px-3 py-1.5 rounded-lg border border-slate-300 text-sm disabled:opacity-40"
          >
            Trang trước
          </button>
          <span className="text-sm text-slate-600">
            Trang {page} / {totalPages}
          </span>
          <button
            type="button"
            disabled={page >= totalPages}
            onClick={() => setPage((p) => Math.min(totalPages, p + 1))}
            className="px-3 py-1.5 rounded-lg border border-slate-300 text-sm disabled:opacity-40"
          >
            Trang sau
          </button>
        </div>
      ) : null}
    </div>
  );
}
