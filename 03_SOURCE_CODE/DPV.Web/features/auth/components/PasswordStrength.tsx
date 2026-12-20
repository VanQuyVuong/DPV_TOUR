"use client";

import type { PasswordRulesStatus } from "../types/auth.types";

const LEVEL_META: Record<
  PasswordRulesStatus["level"],
  { label: string; textClass: string; activeBars: number; barClass: string }
> = {
  EMPTY: { label: "Chưa nhập", textClass: "text-slate-400", activeBars: 0, barClass: "bg-slate-200" },
  WEAK: { label: "Yếu", textClass: "text-red-600", activeBars: 1, barClass: "bg-red-500" },
  MEDIUM: { label: "Trung bình", textClass: "text-amber-700", activeBars: 2, barClass: "bg-amber-500" },
  STRONG: { label: "Đạt yêu cầu", textClass: "text-emerald-700", activeBars: 3, barClass: "bg-emerald-600" },
};

export function PasswordStrength({ rules }: { rules: PasswordRulesStatus }) {
  const meta = LEVEL_META[rules.level];

  return (
    <div className="rounded-xl border border-slate-200 bg-slate-50/80 p-2 space-y-1.5">
      <div className="flex items-center justify-between gap-2 text-[11px]">
        <span className="font-semibold text-slate-600">Độ mạnh mật khẩu (mô phỏng UI):</span>
        <span className={`font-bold ${meta.textClass}`}>{meta.label}</span>
      </div>

      <div className="grid grid-cols-3 gap-1.5" aria-hidden="true">
        {[1, 2, 3].map((bar) => (
          <span
            key={bar}
            className={`h-1.5 rounded-full transition-colors ${
              bar <= meta.activeBars ? meta.barClass : "bg-slate-200"
            }`}
          />
        ))}
      </div>

      <div className="grid grid-cols-2 gap-x-3 gap-y-1 text-[11px] font-medium">
        <span className={rules.minLength ? "text-emerald-700" : "text-slate-500"}>
          {rules.minLength ? "✓" : "○"} Tối thiểu 8 ký tự
        </span>
        <span className={rules.hasUppercase ? "text-emerald-700" : "text-slate-500"}>
          {rules.hasUppercase ? "✓" : "○"} Có chữ in hoa (A–Z)
        </span>
        <span className={rules.hasLowercase ? "text-emerald-700" : "text-slate-500"}>
          {rules.hasLowercase ? "✓" : "○"} Có chữ thường (a–z)
        </span>
        <span className={rules.hasDigit ? "text-emerald-700" : "text-slate-500"}>
          {rules.hasDigit ? "✓" : "○"} Có chữ số (0–9)
        </span>
      </div>
    </div>
  );
}
