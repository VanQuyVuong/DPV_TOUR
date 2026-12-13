"use client";

import Link from "next/link";
import { formatVnd } from "../services/customer.mock";
import type { TourDeparture, TourProduct } from "../types/customer.types";
import { CustomerStatusBadge } from "./CustomerUiPrimitives";

export function TourCard({
  tour,
  departures,
  isFavorite,
  onToggleFavorite,
}: {
  tour: TourProduct;
  departures: TourDeparture[];
  isFavorite: boolean;
  onToggleFavorite: (tourId: string) => void;
}) {
  const openDepartures = departures.filter((d) => d.status === "MO_DANG_KY" && d.remainingSeats > 0);
  const nearestDeparture = openDepartures[0] ?? departures[0];
  const minAdultPrice =
    openDepartures.length > 0
      ? Math.min(...openDepartures.map((d) => d.adultPrice))
      : nearestDeparture?.adultPrice ?? 0;

  return (
    <article className="group flex flex-col rounded-2xl border border-slate-200 bg-white overflow-hidden shadow-xs hover:shadow-md hover:border-blue-200 transition-all">
      {/* Scenic Visual Banner (Guaranteed crisp aspect ratio on every screen) */}
      <div
        className={`relative h-44 bg-gradient-to-br ${tour.visualGradient} p-4 flex flex-col justify-between text-white`}
      >
        <div className="flex items-start justify-between gap-2">
          <div className="flex flex-wrap gap-1.5">
            <span className="rounded-full bg-white/20 backdrop-blur-xs px-2.5 py-0.5 text-[11px] font-bold">
              {tour.category}
            </span>
            {tour.badgeText ? (
              <span className="rounded-full bg-amber-400 text-slate-950 px-2.5 py-0.5 text-[11px] font-bold">
                {tour.badgeText}
              </span>
            ) : null}
          </div>

          <button
            type="button"
            onClick={() => onToggleFavorite(tour.id)}
            aria-label={isFavorite ? `Bỏ yêu thích ${tour.name}` : `Lưu yêu thích ${tour.name}`}
            className={`flex h-8 w-8 shrink-0 items-center justify-center rounded-full border transition-colors ${
              isFavorite
                ? "border-rose-300 bg-rose-600 text-white"
                : "border-white/30 bg-slate-950/25 text-white hover:bg-slate-950/45"
            }`}
          >
            {isFavorite ? "♥" : "♡"}
          </button>
        </div>

        <div className="space-y-1">
          <p className="text-[10px] font-bold tracking-wider text-white/80 uppercase">
            {tour.visualAccentLabel}
          </p>
          <div className="flex items-center justify-between gap-2 text-xs">
            <span className="rounded-lg bg-slate-950/35 px-2.5 py-1 font-semibold">
              {tour.durationLabel}
            </span>
            <span className="rounded-lg bg-slate-950/35 px-2.5 py-1 font-semibold">
              ★ {tour.rating.toFixed(1)} ({tour.reviewCount})
            </span>
          </div>
        </div>
      </div>

      {/* Card Body */}
      <div className="flex-1 p-4 flex flex-col justify-between gap-3">
        <div className="space-y-2">
          <p className="text-xs font-medium text-slate-500">
            {tour.departureCity} → <span className="font-semibold text-slate-700">{tour.province}</span>
          </p>

          <h3 className="text-sm sm:text-base font-bold text-slate-900 leading-snug line-clamp-2 group-hover:text-blue-700 transition-colors">
            <Link href={`/customer/tours/${tour.id}`}>{tour.name}</Link>
          </h3>

          <div className="text-xs text-slate-600 space-y-1">
            <p>
              Khởi hành gần nhất:{" "}
              <span className="font-semibold text-slate-800">
                {nearestDeparture ? nearestDeparture.startDate : "Đang cập nhật"}
              </span>
              {openDepartures.length > 1 ? ` (+${openDepartures.length - 1} đợt)` : ""}
            </p>
            <p className="truncate text-slate-500">{tour.transportLabel}</p>
          </div>

          <div className="pt-0.5 flex flex-wrap items-center gap-1.5">
            {nearestDeparture && nearestDeparture.remainingSeats > 0 ? (
              <CustomerStatusBadge
                label={`Còn ${nearestDeparture.remainingSeats} chỗ (Mẫu)`}
                tone={nearestDeparture.remainingSeats <= 5 ? "WARNING" : "SUCCESS"}
              />
            ) : (
              <CustomerStatusBadge label="Tạm hết chỗ" tone="ERROR" />
            )}
            <span className="text-[11px] text-slate-400">Mã: {tour.code}</span>
          </div>
        </div>

        {/* Footer Price & CTA */}
        <div className="pt-3 border-t border-slate-100 flex items-end justify-between gap-2">
          <div>
            <p className="text-[11px] text-slate-500">Giá từ (Mock Data)</p>
            <p className="text-base sm:text-lg font-bold text-blue-700 leading-tight">
              {formatVnd(minAdultPrice)}
            </p>
          </div>

          <Link
            href={`/customer/tours/${tour.id}`}
            className="inline-flex items-center justify-center rounded-xl bg-blue-600 px-3.5 py-2 text-xs sm:text-sm font-bold text-white hover:bg-blue-700 transition-colors whitespace-nowrap"
          >
            Xem chi tiết
          </Link>
        </div>
      </div>
    </article>
  );
}
