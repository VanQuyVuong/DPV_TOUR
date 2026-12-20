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
  fetchPublicToursApi,
  fetchWishlistApi,
  formatVnd,
  removeWishlistApi,
} from "@/features/customer/services/customer-api.service";
import type {
  PublicDepartureCardDto,
  PublicTourDto,
} from "@/features/customer/types/customer-api.types";
import { parseTourStructuredContent } from "@/lib/tour/tour-structured-content";

function formatShortDayMonth(iso: string): string {
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return "—";
  const dd = String(d.getDate()).padStart(2, "0");
  const mm = String(d.getMonth() + 1).padStart(2, "0");
  return `${dd}/${mm}`;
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

interface GroupedTourCard {
  tour: PublicTourDto;
  departureFrom: string;
  destinationCountry: string;
  destinationProvince: string;
  transport: string;
  tourLine: string;
  upcomingDepartures: PublicDepartureCardDto[];
  minPrice: number;
  soonestStartMs: number;
}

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
  const [appliedSearch, setAppliedSearch] = useState("");
  const [fromDateInput, setFromDateInput] = useState("");
  const [budgetPreset, setBudgetPreset] = useState<string>("all");
  const [sortBy, setSortBy] = useState<"soonest" | "price_asc" | "price_desc">("soonest");
  const [viewMode, setViewMode] = useState<"grid" | "list">("grid");

  const [tours, setTours] = useState<PublicTourDto[]>([]);
  const [departures, setDepartures] = useState<PublicDepartureCardDto[]>([]);
  const [wishlistIds, setWishlistIds] = useState<Set<string>>(new Set());
  const [busyWishlistTourId, setBusyWishlistTourId] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [nowMs] = useState<number>(() => Date.now());

  useEffect(() => {
    let active = true;
    Promise.all([
      fetchPublicToursApi({ page: 1, pageSize: 100 }),
      fetchPublicDeparturesApi({ page: 1, pageSize: 200 }),
      fetchPublicDestinations().catch(() => ({ countries: [], provinces: [], places: [] })),
      fetchWishlistApi().catch(() => []),
    ])
      .then(([tourPage, depPage, destCatalog, wishlist]) => {
        if (!active) return;
        setTours(tourPage.items);
        setDepartures(depPage.items);
        setDestinations(destCatalog);
        setWishlistIds(new Set(wishlist.map((w) => w.tourId)));
        setError(null);
      })
      .catch((err: unknown) => {
        if (active) {
          setError(err instanceof Error ? err.message : "Không thể tải danh sách chương trình tour.");
        }
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);

  // Group all upcoming departures by tourId (auto-hides past dates!)
  const groupedTours = useMemo<GroupedTourCard[]>(() => {
    const depsByTour = new Map<string, PublicDepartureCardDto[]>();

    for (const dep of departures) {
      const startMs = new Date(dep.startDateUtc).getTime();
      // Auto-hide departures whose date has already passed
      if (Number.isNaN(startMs) || startMs < nowMs) continue;
      const arr = depsByTour.get(dep.tourId);
      if (arr) arr.push(dep);
      else depsByTour.set(dep.tourId, [dep]);
    }

    const cards: GroupedTourCard[] = [];
    for (const tour of tours) {
      const upcoming = (depsByTour.get(tour.id) ?? []).sort(
        (a, b) => new Date(a.startDateUtc).getTime() - new Date(b.startDateUtc).getTime()
      );
      if (upcoming.length === 0) continue;

      const meta = parseTourStructuredContent(tour.description);
      const prices = upcoming.map((d) => d.adultPrice).filter((p) => p > 0);
      const minPrice = prices.length > 0 ? Math.min(...prices) : tour.adultPrice;
      const soonestStartMs = new Date(upcoming[0].startDateUtc).getTime();

      cards.push({
        tour,
        departureFrom: meta.departureFrom || "TP. Hồ Chí Minh",
        destinationCountry: meta.destinationCountry || "Việt Nam",
        destinationProvince: meta.destinationProvince || "",
        transport: meta.transport || "Máy bay, Xe du lịch",
        tourLine: meta.tourLine || tour.tourTypeName || "Tiêu chuẩn",
        upcomingDepartures: upcoming,
        minPrice,
        soonestStartMs,
      });
    }

    return cards;
  }, [tours, departures, nowMs]);

  // Accurate client-side filtering across Departure City, Country, Keyword, Date, and Budget
  const filteredTours = useMemo(() => {
    const preset = BUDGET_PRESETS.find((b) => b.id === budgetPreset) ?? BUDGET_PRESETS[0];
    const keyword = appliedSearch.trim().toLowerCase();
    const countryLower = selectedCountry.trim().toLowerCase();
    const cityLower =
      departureCity !== "Tất cả điểm khởi hành" ? departureCity.trim().toLowerCase() : "";
    const fromDateMs = fromDateInput ? new Date(`${fromDateInput}T00:00:00`).getTime() : null;

    const list = groupedTours.filter((card) => {
      if (cityLower) {
        const cardCity = card.departureFrom.toLowerCase();
        if (!cardCity.includes(cityLower)) return false;
      }

      if (countryLower) {
        const haystack = [
          card.destinationCountry,
          card.destinationProvince,
          card.tour.name,
          card.tour.shortDescription ?? "",
          ...card.tour.destinations.map((d) => `${d.placeName} ${d.provinceName ?? ""}`),
        ]
          .join(" ")
          .toLowerCase();
        if (!haystack.includes(countryLower)) return false;
      }

      if (keyword) {
        const haystack = [
          card.tour.code,
          card.tour.name,
          card.tour.shortDescription ?? "",
          card.destinationCountry,
          card.destinationProvince,
          card.departureFrom,
          ...card.tour.destinations.map((d) => `${d.placeName} ${d.provinceName ?? ""}`),
        ]
          .join(" ")
          .toLowerCase();
        if (!haystack.includes(keyword)) return false;
      }

      if (preset.min !== undefined && card.minPrice < preset.min) return false;
      if (preset.max !== undefined && card.minPrice > preset.max) return false;

      if (fromDateMs !== null && !Number.isNaN(fromDateMs)) {
        const hasMatchingDate = card.upcomingDepartures.some(
          (d) => new Date(d.startDateUtc).getTime() >= fromDateMs
        );
        if (!hasMatchingDate) return false;
      }

      return true;
    });

    const sorted = [...list];
    if (sortBy === "price_asc") sorted.sort((a, b) => a.minPrice - b.minPrice);
    else if (sortBy === "price_desc") sorted.sort((a, b) => b.minPrice - a.minPrice);
    else sorted.sort((a, b) => a.soonestStartMs - b.soonestStartMs);

    return sorted;
  }, [groupedTours, departureCity, selectedCountry, appliedSearch, budgetPreset, fromDateInput, sortBy]);

  const activeCountryObj = useMemo(() => {
    if (!selectedCountry) return null;
    return (
      destinations.countries.find(
        (c) => c.name.toLowerCase() === selectedCountry.toLowerCase()
      ) ?? null
    );
  }, [destinations.countries, selectedCountry]);

  const heroBannerImage = useMemo(() => {
    if (activeCountryObj?.bannerImageUrl) return activeCountryObj.bannerImageUrl;
    if (selectedCountry) {
      const match = filteredTours.find((c) => c.tour.coverImageUrl);
      if (match?.tour.coverImageUrl) return match.tour.coverImageUrl;
    }
    return groupedTours.find((c) => c.tour.coverImageUrl)?.tour.coverImageUrl ?? null;
  }, [activeCountryObj, selectedCountry, filteredTours, groupedTours]);

  function handleSearchSubmit(e: FormEvent) {
    e.preventDefault();
    setAppliedSearch(searchInput.trim());
  }

  function handleResetFilters() {
    setSelectedCountry("");
    setDepartureCity("Tất cả điểm khởi hành");
    setSearchInput("");
    setAppliedSearch("");
    setFromDateInput("");
    setBudgetPreset("all");
  }

  async function handleToggleWishlist(tour: PublicTourDto) {
    const liked = wishlistIds.has(tour.id);
    setBusyWishlistTourId(tour.id);
    try {
      if (liked) {
        await removeWishlistApi(tour.id);
        setWishlistIds((prev) => {
          const next = new Set(prev);
          next.delete(tour.id);
          return next;
        });
        showToast({ variant: "info", title: "Đã bỏ khỏi Yêu thích", description: tour.name });
      } else {
        await addWishlistApi(tour.id);
        setWishlistIds((prev) => new Set(prev).add(tour.id));
        showToast({ variant: "wishlist", title: "Đã thêm vào Yêu thích ♥", description: tour.name });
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

  return (
    <div className="space-y-6 dpv-fade-up">
      {/* Dynamic Destination Hero Banner with Cultural Travel Animations */}
      <section className="relative overflow-hidden rounded-3xl bg-gradient-to-r from-sky-600 via-indigo-600 via-55% to-amber-500 text-white shadow-xl shadow-sky-600/20 min-h-[240px] flex flex-col justify-end">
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
              ✈️ DPV TOUR • Khám phá &amp; Nghỉ dưỡng
            </span>
            {selectedCountry ? (
              <button
                type="button"
                onClick={() => setSelectedCountry("")}
                className="rounded-full bg-rose-500/90 px-2.5 py-1 text-[11px] font-bold text-white hover:bg-rose-600 cursor-pointer"
              >
                ✕ {selectedCountry}
              </button>
            ) : null}
          </div>

          <h1 className="text-2xl sm:text-4xl font-extrabold tracking-tight text-white drop-shadow-xs">
            {selectedCountry ? `Du lịch ${selectedCountry}` : "Chương trình Tour đang mở bán"}
          </h1>
          <p className="text-sm sm:text-base text-slate-100/95 leading-relaxed">
            {activeCountryObj?.description
              ? activeCountryObj.description
              : selectedCountry
                ? `Khám phá các chương trình tour đến ${selectedCountry} với nhiều ngày khởi hành linh hoạt.`
                : "Mỗi thẻ chương trình hiển thị đầy đủ các ngày khởi hành sắp tới — chọn ngày phù hợp để đặt chỗ ngay."}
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
              onChange={(e) => setSelectedCountry(e.target.value)}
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
              onChange={(e) => {
                setSearchInput(e.target.value);
                setAppliedSearch(e.target.value.trim());
              }}
              placeholder="Tên tour, mã tour, địa danh..."
              className="w-full rounded-xl border border-slate-300 px-3 py-2.5 text-sm text-slate-900 focus:border-blue-500 focus:outline-none"
            />
          </div>

          <div className="md:col-span-2">
            <label className="block text-[11px] font-bold uppercase tracking-wider text-slate-500 mb-1">
              Khởi hành từ ngày
            </label>
            <input
              type="date"
              value={fromDateInput}
              onChange={(e) => setFromDateInput(e.target.value)}
              className="w-full rounded-xl border border-slate-300 px-3 py-2.5 text-sm text-slate-800 focus:border-blue-500 focus:outline-none"
            />
          </div>

          <div className="md:col-span-1">
            <button
              type="submit"
              className="dpv-btn w-full rounded-xl bg-blue-600 px-3 py-2.5 text-sm font-bold text-white hover:bg-blue-700 cursor-pointer"
            >
              Tìm
            </button>
          </div>
        </form>
      </section>

      {/* Main 2-Column Layout */}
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
                    onClick={() => setBudgetPreset(preset.id)}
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

          {/* Country Chips */}
          {destinations.countries.length > 0 ? (
            <div className="space-y-2.5 border-t border-slate-100 pt-4">
              <p className="text-xs font-bold uppercase tracking-wider text-slate-500">
                Quốc gia ({destinations.countries.length})
              </p>
              <div className="flex flex-wrap gap-1.5">
                {destinations.countries.map((country) => {
                  const active = selectedCountry.toLowerCase() === country.name.toLowerCase();
                  return (
                    <button
                      key={country.id}
                      type="button"
                      onClick={() => setSelectedCountry(active ? "" : country.name)}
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

          {/* Popular Attractions */}
          {destinations.places.length > 0 ? (
            <div className="space-y-2.5 border-t border-slate-100 pt-4">
              <p className="text-xs font-bold uppercase tracking-wider text-slate-500">
                Điểm tham quan nổi bật
              </p>
              <div className="flex flex-wrap gap-1.5">
                {destinations.places.slice(0, 12).map((place) => (
                  <button
                    key={place.id}
                    type="button"
                    onClick={() => {
                      setSearchInput(place.name);
                      setAppliedSearch(place.name);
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

        {/* Right Results Column (1 Card = 1 Tour with all upcoming departure date chips!) */}
        <div className="lg:col-span-9 space-y-4">
          <div className="flex flex-wrap items-center justify-between gap-3 rounded-2xl border border-slate-200 bg-white px-4 py-3 shadow-2xs">
            <p className="text-sm text-slate-700">
              Tìm thấy{" "}
              <strong className="text-blue-700 text-base">{filteredTours.length}</strong>{" "}
              chương trình tour đang có lịch khởi hành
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
          ) : filteredTours.length === 0 ? (
            <div className="rounded-2xl border border-slate-200 bg-white p-10 text-center space-y-3">
              <p className="text-base font-bold text-slate-800">
                Không có chương trình tour phù hợp bộ lọc hiện tại
              </p>
              <p className="text-sm text-slate-500">
                Thử đổi điểm khởi hành, quốc gia hoặc bấm Đặt lại để xem toàn bộ tour đang mở bán.
              </p>
              <button
                type="button"
                onClick={handleResetFilters}
                className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-xs font-bold text-white hover:bg-blue-700 cursor-pointer"
              >
                Xem tất cả chương trình
              </button>
            </div>
          ) : (
            <div
              className={
                viewMode === "grid"
                  ? "grid grid-cols-1 md:grid-cols-2 gap-5"
                  : "space-y-4"
              }
            >
              {filteredTours.map((card) => {
                const { tour, upcomingDepartures } = card;
                const liked = wishlistIds.has(tour.id);
                return (
                  <article
                    key={tour.id}
                    className={`dpv-card group overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-xs hover:shadow-lg transition-all duration-300 ${
                      viewMode === "list" ? "flex flex-col sm:flex-row" : "flex flex-col"
                    }`}
                  >
                    {/* Cover Image */}
                    <div
                      className={`relative overflow-hidden bg-slate-100 shrink-0 ${
                        viewMode === "list" ? "sm:w-72 h-52 sm:h-auto" : "h-52 w-full"
                      }`}
                    >
                      <Link href={`/role/khach-hang/tours/${encodeURIComponent(tour.id)}`}>
                        <TourMediaImage
                          src={tour.coverImageUrl}
                          alt={tour.name}
                          className="h-full w-full object-cover transition-transform duration-500 group-hover:scale-105"
                        />
                      </Link>

                      <span className="absolute left-3 top-3 rounded-lg bg-blue-600/90 backdrop-blur-xs px-2.5 py-1 text-[11px] font-bold text-white shadow-xs">
                        {card.tourLine}
                      </span>

                      <div className="absolute right-2.5 top-2.5">
                        <WishlistButton
                          liked={liked}
                          busy={busyWishlistTourId === tour.id}
                          onToggle={() => void handleToggleWishlist(tour)}
                        />
                      </div>
                    </div>

                    {/* Card Content */}
                    <div className="flex flex-1 flex-col justify-between p-4 space-y-3">
                      <div className="space-y-2.5">
                        <Link
                          href={`/role/khach-hang/tours/${encodeURIComponent(tour.id)}`}
                          className="block text-base font-extrabold text-slate-900 line-clamp-2 group-hover:text-blue-700 transition-colors"
                        >
                          {tour.name}
                        </Link>

                        <div className="grid grid-cols-2 gap-x-3 gap-y-1.5 text-xs text-slate-600">
                          <div className="flex items-center gap-1.5 truncate">
                            <span>🏷️</span>
                            <span className="font-mono font-bold text-blue-700 truncate">
                              {tour.code}
                            </span>
                          </div>
                          <div className="flex items-center gap-1.5">
                            <span>⏱️</span>
                            <span className="font-semibold text-slate-800">
                              {tour.days}N{tour.nights}Đ
                            </span>
                          </div>
                          <div className="flex items-center gap-1.5 truncate">
                            <span>📍</span>
                            <span className="truncate">{card.departureFrom}</span>
                          </div>
                          <div className="flex items-center gap-1.5 truncate">
                            <span>✈️</span>
                            <span className="truncate">{card.transport}</span>
                          </div>
                        </div>

                        {/* All Upcoming Departure Date Chips (Auto-hides past dates) */}
                        <div className="space-y-1.5 pt-1">
                          <p className="text-[11px] font-bold text-slate-500">
                            📅 Ngày khởi hành ({upcomingDepartures.length} đợt sắp tới):
                          </p>
                          <div className="flex flex-wrap gap-1.5">
                            {upcomingDepartures.slice(0, 6).map((dep) => (
                              <Link
                                key={dep.departureId}
                                href={`/role/khach-hang/departures/${encodeURIComponent(dep.departureId)}`}
                                title={`Đợt ${dep.departureCode} • Còn ${dep.remainingSeats} chỗ • ${formatVnd(dep.adultPrice)}`}
                                className="rounded-lg border border-rose-300 bg-rose-50/70 px-2.5 py-1 text-xs font-extrabold text-rose-600 hover:bg-rose-600 hover:text-white transition-colors"
                              >
                                {formatShortDayMonth(dep.startDateUtc)}
                              </Link>
                            ))}
                            {upcomingDepartures.length > 6 ? (
                              <Link
                                href={`/role/khach-hang/tours/${encodeURIComponent(tour.id)}#lich-khoi-hanh`}
                                className="rounded-lg border border-slate-200 bg-slate-50 px-2 py-1 text-xs font-bold text-slate-600 hover:bg-slate-100"
                              >
                                +{upcomingDepartures.length - 6} ngày
                              </Link>
                            ) : null}
                          </div>
                        </div>
                      </div>

                      <div className="border-t border-slate-100 pt-3 flex items-end justify-between gap-2">
                        <div>
                          <p className="text-[11px] text-slate-500">Giá từ:</p>
                          <p className="text-xl font-extrabold text-rose-600 leading-tight">
                            {formatVnd(card.minPrice)}
                          </p>
                        </div>

                        <button
                          type="button"
                          onClick={() =>
                            router.push(
                              `/role/khach-hang/tours/${encodeURIComponent(tour.id)}`
                            )
                          }
                          className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-xs font-bold text-white hover:bg-blue-700 cursor-pointer"
                        >
                          Xem chi tiết
                        </button>
                      </div>
                    </div>
                  </article>
                );
              })}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
