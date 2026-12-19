"use client";

import Link from "next/link";
import { useEffect, useState, type FormEvent } from "react";
import { useRouter } from "next/navigation";
import { useToast } from "@/components/ui/DpvToast";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { WishlistButton } from "@/components/ui/WishlistButton";
import {
  addWishlistApi,
  fetchPublicDeparturesApi,
  fetchWishlistApi,
  formatVnd,
  removeWishlistApi,
} from "@/features/customer/services/customer-api.service";
import { addOrUpdateCartItem } from "@/features/customer/services/customer-cart.storage";
import type { PublicDepartureCardDto } from "@/features/customer/types/customer-api.types";

function formatDateVi(iso: string): string {
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return "—";
  return d.toLocaleDateString("vi-VN", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
}

export default function KhachHangExploreToursPage() {
  const router = useRouter();
  const { showToast } = useToast();

  const [searchInput, setSearchInput] = useState("");
  const [minPriceInput, setMinPriceInput] = useState("");
  const [maxPriceInput, setMaxPriceInput] = useState("");
  const [fromDateInput, setFromDateInput] = useState("");

  const [filters, setFilters] = useState<{
    search: string;
    minPrice?: number;
    maxPrice?: number;
    fromDate?: string;
    page: number;
  }>({ search: "", page: 1 });

  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [departures, setDepartures] = useState<PublicDepartureCardDto[]>([]);
  const [wishlistIds, setWishlistIds] = useState<Set<string>>(new Set());
  const [busyWishlistTourId, setBusyWishlistTourId] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;

    async function run() {
      try {
        const [paged, wishlist] = await Promise.all([
          fetchPublicDeparturesApi({
            search: filters.search || undefined,
            minPrice: filters.minPrice,
            maxPrice: filters.maxPrice,
            fromDate: filters.fromDate,
            page: filters.page,
            pageSize: 9,
          }),
          fetchWishlistApi().catch(() => []),
        ]);
        if (!active) return;
        setDepartures(paged.items);
        setTotalCount(paged.totalCount);
        setTotalPages(Math.max(1, paged.totalPages));
        setWishlistIds(new Set(wishlist.map((w) => w.tourId)));
        setError(null);
      } catch (err: unknown) {
        if (active) {
          setError(err instanceof Error ? err.message : "Không thể tải danh sách chuyến khởi hành.");
        }
      } finally {
        if (active) setLoading(false);
      }
    }

    void run();
    return () => {
      active = false;
    };
  }, [filters]);

  function handleSearchSubmit(e: FormEvent) {
    e.preventDefault();
    setLoading(true);
    setFilters({
      search: searchInput.trim(),
      minPrice: minPriceInput ? Number(minPriceInput) : undefined,
      maxPrice: maxPriceInput ? Number(maxPriceInput) : undefined,
      fromDate: fromDateInput || undefined,
      page: 1,
    });
  }

  function handleResetFilters() {
    setSearchInput("");
    setMinPriceInput("");
    setMaxPriceInput("");
    setFromDateInput("");
    setLoading(true);
    setFilters({ search: "", page: 1 });
  }

  async function handleToggleWishlist(dep: PublicDepartureCardDto) {
    const liked = wishlistIds.has(dep.tourId);
    setBusyWishlistTourId(dep.tourId);
    try {
      if (liked) {
        await removeWishlistApi(dep.tourId);
        setWishlistIds((prev) => {
          const next = new Set(prev);
          next.delete(dep.tourId);
          return next;
        });
        showToast({
          variant: "info",
          title: "Đã bỏ khỏi Yêu thích",
          description: dep.tourName,
        });
      } else {
        await addWishlistApi(dep.tourId);
        setWishlistIds((prev) => new Set(prev).add(dep.tourId));
        showToast({
          variant: "wishlist",
          title: "Đã lưu vào Yêu thích ♥",
          description: dep.tourName,
        });
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : "Không thể cập nhật yêu thích.";
      setError(msg);
      showToast({ variant: "error", title: "Thao tác thất bại", description: msg });
    } finally {
      setBusyWishlistTourId(null);
    }
  }

  function handleAddToCart(dep: PublicDepartureCardDto, goCheckout = false) {
    addOrUpdateCartItem({
      tourId: dep.tourId,
      tourCode: dep.tourCode,
      tourName: dep.tourName,
      departureId: dep.departureId,
      departureCode: dep.departureCode,
      startDateUtc: dep.startDateUtc,
      endDateUtc: dep.endDateUtc,
      coverImageUrl: dep.coverImageUrl,
      adultPrice: dep.adultPrice,
      childPrice: dep.childPrice ?? dep.adultPrice,
      infantPrice: dep.infantPrice ?? 0,
      adultCount: 1,
      childCount: 0,
      infantCount: 0,
    });

    if (goCheckout) {
      router.push(`/role/khach-hang/checkout?departureId=${encodeURIComponent(dep.departureId)}`);
      return;
    }

    showToast({
      variant: "success",
      title: "Đã thêm vào Giỏ hàng",
      description: `${dep.tourName} • Đợt ${dep.departureCode} (${formatDateVi(dep.startDateUtc)})`,
    });
  }

  const hasActiveFilter =
    Boolean(filters.search) ||
    filters.minPrice !== undefined ||
    filters.maxPrice !== undefined ||
    Boolean(filters.fromDate);

  return (
    <div className="space-y-6 dpv-fade-up">
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 rounded-2xl border border-emerald-100 bg-gradient-to-r from-emerald-600 via-teal-600 to-cyan-600 p-6 text-white shadow-sm">
        <div className="space-y-1.5">
          <span className="inline-flex items-center rounded-full bg-white/20 px-3 py-0.5 text-[11px] font-bold uppercase tracking-wider backdrop-blur-xs">
            Lịch khởi hành đang mở bán
          </span>
          <h1 className="text-2xl sm:text-3xl font-bold tracking-tight">
            Khám phá từng Chuyến khởi hành
          </h1>
          <p className="text-sm text-emerald-50">
            Mỗi ngày khởi hành hiển thị thành một hành trình riêng kèm ảnh bìa, 2 mốc thời gian đi
            → về và số chỗ thực tế.
          </p>
        </div>
        <div className="shrink-0 rounded-2xl bg-white/15 px-4 py-2.5 backdrop-blur-xs border border-white/20 text-right">
          <p className="text-[11px] uppercase tracking-wider text-emerald-100 font-semibold">
            Tổng chuyến mở bán
          </p>
          <p className="text-2xl font-extrabold">{totalCount}</p>
        </div>
      </div>

      {/* Filter Form */}
      <form
        onSubmit={handleSearchSubmit}
        className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-12 gap-3 bg-white p-4 rounded-2xl border border-slate-200 shadow-2xs"
      >
        <input
          type="search"
          value={searchInput}
          onChange={(e) => setSearchInput(e.target.value)}
          placeholder="Tìm tên tour, mã tour hoặc mã đợt..."
          className="lg:col-span-4 px-3.5 py-2.5 rounded-xl border border-slate-200 bg-slate-50 text-sm focus:bg-white focus:border-emerald-500 focus:outline-none"
        />
        <input
          type="date"
          value={fromDateInput}
          onChange={(e) => setFromDateInput(e.target.value)}
          aria-label="Khởi hành từ ngày"
          className="lg:col-span-2 px-3 py-2.5 rounded-xl border border-slate-200 bg-slate-50 text-sm focus:bg-white focus:border-emerald-500 focus:outline-none"
        />
        <input
          type="number"
          min={0}
          value={minPriceInput}
          onChange={(e) => setMinPriceInput(e.target.value)}
          placeholder="Giá từ (VND)"
          className="lg:col-span-2 px-3 py-2.5 rounded-xl border border-slate-200 bg-slate-50 text-sm focus:bg-white focus:border-emerald-500 focus:outline-none"
        />
        <input
          type="number"
          min={0}
          value={maxPriceInput}
          onChange={(e) => setMaxPriceInput(e.target.value)}
          placeholder="Giá đến (VND)"
          className="lg:col-span-2 px-3 py-2.5 rounded-xl border border-slate-200 bg-slate-50 text-sm focus:bg-white focus:border-emerald-500 focus:outline-none"
        />
        <div className="lg:col-span-2 flex gap-2">
          <button
            type="submit"
            className="dpv-btn flex-1 px-4 py-2.5 rounded-xl bg-emerald-600 text-white text-sm font-semibold hover:bg-emerald-700"
          >
            Tìm chuyến
          </button>
          {hasActiveFilter ? (
            <button
              type="button"
              onClick={handleResetFilters}
              className="dpv-btn px-3 py-2.5 rounded-xl border border-slate-300 text-xs font-semibold text-slate-600 hover:bg-slate-50"
            >
              Xóa
            </button>
          ) : null}
        </div>
      </form>

      {error ? (
        <div className="dpv-fade-up p-4 rounded-xl border border-red-200 bg-red-50 text-red-700 text-sm">
          {error}
        </div>
      ) : null}

      {loading ? (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
          {[0, 1, 2].map((i) => (
            <div key={i} className="rounded-2xl border border-slate-200 bg-white p-4 space-y-3">
              <div className="dpv-skeleton h-48 w-full rounded-xl" />
              <div className="dpv-skeleton h-4 w-1/2 rounded" />
              <div className="dpv-skeleton h-5 w-4/5 rounded" />
              <div className="dpv-skeleton h-10 w-full rounded-xl" />
            </div>
          ))}
        </div>
      ) : departures.length === 0 ? (
        <div className="p-12 text-center bg-white rounded-2xl border border-slate-200 text-slate-500 space-y-3">
          <p className="text-base font-semibold text-slate-800">
            Hiện chưa có chuyến khởi hành nào phù hợp bộ lọc.
          </p>
          {hasActiveFilter ? (
            <button
              type="button"
              onClick={handleResetFilters}
              className="dpv-btn inline-flex rounded-xl bg-emerald-600 px-4 py-2 text-xs font-semibold text-white hover:bg-emerald-700"
            >
              Xem toàn bộ chuyến đi
            </button>
          ) : null}
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {departures.map((dep, index) => {
            const liked = wishlistIds.has(dep.tourId);
            const lowSeats = dep.remainingSeats > 0 && dep.remainingSeats <= 5;
            const detailUrl = `/role/khach-hang/departures/${dep.departureId}`;
            const staggerClass = `dpv-stagger-${(index % 6) + 1}`;

            return (
              <article
                key={dep.departureId}
                className={`dpv-card dpv-card-press dpv-fade-up ${staggerClass} group overflow-hidden rounded-2xl border border-slate-200 bg-white flex flex-col justify-between hover:border-emerald-300`}
              >
                {/* Cover + Badges + Heart */}
                <div className="relative h-52 w-full overflow-hidden bg-slate-100">
                  <Link href={detailUrl} className="block h-full w-full">
                    <TourMediaImage
                      src={dep.coverImageUrl}
                      alt={dep.tourName}
                      fallbackTitle={dep.tourName}
                      fallbackBadge={`${dep.days}N${dep.nights}Đ • ${dep.departureCode}`}
                      className="h-full w-full object-cover transition-transform duration-500 ease-out group-hover:scale-105"
                    />
                  </Link>
                  <div className="pointer-events-none absolute inset-0 bg-gradient-to-t from-slate-950/65 via-transparent to-black/15" />

                  <div className="absolute top-3 left-3 right-3 flex items-start justify-between gap-2">
                    <span className="rounded-full bg-slate-950/70 px-2.5 py-1 text-[11px] font-bold text-white backdrop-blur-md">
                      {dep.departureCode}
                    </span>
                    <WishlistButton
                      variant="icon"
                      liked={liked}
                      busy={busyWishlistTourId === dep.tourId}
                      onToggle={() => handleToggleWishlist(dep)}
                    />
                  </div>

                  <div className="pointer-events-none absolute bottom-3 left-3 right-3 flex items-center justify-between gap-2 text-white">
                    <span className="rounded-lg bg-white/20 px-2.5 py-1 text-[11px] font-semibold backdrop-blur-md">
                      {dep.days} ngày {dep.nights} đêm
                    </span>
                    {dep.galleryCount > 0 ? (
                      <span className="rounded-lg bg-black/45 px-2 py-1 text-[11px] font-medium backdrop-blur-md">
                        📷 {dep.galleryCount + (dep.coverImageUrl ? 1 : 0)} ảnh
                      </span>
                    ) : null}
                  </div>
                </div>

                {/* Details */}
                <div className="p-5 flex-1 flex flex-col justify-between gap-4">
                  <div className="space-y-2.5">
                    <div className="flex flex-wrap items-center gap-1.5 text-[11px]">
                      <span className="rounded-md bg-slate-100 px-2 py-0.5 font-semibold text-slate-700">
                        {dep.tourCode}
                      </span>
                      {dep.tourTypeName ? (
                        <span className="rounded-md bg-emerald-50 px-2 py-0.5 font-semibold text-emerald-700">
                          {dep.tourTypeName}
                        </span>
                      ) : null}
                      <span
                        className={`rounded-md px-2 py-0.5 font-semibold ${
                          lowSeats
                            ? "bg-amber-50 text-amber-700 border border-amber-200"
                            : "bg-blue-50 text-blue-700"
                        }`}
                      >
                        Còn {dep.remainingSeats}/{dep.maxSeats} chỗ
                      </span>
                    </div>

                    <Link href={detailUrl} className="block">
                      <h2 className="font-bold text-slate-900 line-clamp-2 group-hover:text-emerald-700 transition-colors">
                        {dep.tourName}
                      </h2>
                    </Link>

                    {dep.shortDescription ? (
                      <p className="text-xs text-slate-600 line-clamp-2 leading-relaxed">
                        {dep.shortDescription}
                      </p>
                    ) : null}

                    {/* 2 time milestones */}
                    <div className="rounded-xl border border-slate-100 bg-slate-50 px-3 py-2 text-xs flex items-center justify-between gap-2">
                      <span className="text-slate-500 font-medium">Lịch đi → về</span>
                      <strong className="text-slate-900 whitespace-nowrap">
                        {formatDateVi(dep.startDateUtc)} → {formatDateVi(dep.endDateUtc)}
                      </strong>
                    </div>
                  </div>

                  <div className="pt-3 border-t border-slate-100 space-y-3">
                    <div className="flex items-center justify-between">
                      <div>
                        <div className="text-[11px] text-slate-500">Giá người lớn</div>
                        <div className="text-lg font-extrabold text-emerald-700">
                          {formatVnd(dep.adultPrice)}
                        </div>
                      </div>
                      <Link
                        href={detailUrl}
                        className="text-xs font-semibold text-slate-700 hover:text-emerald-700 hover:underline"
                      >
                        Xem lịch trình →
                      </Link>
                    </div>

                    <div className="grid grid-cols-2 gap-2">
                      <button
                        type="button"
                        onClick={() => handleAddToCart(dep, false)}
                        className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                      >
                        + Giỏ hàng
                      </button>
                      <button
                        type="button"
                        disabled={dep.remainingSeats <= 0}
                        onClick={() => handleAddToCart(dep, true)}
                        className="dpv-btn rounded-xl bg-emerald-600 px-3 py-2 text-xs font-semibold text-white hover:bg-emerald-700 disabled:opacity-45"
                      >
                        Đặt ngay
                      </button>
                    </div>
                  </div>
                </div>
              </article>
            );
          })}
        </div>
      )}

      {totalPages > 1 ? (
        <div className="flex items-center justify-center gap-3 pt-2">
          <button
            type="button"
            disabled={filters.page <= 1}
            onClick={() => {
              setLoading(true);
              setFilters((f) => ({ ...f, page: Math.max(1, f.page - 1) }));
            }}
            className="dpv-btn px-4 py-2 rounded-xl border border-slate-300 bg-white text-sm font-semibold disabled:opacity-40"
          >
            ← Trang trước
          </button>
          <span className="text-sm font-medium text-slate-600">
            Trang {filters.page} / {totalPages}
          </span>
          <button
            type="button"
            disabled={filters.page >= totalPages}
            onClick={() => {
              setLoading(true);
              setFilters((f) => ({ ...f, page: Math.min(totalPages, f.page + 1) }));
            }}
            className="dpv-btn px-4 py-2 rounded-xl border border-slate-300 bg-white text-sm font-semibold disabled:opacity-40"
          >
            Trang sau →
          </button>
        </div>
      ) : null}
    </div>
  );
}
