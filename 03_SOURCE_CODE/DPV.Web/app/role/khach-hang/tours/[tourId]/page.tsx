"use client";

import Link from "next/link";
import { useParams, useRouter } from "next/navigation";
import { useEffect, useMemo, useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { TourMediaGallery, TourPlacementGallery } from "@/components/ui/TourMediaGallery";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { WishlistButton } from "@/components/ui/WishlistButton";
import {
  addWishlistApi,
  fetchPublicTourDeparturesApi,
  fetchPublicTourDetailApi,
  fetchPublicToursApi,
  fetchWishlistApi,
  formatVnd,
  removeWishlistApi,
} from "@/features/customer/services/customer-api.service";
import { addOrUpdateCartItem } from "@/features/customer/services/customer-cart.storage";
import type { PublicDepartureDto, PublicTourDto } from "@/features/customer/types/customer-api.types";
import {
  parseTourStructuredContent,
  SHARED_TOUR_IMPORTANT_NOTES,
} from "@/lib/tour/tour-structured-content";

function formatWeekdayDate(iso: string): string {
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return "—";
  const days = ["CN", "T2", "T3", "T4", "T5", "T6", "T7"];
  const wd = days[d.getDay()];
  const dd = String(d.getDate()).padStart(2, "0");
  const mm = String(d.getMonth() + 1).padStart(2, "0");
  const yyyy = d.getFullYear();
  return `${wd}, ${dd}/${mm}/${yyyy}`;
}

export default function KhachHangTourDetailPage() {
  const params = useParams<{ tourId: string }>();
  const router = useRouter();
  const { showToast } = useToast();
  const tourId = params?.tourId ?? "";

  const [tour, setTour] = useState<PublicTourDto | null>(null);
  const [departures, setDepartures] = useState<PublicDepartureDto[]>([]);
  const [relatedTours, setRelatedTours] = useState<PublicTourDto[]>([]);
  const [liked, setLiked] = useState(false);
  const [busyWishlist, setBusyWishlist] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [selectedMonth, setSelectedMonth] = useState<string>("ALL");
  const [openDays, setOpenDays] = useState<Record<number, boolean>>({ 1: true });
  const [openNoteIds, setOpenNoteIds] = useState<Record<string, boolean>>({
    "cancel-normal": true,
  });

  useEffect(() => {
    if (!tourId) return;
    let active = true;
    Promise.all([
      fetchPublicTourDetailApi(tourId),
      fetchPublicTourDeparturesApi(tourId),
      fetchWishlistApi().catch(() => []),
      fetchPublicToursApi({ page: 1, pageSize: 5 }).catch(() => ({ items: [] })),
    ])
      .then(([t, deps, wishlist, others]) => {
        if (!active) return;
        setTour(t);
        setDepartures(deps);
        setLiked(wishlist.some((w) => w.tourId === t.id));
        setRelatedTours(others.items.filter((o) => o.id !== t.id).slice(0, 4));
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

  const parsed = useMemo(
    () => parseTourStructuredContent(tour?.description),
    [tour?.description]
  );

  const monthGroups = useMemo(() => {
    const map = new Map<string, { key: string; label: string; items: PublicDepartureDto[] }>();
    for (const dep of departures) {
      const d = new Date(dep.startDateUtc);
      if (Number.isNaN(d.getTime())) continue;
      const key = `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}`;
      const label = `Tháng ${d.getMonth() + 1} / ${d.getFullYear()}`;
      const existing = map.get(key);
      if (existing) existing.items.push(dep);
      else map.set(key, { key, label, items: [dep] });
    }
    return Array.from(map.values()).sort((a, b) => a.key.localeCompare(b.key));
  }, [departures]);

  const visibleDepartures = useMemo(() => {
    if (selectedMonth === "ALL") return departures;
    return monthGroups.find((g) => g.key === selectedMonth)?.items ?? departures;
  }, [departures, monthGroups, selectedMonth]);

  const minPrice = useMemo(() => {
    if (!tour) return 0;
    const prices = departures
      .map((d) => d.adultPrice)
      .filter((p) => p > 0);
    return prices.length > 0 ? Math.min(...prices) : tour.adultPrice;
  }, [departures, tour]);

  if (loading) {
    return (
      <div className="space-y-4">
        <div className="dpv-skeleton h-80 w-full rounded-3xl" />
        <div className="dpv-skeleton h-40 w-full rounded-2xl" />
      </div>
    );
  }
  if (error || !tour) {
    return (
      <div className="p-6 rounded-2xl bg-white border border-rose-200 text-rose-700 space-y-3">
        <p className="font-semibold">{error ?? "Không tìm thấy tour công khai."}</p>
        <Link href="/role/khach-hang" className="inline-block text-sm font-semibold underline text-slate-700">
          ← Quay lại danh sách chuyến đi
        </Link>
      </div>
    );
  }

  const meta = parsed;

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

  const destinationSummary = (() => {
    const spots = [
      ...tour.destinations.map((d) => d.placeName),
      ...(meta.customPlaces ?? []),
    ].filter(Boolean);
    if (spots.length > 0) return spots.join(" • ");
    return [meta.destinationProvince, meta.destinationCountry].filter(Boolean).join(", ") || "Theo lịch trình chương trình";
  })();

  return (
    <div className="space-y-6 dpv-fade-up pb-12">
      {/* Breadcrumb */}
      <nav className="flex flex-wrap items-center gap-2 text-xs text-slate-500">
        <Link href="/role/khach-hang" className="font-semibold text-blue-600 hover:underline">
          Du lịch
        </Link>
        <span>/</span>
        <span>{meta.destinationCountry || tour.tourTypeName || "Chương trình tour"}</span>
        <span>/</span>
        <span className="font-semibold text-slate-800 truncate">{tour.name}</span>
      </nav>

      {/* Tour Title Card */}
      <header className="rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs flex flex-wrap items-start justify-between gap-4">
        <div className="space-y-2 max-w-4xl">
          <div className="flex flex-wrap items-center gap-2">
            <span className="rounded-full bg-blue-50 border border-blue-200 px-3 py-0.5 text-xs font-bold text-blue-700 font-mono">
              {tour.code}
            </span>
            {meta.tourLine ? (
              <span className="rounded-full bg-amber-50 border border-amber-200 px-3 py-0.5 text-xs font-bold text-amber-800">
                {meta.tourLine}
              </span>
            ) : null}
            {tour.tourTypeName ? (
              <span className="rounded-full bg-emerald-50 border border-emerald-200 px-3 py-0.5 text-xs font-semibold text-emerald-700">
                {tour.tourTypeName}
              </span>
            ) : null}
          </div>
          <h1 className="text-xl sm:text-2xl font-extrabold text-slate-900 leading-snug">
            {tour.name}
          </h1>
        </div>

        <WishlistButton
          variant="pill"
          liked={liked}
          busy={busyWishlist}
          labelWhenLiked="Đã yêu thích"
          labelWhenUnliked="Lưu yêu thích"
          onToggle={() => void handleToggleWishlist()}
        />
      </header>

      {/* Sticky Section Anchor Bar */}
      <div className="sticky top-0 z-20 rounded-2xl border border-slate-200 bg-white/95 backdrop-blur px-4 py-2.5 shadow-xs flex items-center gap-4 overflow-x-auto text-sm font-semibold text-slate-700">
        <a href="#thong-tin" className="whitespace-nowrap hover:text-blue-600">Thông tin</a>
        <a href="#lich-khoi-hanh" className="whitespace-nowrap hover:text-blue-600">Lịch khởi hành</a>
        <a href="#diem-noi-bat" className="whitespace-nowrap hover:text-blue-600">Điểm nổi bật</a>
        <a href="#lich-trinh" className="whitespace-nowrap hover:text-blue-600">Lịch trình</a>
        <a href="#luu-y" className="whitespace-nowrap hover:text-blue-600">Lưu ý</a>
      </div>

      {/* Main 2-Column Layout: Content + Sticky Right Price Card */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
        {/* Left Main Content */}
        <div className="lg:col-span-8 space-y-6">
          {/* Gallery */}
          <section className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs">
            <TourMediaGallery
              title={tour.name}
              coverImageUrl={tour.coverImageUrl}
              images={tour.images}
            />
          </section>

          {/* Promo Banner Box */}
          {meta.promoBannerTitle || meta.promoBannerDetails ? (
            <section className="rounded-2xl border border-orange-200 bg-gradient-to-br from-orange-50 via-amber-50/70 to-rose-50/60 p-5 shadow-xs space-y-2">
              <p className="text-sm font-extrabold uppercase tracking-wide text-rose-700">
                🎁 {meta.promoBannerTitle || "KHUYẾN MÃI & ƯU ĐÃI ĐẶC BIỆT"}
              </p>
              {meta.promoBannerDetails ? (
                <div className="text-sm text-slate-800 whitespace-pre-line leading-relaxed">
                  {meta.promoBannerDetails}
                </div>
              ) : null}
            </section>
          ) : null}

          {/* Lịch trình khởi hành */}
          <section
            id="lich-khoi-hanh"
            className="scroll-mt-20 rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs space-y-4"
          >
            <div className="flex flex-wrap items-center justify-between gap-2">
              <h2 className="text-lg font-extrabold text-slate-900">
                Lịch trình khởi hành
              </h2>
              <span className="text-xs font-semibold text-slate-500">
                {departures.length} đợt đang mở bán
              </span>
            </div>

            {monthGroups.length > 0 ? (
              <div className="flex flex-wrap gap-2">
                <button
                  type="button"
                  onClick={() => setSelectedMonth("ALL")}
                  className={`rounded-xl px-3.5 py-2 text-xs font-bold cursor-pointer ${
                    selectedMonth === "ALL"
                      ? "bg-blue-600 text-white shadow-xs"
                      : "border border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
                  }`}
                >
                  Tất cả ({departures.length})
                </button>
                {monthGroups.map((group) => (
                  <button
                    key={group.key}
                    type="button"
                    onClick={() => setSelectedMonth(group.key)}
                    className={`rounded-xl px-3.5 py-2 text-xs font-bold cursor-pointer ${
                      selectedMonth === group.key
                        ? "bg-blue-600 text-white shadow-xs"
                        : "border border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
                    }`}
                  >
                    {group.label} ({group.items.length})
                  </button>
                ))}
              </div>
            ) : null}

            {visibleDepartures.length === 0 ? (
              <p className="rounded-xl border border-dashed border-slate-200 bg-slate-50 p-5 text-center text-sm text-slate-500">
                Hiện chưa có đợt khởi hành mở bán cho chương trình này.
              </p>
            ) : (
              <div className="space-y-3">
                {visibleDepartures.map((dep) => {
                  const unitPrice = dep.adultPrice > 0 ? dep.adultPrice : tour.adultPrice;
                  return (
                    <div
                      key={dep.id}
                      className="flex flex-wrap items-center justify-between gap-4 rounded-2xl border border-slate-200 bg-slate-50/70 p-4 hover:border-blue-300 hover:bg-sky-50/40 transition-colors"
                    >
                      <div className="flex flex-wrap items-center gap-3">
                        <span className="rounded-xl bg-blue-600 px-3 py-1.5 text-xs font-extrabold text-white">
                          {formatWeekdayDate(dep.startDateUtc)}
                        </span>
                        <div>
                          <p className="font-mono text-xs font-bold text-slate-800">
                            🎟️ {dep.code}
                          </p>
                          <p className="text-xs text-slate-500">
                            Còn <strong className="text-emerald-700">{dep.remainingSeats}</strong> / {dep.maxSeats} chỗ
                          </p>
                        </div>
                      </div>

                      <div className="flex flex-wrap items-center gap-3">
                        <div className="text-right">
                          <p className="text-base font-extrabold text-rose-600">
                            {formatVnd(unitPrice)}
                          </p>
                          <p className="text-[11px] text-slate-500">/ khách người lớn</p>
                        </div>
                        <button
                          type="button"
                          onClick={() => handleAddToCart(dep)}
                          className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-2 text-xs font-bold text-slate-700 hover:bg-slate-50 cursor-pointer"
                        >
                          + Giỏ hàng
                        </button>
                        <button
                          type="button"
                          onClick={() =>
                            router.push(`/role/khach-hang/departures/${encodeURIComponent(dep.id)}`)
                          }
                          className="dpv-btn rounded-xl bg-rose-600 px-4 py-2 text-xs font-bold text-white hover:bg-rose-700 cursor-pointer"
                        >
                          Chọn ngày
                        </button>
                      </div>
                    </div>
                  );
                })}
              </div>
            )}
          </section>

          {/* 5 Trip Info Icon Cards */}
          <section
            id="thong-tin"
            className="scroll-mt-20 rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs space-y-4"
          >
            <h2 className="text-lg font-extrabold text-slate-900">
              Thông tin thêm về chuyến đi
            </h2>
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
              <div className="rounded-xl border border-slate-100 bg-slate-50/70 p-4 space-y-1">
                <p className="text-base">🗺️</p>
                <p className="text-xs font-bold text-slate-900">Điểm tham quan</p>
                <p className="text-xs text-slate-600 leading-relaxed">{destinationSummary}</p>
              </div>
              <div className="rounded-xl border border-slate-100 bg-slate-50/70 p-4 space-y-1">
                <p className="text-base">🍽️</p>
                <p className="text-xs font-bold text-slate-900">Ẩm thực</p>
                <p className="text-xs text-slate-600 leading-relaxed">
                  {meta.cuisine || "Buffet sáng tại khách sạn, thực đơn địa phương đặc sắc"}
                </p>
              </div>
              <div className="rounded-xl border border-slate-100 bg-slate-50/70 p-4 space-y-1">
                <p className="text-base">🌤️</p>
                <p className="text-xs font-bold text-slate-900">Thời gian lý tưởng</p>
                <p className="text-xs text-slate-600 leading-relaxed">
                  {meta.idealTime || "Quanh năm, đẹp nhất vào mùa xuân & mùa thu"}
                </p>
              </div>
              <div className="rounded-xl border border-slate-100 bg-slate-50/70 p-4 space-y-1">
                <p className="text-base">✈️</p>
                <p className="text-xs font-bold text-slate-900">Phương tiện</p>
                <p className="text-xs text-slate-600 leading-relaxed">
                  {meta.transport || "Máy bay khứ hồi & Xe du lịch đời mới"}
                </p>
              </div>
              <div className="rounded-xl border border-slate-100 bg-slate-50/70 p-4 space-y-1 sm:col-span-2">
                <p className="text-base">🎁</p>
                <p className="text-xs font-bold text-slate-900">Quà tặng &amp; Khuyến mãi</p>
                <p className="text-xs text-slate-600 leading-relaxed">
                  {meta.giftOrOffer || "Nón du lịch, nước suối hằng ngày, bảo hiểm du lịch trọn gói"}
                </p>
              </div>
            </div>
          </section>

          {/* Điểm nhấn chương trình */}
          <section
            id="diem-noi-bat"
            className="scroll-mt-20 rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs space-y-3"
          >
            <h2 className="text-lg font-extrabold text-slate-900">
              Điểm nhấn chương trình
            </h2>
            {tour.shortDescription ? (
              <p className="text-sm font-medium text-slate-700 leading-relaxed">
                {tour.shortDescription}
              </p>
            ) : null}
            {meta.highlights && meta.highlights.length > 0 ? (
              <ul className="space-y-2">
                {meta.highlights.map((h, idx) => (
                  <li key={idx} className="flex items-start gap-2.5 text-sm text-slate-700">
                    <span className="mt-0.5 text-blue-600 font-bold">✦</span>
                    <span>{h}</span>
                  </li>
                ))}
              </ul>
            ) : null}
            {meta.extraNotes ? (
              <div className="text-sm text-slate-600 whitespace-pre-line leading-relaxed pt-1">
                {meta.extraNotes}
              </div>
            ) : null}
          </section>

          {/* Lịch trình theo ngày */}
          <section
            id="lich-trinh"
            className="scroll-mt-20 rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs space-y-4"
          >
            <h2 className="text-lg font-extrabold text-slate-900">Lịch trình chi tiết</h2>
            {meta.dailyItinerary.length > 0 ? (
              <div className="space-y-3">
                {meta.dailyItinerary.map((item) => {
                  const isOpen = Boolean(openDays[item.day]);
                  return (
                    <div
                      key={item.day}
                      className="overflow-hidden rounded-2xl border border-slate-200 bg-slate-50/50"
                    >
                      <button
                        type="button"
                        onClick={() =>
                          setOpenDays((prev) => ({ ...prev, [item.day]: !prev[item.day] }))
                        }
                        className="flex w-full items-center justify-between gap-3 px-4 py-3.5 text-left hover:bg-sky-50/60 cursor-pointer"
                      >
                        <div className="space-y-0.5">
                          <p className="text-sm font-extrabold text-blue-800">
                            Ngày {item.day}: {item.title}
                          </p>
                          {item.meals ? (
                            <p className="text-xs font-medium text-slate-500">
                              🍽️ {item.meals}
                            </p>
                          ) : null}
                        </div>
                        <span className="text-xs font-bold text-slate-400">
                          {isOpen ? "▲" : "▼"}
                        </span>
                      </button>
                      {isOpen ? (
                        <div className="border-t border-slate-200 bg-white px-4 py-3.5 text-sm text-slate-700 whitespace-pre-line leading-relaxed">
                          {item.detail || "Chi tiết hoạt động sẽ được hướng dẫn viên phổ biến trực tiếp."}
                        </div>
                      ) : null}
                    </div>
                  );
                })}
              </div>
            ) : (
              <p className="text-sm text-slate-500">
                Lịch trình chi tiết theo ngày sẽ được cập nhật khi chọn đợt khởi hành cụ thể.
              </p>
            )}

            {tour.images && tour.images.length > 0 ? (
              <div className="pt-2">
                <TourPlacementGallery
                  placement="ITINERARY"
                  title="Hình ảnh điểm đến trong hành trình"
                  images={tour.images}
                />
              </div>
            ) : null}
          </section>

          {/* Những thông tin cần lưu ý (Shared 11-section Accordion) */}
          <section
            id="luu-y"
            className="scroll-mt-20 rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs space-y-3"
          >
            <h2 className="text-lg font-extrabold text-slate-900">
              Những thông tin cần lưu ý
            </h2>
            <div className="divide-y divide-slate-200 rounded-xl border border-slate-200 overflow-hidden">
              {SHARED_TOUR_IMPORTANT_NOTES.map((note) => {
                const isOpen = Boolean(openNoteIds[note.id]);
                return (
                  <div key={note.id} className="bg-white">
                    <button
                      type="button"
                      onClick={() =>
                        setOpenNoteIds((prev) => ({ ...prev, [note.id]: !prev[note.id] }))
                      }
                      className="flex w-full items-center justify-between gap-3 px-4 py-3.5 text-left hover:bg-slate-50 cursor-pointer"
                    >
                      <span
                        className={`text-sm font-bold ${
                          isOpen ? "text-blue-700" : "text-slate-800"
                        }`}
                      >
                        {note.title}
                      </span>
                      <span className="text-xs font-bold text-slate-400">
                        {isOpen ? "▲" : "▼"}
                      </span>
                    </button>
                    {isOpen ? (
                      <div className="border-t border-slate-100 bg-slate-50/60 px-4 py-3.5 text-xs sm:text-sm text-slate-700 space-y-1.5 leading-relaxed">
                        {note.bullets.map((line, idx) => (
                          <p key={idx}>• {line}</p>
                        ))}
                      </div>
                    ) : null}
                  </div>
                );
              })}
            </div>
          </section>
        </div>

        {/* Sticky Right Booking Summary Card */}
        <aside className="lg:col-span-4 lg:sticky lg:top-20 space-y-4">
          <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-md space-y-4">
            <div className="space-y-2 text-sm">
              <div className="flex items-center justify-between">
                <span className="text-slate-500">🏷️ Mã chương trình:</span>
                <span className="font-mono font-extrabold text-blue-700">{tour.code}</span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-slate-500">⏱️ Thời gian:</span>
                <span className="font-bold text-slate-900">
                  {tour.days} ngày {tour.nights} đêm
                </span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-slate-500">📍 Khởi hành:</span>
                <span className="font-semibold text-slate-800">
                  {meta.departureFrom || "TP. Hồ Chí Minh"}
                </span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-slate-500">✈️ Phương tiện:</span>
                <span className="font-semibold text-slate-800">
                  {meta.transport || "Máy bay / Xe du lịch"}
                </span>
              </div>
            </div>

            <div className="border-t border-slate-100 pt-4 flex items-center justify-between gap-3">
              <div>
                <p className="text-xs text-slate-500">Giá từ:</p>
                <p className="text-2xl font-extrabold text-rose-600">
                  {formatVnd(minPrice)}
                </p>
              </div>
              <a
                href="#lich-khoi-hanh"
                className="dpv-btn rounded-xl bg-rose-600 px-5 py-2.5 text-sm font-extrabold text-white shadow-sm hover:bg-rose-700"
              >
                Chọn ngày
              </a>
            </div>

            <div className="rounded-xl bg-sky-50 border border-sky-100 p-3 text-xs text-sky-900 space-y-1">
              <p className="font-bold">🛡️ Chính sách hủy tour linh hoạt</p>
              <p className="text-sky-800/90">
                Hỗ trợ hủy trước <strong>36 giờ</strong> so với giờ khởi hành với mức hoàn tiền rõ ràng theo bậc (lên đến 100%).
              </p>
            </div>
          </div>
        </aside>
      </div>

      {/* Các chương trình khác */}
      {relatedTours.length > 0 ? (
        <section className="space-y-4 pt-4">
          <h2 className="text-xl font-extrabold text-slate-900">
            Các chương trình khác
          </h2>
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            {relatedTours.map((other) => (
              <Link
                key={other.id}
                href={`/role/khach-hang/tours/${encodeURIComponent(other.id)}`}
                className="dpv-card group overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-xs hover:shadow-md transition-all"
              >
                <div className="relative h-40 w-full overflow-hidden bg-slate-100">
                  <TourMediaImage
                    src={other.coverImageUrl}
                    alt={other.name}
                    className="h-full w-full object-cover transition-transform duration-500 group-hover:scale-105"
                  />
                  <span className="absolute left-2.5 top-2.5 rounded-lg bg-white/90 px-2 py-0.5 text-[10px] font-bold text-blue-700">
                    {other.tourTypeName || "Tiêu chuẩn"}
                  </span>
                </div>
                <div className="p-3.5 space-y-2">
                  <p className="text-xs font-extrabold text-slate-900 line-clamp-2 group-hover:text-blue-700">
                    {other.name}
                  </p>
                  <div className="flex items-center justify-between text-[11px] text-slate-500">
                    <span>⏱️ {other.days}N{other.nights}Đ</span>
                    <span className="font-extrabold text-rose-600 text-xs">
                      {formatVnd(other.adultPrice)}
                    </span>
                  </div>
                </div>
              </Link>
            ))}
          </div>
        </section>
      ) : null}
    </div>
  );
}
