"use client";

import Link from "next/link";
import { useEffect, useMemo, useState, type FormEvent } from "react";
import { useRouter } from "next/navigation";
import { CulturalTravelBannerDecor } from "@/components/ui/CulturalTravelBannerDecor";
import { useToast } from "@/components/ui/DpvToast";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { WishlistButton } from "@/components/ui/WishlistButton";
import {
  fetchPublicDestinations,
  type PublicDestinationsCatalog,
} from "@/features/admin/services/admin-dashboard.service";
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

const BUDGET_PRESETS = [
  { id: "all", label: "Tất cả mức giá", min: undefined, max: undefined },
  { id: "under5", label: "Dưới 5 triệu", min: undefined, max: 5_000_000 },
  { id: "5to10", label: "5 – 10 triệu", min: 5_000_000, max: 10_000_000 },
  { id: "10to20", label: "10 – 20 triệu", min: 10_000_000, max: 20_000_000 },
  { id: "over20", label: "Trên 20 triệu", min: 20_000_000, max: undefined },
] as const;

const DEPARTURE_CITIES = [
  "Tất cả điểm khởi hành",
  "TP. Hồ Chí Minh",
  "Hà Nội",
  "Đà Nẵng",
  "Cần Thơ",
] as const;

export default function KhachHangExploreToursPage() {
  const router = useRouter();
  const { showToast } = useToast();

  const [destinations, setDestinations] = useState<PublicDestinationsCatalog>({
    countries: [],
    provinces: [],
    places: [],
  });
  const [selectedCountry, setSelectedCountry] = useState<string>("");
  const [departureCity, setDepartureCity] = useState<string>("Tất cả điểm khởi hành");
  const [searchInput, setSearchInput] = useState("");
  const [fromDateInput, setFromDateInput] = useState("");
  const [budgetPreset, setBudgetPreset] = useState<string>("all");
  const [sortBy, setSortBy] = useState<"soonest" | "price_asc" | "price_desc">("soonest");
  const [viewMode, setViewMode] = useState<"grid" | "list">("grid");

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
    void fetchPublicDestinations()
      .then((catalog) => setDestinations(catalog))
      .catch(() => {});
  }, []);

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
            pageSize: 12,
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

  const activeCountryObj = useMemo(() => {
    if (!selectedCountry) return null;
    return (
      destinations.countries.find(
        (c) => c.name.toLowerCase() === selectedCountry.toLowerCase()
      ) ?? null
    );
  }, [destinations.countries, selectedCountry]);

  // Dynamic Hero Banner: Country banner -> matching tour cover -> first tour cover -> gradient
  const heroBannerImage = useMemo(() => {
    if (activeCountryObj?.bannerImageUrl) return activeCountryObj.bannerImageUrl;
    if (selectedCountry) {
      const lower = selectedCountry.toLowerCase();
      const matchingTour = departures.find(
        (d) =>
          d.coverImageUrl &&
          (d.tourName.toLowerCase().includes(lower) ||
            (d.shortDescription ?? "").toLowerCase().includes(lower))
      );
      if (matchingTour?.coverImageUrl) return matchingTour.coverImageUrl;
    }
    return departures.find((d) => d.coverImageUrl)?.coverImageUrl ?? null;
  }, [activeCountryObj, selectedCountry, departures]);

  const sortedDepartures = useMemo(() => {
    const list = [...departures];
    if (sortBy === "price_asc") {
      list.sort((a, b) => a.adultPrice - b.adultPrice);
    } else if (sortBy === "price_desc") {
      list.sort((a, b) => b.adultPrice - a.adultPrice);
    } else {
      list.sort(
        (a, b) =>
          new Date(a.startDateUtc).getTime() - new Date(b.startDateUtc).getTime()
      );
    }
    return list;
  }, [departures, sortBy]);

  function applyCombinedSearch(nextCountry: string, nextKeyword: string, nextBudget: string, nextFromDate: string) {
    const preset = BUDGET_PRESETS.find((b) => b.id === nextBudget) ?? BUDGET_PRESETS[0];
    const combinedQuery = [nextCountry.trim(), nextKeyword.trim()].filter(Boolean).join(" ");
    setLoading(true);
    setFilters({
      search: combinedQuery,
      minPrice: preset.min,
      maxPrice: preset.max,
      fromDate: nextFromDate || undefined,
      page: 1,
    });
  }

  function handleSearchSubmit(e: FormEvent) {
    e.preventDefault();
    applyCombinedSearch(selectedCountry, searchInput, budgetPreset, fromDateInput);
  }

  function handleSelectCountry(countryName: string) {
    const next = selectedCountry === countryName ? "" : countryName;
    setSelectedCountry(next);
    applyCombinedSearch(next, searchInput, budgetPreset, fromDateInput);
  }

  function handleSelectBudget(presetId: string) {
    setBudgetPreset(presetId);
    applyCombinedSearch(selectedCountry, searchInput, presetId, fromDateInput);
  }

  function handleResetFilters() {
    setSelectedCountry("");
    setDepartureCity("Tất cả điểm khởi hành");
    setSearchInput("");
    setFromDateInput("");
    setBudgetPreset("all");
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
        showToast({ variant: "info", title: "Đã bỏ khỏi Yêu thích", description: dep.tourName });
      } else {
        await addWishlistApi(dep.tourId);
        setWishlistIds((prev) => new Set(prev).add(dep.tourId));
        showToast({ variant: "wishlist", title: "Đã thêm vào Yêu thích ♥", description: dep.tourName });
      }
    } catch (err: unknown) {
      showToast({
        variant: "error",
        title: "Không thể cập nhật Yêu thích",
        description: err instanceof Error ? err.message : undefined,
      });
    } finally {
      setBusyWishlistTourId(null);
    }
  }

  function handleAddToCart(dep: PublicDepartureCardDto) {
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
    showToast({
      variant: "success",
      title: "Đã thêm vào Giỏ hàng",
      description: `Đợt ${dep.departureCode} • ${dep.tourName}`,
    });
  }

  return (
    <div className="space-y-6 dpv-fade-up">
      {/* Dynamic Destination Hero Banner with Cultural Travel Animations */}
      <section className="relative overflow-hidden rounded-3xl bg-gradient-to-r from-sky-600 via-indigo-600 via-55% to-amber-500 text-white shadow-xl shadow-sky-600/20 min-h-[250px] flex flex-col justify-end">
        {heroBannerImage ? (
          // eslint-disable-next-line @next/next/no-img-element
          <img
            src={heroBannerImage}
            alt={selectedCountry || "DPV Tour Banner"}
            className="absolute inset-0 h-full w-full object-cover transition-all duration-700"
          />
        ) : null}
        <div className="absolute inset-0 bg-gradient-to-t from-slate-950/85 via-indigo-950/45 to-sky-900/25" />
        <CulturalTravelBannerDecor variant="customer" />

        <div className="relative p-6 sm:p-8 space-y-3 max-w-3xl">
          <div className="flex flex-wrap items-center gap-2">
            <span className="rounded-full bg-white/20 backdrop-blur-xs border border-white/30 px-3 py-1 text-[11px] font-bold uppercase tracking-wider text-sky-100">
              ✈️ DPV TOUR • Khám phá thế giới
            </span>
            {selectedCountry ? (
              <button
                type="button"
                onClick={() => handleSelectCountry(selectedCountry)}
                className="rounded-full bg-rose-500/85 px-2.5 py-1 text-[11px] font-bold text-white hover:bg-rose-600 cursor-pointer"
              >
                ✕ {selectedCountry}
              </button>
            ) : null}
          </div>

          <h1 className="text-2xl sm:text-4xl font-extrabold tracking-tight text-white drop-shadow-xs">
            {selectedCountry ? `Du lịch ${selectedCountry}` : "Hành trình du lịch mở bán"}
          </h1>
          <p className="text-sm sm:text-base text-slate-100/95 leading-relaxed">
            {activeCountryObj?.description
              ? activeCountryObj.description
              : selectedCountry
                ? `Khám phá các chương trình tour khởi hành mới nhất đến ${selectedCountry} với lịch trình chọn lọc và giá ưu đãi.`
                : "Chọn điểm đến yêu thích bên dưới để xem giới thiệu vùng đất và các đợt khởi hành thực tế đang mở bán."}
          </p>
        </div>
      </section>

      {/* Top Horizontal Search Bar */}
      <section className="rounded-2xl border border-slate-200 bg-white p-4 shadow-sm">
        <form onSubmit={handleSearchSubmit} className="grid grid-cols-1 md:grid-cols-12 gap-3 items-end">
          <div className="md:col-span-3">
            <label className="block text-[11px] font-bold uppercase tracking-wider text-slate-500 mb-1">
              Điểm khởi hành
            </label>
            <select
              value={departureCity}
              onChange={(e) => setDepartureCity(e.target.value)}
              className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2.5 text-sm text-slate-800 focus:border-blue-500 focus:outline-none"
            >
              {DEPARTURE_CITIES.map((city) => (
                <option key={city} value={city}>
                  {city}
                </option>
              ))}
            </select>
          </div>

          <div className="md:col-span-3">
            <label className="block text-[11px] font-bold uppercase tracking-wider text-slate-500 mb-1">
              Điểm đến / Quốc gia
            </label>
            <select
              value={selectedCountry}
              onChange={(e) => {
                const next = e.target.value;
                setSelectedCountry(next);
                applyCombinedSearch(next, searchInput, budgetPreset, fromDateInput);
              }}
              className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2.5 text-sm text-slate-800 focus:border-blue-500 focus:outline-none"
            >
              <option value="">Tất cả điểm đến</option>
              {destinations.countries.map((c) => (
                <option key={c.id} value={c.name}>
                  {c.name}
                </option>
              ))}
            </select>
          </div>

          <div className="md:col-span-3">
            <label className="block text-[11px] font-bold uppercase tracking-wider text-slate-500 mb-1">
              Từ khóa tour
            </label>
            <input
              type="text"
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              placeholder="Tên tour, mã tour, điểm tham quan..."
              className="w-full rounded-xl border border-slate-300 px-3 py-2.5 text-sm text-slate-900 focus:border-blue-500 focus:outline-none"
            />
          </div>

          <div className="md:col-span-2">
            <label className="block text-[11px] font-bold uppercase tracking-wider text-slate-500 mb-1">
              Ngày khởi hành từ
            </label>
            <input
              type="date"
              value={fromDateInput}
              onChange={(e) => setFromDateInput(e.target.value)}
              className="w-full rounded-xl border border-slate-300 px-3 py-2.5 text-sm text-slate-800 focus:border-blue-500 focus:outline-none"
            />
          </div>

          <div className="md:col-span-1 flex gap-2">
            <button
              type="submit"
              className="dpv-btn w-full rounded-xl bg-blue-600 px-3 py-2.5 text-sm font-bold text-white hover:bg-blue-700 cursor-pointer"
            >
              Tìm
            </button>
          </div>
        </form>
      </section>

      {/* Main 2-Column Vietravel-Style Layout */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
        {/* Left Filter Sidebar */}
        <aside className="lg:col-span-3 space-y-5 rounded-2xl border border-slate-200 bg-white p-5 shadow-xs lg:sticky lg:top-20">
          <div className="flex items-center justify-between border-b border-slate-100 pb-3">
            <h2 className="text-sm font-extrabold uppercase tracking-wider text-slate-900">
              Bộ lọc tìm kiếm
            </h2>
            <button
              type="button"
              onClick={handleResetFilters}
              className="text-xs font-semibold text-blue-600 hover:underline cursor-pointer"
            >
              Đặt lại
            </button>
          </div>

          {/* Budget Filter */}
          <div className="space-y-2.5">
            <p className="text-xs font-bold uppercase tracking-wider text-slate-500">
              Ngân sách
            </p>
            <div className="flex flex-wrap gap-1.5">
              {BUDGET_PRESETS.map((preset) => {
                const active = budgetPreset === preset.id;
                return (
                  <button
                    key={preset.id}
                    type="button"
                    onClick={() => handleSelectBudget(preset.id)}
                    className={`rounded-xl px-3 py-1.5 text-xs font-semibold transition-all cursor-pointer ${
                      active
                        ? "bg-blue-600 text-white shadow-xs"
                        : "border border-slate-200 bg-slate-50 text-slate-700 hover:bg-sky-50 hover:border-sky-200"
                    }`}
                  >
                    {preset.label}
                  </button>
                );
              })}
            </div>
          </div>

          {/* Destination Chips */}
          {destinations.countries.length > 0 ? (
            <div className="space-y-2.5 border-t border-slate-100 pt-4">
              <p className="text-xs font-bold uppercase tracking-wider text-slate-500">
                Quốc gia / Điểm đến
              </p>
              <div className="flex flex-wrap gap-1.5">
                {destinations.countries.map((country) => {
                  const active = selectedCountry.toLowerCase() === country.name.toLowerCase();
                  return (
                    <button
                      key={country.id}
                      type="button"
                      onClick={() => handleSelectCountry(country.name)}
                      className={`rounded-xl px-3 py-1.5 text-xs font-semibold transition-all cursor-pointer ${
                        active
                          ? "bg-gradient-to-r from-sky-600 to-blue-600 text-white shadow-xs"
                          : "border border-slate-200 bg-white text-slate-700 hover:bg-sky-50 hover:border-sky-200"
                      }`}
                    >
                      🌏 {country.name}
                    </button>
                  );
                })}
              </div>
            </div>
          ) : null}

          {/* Quick Places Chips */}
          {destinations.places.length > 0 ? (
            <div className="space-y-2.5 border-t border-slate-100 pt-4">
              <p className="text-xs font-bold uppercase tracking-wider text-slate-500">
                Điểm tham quan nổi bật
              </p>
              <div className="flex flex-wrap gap-1.5">
                {destinations.places.slice(0, 10).map((place) => (
                  <button
                    key={place.id}
                    type="button"
                    onClick={() => {
                      setSearchInput(place.name);
                      applyCombinedSearch(selectedCountry, place.name, budgetPreset, fromDateInput);
                    }}
                    className="rounded-lg border border-slate-200 bg-slate-50 px-2.5 py-1 text-[11px] font-medium text-slate-700 hover:bg-blue-50 hover:text-blue-700 cursor-pointer"
                  >
                    📍 {place.name}
                  </button>
                ))}
              </div>
            </div>
          ) : null}
        </aside>

        {/* Right Results Column */}
        <div className="lg:col-span-9 space-y-4">
          {/* Result Header & Sort */}
          <div className="flex flex-wrap items-center justify-between gap-3 rounded-2xl border border-slate-200 bg-white px-4 py-3 shadow-2xs">
            <p className="text-sm text-slate-700">
              Tìm thấy{" "}
              <strong className="text-blue-700 text-base">{totalCount}</strong>{" "}
              chương trình khởi hành
            </p>
            <div className="flex items-center gap-2.5">
              <select
                value={sortBy}
                onChange={(e) => setSortBy(e.target.value as "soonest" | "price_asc" | "price_desc")}
                className="rounded-xl border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700"
              >
                <option value="soonest">Khởi hành sớm nhất</option>
                <option value="price_asc">Giá tăng dần</option>
                <option value="price_desc">Giá giảm dần</option>
              </select>

              <div className="inline-flex rounded-xl border border-slate-200 bg-slate-50 p-0.5">
                <button
                  type="button"
                  onClick={() => setViewMode("grid")}
                  className={`rounded-lg px-2.5 py-1 text-xs font-semibold cursor-pointer ${
                    viewMode === "grid" ? "bg-white text-blue-700 shadow-2xs" : "text-slate-500"
                  }`}
                >
                  Lưới
                </button>
                <button
                  type="button"
                  onClick={() => setViewMode("list")}
                  className={`rounded-lg px-2.5 py-1 text-xs font-semibold cursor-pointer ${
                    viewMode === "list" ? "bg-white text-blue-700 shadow-2xs" : "text-slate-500"
                  }`}
                >
                  Danh sách
                </button>
              </div>
            </div>
          </div>

          {/* Results Grid / List */}
          {error ? (
            <div className="rounded-2xl border border-rose-200 bg-rose-50 p-6 text-center text-sm font-medium text-rose-700">
              {error}
            </div>
          ) : loading ? (
            <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-4">
              {[1, 2, 3, 4, 5, 6].map((i) => (
                <div key={i} className="dpv-skeleton h-80 rounded-2xl border border-slate-200" />
              ))}
            </div>
          ) : sortedDepartures.length === 0 ? (
            <div className="rounded-2xl border border-slate-200 bg-white p-10 text-center space-y-3">
              <p className="text-base font-bold text-slate-800">
                Chưa tìm thấy chuyến khởi hành phù hợp
              </p>
              <p className="text-sm text-slate-500">
                Thử đổi điểm đến, nới rộng mức ngân sách hoặc xóa bộ lọc để xem toàn bộ tour đang mở bán.
              </p>
              <button
                type="button"
                onClick={handleResetFilters}
                className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-xs font-bold text-white hover:bg-blue-700 cursor-pointer"
              >
                Xem tất cả chuyến đi
              </button>
            </div>
          ) : (
            <div
              className={
                viewMode === "grid"
                  ? "grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-5"
                  : "space-y-4"
              }
            >
              {sortedDepartures.map((dep) => {
                const liked = wishlistIds.has(dep.tourId);
                return (
                  <article
                    key={dep.departureId}
                    className={`dpv-card group overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-xs hover:shadow-lg transition-all duration-300 ${
                      viewMode === "list" ? "flex flex-col sm:flex-row" : "flex flex-col"
                    }`}
                  >
                    {/* Cover Image */}
                    <div
                      className={`relative overflow-hidden bg-slate-100 shrink-0 ${
                        viewMode === "list" ? "sm:w-72 h-52 sm:h-auto" : "h-48 w-full"
                      }`}
                    >
                      <Link href={`/role/khach-hang/tours/${encodeURIComponent(dep.tourId)}`}>
                        <TourMediaImage
                          src={dep.coverImageUrl}
                          alt={dep.tourName}
                          className="h-full w-full object-cover transition-transform duration-500 group-hover:scale-105"
                        />
                      </Link>

                      <span className="absolute left-3 top-3 rounded-lg bg-blue-600/90 backdrop-blur-xs px-2.5 py-1 text-[11px] font-bold text-white shadow-xs">
                        {dep.tourTypeName || "Tiêu chuẩn"}
                      </span>

                      <span className="absolute left-3 bottom-3 rounded-lg bg-slate-900/75 backdrop-blur-xs px-2.5 py-1 text-[11px] font-semibold text-white">
                        Còn {dep.remainingSeats} chỗ
                      </span>

                      <div className="absolute right-2.5 top-2.5">
                        <WishlistButton
                          liked={liked}
                          busy={busyWishlistTourId === dep.tourId}
                          onToggle={() => void handleToggleWishlist(dep)}
                        />
                      </div>
                    </div>

                    {/* Card Content */}
                    <div className="flex flex-1 flex-col justify-between p-4 space-y-3">
                      <div className="space-y-2">
                        <Link
                          href={`/role/khach-hang/tours/${encodeURIComponent(dep.tourId)}`}
                          className="block text-sm font-extrabold text-slate-900 line-clamp-2 group-hover:text-blue-700 transition-colors"
                        >
                          {dep.tourName}
                        </Link>

                        <div className="grid grid-cols-2 gap-x-3 gap-y-1.5 text-xs text-slate-600">
                          <div className="flex items-center gap-1.5 truncate">
                            <span>🏷️</span>
                            <span className="font-mono font-bold text-blue-700 truncate">
                              {dep.tourCode}
                            </span>
                          </div>
                          <div className="flex items-center gap-1.5">
                            <span>⏱️</span>
                            <span>
                              {dep.days}N{dep.nights}Đ
                            </span>
                          </div>
                          <div className="flex items-center gap-1.5 col-span-2">
                            <span>📅</span>
                            <span>Khởi hành:</span>
                            <span className="rounded-md bg-sky-50 border border-sky-200 px-2 py-0.5 font-bold text-sky-800">
                              {formatDateVi(dep.startDateUtc)}
                            </span>
                          </div>
                        </div>
                      </div>

                      <div className="border-t border-slate-100 pt-3 flex items-end justify-between gap-2">
                        <div>
                          <p className="text-[11px] text-slate-500">Giá từ:</p>
                          <p className="text-lg font-extrabold text-rose-600 leading-tight">
                            {formatVnd(dep.adultPrice)}
                          </p>
                        </div>

                        <div className="flex items-center gap-1.5">
                          <button
                            type="button"
                            onClick={() => handleAddToCart(dep)}
                            title="Thêm vào giỏ hàng"
                            className="dpv-btn rounded-xl border border-slate-200 bg-slate-50 px-2.5 py-2 text-xs font-bold text-slate-700 hover:bg-sky-50 hover:text-sky-700 cursor-pointer"
                          >
                            🛒
                          </button>
                          <button
                            type="button"
                            onClick={() =>
                              router.push(
                                `/role/khach-hang/tours/${encodeURIComponent(dep.tourId)}`
                              )
                            }
                            className="dpv-btn rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-bold text-white hover:bg-blue-700 cursor-pointer"
                          >
                            Xem chi tiết
                          </button>
                        </div>
                      </div>
                    </div>
                  </article>
                );
              })}
            </div>
          )}

          {/* Pagination */}
          {totalPages > 1 ? (
            <div className="flex items-center justify-center gap-2 pt-3">
              <button
                type="button"
                disabled={filters.page <= 1}
                onClick={() => {
                  setLoading(true);
                  setFilters((f) => ({ ...f, page: Math.max(1, f.page - 1) }));
                }}
                className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 disabled:opacity-40 cursor-pointer"
              >
                ← Trang trước
              </button>
              <span className="text-xs font-semibold text-slate-600">
                Trang {filters.page} / {totalPages}
              </span>
              <button
                type="button"
                disabled={filters.page >= totalPages}
                onClick={() => {
                  setLoading(true);
                  setFilters((f) => ({ ...f, page: f.page + 1 }));
                }}
                className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 disabled:opacity-40 cursor-pointer"
              >
                Trang sau →
              </button>
            </div>
          ) : null}
        </div>
      </div>
    </div>
  );
}
