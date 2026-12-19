"use client";

import { parseTourStructuredContent } from "@/lib/tour/tour-structured-content";

export function TourStructuredContentView({
  description,
  emptyText = "Chưa có mô tả chi tiết.",
}: {
  description: string | null | undefined;
  emptyText?: string;
}) {
  if (!description?.trim()) {
    return <p className="text-sm text-slate-500">{emptyText}</p>;
  }

  const hasStructuredMarker = description.includes("<!--DPV_TOUR_META_V1:");
  if (!hasStructuredMarker) {
    return (
      <p className="text-sm text-slate-700 whitespace-pre-line leading-relaxed">
        {description}
      </p>
    );
  }

  const meta = parseTourStructuredContent(description);

  return (
    <div className="space-y-4 text-sm">
      {/* Structured Info Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-2.5">
        <div className="rounded-xl border border-slate-200 bg-slate-50/70 px-3 py-2">
          <p className="text-[11px] font-bold uppercase tracking-wider text-slate-500">📍 Điểm khởi hành</p>
          <p className="font-semibold text-slate-900 mt-0.5">{meta.departureFrom}</p>
        </div>
        <div className="rounded-xl border border-slate-200 bg-slate-50/70 px-3 py-2">
          <p className="text-[11px] font-bold uppercase tracking-wider text-slate-500">🌏 Điểm đến</p>
          <p className="font-semibold text-slate-900 mt-0.5">
            {[meta.destinationProvince, meta.destinationCountry].filter(Boolean).join(", ")}
          </p>
        </div>
        <div className="rounded-xl border border-slate-200 bg-slate-50/70 px-3 py-2">
          <p className="text-[11px] font-bold uppercase tracking-wider text-slate-500">✈️ Phương tiện</p>
          <p className="font-semibold text-slate-900 mt-0.5">{meta.transport}</p>
        </div>
        <div className="rounded-xl border border-slate-200 bg-slate-50/70 px-3 py-2">
          <p className="text-[11px] font-bold uppercase tracking-wider text-slate-500">🏷️ Dòng tour</p>
          <p className="font-semibold text-blue-700 mt-0.5">{meta.tourLine}</p>
        </div>
        <div className="rounded-xl border border-slate-200 bg-slate-50/70 px-3 py-2">
          <p className="text-[11px] font-bold uppercase tracking-wider text-slate-500">🌤️ Thời gian lý tưởng</p>
          <p className="font-semibold text-slate-900 mt-0.5">{meta.idealTime}</p>
        </div>
        <div className="rounded-xl border border-slate-200 bg-slate-50/70 px-3 py-2">
          <p className="text-[11px] font-bold uppercase tracking-wider text-slate-500">🍽️ Ẩm thực</p>
          <p className="font-semibold text-slate-900 mt-0.5">{meta.cuisine}</p>
        </div>
      </div>

      {/* Custom Places */}
      {meta.customPlaces.length > 0 ? (
        <div className="rounded-xl border border-sky-200 bg-sky-50/50 p-3 space-y-1.5">
          <p className="text-xs font-bold uppercase tracking-wider text-sky-800">🗺️ Điểm tham quan bổ sung</p>
          <div className="flex flex-wrap gap-1.5">
            {meta.customPlaces.map((place, idx) => (
              <span
                key={idx}
                className="rounded-lg border border-sky-200 bg-white px-2.5 py-1 text-xs font-semibold text-sky-900"
              >
                {place}
              </span>
            ))}
          </div>
        </div>
      ) : null}

      {/* Gift / Offer */}
      {meta.giftOrOffer ? (
        <div className="rounded-xl border border-emerald-200 bg-emerald-50/50 px-3.5 py-2.5 text-xs text-emerald-900">
          <strong className="font-bold">🎁 Quà tặng &amp; Ưu đãi:</strong> {meta.giftOrOffer}
        </div>
      ) : null}

      {/* Promo Banner */}
      {meta.promoBannerTitle || meta.promoBannerDetails ? (
        <div className="rounded-xl border border-orange-200 bg-orange-50/60 p-3.5 space-y-1">
          <p className="text-xs font-extrabold uppercase tracking-wide text-rose-700">
            🔥 {meta.promoBannerTitle || "Khuyến mãi nổi bật"}
          </p>
          {meta.promoBannerDetails ? (
            <p className="text-xs text-slate-800 whitespace-pre-line leading-relaxed">
              {meta.promoBannerDetails}
            </p>
          ) : null}
        </div>
      ) : null}

      {/* Highlights */}
      {meta.highlights.length > 0 ? (
        <div className="space-y-1.5">
          <p className="text-xs font-bold uppercase tracking-wider text-slate-600">✦ Điểm nhấn chương trình</p>
          <ul className="space-y-1 text-slate-700">
            {meta.highlights.map((hl, idx) => (
              <li key={idx} className="flex items-start gap-2">
                <span className="text-blue-600 font-bold">•</span>
                <span>{hl}</span>
              </li>
            ))}
          </ul>
        </div>
      ) : null}

      {/* Day-by-Day Itinerary */}
      {meta.dailyItinerary.length > 0 ? (
        <div className="space-y-2">
          <p className="text-xs font-bold uppercase tracking-wider text-slate-600">
            📅 Lịch trình chi tiết ({meta.dailyItinerary.length} ngày)
          </p>
          <div className="space-y-2">
            {meta.dailyItinerary.map((day) => (
              <div
                key={day.day}
                className="rounded-xl border border-slate-200 bg-slate-50/60 p-3 space-y-1"
              >
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <p className="font-bold text-blue-800">
                    Ngày {day.day}: {day.title || "Chương trình tham quan"}
                  </p>
                  {day.meals ? (
                    <span className="rounded-md bg-white border border-slate-200 px-2 py-0.5 text-[11px] font-medium text-slate-600">
                      🍽️ {day.meals}
                    </span>
                  ) : null}
                </div>
                {day.detail ? (
                  <p className="text-xs text-slate-700 whitespace-pre-line leading-relaxed">
                    {day.detail}
                  </p>
                ) : null}
              </div>
            ))}
          </div>
        </div>
      ) : null}

      {meta.extraNotes ? (
        <p className="text-xs text-slate-600 whitespace-pre-line leading-relaxed border-t border-slate-100 pt-2">
          {meta.extraNotes}
        </p>
      ) : null}
    </div>
  );
}
