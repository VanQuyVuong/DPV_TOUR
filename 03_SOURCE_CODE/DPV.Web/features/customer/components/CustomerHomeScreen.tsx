"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useMemo, useState, type FormEvent } from "react";
import { FEATURED_DESTINATIONS, formatVnd } from "../services/customer.mock";
import { useCustomerContext } from "./CustomerContext";
import { CustomerStatusBadge } from "./CustomerUiPrimitives";
import { TourCard } from "./TourCard";

const QUICK_SEARCH_TAGS = ["Vịnh Hạ Long", "Đà Nẵng", "Phú Quốc", "Sa Pa", "Nhật Bản"];

const CATEGORIES = [
  { name: "Tour Biển Đảo", desc: "Hạ Long, Phú Quốc, nghỉ dưỡng resort & du thuyền" },
  { name: "Tour Trong Nước", desc: "Đà Nẵng, Hội An, Đà Lạt giàu bản sắc địa phương" },
  { name: "Tour Khám Phá & Trekking", desc: "Sa Pa, Fansipan, hành trình thiên nhiên kỳ vĩ" },
  { name: "Tour Quốc Tế", desc: "Nhật Bản mùa thu vàng & tuyến điểm chọn lọc" },
] as const;

export function CustomerHomeScreen() {
  const router = useRouter();
  const { tours, departures, favoriteTourIds, toggleFavorite, getDeparturesForTour } =
    useCustomerContext();

  const [keyword, setKeyword] = useState("");
  const [category, setCategory] = useState("ALL");
  const [priceRange, setPriceRange] = useState("ALL");

  const featuredTours = useMemo(() => tours.filter((t) => t.isFeatured), [tours]);

  const upcomingOpenDepartures = useMemo(() => {
    return departures
      .filter((d) => d.status === "MO_DANG_KY" && d.remainingSeats > 0)
      .slice(0, 4)
      .map((dep) => ({
        departure: dep,
        tour: tours.find((t) => t.id === dep.tourId),
      }))
      .filter((item): item is { departure: typeof item.departure; tour: NonNullable<typeof item.tour> } =>
        Boolean(item.tour)
      );
  }, [departures, tours]);

  const handleSearch = (e: FormEvent) => {
    e.preventDefault();
    const params = new URLSearchParams();
    if (keyword.trim()) params.set("q", keyword.trim());
    if (category !== "ALL") params.set("category", category);
    if (priceRange !== "ALL") params.set("price", priceRange);
    const qs = params.toString();
    router.push(qs ? `/customer/tours?${qs}` : "/customer/tours");
  };

  return (
    <div className="space-y-10 pb-6">
      {/* Hero Banner & Search Bar */}
      <section className="bg-gradient-to-br from-blue-800 via-blue-700 to-cyan-700 text-white">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 py-10 sm:py-14 space-y-6">
          <div className="max-w-3xl space-y-3">
            <span className="inline-flex items-center rounded-full bg-white/15 px-3 py-1 text-xs font-semibold">
              DPV TourDuLich • Cổng đặt Tour trực tuyến (UI Template)
            </span>
            <h1 className="text-2xl sm:text-4xl lg:text-5xl font-bold leading-tight tracking-tight">
              Khám phá hành trình, kết nối trải nghiệm
            </h1>
            <p className="text-sm sm:text-base text-blue-100 leading-relaxed">
              Tìm kiếm chương trình Tour minh bạch, chọn đúng Đợt khởi hành phù hợp lịch trình và theo dõi trạng thái
              đơn đặt rõ ràng trên mọi thiết bị.
            </p>
          </div>

          {/* Search Form Card */}
          <form
            onSubmit={handleSearch}
            className="rounded-2xl bg-white p-3.5 sm:p-5 text-slate-900 shadow-lg space-y-3.5"
          >
            <div className="grid grid-cols-1 md:grid-cols-12 gap-3">
              <div className="md:col-span-5">
                <label htmlFor="home-search-keyword" className="block text-[11px] font-bold text-slate-500 uppercase">
                  Điểm đến hoặc tên Tour
                </label>
                <input
                  id="home-search-keyword"
                  type="text"
                  value={keyword}
                  onChange={(e) => setKeyword(e.target.value)}
                  placeholder="VD: Vịnh Hạ Long, Đà Nẵng, Phú Quốc, Nhật Bản..."
                  className="mt-1 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                />
              </div>

              <div className="md:col-span-3">
                <label htmlFor="home-search-category" className="block text-[11px] font-bold text-slate-500 uppercase">
                  Loại hình Tour
                </label>
                <select
                  id="home-search-category"
                  value={category}
                  onChange={(e) => setCategory(e.target.value)}
                  className="mt-1 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2.5 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                >
                  <option value="ALL">Tất cả loại hình</option>
                  {CATEGORIES.map((c) => (
                    <option key={c.name} value={c.name}>
                      {c.name}
                    </option>
                  ))}
                </select>
              </div>

              <div className="md:col-span-2">
                <label htmlFor="home-search-price" className="block text-[11px] font-bold text-slate-500 uppercase">
                  Khoảng giá
                </label>
                <select
                  id="home-search-price"
                  value={priceRange}
                  onChange={(e) => setPriceRange(e.target.value)}
                  className="mt-1 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2.5 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                >
                  <option value="ALL">Mọi mức giá</option>
                  <option value="UNDER_3M">Dưới 3 triệu</option>
                  <option value="3M_6M">3 – 6 triệu</option>
                  <option value="OVER_6M">Trên 6 triệu</option>
                </select>
              </div>

              <div className="md:col-span-2 flex items-end">
                <button
                  type="submit"
                  className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-bold text-white shadow-xs hover:bg-blue-700 transition-colors"
                >
                  Tìm kiếm Tour
                </button>
              </div>
            </div>

            <div className="flex flex-wrap items-center gap-1.5 pt-1 text-xs">
              <span className="text-slate-500 font-medium mr-1">Gợi ý nhanh:</span>
              {QUICK_SEARCH_TAGS.map((tag) => (
                <Link
                  key={tag}
                  href={`/customer/tours?q=${encodeURIComponent(tag)}`}
                  className="rounded-full border border-blue-100 bg-blue-50 px-3 py-1 font-semibold text-blue-700 hover:bg-blue-100 transition-colors"
                >
                  {tag}
                </Link>
              ))}
            </div>
          </form>
        </div>
      </section>

      <div className="max-w-7xl mx-auto px-4 sm:px-6 space-y-10">
        {/* Trust Highlights */}
        <section className="grid grid-cols-2 lg:grid-cols-4 gap-3 sm:gap-4">
          {[
            { title: "Tour công khai rõ ràng", desc: "Lịch trình, điểm đến và dịch vụ minh bạch theo sản phẩm" },
            { title: "Đợt khởi hành riêng biệt", desc: "Chọn ngày khởi hành & kiểm tra chỗ còn theo từng đợt" },
            { title: "Đơn đặt & Thanh toán tách bạch", desc: "Theo dõi độc lập trạng thái giữ chỗ và giao dịch" },
            { title: "Hỗ trợ khách hàng 24/7", desc: "Tổng đài 1900 6868 đồng hành trước và trong chuyến đi" },
          ].map((item) => (
            <div key={item.title} className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs">
              <p className="text-xs sm:text-sm font-bold text-blue-800">{item.title}</p>
              <p className="mt-1 text-xs text-slate-500 leading-relaxed">{item.desc}</p>
            </div>
          ))}
        </section>

        {/* Featured Tours */}
        <section className="space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-2">
            <div>
              <p className="text-[11px] font-bold tracking-wider text-blue-700 uppercase">Hành trình nổi bật</p>
              <h2 className="text-xl sm:text-2xl font-bold text-slate-900">Tour Nổi Bật Đang Mở Bán</h2>
            </div>
            <Link href="/customer/tours" className="text-sm font-bold text-blue-700 hover:underline">
              Xem tất cả {tours.length} Tour →
            </Link>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 sm:gap-5">
            {featuredTours.map((tour) => (
              <TourCard
                key={tour.id}
                tour={tour}
                departures={getDeparturesForTour(tour.id)}
                isFavorite={favoriteTourIds.includes(tour.id)}
                onToggleFavorite={toggleFavorite}
              />
            ))}
          </div>
        </section>

        {/* Featured Destinations */}
        <section className="space-y-4">
          <div>
            <p className="text-[11px] font-bold tracking-wider text-blue-700 uppercase">Xu hướng khám phá</p>
            <h2 className="text-xl sm:text-2xl font-bold text-slate-900">Điểm Đến Nổi Bật</h2>
          </div>

          <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3 sm:gap-4">
            {FEATURED_DESTINATIONS.map((dest) => (
              <Link
                key={dest.name}
                href={`/customer/tours?q=${encodeURIComponent(dest.province)}`}
                className={`group rounded-2xl bg-gradient-to-br ${dest.gradient} p-4 h-36 flex flex-col justify-between text-white shadow-xs hover:shadow-md transition-all`}
              >
                <span className="self-start rounded-full bg-white/20 px-2.5 py-0.5 text-[11px] font-semibold">
                  {dest.toursCount} lịch mẫu
                </span>
                <div>
                  <p className="text-sm font-bold leading-snug group-hover:underline">{dest.name}</p>
                  <p className="text-[11px] text-white/80">{dest.province}</p>
                </div>
              </Link>
            ))}
          </div>
        </section>

        {/* Upcoming Departures (DOT_KHOI_HANH) */}
        <section className="space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-2">
            <div>
              <p className="text-[11px] font-bold tracking-wider text-amber-700 uppercase">
                Lịch khởi hành gần nhất (DOT_KHOI_HANH)
              </p>
              <h2 className="text-xl sm:text-2xl font-bold text-slate-900">Đợt Khởi Hành Sắp Diễn Ra</h2>
            </div>
            <Link href="/customer/tours" className="text-sm font-bold text-blue-700 hover:underline">
              Khám phá thêm lịch khởi hành →
            </Link>
          </div>

          <div className="space-y-3">
            {upcomingOpenDepartures.map(({ departure, tour }) => (
              <div
                key={departure.id}
                className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs flex flex-col md:flex-row md:items-center justify-between gap-4 hover:border-blue-200 transition-colors"
              >
                <div className="flex items-start gap-3.5 min-w-0">
                  <div className="shrink-0 rounded-xl bg-blue-50 border border-blue-100 px-3 py-2 text-center min-w-20">
                    <p className="text-xs font-bold text-blue-700">{departure.startDate}</p>
                    <p className="text-[11px] text-slate-500 mt-0.5">{tour.durationLabel}</p>
                  </div>
                  <div className="min-w-0">
                    <div className="flex flex-wrap items-center gap-1.5">
                      <span className="text-xs font-bold text-blue-700">{departure.code}</span>
                      <CustomerStatusBadge
                        label={`Còn ${departure.remainingSeats} chỗ (Mẫu)`}
                        tone={departure.remainingSeats <= 5 ? "WARNING" : "SUCCESS"}
                      />
                    </div>
                    <h3 className="mt-1 text-sm sm:text-base font-bold text-slate-900">
                      <Link href={`/customer/tours/${tour.id}`} className="hover:text-blue-700">
                        {tour.name}
                      </Link>
                    </h3>
                    <p className="text-xs text-slate-500 mt-0.5">
                      Đón lúc {departure.meetingTime} • {departure.meetingPoint}
                    </p>
                  </div>
                </div>

                <div className="flex items-center justify-between md:justify-end gap-3 shrink-0 pt-2 md:pt-0 border-t md:border-t-0 border-slate-100">
                  <div className="text-left md:text-right">
                    <p className="text-[11px] text-slate-500">Giá người lớn (Mẫu)</p>
                    <p className="text-base sm:text-lg font-bold text-blue-700">{formatVnd(departure.adultPrice)}</p>
                  </div>
                  <Link
                    href={`/customer/booking?tour=${tour.id}&departure=${departure.id}`}
                    className="rounded-xl bg-blue-600 px-4 py-2.5 text-xs sm:text-sm font-bold text-white hover:bg-blue-700 transition-colors whitespace-nowrap"
                  >
                    Đặt ngay →
                  </Link>
                </div>
              </div>
            ))}
          </div>
        </section>

        {/* Browse by Category */}
        <section className="space-y-4">
          <h2 className="text-xl sm:text-2xl font-bold text-slate-900">Khám Phá Theo Danh Mục Tour</h2>
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3.5">
            {CATEGORIES.map((cat) => (
              <Link
                key={cat.name}
                href={`/customer/tours?category=${encodeURIComponent(cat.name)}`}
                className="rounded-2xl border border-slate-200 bg-white p-4 hover:border-blue-300 hover:bg-blue-50/30 transition-colors"
              >
                <p className="text-sm font-bold text-slate-900">{cat.name}</p>
                <p className="mt-1 text-xs text-slate-500 leading-relaxed">{cat.desc}</p>
                <p className="mt-3 text-xs font-bold text-blue-700">Xem Tour thuộc danh mục →</p>
              </Link>
            ))}
          </div>
        </section>
      </div>
    </div>
  );
}
