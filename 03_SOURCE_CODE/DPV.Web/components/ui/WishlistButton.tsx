"use client";

import { useState, type CSSProperties, type MouseEvent } from "react";

interface WishlistButtonProps {
  liked: boolean;
  busy?: boolean;
  variant?: "icon" | "pill";
  labelWhenUnliked?: string;
  labelWhenLiked?: string;
  className?: string;
  onToggle: (e: MouseEvent<HTMLButtonElement>) => void | Promise<void>;
}

const SPARK_ANGLES = [0, 60, 120, 180, 240, 300];

export function WishlistButton({
  liked,
  busy = false,
  variant = "pill",
  labelWhenUnliked = "Yêu thích",
  labelWhenLiked = "Đã thích",
  className = "",
  onToggle,
}: WishlistButtonProps) {
  const [burstKey, setBurstKey] = useState(0);

  function handleClick(e: MouseEvent<HTMLButtonElement>) {
    e.preventDefault();
    e.stopPropagation();
    if (busy) return;
    if (!liked) {
      setBurstKey((k) => k + 1);
    }
    void onToggle(e);
  }

  const icon = (
    <span className="relative inline-flex items-center justify-center">
      {burstKey > 0 ? (
        <span key={burstKey} className="pointer-events-none absolute inset-0 flex items-center justify-center">
          <span className="dpv-heart-burst absolute h-7 w-7 rounded-full border-2 border-rose-400" />
          {SPARK_ANGLES.map((angle) => (
            <span
              key={angle}
              style={{ "--dpv-angle": `${angle}deg` } as CSSProperties}
              className="dpv-spark absolute h-1.5 w-1.5 rounded-full bg-rose-500"
            />
          ))}
        </span>
      ) : null}

      <svg
        key={liked ? `liked-${burstKey}` : "unliked"}
        viewBox="0 0 24 24"
        aria-hidden="true"
        className={`h-4 w-4 transition-all duration-200 ${
          liked
            ? `fill-rose-500 text-rose-500 drop-shadow-xs ${burstKey > 0 ? "dpv-heart-pop" : ""}`
            : "fill-transparent stroke-current stroke-[2.1] group-hover/heart:scale-110"
        }`}
      >
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M21 8.25c0-2.485-2.099-4.5-4.688-4.5-1.935 0-3.597 1.126-4.312 2.733-.715-1.607-2.377-2.733-4.313-2.733C5.1 3.75 3 5.765 3 8.25c0 7.22 9 12 9 12s9-4.78 9-12z"
        />
      </svg>
    </span>
  );

  if (variant === "icon") {
    return (
      <button
        type="button"
        disabled={busy}
        aria-pressed={liked}
        title={liked ? "Bỏ khỏi danh sách yêu thích" : "Thêm vào danh sách yêu thích"}
        onClick={handleClick}
        className={`group/heart dpv-btn relative inline-flex h-9 w-9 items-center justify-center rounded-full border backdrop-blur-md transition-all ${
          liked
            ? "border-rose-200 bg-rose-50/95 text-rose-600 shadow-sm shadow-rose-500/20"
            : "border-white/70 bg-white/85 text-slate-700 hover:border-rose-200 hover:bg-rose-50 hover:text-rose-600"
        } disabled:opacity-60 ${className}`}
      >
        {icon}
      </button>
    );
  }

  return (
    <button
      type="button"
      disabled={busy}
      aria-pressed={liked}
      onClick={handleClick}
      className={`group/heart dpv-btn relative inline-flex items-center gap-1.5 rounded-full border px-3 py-1.5 text-xs font-semibold transition-all ${
        liked
          ? "border-rose-300 bg-gradient-to-r from-rose-50 to-pink-50 text-rose-600 shadow-xs shadow-rose-500/15"
          : "border-slate-200 bg-white text-slate-600 hover:border-rose-200 hover:bg-rose-50/70 hover:text-rose-600"
      } disabled:opacity-60 ${className}`}
    >
      {icon}
      <span>{busy ? "Đang lưu..." : liked ? labelWhenLiked : labelWhenUnliked}</span>
    </button>
  );
}
