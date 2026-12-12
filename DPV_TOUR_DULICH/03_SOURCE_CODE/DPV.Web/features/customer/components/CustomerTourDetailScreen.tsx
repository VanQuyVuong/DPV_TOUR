"use client";

import Link from "next/link";
import { useMemo, useState } from "react";
import { DEPARTURE_SALE_META, formatVnd } from "../services/customer.mock";
import { useCustomerContext } from "./CustomerContext";
import { CustomerEmptyState, CustomerStatusBadge } from "./CustomerUiPrimitives";

export function CustomerTourDetailScreen({ tourId: rawTourId }: { tourId: string }) {
  const tourId = rawTourId ? decodeURIComponent(rawTourId) : "";
  const { tours, favoriteTourIds, toggleFavorite, getDeparturesForTour } = useCustomerContext();

  const tour = useMemo(
    () => tours.find((t) => t.id.toLowerCase() === tourId.toLowerCase()),
    [tours, tourId]
  );

  const departures = useMemo(
    () => (tour ? getDeparturesForTour(tour.id) : []),
    [tour, getDeparturesForTour]
  );

  const defaultDeparture = useMemo(
    () => departures.find((d) => d.status === "MO_DANG_KY" && d.remainingSeats > 0) ?? departures[0],
    [departures]
  );

  const [selectedDepartureId, setSelectedDepartureId] = useState<string>(defaultDeparture?.id ?? "");
  const [adults, setAdults] = useState(2);
  const [children, setChildren] = useState(0);
  const [infants, setInfants] = useState(0);
  const [openDays, setOpenDays] = useState<number[]>([1]);

  const selectedDeparture = useMemo(
    () => departures.find((d) => d.id === selectedDepartureId) ?? defaultDeparture,
    [departures, selectedDepartureId, defaultDeparture]
  );

  if (!tour) {
    return (
      <div className="max-w-4xl mx-auto px-4 py-12 space-y-4">
        <CustomerEmptyState
          title="Không tìm thấy chương trình Tour"
          description={`Mã Tour "${tourId}" không tồn tại hoặc hiện không ở trạng thái công khai mở bán.`}
          action={
            <Link
              href="/customer/tours"
              className="rounded-xl bg-blue-600 px-4 py-2 text-sm font-bold text-white hover:bg-blue-700"
            >
              ← Quay về Danh sách Tour
            </Link>
          }
        />
      </div>
    );
  }

  const isFavorite = favoriteTourIds.includes(tour.id);
  const canBookSelected =
    Boolean(selectedDeparture) &&
    selectedDeparture.status === "MO_DANG_KY" &&
    selectedDeparture.remainingSeats > 0;

  const estimatedTotal = selectedDeparture
    ? adults * selectedDeparture.adultPrice +
      children * selectedDeparture.childPrice +
      infants * selectedDeparture.infantPrice
    : 0;

  const totalPayingGuests = adults + children;
  const exceedsMockSeats = Boolean(
    selectedDeparture && totalPayingGuests > selectedDeparture.remainingSeats
  );

  const toggleDay = (dayNum: number) => {
    setOpenDays((prev) =>
      prev.includes(dayNum) ? prev.filter((n) => n !== dayNum) : [...prev, dayNum]
    );
  };

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 py-6 sm:py-8 space-y-6">
      {/* Breadcrumb */}
      <nav className="text-xs text-slate-500 flex flex-wrap items-center gap-1.5" aria-label="Breadcrumb">
        <Link href="/customer/home" className="hover:text-blue-700">
          Trang chủ
        </Link>
        <span>/</span>
        <Link href="/customer/tours" className="hover:text-blue-700">
          Danh sách Tour
        </Link>
        <span>/</span>
        <span className="font-semibold text-slate-800">{tour.code}</span>
      </nav>

      {/* Hero Title + Visual Banner */}
      <section className="space-y-4">
        <div className="flex flex-col sm:flex-row sm:items-start justify-between gap-3">
          <div className="space-y-1.5 min-w-0">
            <div className="flex flex-wrap items-center gap-2">
              <CustomerStatusBadge label={`TOUR • ${tour.code}`} tone="INFO" showDot={false} />
              <CustomerStatusBadge label={tour.category} tone="TEAL" showDot={false} />
              <span className="text-xs font-semibold text-amber-700">
                ★ {tour.rating.toFixed(1)} ({tour.reviewCount} đánh giá)
              </span>
            </div>
            <h1 className="text-2xl sm:text-3xl font-bold text-slate-900 leading-tight">{tour.name}</h1>
            <p className="text-xs sm:text-sm text-slate-500">
              {tour.durationLabel} • Khởi hành từ {tour.departureCity} • Điểm đến: {tour.destinations.join(" • ")}
            </p>
          </div>

          <button
            type="button"
            onClick={() => toggleFavorite(tour.id)}
            className={`inline-flex shrink-0 items-center justify-center gap-1.5 rounded-xl border px-3.5 py-2 text-xs sm:text-sm font-semibold transition-colors ${
              isFavorite
                ? "border-rose-200 bg-rose-50 text-rose-700"
                : "border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
            }`}
          >
            <span>{isFavorite ? "♥" : "♡"}</span>
            <span>{isFavorite ? "Đã lưu yêu thích" : "Lưu yêu thích"}</span>
          </button>
        </div>

        {/* Visual Scenic Gallery Grid */}
        <div className="grid grid-cols-1 md:grid-cols-12 gap-3">
          <div
            className={`md:col-span-8 rounded-3xl bg-gradient-to-br ${tour.visualGradient} p-6 sm:p-8 min-h-56 sm:min-h-64 flex flex-col justify-between text-white shadow-xs`}
          >
            <span className="self-start rounded-full bg-white/20 backdrop-blur-xs px-3 py-1 text-xs font-bold">
              {tour.visualAccentLabel}
            </span>
            <div className="space-y-1.5">
              <p className="text-lg sm:text-2xl font-bold leading-snug">{tour.province} — {tour.country}</p>
              <p className="text-xs sm:text-sm text-white/90 max-w-2xl leading-relaxed">{tour.summary}</p>
            </div>
          </div>

          <div className="md:col-span-4 grid grid-cols-2 md:grid-cols-1 gap-3">
            <div className="rounded-2xl border border-slate-200 bg-white p-4 flex flex-col justify-between">
              <p className="text-[11px] font-bold text-blue-700 uppercase">Phương tiện &amp; Lưu trú</p>
              <div className="mt-2 space-y-1 text-xs">
                <p className="font-bold text-slate-900">{tour.transportLabel}</p>
                <p className="text-slate-600">{tour.hotelLabel}</p>
              </div>
            </div>
            <div className="rounded-2xl border border-slate-200 bg-white p-4 flex flex-col justify-between">
              <p className="text-[11px] font-bold text-cyan-800 uppercase">Điểm tham quan nổi bật</p>
              <div className="mt-2 flex flex-wrap gap-1.5">
                {tour.destinations.map((dest) => (
                  <span
                    key={dest}
                    className="rounded-full bg-slate-100 px-2.5 py-0.5 text-[11px] font-semibold text-slate-700"
                  >
                    {dest}
                  </span>
                ))}
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* Main 2-Column Content + Sticky Booking Sidebar */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
        {/* Left 8 cols */}
        <div className="lg:col-span-8 space-y-6">
          {/* 1. Tour Highlights */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
            <h2 className="text-base sm:text-lg font-bold text-slate-900">1. Điểm Nổi Bật Của Chương Trình Tour</h2>
            <ul className="grid grid-cols-1 sm:grid-cols-2 gap-2.5 text-xs sm:text-sm text-slate-700">
              {tour.highlights.map((h) => (
                <li key={h} className="flex items-start gap-2 rounded-xl bg-blue-50/50 border border-blue-100 p-3">
                  <span className="text-blue-700 font-bold">✓</span>
                  <span className="leading-relaxed">{h}</span>
                </li>
              ))}
            </ul>
          </section>

          {/* 2. Separate DOT_KHOI_HANH Departure Selection */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3.5">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <div>
                <p className="text-[11px] font-bold text-blue-700 uppercase">
                  Tách biệt TOUR &amp; DOT_KHOI_HANH
                </p>
                <h2 className="text-base sm:text-lg font-bold text-slate-900">
                  2. Chọn Đợt Khởi Hành Có Thể Đặt ({departures.length} đợt)
                </h2>
              </div>
              <span className="text-xs text-slate-500">Giá và số chỗ áp dụng riêng cho từng đợt</span>
            </div>

            <div className="space-y-3">
              {departures.map((dep) => {
                const saleMeta = DEPARTURE_SALE_META[dep.status];
                const isSelected = dep.id === selectedDeparture?.id;
                const isOpen = dep.status === "MO_DANG_KY" && dep.remainingSeats > 0;

                return (
                  <div
                    key={dep.id}
                    className={`rounded-2xl border p-4 transition-colors ${
                      isSelected
                        ? "border-blue-600 bg-blue-50/40 ring-1 ring-blue-600"
                        : isOpen
                          ? "border-slate-200 bg-white hover:border-blue-200"
                          : "border-slate-200 bg-slate-50 opacity-75"
                    }`}
                  >
                    <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
                      <div className="space-y-1 min-w-0">
                        <div className="flex flex-wrap items-center gap-2">
                          <span className="text-xs font-bold text-blue-700">{dep.code}</span>
                          <CustomerStatusBadge label={saleMeta.label} tone={saleMeta.tone} />
                          {isOpen ? (
                            <CustomerStatusBadge
                              label={`Còn ${dep.remainingSeats}/${dep.totalSeats} chỗ (Mẫu)`}
                              tone={dep.remainingSeats <= 5 ? "WARNING" : "INFO"}
                              showDot={false}
                            />
                          ) : null}
                        </div>
                        <p className="text-sm font-bold text-slate-900">
                          Khởi hành: {dep.startDate} → Về: {dep.endDate}
                        </p>
                        <p className="text-xs text-slate-500">
                          Tập trung lúc {dep.meetingTime} tại {dep.meetingPoint}
                        </p>
                      </div>

                      <div className="flex items-center justify-between sm:flex-col sm:items-end gap-2 shrink-0">
                        <div className="text-left sm:text-right">
                          <p className="text-base font-bold text-blue-700">{formatVnd(dep.adultPrice)}</p>
                          <p className="text-[11px] text-slate-500">
                            Trẻ em: {formatVnd(dep.childPrice)}
                          </p>
                        </div>
                        <button
                          type="button"
                          disabled={!isOpen}
                          onClick={() => setSelectedDepartureId(dep.id)}
                          className={`rounded-xl px-3.5 py-2 text-xs font-bold transition-colors disabled:opacity-50 disabled:cursor-not-allowed ${
                            isSelected
                              ? "bg-blue-600 text-white"
                              : "border border-blue-600 bg-white text-blue-700 hover:bg-blue-50"
                          }`}
                        >
                          {!isOpen ? "Đã hết chỗ" : isSelected ? "✓ Đang chọn đợt này" : "Chọn đợt này"}
                        </button>
                      </div>
                    </div>
                  </div>
                );
              })}
            </div>
          </section>

          {/* 3. Detailed Itinerary */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
            <h2 className="text-base sm:text-lg font-bold text-slate-900">3. Lịch Trình Chi Tiết Từng Ngày</h2>
            <div className="space-y-2.5">
              {tour.itinerary.map((day) => {
                const open = openDays.includes(day.dayNumber);
                return (
                  <div key={day.dayNumber} className="rounded-xl border border-slate-200 overflow-hidden">
                    <button
                      type="button"
                      onClick={() => toggleDay(day.dayNumber)}
                      aria-expanded={open}
                      className="w-full px-4 py-3 bg-slate-50 hover:bg-slate-100/80 flex items-center justify-between gap-2 text-left"
                    >
                      <div className="min-w-0">
                        <span className="text-xs font-bold text-blue-700">
                          Ngày {day.dayNumber} • Bữa ăn: {day.meals}
                        </span>
                        <p className="text-sm font-bold text-slate-900 mt-0.5">{day.title}</p>
                      </div>
                      <span className="text-xs font-semibold text-slate-500 shrink-0">
                        {open ? "Thu gọn ▲" : "Xem chi tiết ▼"}
                      </span>
                    </button>

                    {open ? (
                      <div className="p-4 space-y-3 bg-white border-t border-slate-100">
                        <div className="flex flex-wrap gap-1.5">
                          {day.attractions.map((place) => (
                            <span
                              key={place}
                              className="rounded-full bg-cyan-50 border border-cyan-200 px-2.5 py-0.5 text-[11px] font-semibold text-cyan-800"
                            >
                              {place}
                            </span>
                          ))}
                        </div>
                        <ul className="space-y-2 text-xs sm:text-sm">
                          {day.details.map((item) => (
                            <li key={`${item.time}-${item.title}`} className="rounded-lg bg-slate-50 p-3">
                              <p className="font-bold text-slate-900">
                                <span className="text-blue-700 mr-2">{item.time}</span>
                                {item.title}
                              </p>
                              <p className="text-xs text-slate-600 mt-1 leading-relaxed">{item.description}</p>
                            </li>
                          ))}
                        </ul>
                      </div>
                    ) : null}
                  </div>
                );
              })}
            </div>
          </section>

          {/* 4. Included / Excluded Services */}
          <section className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div className="rounded-2xl border border-emerald-200 bg-emerald-50/40 p-5 space-y-2.5">
              <h2 className="text-sm sm:text-base font-bold text-emerald-900">Dịch Vụ Bao Gồm</h2>
              <ul className="space-y-2 text-xs sm:text-sm text-emerald-950">
                {tour.includedServices.map((s) => (
                  <li key={s} className="flex items-start gap-2">
                    <span className="font-bold text-emerald-700">✓</span>
                    <span>{s}</span>
                  </li>
                ))}
              </ul>
            </div>

            <div className="rounded-2xl border border-slate-200 bg-white p-5 space-y-2.5">
              <h2 className="text-sm sm:text-base font-bold text-slate-900">Dịch Vụ Không Bao Gồm</h2>
              <ul className="space-y-2 text-xs sm:text-sm text-slate-700">
                {tour.excludedServices.map((s) => (
                  <li key={s} className="flex items-start gap-2">
                    <span className="font-bold text-slate-400">•</span>
                    <span>{s}</span>
                  </li>
                ))}
              </ul>
            </div>
          </section>

          {/* 5. Cancellation Policy (Read-only display) */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
            <h2 className="text-base sm:text-lg font-bold text-slate-900">4. Chính Sách Hủy &amp; Lưu Ý</h2>
            <div className="space-y-2">
              {tour.cancellationPolicies.map((row) => (
                <div
                  key={row.windowLabel}
                  className="rounded-xl border border-slate-100 bg-slate-50 p-3 grid grid-cols-1 sm:grid-cols-3 gap-2 text-xs"
                >
                  <p className="font-bold text-slate-900">{row.windowLabel}</p>
                  <p className="text-slate-700">{row.feeNote}</p>
                  <p className="text-blue-800 font-medium">{row.refundNote}</p>
                </div>
              ))}
            </div>
          </section>

          {/* 6. Reviews */}
          {tour.reviews.length > 0 ? (
            <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
              <h2 className="text-base sm:text-lg font-bold text-slate-900">
                5. Đánh Giá Từ Khách Hàng ({tour.reviewCount})
              </h2>
              <div className="space-y-3">
                {tour.reviews.map((rv) => (
                  <div key={rv.id} className="rounded-xl border border-slate-100 bg-slate-50 p-3.5 space-y-1">
                    <div className="flex items-center justify-between gap-2 text-xs">
                      <span className="font-bold text-slate-900">{rv.authorName}</span>
                      <span className="text-amber-600 font-bold">{"★".repeat(rv.rating)} • {rv.dateLabel}</span>
                    </div>
                    <p className="text-xs sm:text-sm text-slate-700 leading-relaxed">{rv.comment}</p>
                  </div>
                ))}
              </div>
            </section>
          ) : null}
        </div>

        {/* Right 4 cols: Sticky Booking Calculator Box */}
        <aside className="lg:col-span-4">
          <div className="sticky top-20 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm space-y-4">
            <div className="pb-3 border-b border-slate-100">
              <p className="text-[11px] font-bold text-slate-500 uppercase">Đợt khởi hành đang chọn</p>
              <p className="mt-1 text-sm font-bold text-blue-700">
                {selectedDeparture ? `${selectedDeparture.code} (${selectedDeparture.startDate})` : "Chưa chọn đợt"}
              </p>
              {selectedDeparture ? (
                <p className="mt-1 text-2xl font-bold text-slate-900">
                  {formatVnd(selectedDeparture.adultPrice)}
                  <span className="text-xs font-normal text-slate-500"> / người lớn</span>
                </p>
              ) : null}
            </div>

            {/* Passenger Quantity Steppers */}
            <div className="space-y-2.5 text-xs sm:text-sm">
              {[
                {
                  label: "Người lớn (≥ 12 tuổi)",
                  price: selectedDeparture?.adultPrice ?? 0,
                  value: adults,
                  min: 1,
                  set: setAdults,
                },
                {
                  label: "Trẻ em (5 – 11 tuổi)",
                  price: selectedDeparture?.childPrice ?? 0,
                  value: children,
                  min: 0,
                  set: setChildren,
                },
                {
                  label: "Em bé (< 5 tuổi)",
                  price: selectedDeparture?.infantPrice ?? 0,
                  value: infants,
                  min: 0,
                  set: setInfants,
                },
              ].map((row) => (
                <div
                  key={row.label}
                  className="flex items-center justify-between gap-2 rounded-xl border border-slate-100 bg-slate-50 px-3 py-2"
                >
                  <div>
                    <p className="font-semibold text-slate-900 text-xs">{row.label}</p>
                    <p className="text-[11px] text-slate-500">{formatVnd(row.price)}</p>
                  </div>
                  <div className="flex items-center gap-2">
                    <button
                      type="button"
                      disabled={row.value <= row.min}
                      onClick={() => row.set((v) => Math.max(row.min, v - 1))}
                      className="h-7 w-7 rounded-lg border border-slate-300 bg-white font-bold text-slate-700 hover:bg-slate-100 disabled:opacity-40"
                      aria-label={`Giảm ${row.label}`}
                    >
                      −
                    </button>
                    <span className="w-5 text-center font-bold text-slate-900">{row.value}</span>
                    <button
                      type="button"
                      onClick={() => row.set((v) => Math.min(10, v + 1))}
                      className="h-7 w-7 rounded-lg border border-slate-300 bg-white font-bold text-slate-700 hover:bg-slate-100"
                      aria-label={`Tăng ${row.label}`}
                    >
                      +
                    </button>
                  </div>
                </div>
              ))}
            </div>

            {exceedsMockSeats && selectedDeparture ? (
              <div
                role="alert"
                className="rounded-xl border border-amber-200 bg-amber-50 px-3 py-2 text-xs font-semibold text-amber-900"
              >
                Số khách đang chọn ({totalPayingGuests}) vượt quá số chỗ hiển thị mẫu ({selectedDeparture.remainingSeats}{" "}
                chỗ). Vui lòng giảm số lượng hoặc chọn đợt khác.
              </div>
            ) : null}

            {/* Subtotal */}
            <div className="pt-3 border-t border-slate-100 space-y-1">
              <div className="flex items-center justify-between">
                <span className="text-xs font-semibold text-slate-600">Tạm tính theo Mock Data:</span>
                <span className="text-lg font-bold text-blue-700">{formatVnd(estimatedTotal)}</span>
              </div>
              <p className="text-[11px] text-slate-400 leading-relaxed">
                Giá cuối cùng và sức chứa còn lại thực tế sẽ được Backend kiểm tra và khóa chỗ nguyên tử khi xác nhận đơn.
              </p>
            </div>

            {canBookSelected && selectedDeparture && !exceedsMockSeats ? (
              <Link
                href={`/customer/booking?tour=${tour.id}&departure=${selectedDeparture.id}&adults=${adults}&children=${children}&infants=${infants}`}
                className="block w-full text-center rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 transition-colors"
              >
                Đặt Tour cho đợt này →
              </Link>
            ) : (
              <button
                type="button"
                disabled
                className="w-full rounded-xl bg-slate-200 px-4 py-3 text-sm font-bold text-slate-500 cursor-not-allowed"
              >
                {!canBookSelected ? "Đợt khởi hành đã hết chỗ" : "Vượt quá số chỗ hiển thị mẫu"}
              </button>
            )}
          </div>
        </aside>
      </div>
    </div>
  );
}
