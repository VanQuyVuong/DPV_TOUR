"use client";

import type { StatusTone } from "../types/department-head.types";

const TONE_CLASSES: Record<StatusTone, { wrap: string; dot: string }> = {
  SUCCESS: { wrap: "bg-emerald-50 text-emerald-700 border-emerald-200", dot: "bg-emerald-500" },
  WARNING: { wrap: "bg-amber-50 text-amber-800 border-amber-200", dot: "bg-amber-500" },
  ERROR: { wrap: "bg-red-50 text-red-700 border-red-200", dot: "bg-red-500" },
  INFO: { wrap: "bg-blue-50 text-blue-700 border-blue-200", dot: "bg-blue-500" },
  NEUTRAL: { wrap: "bg-slate-100 text-slate-700 border-slate-200", dot: "bg-slate-400" },
};

interface StatusBadgeProps {
  text: string;
  tone: StatusTone;
  className?: string;
}

export function StatusBadge({ text, tone, className = "" }: StatusBadgeProps) {
  const styles = TONE_CLASSES[tone] ?? TONE_CLASSES.NEUTRAL;
  return (
    <span
      className={`inline-flex items-center gap-1.5 rounded-full border px-2.5 py-0.5 text-xs font-semibold whitespace-nowrap ${styles.wrap} ${className}`}
    >
      <span className={`h-1.5 w-1.5 rounded-full ${styles.dot}`} />
      {text}
    </span>
  );
}
