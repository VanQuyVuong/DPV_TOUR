"use client";

import type { ReactNode } from "react";
import { createPortal } from "react-dom";

export function ManagerModalOverlay({ children }: { children: ReactNode }) {
  if (typeof document === "undefined") return null;

  return createPortal(
    <div
      className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center overflow-y-auto bg-slate-900/45 p-4 backdrop-blur-xs"
      role="dialog"
      aria-modal="true"
    >
      {children}
    </div>,
    document.body
  );
}

export function ManagerPaginationBar({
  page,
  totalPages,
  totalCount,
  itemLabel,
  onPageChange,
}: {
  page: number;
  totalPages: number;
  totalCount: number;
  itemLabel: string;
  onPageChange: (nextPage: number) => void;
}) {
  return (
    <div className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-200 bg-slate-50/70 px-4 py-3 text-xs text-slate-600">
      <span>
        Tổng cộng: <strong className="text-slate-900">{totalCount}</strong> {itemLabel}
      </span>
      {totalPages > 1 ? (
        <div className="flex items-center gap-2">
          <button
            type="button"
            disabled={page <= 1}
            onClick={() => onPageChange(page - 1)}
            className="dpv-btn rounded-lg border border-slate-300 bg-white px-2.5 py-1 font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-40 cursor-pointer"
          >
            Trước
          </button>
          <span className="font-medium text-slate-700">
            Trang {page} / {totalPages}
          </span>
          <button
            type="button"
            disabled={page >= totalPages}
            onClick={() => onPageChange(page + 1)}
            className="dpv-btn rounded-lg border border-slate-300 bg-white px-2.5 py-1 font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-40 cursor-pointer"
          >
            Sau
          </button>
        </div>
      ) : null}
    </div>
  );
}

export function ManagerLoadingSkeleton({ label = "Đang tải dữ liệu..." }: { label?: string }) {
  return (
    <div className="dpv-fade-in space-y-4" aria-busy="true" aria-label={label}>
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        {[1, 2, 3, 4].map((item) => (
          <div key={item} className="h-24 rounded-2xl border border-slate-200 bg-white p-5 space-y-3">
            <div className="dpv-skeleton h-3 w-24 rounded-md" />
            <div className="dpv-skeleton h-6 w-16 rounded-md" />
          </div>
        ))}
      </div>
      <div className="dpv-skeleton h-64 rounded-2xl border border-slate-200 p-6" />
    </div>
  );
}

export function ManagerEmptyState({
  title,
  description,
}: {
  title: string;
  description: string;
}) {
  return (
    <div className="dpv-fade-up rounded-2xl border border-dashed border-slate-300 bg-white px-6 py-12 text-center">
      <p className="text-base font-semibold text-slate-900">{title}</p>
      <p className="mt-1.5 text-sm text-slate-500">{description}</p>
    </div>
  );
}

export function ManagerErrorState({
  message,
  onRetry,
}: {
  message: string;
  onRetry?: () => void;
}) {
  return (
    <div className="dpv-fade-up rounded-2xl border border-rose-200 bg-rose-50 p-6 text-rose-950">
      <p className="text-xs font-bold uppercase tracking-wider">Không thể tải dữ liệu</p>
      <p className="mt-1.5 text-sm leading-relaxed">{message}</p>
      {onRetry ? (
        <button
          type="button"
          onClick={onRetry}
          className="dpv-btn mt-4 rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-800 hover:bg-slate-50 cursor-pointer"
        >
          Thử lại
        </button>
      ) : null}
    </div>
  );
}
