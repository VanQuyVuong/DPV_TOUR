"use client";

import Link from "next/link";
import { useState, type FormEvent } from "react";
import { savePendingOtpSession } from "../services/auth.mock";
import { isValidEmail } from "../services/auth.validation";
import { AuthAlertBanner, AuthCenteredCard, AuthStepProgress } from "./AuthCard";
import { FormField } from "./FormField";

export function ForgotPasswordScreen() {
  const [email, setEmail] = useState("");
  const [emailError, setEmailError] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isSent, setIsSent] = useState(false);

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    setEmailError("");

    if (!email.trim()) {
      setEmailError("Vui lòng nhập địa chỉ Email cần khôi phục mật khẩu.");
      return;
    }

    if (!isValidEmail(email)) {
      setEmailError("Địa chỉ Email chưa đúng định dạng (VD: vidu@dpv.vn).");
      return;
    }

    setIsSubmitting(true);
    window.setTimeout(() => {
      savePendingOtpSession({
        email: email.trim(),
        purpose: "RESET_PASSWORD",
      });
      setIsSubmitting(false);
      setIsSent(true);
    }, 350);
  };

  return (
    <AuthCenteredCard
      screenCode="DPVWEBAuthQuenMatKhau"
      badgeIcon="KEY"
      title="Quên mật khẩu?"
      subtitle="Nhập địa chỉ Email đã liên kết với tài khoản DPV (Khách hàng, HDV hoặc Trưởng ban) để nhận mã xác minh đặt lại mật khẩu."
      footer={
        <div className="flex items-center justify-between gap-2 text-xs">
          <Link href="/auth/login" className="font-semibold text-slate-600 hover:text-slate-900">
            ← Quay lại Đăng nhập
          </Link>
          <Link href="/auth/reset-password-otp" className="font-bold text-blue-700 hover:underline">
            Đã có mã OTP?
          </Link>
        </div>
      }
    >
      <AuthStepProgress
        steps={["1. Nhập Email", "2. Xác thực OTP", "3. Mật khẩu mới"]}
        currentIndex={0}
      />

      {!isSent ? (
        <form onSubmit={handleSubmit} className="space-y-4" noValidate>
          <FormField
            id="forgot-email"
            label="Địa chỉ Email tài khoản"
            required
            error={emailError}
            hint="Áp dụng cho tài khoản Web. Hệ thống không tiết lộ Email có tồn tại hay không."
          >
            <input
              id="forgot-email"
              type="email"
              autoComplete="email"
              value={email}
              disabled={isSubmitting}
              aria-invalid={Boolean(emailError)}
              onChange={(e) => {
                setEmail(e.target.value);
                if (emailError) setEmailError("");
              }}
              placeholder="hoangnam.dev@gmail.com"
              className={`w-full rounded-xl border px-3.5 py-2.5 text-sm text-slate-900 focus:bg-white focus:outline-none disabled:opacity-60 ${
                emailError
                  ? "border-red-300 bg-red-50/40 focus:border-red-500"
                  : "border-slate-200 bg-slate-50 focus:border-blue-500"
              }`}
            />
          </FormField>

          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-60 transition-colors cursor-pointer"
          >
            {isSubmitting ? "Đang gửi yêu cầu (Mô phỏng)..." : "Gửi yêu cầu đặt lại mật khẩu →"}
          </button>
        </form>
      ) : (
        <div className="space-y-4">
          <AuthAlertBanner
            tone="SUCCESS"
            title="Đã tiếp nhận yêu cầu khôi phục mật khẩu (Mô phỏng)"
            message={`Nếu địa chỉ ${email} tồn tại trong hệ thống DPV, mã xác thực OTP / hướng dẫn đặt lại mật khẩu đã được gửi tới hộp thư của bạn. Hệ thống không tiết lộ trạng thái tồn tại của tài khoản nhằm bảo vệ quyền riêng tư.`}
          />

          <Link
            href={`/auth/reset-password-otp?email=${encodeURIComponent(email.trim())}`}
            className="block w-full text-center rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 transition-colors"
          >
            Tiếp tục xác thực OTP đặt lại mật khẩu →
          </Link>

          <button
            type="button"
            onClick={() => setIsSent(false)}
            className="w-full rounded-xl border border-slate-200 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
          >
            Nhập địa chỉ Email khác
          </button>
        </div>
      )}

      <p className="text-[11px] text-slate-400 text-center">
        API tham chiếu: <code className="font-mono">POST /api/auth/forgot-password</code> (mô phỏng UI, không gửi Email thật).
      </p>
    </AuthCenteredCard>
  );
}
