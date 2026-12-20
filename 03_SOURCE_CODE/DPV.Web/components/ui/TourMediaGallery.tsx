"use client";

import { useCallback, useEffect, useMemo, useState } from "react";
import {
  getPlacementLabel,
  type TourImageItemDto,
} from "@/lib/media/tour-media";
import { TourMediaImage } from "./TourMediaImage";

interface TourMediaGalleryProps {
  title: string;
  coverImageUrl?: string | null;
  images?: readonly TourImageItemDto[] | null;
  emptyLabel?: string;
}

export function TourMediaGallery({
  title,
  coverImageUrl,
  images,
  emptyLabel = "Tour chưa cập nhật hình ảnh minh họa.",
}: TourMediaGalleryProps) {
  const allSlides = useMemo(() => {
    const list: TourImageItemDto[] = [];
    if (coverImageUrl?.trim()) {
      list.push({
        url: coverImageUrl.trim(),
        title: `${title} — Ảnh bìa chính`,
        caption: "Ảnh đại diện chương trình tour",
        placement: "GALLERY",
        order: 0,
      });
    }
    for (const img of images ?? []) {
      if (!img.url?.trim()) continue;
      if (list.some((existing) => existing.url === img.url && existing.placement === img.placement)) {
        continue;
      }
      list.push(img);
    }
    return list;
  }, [coverImageUrl, images, title]);

  const [selectedIndex, setSelectedIndex] = useState(0);
  const [lightboxOpen, setLightboxOpen] = useState(false);

  const safeIndex = allSlides.length > 0 ? Math.min(selectedIndex, allSlides.length - 1) : 0;
  const activeSlide = allSlides[safeIndex] ?? null;

  const goPrev = useCallback(() => {
    if (allSlides.length <= 1) return;
    setSelectedIndex((idx) => (idx - 1 + allSlides.length) % allSlides.length);
  }, [allSlides.length]);

  const goNext = useCallback(() => {
    if (allSlides.length <= 1) return;
    setSelectedIndex((idx) => (idx + 1) % allSlides.length);
  }, [allSlides.length]);

  useEffect(() => {
    if (!lightboxOpen) return;
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === "Escape") setLightboxOpen(false);
      if (e.key === "ArrowLeft") goPrev();
      if (e.key === "ArrowRight") goNext();
    };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [lightboxOpen, goNext, goPrev]);

  if (allSlides.length === 0) {
    return (
      <div className="overflow-hidden rounded-2xl border border-slate-200 bg-slate-100">
        <div className="h-56 w-full">
          <TourMediaImage src={null} alt={title} fallbackTitle={title} fallbackBadge={emptyLabel} />
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-3">
      {/* Main Hero Media */}
      <div className="group relative overflow-hidden rounded-2xl border border-slate-200 bg-slate-900">
        <button
          type="button"
          onClick={() => setLightboxOpen(true)}
          className="relative block h-64 w-full sm:h-80 md:h-96 overflow-hidden cursor-zoom-in text-left"
        >
          <TourMediaImage
            src={activeSlide?.url}
            alt={activeSlide?.title || title}
            fallbackTitle={title}
            className="h-full w-full object-cover transition-transform duration-500 ease-out group-hover:scale-[1.03]"
          />
          <div className="pointer-events-none absolute inset-0 bg-gradient-to-t from-slate-950/75 via-slate-950/15 to-transparent" />

          <div className="absolute bottom-4 left-4 right-4 flex items-end justify-between gap-3 text-white">
            <div className="min-w-0 space-y-1">
              <span className="inline-flex items-center rounded-full bg-white/20 px-2.5 py-0.5 text-[11px] font-semibold backdrop-blur-md">
                {getPlacementLabel(activeSlide?.placement)}
              </span>
              {activeSlide?.title ? (
                <p className="truncate text-sm sm:text-base font-bold">{activeSlide.title}</p>
              ) : null}
              {activeSlide?.caption ? (
                <p className="line-clamp-1 text-xs text-slate-200">{activeSlide.caption}</p>
              ) : null}
            </div>
            <span className="shrink-0 rounded-xl bg-black/50 px-3 py-1.5 text-xs font-semibold backdrop-blur-md">
              🔍 Phóng to ({safeIndex + 1}/{allSlides.length})
            </span>
          </div>
        </button>

        {allSlides.length > 1 ? (
          <>
            <button
              type="button"
              aria-label="Ảnh trước"
              onClick={goPrev}
              className="dpv-btn absolute left-3 top-1/2 -translate-y-1/2 flex h-9 w-9 items-center justify-center rounded-full bg-white/85 text-slate-900 shadow-md backdrop-blur-xs hover:bg-white opacity-90 group-hover:opacity-100"
            >
              ‹
            </button>
            <button
              type="button"
              aria-label="Ảnh tiếp theo"
              onClick={goNext}
              className="dpv-btn absolute right-3 top-1/2 -translate-y-1/2 flex h-9 w-9 items-center justify-center rounded-full bg-white/85 text-slate-900 shadow-md backdrop-blur-xs hover:bg-white opacity-90 group-hover:opacity-100"
            >
              ›
            </button>
          </>
        ) : null}
      </div>

      {/* Thumbnails Strip */}
      {allSlides.length > 1 ? (
        <div className="flex items-center gap-2.5 overflow-x-auto pb-1">
          {allSlides.map((slide, idx) => {
            const isSelected = idx === safeIndex;
            return (
              <button
                key={`${slide.url}-${idx}`}
                type="button"
                onClick={() => setSelectedIndex(idx)}
                className={`group/thumb relative h-16 w-24 shrink-0 overflow-hidden rounded-xl border-2 transition-all cursor-pointer ${
                  isSelected
                    ? "border-emerald-600 ring-2 ring-emerald-500/30 scale-[1.02]"
                    : "border-slate-200 opacity-75 hover:opacity-100 hover:border-slate-400"
                }`}
              >
                <TourMediaImage
                  src={slide.url}
                  alt={slide.title || `${title} ${idx + 1}`}
                  className="h-full w-full object-cover transition-transform duration-300 group-hover/thumb:scale-105"
                />
                <span className="absolute bottom-1 right-1 rounded bg-black/60 px-1 text-[10px] font-semibold text-white">
                  {idx + 1}
                </span>
              </button>
            );
          })}
        </div>
      ) : null}

      {/* Lightbox Modal */}
      {lightboxOpen && activeSlide ? (
        <div
          role="dialog"
          aria-modal="true"
          onClick={() => setLightboxOpen(false)}
          className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-950/90 p-4 backdrop-blur-sm"
        >
          <div
            onClick={(e) => e.stopPropagation()}
            className="dpv-scale-in relative w-full max-w-5xl space-y-3"
          >
            <div className="flex items-center justify-between text-white">
              <div className="flex items-center gap-2.5">
                <span className="rounded-full bg-white/15 px-3 py-1 text-xs font-semibold">
                  {getPlacementLabel(activeSlide.placement)}
                </span>
                <span className="text-xs text-slate-300">
                  {safeIndex + 1} / {allSlides.length}
                </span>
              </div>
              <button
                type="button"
                onClick={() => setLightboxOpen(false)}
                className="dpv-btn rounded-xl bg-white/15 px-3 py-1.5 text-xs font-semibold text-white hover:bg-white/25"
              >
                Đóng (Esc)
              </button>
            </div>

            <div className="relative overflow-hidden rounded-2xl border border-white/15 bg-black">
              <div className="h-[62vh] w-full">
                <TourMediaImage
                  src={activeSlide.url}
                  alt={activeSlide.title || title}
                  className="h-full w-full object-contain"
                />
              </div>

              {allSlides.length > 1 ? (
                <>
                  <button
                    type="button"
                    aria-label="Ảnh trước"
                    onClick={goPrev}
                    className="dpv-btn absolute left-3 top-1/2 -translate-y-1/2 flex h-11 w-11 items-center justify-center rounded-full bg-white/90 text-xl font-bold text-slate-900 shadow-lg hover:bg-white"
                  >
                    ‹
                  </button>
                  <button
                    type="button"
                    aria-label="Ảnh tiếp theo"
                    onClick={goNext}
                    className="dpv-btn absolute right-3 top-1/2 -translate-y-1/2 flex h-11 w-11 items-center justify-center rounded-full bg-white/90 text-xl font-bold text-slate-900 shadow-lg hover:bg-white"
                  >
                    ›
                  </button>
                </>
              ) : null}
            </div>

            {(activeSlide.title || activeSlide.caption) ? (
              <div className="rounded-xl bg-white/10 px-4 py-3 text-white backdrop-blur-xs">
                {activeSlide.title ? <p className="text-sm font-bold">{activeSlide.title}</p> : null}
                {activeSlide.caption ? (
                  <p className="mt-0.5 text-xs text-slate-200">{activeSlide.caption}</p>
                ) : null}
              </div>
            ) : null}
          </div>
        </div>
      ) : null}
    </div>
  );
}

