"use client";

import type { ReactNode } from "react";
import type { CustomerTone } from "../types/customer.types";

const BADGE_MAP: Record<CustomerTone, string> = {
  INFO: "bg-blue-50 text-blue-700 border-blue-200",
  SUCCESS: "bg-emerald-50 text-emerald-700 border-emerald-200",
  WARNING: "bg-amber-50 text-amber-800 border-amber-200",
  ERROR: "bg-red-50 text-red-700 border-red-200",
  TEAL: "bg-cyan-50 text-cyan-800 border-cyan-200",
  NEUTRAL: "bg-slate-100 text-slate-700 border-slate-200",
};

const DOT_MAP: Record<CustomerTone, string> = {
  INFO: "bg-blue-600",
  SUCCESS: "bg-emerald-600",
  WARNING: "bg-amber-500",
  ERROR: "bg-red-600",
  TEAL: "bg-cyan-600",
  NEUTRAL: "bg-slate-500",
};

export function CustomerStatusBadge({
  label,
  tone = "NEUTRAL",
  showDot = true,
}: {
  label: string;
  tone?: CustomerTone;
  showDot?: boolean;
}) {
  return (
    <span
      className={`inline-flex items-center gap-1.5 rounded-full border px-2.5 py-0.5 text-xs font-semibold whitespace-nowrap ${BADGE_MAP[tone]}`}
    >
      {showDot ? <span className={`h-1.5 w-1.5 rounded-full ${DOT_MAP[tone]}`} aria-hidden="true" /> : null}
      {label}
    </span>
  );
}

export function BookingFlowStepper({ currentStep }: { currentStep: 1 | 2 | 3 | 4 }) {
  const steps = [
    { step: 1, label: "Chọn Tour & Đợt" },
    { step: 2, label: "Hành khách & Liên hệ" },
    { step: 3, label: "Thanh toán" },
    { step: 4, label: "Kết quả đặt Tour" },
  ] as const;

  return (
    <nav aria-label="Tiến trình đặt Tour" className="rounded-2xl border border-slate-200 bg-white p-3 sm:p-4 shadow-xs">
      <ol className="grid grid-cols-2 sm:grid-cols-4 gap-2">
        {steps.map((s) => {
          const done = s.step < currentStep;
          const active = s.step === currentStep;
          return (
            <li
              key={s.step}
              className={`flex items-center gap-2 rounded-xl border px-3 py-2 text-xs font-semibold ${
                active
                  ? "border-blue-600 bg-blue-50 text-blue-900"
                  : done
                    ? "border-emerald-200 bg-emerald-50 text-emerald-800"
                    : "border-slate-200 bg-slate-50 text-slate-500"
              }`}
            >
              <span
                className={`flex h-5 w-5 shrink-0 items-center justify-center rounded-full text-[11px] font-bold ${
                  active
                    ? "bg-blue-600 text-white"
                    : done
                      ? "bg-emerald-600 text-white"
                      : "bg-slate-200 text-slate-600"
                }`}
              >
                {done ? "✓" : s.step}
              </span>
              <span className="truncate">{s.label}</span>
            </li>
          );
        })}
      </ol>
    </nav>
  );
}

export function CustomerEmptyState({
  title,
  description,
  action,
}: {
  title: string;
  description: string;
  action?: ReactNode;
}) {
  return (
    <div className="rounded-2xl border border-dashed border-slate-300 bg-white px-6 py-10 text-center">
      <p className="text-sm font-bold text-slate-900">{title}</p>
      <p className="mt-1 text-xs sm:text-sm text-slate-500 max-w-md mx-auto leading-relaxed">{description}</p>
      {action ? <div className="mt-4 flex justify-center">{action}</div> : null}
    </div>
  );
}

export function CustomerConfirmModal({
  open,
  title,
  description,
  confirmLabel,
  cancelLabel = "Kiểm tra lại",
  tone = "INFO",
  onConfirm,
  onCancel,
}: {
  open: boolean;
  title: string;
  description: string;
  confirmLabel: string;
  cancelLabel?: string;
  tone?: CustomerTone;
  onConfirm: () => void;
  onCancel: () => void;
}) {
  if (!open) return null;

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4" role="dialog" aria-modal="true">
      <div className="fixed inset-0 bg-slate-900/50 backdrop-blur-[1px]" onClick={onCancel} aria-hidden="true" />
      <div className="relative z-10 w-full max-w-md rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-2xl space-y-4">
        <div>
          <CustomerStatusBadge
            label={tone === "WARNING" ? "Xác nhận thao tác" : "Xác nhận đơn đặt"}
            tone={tone}
          />
          <h3 className="mt-2.5 text-lg font-bold text-slate-900">{title}</h3>
          <p className="mt-1.5 text-xs sm:text-sm text-slate-600 leading-relaxed">{description}</p>
        </div>
        <div className="flex flex-col-reverse sm:flex-row sm:justify-end gap-2 pt-2 border-t border-slate-100">
          <button
            type="button"
            onClick={onCancel}
            className="rounded-xl border border-slate-200 bg-white px-4 py-2 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50"
          >
            {cancelLabel}
          </button>
          <button
            type="button"
            onClick={onConfirm}
            className="rounded-xl bg-blue-600 px-4 py-2 text-xs sm:text-sm font-bold text-white hover:bg-blue-700"
          >
            {confirmLabel}
          </button>
        </div>
      </div>
    </div>
  );
}
