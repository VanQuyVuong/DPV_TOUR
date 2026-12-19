"use client";
/* eslint-disable @next/next/no-img-element */

import { useState } from "react";
import { resolveTourMediaUrl } from "@/lib/media/tour-media";

interface TourMediaImageProps {
  src?: string | null;
  alt: string;
  className?: string;
  fallbackTitle?: string;
  fallbackBadge?: string;
}

export function TourMediaImage({
  src,
  alt,
  className = "h-full w-full object-cover",
  fallbackTitle,
  fallbackBadge = "DPV TOUR",
}: TourMediaImageProps) {
  const [failedSrc, setFailedSrc] = useState<string | null>(null);
  const resolved = resolveTourMediaUrl(src);

  if (!resolved || failedSrc === resolved) {
    return (
      <div className="relative flex h-full w-full flex-col justify-between overflow-hidden bg-gradient-to-br from-sky-600 via-blue-600 to-cyan-500 p-4 text-white">
        <div className="pointer-events-none absolute -right-10 -top-10 h-32 w-32 rounded-full bg-white/15 blur-xl" />
        <div className="pointer-events-none absolute -bottom-10 -left-8 h-32 w-32 rounded-full bg-cyan-300/20 blur-xl" />
        <span className="relative z-10 inline-flex w-fit items-center rounded-full bg-black/25 px-2.5 py-0.5 text-[10px] font-bold uppercase tracking-wider backdrop-blur-xs">
          {fallbackBadge}
        </span>
        <p className="relative z-10 line-clamp-2 text-sm font-bold leading-snug drop-shadow-xs">
          {fallbackTitle || alt}
        </p>
      </div>
    );
  }

  return (
    <img
      src={resolved}
      alt={alt}
      loading="lazy"
      onError={() => setFailedSrc(resolved)}
      className={className}
    />
  );
}