interface TourPlacementSectionProps {
  title: string;
  subtitle?: string;
  images: readonly TourImageItemDto[];
  placement: string;
}

export function TourPlacementGallery({
  title,
  subtitle,
  images,
  placement,
}: TourPlacementSectionProps) {
  const filtered = images.filter((img) => img.placement === placement);
  const [preview, setPreview] = useState<TourImageItemDto | null>(null);

  if (filtered.length === 0) {
    return null;
  }

  return (
    <div className="space-y-3 rounded-2xl border border-slate-200 bg-slate-50/70 p-4">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div>
          <h3 className="text-sm font-bold text-slate-900">{title}</h3>
          {subtitle ? <p className="text-xs text-slate-500">{subtitle}</p> : null}
        </div>
        <span className="rounded-full bg-white px-2.5 py-0.5 text-[11px] font-semibold text-slate-600 border border-slate-200">
          {filtered.length} ảnh
        </span>
      </div>

      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
        {filtered.map((img, idx) => (
          <button
            key={`${img.url}-${idx}`}
            type="button"
            onClick={() => setPreview(img)}
            className="dpv-card group overflow-hidden rounded-xl border border-slate-200 bg-white text-left cursor-zoom-in"
          >
            <div className="h-44 w-full overflow-hidden bg-slate-100">
              <TourMediaImage
                src={img.url}
                alt={img.title || title}
                className="h-full w-full object-cover transition-transform duration-500 group-hover:scale-105"
              />
            </div>
            {(img.title || img.caption) ? (
              <div className="p-3 space-y-0.5">
                {img.title ? <p className="text-xs font-bold text-slate-900">{img.title}</p> : null}
                {img.caption ? <p className="text-xs text-slate-500 line-clamp-2">{img.caption}</p> : null}
              </div>
            ) : null}
          </button>
        ))}
      </div>

      {preview ? (
        <div
          role="dialog"
          aria-modal="true"
          onClick={() => setPreview(null)}
          className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-950/90 p-4 backdrop-blur-sm"
        >
          <div onClick={(e) => e.stopPropagation()} className="dpv-scale-in max-w-4xl w-full space-y-2">
            <div className="flex justify-end">
              <button
                type="button"
                onClick={() => setPreview(null)}
                className="dpv-btn rounded-xl bg-white/15 px-3 py-1.5 text-xs font-semibold text-white hover:bg-white/25"
              >
                Đóng
              </button>
            </div>
            <div className="h-[65vh] w-full overflow-hidden rounded-2xl bg-black">
              <TourMediaImage
                src={preview.url}
                alt={preview.title || title}
                className="h-full w-full object-contain"
              />
            </div>
            {(preview.title || preview.caption) ? (
              <div className="rounded-xl bg-white/10 p-3 text-white">
                {preview.title ? <p className="text-sm font-bold">{preview.title}</p> : null}
                {preview.caption ? <p className="text-xs text-slate-200">{preview.caption}</p> : null}
              </div>
            ) : null}
          </div>
        </div>
      ) : null}
    </div>
  );
}
