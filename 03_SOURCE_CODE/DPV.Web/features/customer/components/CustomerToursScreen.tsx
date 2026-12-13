"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useMemo, useState } from "react";
import { useCustomerContext } from "./CustomerContext";
import { CustomerEmptyState } from "./CustomerUiPrimitives";
import { TourCard } from "./TourCard";

type SortMode = "FEATURED" | "PRICE_ASC" | "PRICE_DESC" | "RATING_DESC" | "EARLIEST_DEPARTURE";

const PAGE_SIZE = 4;

export function CustomerToursScreen() {
  const searchParams = useSearchParams();
  const { tours, favoriteTourIds, toggleFavorite, getDeparturesForTour } = useCustomerContext();

  const [searchText, setSearchText] = useState(() => searchParams.get("q") || "");
  const [country, setCountry] = useState("ALL");
  const [province, setProvince] = useState("ALL");
  const [category, setCategory] = useState(() => searchParams.get("category") || "ALL");
  const [priceRange, setPriceRange] = useState(() => searchParams.get("price") || "ALL");
  const [departureMonth, setDepartureMonth] = useState("ALL");
  const [onlyAvailable, setOnlyAvailable] = useState(true);
  const [onlyFavorites, setOnlyFavorites] = useState(false);
  const [sortMode, setSortMode] = useState<SortMode>("FEATURED");
  const [currentPage, setCurrentPage] = useState(1);
  const [mobileFilterOpen, setMobileFilterOpen] = useState(false);

  const countries = useMemo(() => Array.from(new Set(tours.map((t) => t.country))), [tours]);
  const provinces = useMemo(() => Array.from(new Set(tours.map((t) => t.province))), [tours]);
  const categories = useMemo(() => Array.from(new Set(tours.map((t) => t.category))), [tours]);

  const enrichedTours = useMemo(() => {
    return tours
      .filter((t) => t.publishStatus === "CONG_KHAI")
      .map((tour) => {
        const deps = getDeparturesForTour(tour.id);
        const openDeps = deps.filter((d) => d.status === "MO_DANG_KY" && d.remainingSeats > 0);
        const minPrice =
          openDeps.length > 0
            ? Math.min(...openDeps.map((d) => d.adultPrice))
            : deps[0]?.adultPrice ?? 0;
        const earliestIso = openDeps[0]?.startDateIso ?? "9999-12-31";
        return { tour, deps, openDeps, minPrice, earliestIso };
      });
  }, [tours, getDeparturesForTour]);

  const filteredTours = useMemo(() => {
    const term = searchText.trim().toLowerCase();
    const matched = enrichedTours.filter(({ tour, deps, openDeps, minPrice }) => {
      if (onlyAvailable && openDeps.length === 0) return false;
      if (onlyFavorites && !favoriteTourIds.includes(tour.id)) return false;
      if (country !== "ALL" && tour.country !== country) return false;
      if (province !== "ALL" && tour.province !== province) return false;
      if (category !== "ALL" && tour.category !== category) return false;

      if (priceRange === "UNDER_3M" && minPrice >= 3_000_000) return false;
      if (priceRange === "3M_6M" && (minPrice < 3_000_000 || minPrice > 6_000_000)) return false;
      if (priceRange === "OVER_6M" && minPrice <= 6_000_000) return false;

      if (departureMonth !== "ALL") {
        const hasMonth = deps.some((d) => d.startDateIso.startsWith(departureMonth));
        if (!hasMonth) return false;
      }

      if (term) {
        const hay = `${tour.name} ${tour.code} ${tour.province} ${tour.country} ${tour.destinations.join(" ")}`.toLowerCase();
        if (!hay.includes(term)) return false;
      }

      return true;
    });

    return [...matched].sort((a, b) => {
      switch (sortMode) {
        case "PRICE_ASC":
          return a.minPrice - b.minPrice;
        case "PRICE_DESC":
          return b.minPrice - a.minPrice;
        case "RATING_DESC":
          return b.tour.rating - a.tour.rating;
        case "EARLIEST_DEPARTURE":
          return a.earliestIso.localeCompare(b.earliestIso);
        default:
          return Number(b.tour.isFeatured) - Number(a.tour.isFeatured);
      }
    });
  }, [
    enrichedTours,
    searchText,
    onlyAvailable,
    onlyFavorites,
    favoriteTourIds,
    country,
    province,
    category,
    priceRange,
    departureMonth,
    sortMode,
  ]);

  const totalPages = Math.max(1, Math.ceil(filteredTours.length / PAGE_SIZE));
  const safePage = Math.min(currentPage, totalPages);
  const pagedTours = filteredTours.slice((safePage - 1) * PAGE_SIZE, safePage * PAGE_SIZE);

  const resetFilters = () => {
    setSearchText("");
    setCountry("ALL");
    setProvince("ALL");
    setCategory("ALL");
    setPriceRange("ALL");
    setDepartureMonth("ALL");
    setOnlyAvailable(true);
    setOnlyFavorites(false);
    setSortMode("FEATURED");
    setCurrentPage(1);
  };

  const renderFilterForm = () => (
    <div className="space-y-4 text-xs sm:text-sm">
      <div className="flex items-center justify-between">
        <h2 className="text-sm font-bold text-slate-900">Bộ lọc tìm kiếm</h2>
        <button
          type="button"
          onClick={resetFilters}
          className="text-xs font-semibold text-blue-700 hover:underline"
        >
          Xóa bộ lọc
        </button>
      </div>

      <div>
        <label htmlFor="tours-search" className="block text-xs font-bold text-slate-700">
          Từ khóa / Điểm đến
        </label>
        <input
          id="tours-search"
          type="search"
          value={searchText}
          onChange={(e) => {
            setSearchText(e.target.value);
            setCurrentPage(1);
          }}
          placeholder="Tên tour, Hạ Long, Đà Nẵng..."
          className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
        />
      </div>

      <div>
        <label htmlFor="tours-country" className="block text-xs font-bold text-slate-700">
          Quốc gia
        </label>
        <select
          id="tours-country"
          value={country}
          onChange={(e) => {
            setCountry(e.target.value);
            setCurrentPage(1);
          }}
          className="mt-1.5 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
        >
          <option value="ALL">Tất cả quốc gia</option>
          {countries.map((c) => (
            <option key={c} value={c}>
              {c}
            </option>
          ))}
        </select>
      </div>

      <div>
        <label htmlFor="tours-province" className="block text-xs font-bold text-slate-700">
          Tỉnh / Điểm đến chính
        </label>
        <select
          id="tours-province"
          value={province}
          onChange={(e) => {
            setProvince(e.target.value);
            setCurrentPage(1);
          }}
          className="mt-1.5 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
        >
          <option value="ALL">Tất cả điểm đến</option>
          {provinces.map((p) => (
            <option key={p} value={p}>
              {p}
            </option>
          ))}
        </select>
      </div>

      <div>
        <label htmlFor="tours-category" className="block text-xs font-bold text-slate-700">
          Loại hình Tour
        </label>
        <select
          id="tours-category"
          value={category}
          onChange={(e) => {
            setCategory(e.target.value);
            setCurrentPage(1);
          }}
          className="mt-1.5 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
        >
          <option value="ALL">Tất cả loại hình</option>
          {categories.map((cat) => (
            <option key={cat} value={cat}>
              {cat}
            </option>
          ))}
        </select>
      </div>

      <div>
        <label htmlFor="tours-month" className="block text-xs font-bold text-slate-700">
          Thời gian khởi hành
        </label>
        <select
          id="tours-month"
          value={departureMonth}
          onChange={(e) => {
            setDepartureMonth(e.target.value);
            setCurrentPage(1);
          }}
          className="mt-1.5 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
        >
          <option value="ALL">Mọi thời gian</option>
          <option value="2026-12">Tháng 12 / 2026</option>
          <option value="2027-01">Tháng 01 / 2027</option>
        </select>
      </div>

      <div>
        <label htmlFor="tours-price" className="block text-xs font-bold text-slate-700">
          Khoảng giá người lớn
        </label>
        <select
          id="tours-price"
          value={priceRange}
          onChange={(e) => {
            setPriceRange(e.target.value);
            setCurrentPage(1);
          }}
          className="mt-1.5 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
        >
          <option value="ALL">Mọi mức giá</option>
          <option value="UNDER_3M">Dưới 3.000.000 đ</option>
          <option value="3M_6M">3.000.000 – 6.000.000 đ</option>
          <option value="OVER_6M">Trên 6.000.000 đ</option>
        </select>
      </div>

      <div className="space-y-2 pt-2 border-t border-slate-100">
        <label className="flex items-center gap-2 text-xs font-semibold text-slate-700 cursor-pointer">
          <input
            type="checkbox"
            checked={onlyAvailable}
            onChange={(e) => {
              setOnlyAvailable(e.target.checked);
              setCurrentPage(1);
            }}
            className="h-4 w-4 rounded border-slate-300 text-blue-600"
          />
          Chỉ hiển thị Tour có đợt còn chỗ
        </label>

        <label className="flex items-center gap-2 text-xs font-semibold text-slate-700 cursor-pointer">
          <input
            type="checkbox"
            checked={onlyFavorites}
            onChange={(e) => {
              setOnlyFavorites(e.target.checked);
              setCurrentPage(1);
            }}
            className="h-4 w-4 rounded border-slate-300 text-rose-600"
          />
          Chỉ xem Tour đã yêu thích ({favoriteTourIds.length})
        </label>
      </div>
    </div>
  );

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 py-6 sm:py-8 space-y-6">
      {/* Breadcrumb & Header */}
      <div className="space-y-2">
        <nav className="text-xs text-slate-500 flex items-center gap-1.5" aria-label="Breadcrumb">
          <Link href="/customer/home" className="hover:text-blue-700">
            Trang chủ
          </Link>
          <span>/</span>
          <span className="font-semibold text-slate-800">Danh sách Tour</span>
        </nav>

        <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-3">
          <div>
            <p className="text-[11px] font-bold tracking-wider text-blue-700 uppercase">
              DPVWEBUserDanhSachTour • TOUR CÔNG KHAI
            </p>
            <h1 className="text-2xl sm:text-3xl font-bold text-slate-900">Khám Phá Danh Sách Tour Du Lịch</h1>
            <p className="text-xs sm:text-sm text-slate-500 mt-0.5">
              Tìm thấy <strong className="text-slate-900">{filteredTours.length}</strong> chương trình Tour đang công
              khai mở bán (dữ liệu mẫu).
            </p>
          </div>

          <div className="flex items-center gap-2">
            <button
              type="button"
              onClick={() => setMobileFilterOpen((prev) => !prev)}
              className="lg:hidden rounded-xl border border-slate-200 bg-white px-3.5 py-2 text-xs font-bold text-slate-800 hover:bg-slate-50"
            >
              {mobileFilterOpen ? "Ẩn bộ lọc" : "Bộ lọc"}
            </button>

            <select
              aria-label="Sắp xếp danh sách Tour"
              value={sortMode}
              onChange={(e) => setSortMode(e.target.value as SortMode)}
              className="rounded-xl border border-slate-200 bg-white px-3.5 py-2 text-xs sm:text-sm font-semibold text-slate-800 focus:border-blue-500 focus:outline-none"
            >
              <option value="FEATURED">Sắp xếp: Nổi bật nhất</option>
              <option value="PRICE_ASC">Giá tăng dần</option>
              <option value="PRICE_DESC">Giá giảm dần</option>
              <option value="RATING_DESC">Đánh giá cao nhất</option>
              <option value="EARLIEST_DEPARTURE">Khởi hành sớm nhất</option>
            </select>
          </div>
        </div>
      </div>

      {/* Mobile collapsible filter panel */}
      {mobileFilterOpen ? (
        <div className="lg:hidden rounded-2xl border border-slate-200 bg-white p-4 shadow-xs">
          {renderFilterForm()}
        </div>
      ) : null}

      {/* Desktop 2-Column Layout */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
        <aside className="hidden lg:block lg:col-span-3">
          <div className="sticky top-20 rounded-2xl border border-slate-200 bg-white p-5 shadow-xs">
            {renderFilterForm()}
          </div>
        </aside>

        <div className="lg:col-span-9 space-y-5">
          {pagedTours.length === 0 ? (
            <CustomerEmptyState
              title="Không tìm thấy chương trình Tour phù hợp"
              description="Thử mở rộng khoảng giá, thay đổi điểm đến hoặc xóa bớt bộ lọc để xem toàn bộ Tour đang mở bán."
              action={
                <button
                  type="button"
                  onClick={resetFilters}
                  className="rounded-xl bg-blue-600 px-4 py-2 text-xs sm:text-sm font-bold text-white hover:bg-blue-700"
                >
                  Đặt lại bộ lọc
                </button>
              }
            />
          ) : (
            <>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4 sm:gap-5">
                {pagedTours.map(({ tour, deps }) => (
                  <TourCard
                    key={tour.id}
                    tour={tour}
                    departures={deps}
                    isFavorite={favoriteTourIds.includes(tour.id)}
                    onToggleFavorite={toggleFavorite}
                  />
                ))}
              </div>

              {/* Pagination */}
              {totalPages > 1 ? (
                <div className="flex items-center justify-between gap-3 rounded-2xl border border-slate-200 bg-white px-4 py-3 text-xs sm:text-sm">
                  <p className="text-slate-500">
                    Trang <strong className="text-slate-900">{safePage}</strong> / {totalPages} (Hiển thị{" "}
                    {pagedTours.length} / {filteredTours.length} Tour)
                  </p>
                  <div className="flex items-center gap-1.5">
                    <button
                      type="button"
                      disabled={safePage <= 1}
                      onClick={() => setCurrentPage((p) => Math.max(1, p - 1))}
                      className="rounded-lg border border-slate-200 px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-40 disabled:cursor-not-allowed"
                    >
                      ← Trước
                    </button>
                    {Array.from({ length: totalPages }, (_, idx) => idx + 1).map((pageNum) => (
                      <button
                        key={pageNum}
                        type="button"
                        onClick={() => setCurrentPage(pageNum)}
                        className={`rounded-lg px-3 py-1.5 font-bold ${
                          pageNum === safePage
                            ? "bg-blue-600 text-white"
                            : "border border-slate-200 text-slate-700 hover:bg-slate-50"
                        }`}
                      >
                        {pageNum}
                      </button>
                    ))}
                    <button
                      type="button"
                      disabled={safePage >= totalPages}
                      onClick={() => setCurrentPage((p) => Math.min(totalPages, p + 1))}
                      className="rounded-lg border border-slate-200 px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-40 disabled:cursor-not-allowed"
                    >
                      Tiếp →
                    </button>
                  </div>
                </div>
              ) : null}
            </>
          )}
        </div>
      </div>
    </div>
  );
}
