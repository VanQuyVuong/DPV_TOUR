"use client";

import { useState, type FormEvent } from "react";

interface RequestTourChangesDialogProps {
  open: boolean;
  tourCode: string;
  tourName: string;
  submitting: boolean;
  serverError: string | null;
  fieldError: string | null;
  onClose: () => void;
  onSubmit: (reason: string) => void;
}

export function RequestTourChangesDialog({
  open,
  tourCode,
  tourName,
  submitting,
  serverError,
  fieldError,
  onClose,
  onSubmit,
}: RequestTourChangesDialogProps) {
  const [reason, setReason] = useState("");
  const [localError, setLocalError] = useState<string | null>(null);

  if (!open) return null;

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    const trimmed = reason.trim();
    if (!trimmed) {
      setLocalError("Vui lòng nhập lý do yêu cầu chỉnh sửa tour.");
      return;
    }
    if (trimmed.length < 10) {
      setLocalError("Lý do yêu cầu chỉnh sửa phải có ít nhất 10 ký tự.");
      return;
    }
    setLocalError(null);
    onSubmit(trimmed);
  };

  const displayError = localError || fieldError || serverError;

  return (
    <div
      className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 backdrop-blur-xs p-4"
      role="dialog"
      aria-modal="true"
      aria-labelledby="request-changes-title"
    >
      <div className="dpv-scale-in w-full max-w-lg rounded-2xl border border-slate-200 bg-white p-6 shadow-xl">
        <h2 id="request-changes-title" className="text-lg font-bold text-slate-900">
          Yêu cầu chỉnh sửa tour
        </h2>
        <p className="mt-1 text-sm text-slate-600">
          Tour <strong>{tourCode}</strong> — {tourName} sẽ chuyển về trạng thái{" "}
          <strong>Yêu cầu chỉnh sửa (TU_CHOI)</strong> để Quản lý tổng cập nhật và gửi duyệt lại.
        </p>

        <form onSubmit={handleSubmit} className="mt-4 space-y-4">
          <div>
            <label htmlFor="reject-reason" className="block text-sm font-semibold text-slate-800">
              Lý do yêu cầu chỉnh sửa <span className="text-rose-600">*</span>
            </label>
            <textarea
              id="reject-reason"
              rows={4}
              value={reason}
              onChange={(e) => setReason(e.target.value)}
              disabled={submitting}
              maxLength={1000}
              placeholder="Ví dụ: Cần bổ sung chi tiết mô tả ngày 2 và kiểm tra lại giá trẻ em..."
              className="mt-1.5 w-full rounded-xl border border-slate-300 px-3.5 py-2.5 text-sm text-slate-900 focus:border-blue-600 focus:outline-none"
            />
            <div className="mt-1 flex items-center justify-between text-xs text-slate-500">
              <span>Tối thiểu 10 ký tự, tối đa 1000 ký tự.</span>
              <span>{reason.trim().length}/1000</span>
            </div>
          </div>

          {displayError ? (
            <p className="rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-2 text-xs font-medium text-rose-800">
              {displayError}
            </p>
          ) : null}

          <div className="flex justify-end gap-2.5 pt-2">
            <button
              type="button"
              onClick={onClose}
              disabled={submitting}
              className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer disabled:opacity-50"
            >
              Hủy
            </button>
            <button
              type="submit"
              disabled={submitting}
              className="dpv-btn rounded-xl bg-rose-600 px-4 py-2 text-sm font-semibold text-white hover:bg-rose-700 cursor-pointer disabled:opacity-50"
            >
              {submitting ? "Đang gửi..." : "Xác nhận yêu cầu chỉnh sửa"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
