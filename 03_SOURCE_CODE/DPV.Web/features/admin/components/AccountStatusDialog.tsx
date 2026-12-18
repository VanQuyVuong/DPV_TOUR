"use client";

import { useState, type FormEvent } from "react";
import type {
  AccountStatusCode,
  AdminAccountSummary,
} from "../types/admin-accounts.types";

interface AccountStatusDialogProps {
  target: {
    account: AdminAccountSummary;
    targetStatus: AccountStatusCode;
  } | null;
  submitting: boolean;
  error: string | null;
  onCancel: () => void;
  onConfirm: (reason: string) => Promise<void>;
}

export function AccountStatusDialog({
  target,
  submitting,
  error,
  onCancel,
  onConfirm,
}: AccountStatusDialogProps) {
  const [reason, setReason] = useState("");

  if (!target) return null;

  const isLocking = target.targetStatus === "DA_KHOA";

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    await onConfirm(reason);
  };

  return (
    <div
      className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 backdrop-blur-xs p-4"
      role="dialog"
      aria-modal="true"
      aria-labelledby="adm01-status-dialog-title"
    >
      <form
        onSubmit={handleSubmit}
        className="dpv-scale-in w-full max-w-md rounded-2xl border border-slate-200 bg-white shadow-2xl overflow-hidden"
      >
        <div className="border-b border-slate-200 px-6 py-4">
          <p className="text-xs font-semibold uppercase tracking-wider text-slate-500">
            Xác nhận thao tác ADM-01
          </p>
          <h2
            id="adm01-status-dialog-title"
            className="text-lg font-bold text-slate-900"
          >
            {isLocking ? "Khóa tài khoản hành chính" : "Mở khóa tài khoản"}
          </h2>
        </div>

        <div className="p-6 space-y-4">
          <div className="rounded-xl border border-slate-200 bg-slate-50 p-3.5 text-sm space-y-1">
            <p className="font-semibold text-slate-900">
              {target.account.username}
            </p>
            <p className="text-xs text-slate-600">{target.account.email}</p>
            <p className="text-xs text-slate-500">
              Chuyển trạng thái:{" "}
              <strong>{target.account.status}</strong> →{" "}
              <strong className={isLocking ? "text-red-700" : "text-emerald-700"}>
                {target.targetStatus}
              </strong>
            </p>
          </div>

          <p className="text-xs text-slate-600 leading-relaxed">
            {isLocking
              ? "Tài khoản bị khóa sẽ bị từ chối đăng nhập mới và bị thu hồi quyền truy cập ngay lập tức trên các phiên JWT hiện tại. Thao tác được ghi vào NHAT_KY_HE_THONG."
              : "Tài khoản sẽ được chuyển về HOAT_DONG, đồng thời đặt lại bộ đếm đăng nhập sai và xóa khóa tạm thời (nếu có) để người dùng có thể đăng nhập lại. Thao tác được ghi vào NHAT_KY_HE_THONG."}
          </p>

          <div className="space-y-1.5">
            <label
              htmlFor="adm01-status-reason"
              className="block text-xs font-semibold text-slate-700"
            >
              Lý do thao tác (tùy chọn, tối đa 500 ký tự)
            </label>
            <textarea
              id="adm01-status-reason"
              rows={3}
              maxLength={500}
              value={reason}
              onChange={(e) => setReason(e.target.value)}
              placeholder={
                isLocking
                  ? "Ví dụ: Tạm khóa để xác minh hoạt động bất thường..."
                  : "Ví dụ: Đã hoàn tất xác minh thông tin chủ tài khoản..."
              }
              className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm text-slate-900 placeholder:text-slate-400 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20"
            />
            <p className="text-[11px] text-slate-400 text-right">
              {reason.length}/500
            </p>
          </div>

          {error ? (
            <div className="rounded-xl border border-red-200 bg-red-50 p-3 text-xs font-medium text-red-700">
              {error}
            </div>
          ) : null}
        </div>

        <div className="flex items-center justify-end gap-2.5 border-t border-slate-200 bg-slate-50 px-6 py-4">
          <button
            type="button"
            disabled={submitting}
            onClick={onCancel}
            className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-100 disabled:opacity-50 cursor-pointer"
          >
            Hủy
          </button>
          <button
            type="submit"
            disabled={submitting}
            className={`dpv-btn rounded-xl px-4 py-2 text-xs font-semibold text-white disabled:opacity-50 cursor-pointer ${
              isLocking
                ? "bg-red-600 hover:bg-red-700"
                : "bg-emerald-600 hover:bg-emerald-700"
            }`}
          >
            {submitting
              ? "Đang xử lý..."
              : isLocking
                ? "Xác nhận khóa"
                : "Xác nhận mở khóa"}
          </button>
        </div>
      </form>
    </div>
  );
}
