"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useState, type FormEvent } from "react";
import {
  generateMockResetToken,
  readPendingOtpSession,
  savePendingOtpSession,
} from "../services/auth.mock";
import {
  evaluatePasswordRules,
  validateResetPasswordFields,
  type ResetPasswordFieldErrors,
} from "../services/auth.validation";
import { AuthAlertBanner, AuthCenteredCard, AuthStepProgress } from "./AuthCard";
import { FormField } from "./FormField";
import { PasswordInput } from "./PasswordInput";
import { PasswordStrength } from "./PasswordStrength";

export function ResetPasswordScreen() {
  const searchParams = useSearchParams();
  const queryEmail = searchParams.get("email") || "";
  const queryToken = searchParams.get("token") || "";
  const pending = readPendingOtpSession("RESET_PASSWORD");

  const resolvedEmail = queryEmail.trim() || pending?.email || "";
  const initialToken = queryToken.trim() || pending?.verifiedToken || "";
  const hasVerifiedSession = Boolean(initialToken);

  const [token, setToken] = useState(initialToken);
  const [newPassword, setNewPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [fieldErrors, setFieldErrors] = useState<ResetPasswordFieldErrors>({});
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isCompleted, setIsCompleted] = useState(false);

  const passwordRules = evaluatePasswordRules(newPassword);

  const clearError = (field: keyof ResetPasswordFieldErrors) => {
    if (fieldErrors[field]) {
      setFieldErrors((prev) => ({ ...prev, [field]: undefined }));
    }
  };

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    const errors = validateResetPasswordFields({
      token,
      newPassword,
      confirmPassword,
    });
    setFieldErrors(errors);

    if (Object.values(errors).some(Boolean)) {
      return;
    }

    setIsSubmitting(true);
    window.setTimeout(() => {
      // Đánh dấu hủy phiên OTP/Token một lần và không lưu mật khẩu văn bản
      savePendingOtpSession(null);
      setNewPassword("");
      setConfirmPassword("");
      setIsSubmitting(false);
      setIsCompleted(true);
    }, 350);
  };

  return (
    <AuthCenteredCard
      screenCode="DPVWEBAuthDatLaiMatKhau"
      badgeIcon="NEW"
      title="Đặt lại mật khẩu mới"
      subtitle="Thiết lập mật khẩu mới đạt chính sách bảo mật sau khi đã xác minh bằng OTP hoặc Token đặt lại một lần."
      footer={
        <div className="flex items-center justify-between gap-2 text-xs">
          <Link href="/auth/reset-password-otp" className="font-semibold text-slate-600 hover:text-slate-900">
            ← Xác thực OTP lại
          </Link>
          <Link href="/auth/login" className="font-bold text-blue-700 hover:underline">
            Về trang Đăng nhập
          </Link>
        </div>
      }
    >
      <AuthStepProgress
        steps={["1. Nhập Email", "2. Xác thực OTP", "3. Mật khẩu mới"]}
        currentIndex={2}
      />

      {isCompleted ? (
        <div className="rounded-2xl border border-emerald-200 bg-emerald-50/80 p-5 text-center space-y-3">
          <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-emerald-600 text-white text-xl font-bold">
            ✓
          </div>
          <h2 className="text-lg font-bold text-emerald-950">
            Đặt lại mật khẩu thành công (Mô phỏng)
          </h2>
          <p className="text-xs sm:text-sm text-emerald-900 leading-relaxed">
            Phiên xác minh dùng một lần đã được đóng. Vui lòng quay lại trang Đăng nhập để tiếp tục truy
            cập hệ thống DPV (không thay đổi dữ liệu thật trong giai đoạn Template).
          </p>
          <Link
            href="/auth/login"
            className="inline-block w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-bold text-white hover:bg-blue-700 transition-colors"
          >
            Đăng nhập lại ngay →
          </Link>
        </div>
      ) : (
        <form onSubmit={handleSubmit} className="space-y-4" noValidate>
          {hasVerifiedSession ? (
            <AuthAlertBanner
              tone="SUCCESS"
              title="Phiên xác minh OTP / Token hợp lệ (Mô phỏng)"
              message={
                resolvedEmail
                  ? `Tài khoản ${resolvedEmail} đã được xác minh (Token một lần: ${token}).`
                  : `Token xác minh một lần: ${token}.`
              }
            />
          ) : (
            <AuthAlertBanner
              tone="WARNING"
              title="Chưa phát hiện phiên OTP đã xác thực"
              message="Bạn có thể xác thực OTP đặt lại mật khẩu trước, hoặc nhập Token đặt lại mật khẩu dùng một lần theo đặc tả API POST /api/auth/reset-password."
            >
              <div className="flex flex-wrap gap-2">
                <Link
                  href="/auth/reset-password-otp"
                  className="rounded-lg bg-amber-600 px-2.5 py-1 text-[11px] font-bold text-white hover:bg-amber-700"
                >
                  Xác thực OTP trước →
                </Link>
                <button
                  type="button"
                  onClick={() => {
                    setToken(generateMockResetToken(resolvedEmail || "user"));
                    clearError("token");
                  }}
                  className="rounded-lg border border-amber-300 bg-white px-2.5 py-1 text-[11px] font-semibold text-amber-900 hover:bg-amber-100 cursor-pointer"
                >
                  Điền Token mô phỏng
                </button>
              </div>
            </AuthAlertBanner>
          )}

          {!hasVerifiedSession ? (
            <FormField
              id="reset-token"
              label="Token đặt lại mật khẩu (dùng một lần)"
              required
              error={fieldErrors.token}
              hint="Đối chiếu theo UX/UI Master Spec: POST /api/auth/reset-password nhận Token có thời hạn."
            >
              <input
                id="reset-token"
                type="text"
                value={token}
                disabled={isSubmitting}
                aria-invalid={Boolean(fieldErrors.token)}
                onChange={(e) => {
                  setToken(e.target.value);
                  clearError("token");
                }}
                placeholder="DPV-RST-USER-2026-MOCK"
                className={`w-full rounded-xl border px-3.5 py-2.5 font-mono text-sm text-slate-900 focus:bg-white focus:outline-none ${
                  fieldErrors.token
                    ? "border-red-300 bg-red-50/40 focus:border-red-500"
                    : "border-slate-200 bg-slate-50 focus:border-blue-500"
                }`}
              />
            </FormField>
          ) : null}

          <FormField
            id="reset-new-password"
            label="Mật khẩu mới"
            required
            error={fieldErrors.newPassword}
          >
            <PasswordInput
              id="reset-new-password"
              value={newPassword}
              onChange={(val) => {
                setNewPassword(val);
                clearError("newPassword");
              }}
              placeholder="Tối thiểu 8 ký tự"
              autoComplete="new-password"
              disabled={isSubmitting}
              hasError={Boolean(fieldErrors.newPassword)}
            />
          </FormField>

          <PasswordStrength rules={passwordRules} />

          <FormField
            id="reset-confirm-password"
            label="Xác nhận mật khẩu mới"
            required
            error={fieldErrors.confirmPassword}
          >
            <PasswordInput
              id="reset-confirm-password"
              value={confirmPassword}
              onChange={(val) => {
                setConfirmPassword(val);
                clearError("confirmPassword");
              }}
              placeholder="Nhập lại mật khẩu mới"
              autoComplete="new-password"
              disabled={isSubmitting}
              hasError={Boolean(fieldErrors.confirmPassword)}
            />
          </FormField>

          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-60 transition-colors cursor-pointer"
          >
            {isSubmitting ? "Đang cập nhật mật khẩu (Mô phỏng)..." : "Xác nhận đặt lại mật khẩu"}
          </button>
        </form>
      )}

      <p className="text-[11px] text-slate-400 text-center">
        API tham chiếu: <code className="font-mono">POST /api/auth/reset-password</code> (Token có hạn, dùng một lần).
      </p>
    </AuthCenteredCard>
  );
}
