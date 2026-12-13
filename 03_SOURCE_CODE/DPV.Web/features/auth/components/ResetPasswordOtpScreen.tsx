"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useState, type FormEvent } from "react";
import {
  generateMockResetToken,
  readPendingOtpSession,
  savePendingOtpSession,
} from "../services/auth.mock";
import { isValidEmail } from "../services/auth.validation";
import { AuthAlertBanner, AuthCenteredCard, AuthStepProgress } from "./AuthCard";
import { EmailOtpStep } from "./EmailOtpStep";
import { FormField } from "./FormField";

export function ResetPasswordOtpScreen() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const queryEmail = searchParams.get("email") || "";
  const pending = readPendingOtpSession("RESET_PASSWORD");
  const initialEmail = isValidEmail(queryEmail)
    ? queryEmail.trim()
    : pending?.email && isValidEmail(pending.email)
      ? pending.email
      : "";

  const [email, setEmail] = useState(initialEmail);
  const [step, setStep] = useState<"ENTER_EMAIL" | "OTP" | "VERIFIED">(() =>
    initialEmail ? "OTP" : "ENTER_EMAIL"
  );
  const [emailError, setEmailError] = useState("");
  const [issuedToken, setIssuedToken] = useState("");

  const handleConfirmEmail = (e: FormEvent) => {
    e.preventDefault();
    setEmailError("");
    if (!isValidEmail(email)) {
      setEmailError("Vui lòng nhập địa chỉ Email hợp lệ để nhận mã OTP đặt lại mật khẩu.");
      return;
    }
    savePendingOtpSession({
      email: email.trim(),
      purpose: "RESET_PASSWORD",
    });
    setStep("OTP");
  };

  const handleOtpVerified = (_otpCode: string, mockResetToken?: string) => {
    const token = mockResetToken || generateMockResetToken(email);
    setIssuedToken(token);
    savePendingOtpSession({
      email: email.trim(),
      purpose: "RESET_PASSWORD",
      verifiedToken: token,
      verifiedAt: new Date().toISOString(),
    });
    setStep("VERIFIED");

    window.setTimeout(() => {
      router.push(
        `/auth/reset-password?email=${encodeURIComponent(email.trim())}&token=${encodeURIComponent(token)}`
      );
    }, 450);
  };

  return (
    <AuthCenteredCard
      screenCode="DPVWEBAuthXacThucOTPDatLaiMatKhau"
      badgeIcon="RST"
      title="Xác thực OTP đặt lại mật khẩu"
      subtitle="Xác minh chủ tài khoản trước khi cấp quyền đặt mật khẩu mới. Luồng này tách biệt hoàn toàn với OTP xác minh đăng ký."
      footer={
        <div className="flex items-center justify-between gap-2 text-xs">
          <Link href="/auth/forgot-password" className="font-semibold text-slate-600 hover:text-slate-900">
            ← Quay lại Quên mật khẩu
          </Link>
          <Link href="/auth/login" className="font-bold text-blue-700 hover:underline">
            Về trang Đăng nhập
          </Link>
        </div>
      }
    >
      <AuthStepProgress
        steps={["1. Nhập Email", "2. Xác thực OTP", "3. Mật khẩu mới"]}
        currentIndex={1}
      />

      {step === "ENTER_EMAIL" ? (
        <form onSubmit={handleConfirmEmail} className="space-y-4" noValidate>
          <AuthAlertBanner
            tone="INFO"
            title="Nhập Email nhận mã OTP khôi phục"
            message="Không tiết lộ Email có tồn tại trong hệ thống hay không. Nhập Email để mở bước mô phỏng xác thực OTP đặt lại mật khẩu."
          />

          <FormField id="reset-otp-email" label="Địa chỉ Email khôi phục" required error={emailError}>
            <input
              id="reset-otp-email"
              type="email"
              value={email}
              onChange={(e) => {
                setEmail(e.target.value);
                if (emailError) setEmailError("");
              }}
              placeholder="hoangnam.dev@gmail.com"
              className={`w-full rounded-xl border px-3.5 py-2.5 text-sm text-slate-900 focus:bg-white focus:outline-none ${
                emailError
                  ? "border-red-300 bg-red-50/40 focus:border-red-500"
                  : "border-slate-200 bg-slate-50 focus:border-blue-500"
              }`}
            />
          </FormField>

          <button
            type="submit"
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 cursor-pointer"
          >
            Tiếp tục nhập mã OTP →
          </button>
        </form>
      ) : null}

      {step === "OTP" ? (
        <EmailOtpStep
          email={email}
          purpose="RESET_PASSWORD"
          purposeLabel="Đặt lại mật khẩu"
          submitLabel="Xác thực OTP & Tiếp tục đặt mật khẩu"
          onVerified={handleOtpVerified}
          onBack={() => setStep("ENTER_EMAIL")}
          backLabel="← Đổi Email"
        />
      ) : null}

      {step === "VERIFIED" ? (
        <div className="space-y-4">
          <AuthAlertBanner
            tone="SUCCESS"
            title="Xác thực OTP đặt lại mật khẩu thành công (Mô phỏng)"
            message={`Đã cấp phiên xác minh dùng một lần (${issuedToken}) cho ${email}. Đang chuyển sang màn hình đặt lại mật khẩu...`}
          />
          <Link
            href={`/auth/reset-password?email=${encodeURIComponent(email.trim())}&token=${encodeURIComponent(issuedToken)}`}
            className="block w-full text-center rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-bold text-white hover:bg-blue-700"
          >
            Chuyển sang Đặt lại mật khẩu ngay →
          </Link>
        </div>
      ) : null}

      <p className="text-[11px] text-slate-400 text-center leading-relaxed">
        Đối chiếu API: <code className="font-mono">POST /api/auth/reset-password</code> dùng Token một lần;
        API xác thực OTP đặt lại mật khẩu cần thống nhất chính thức với Backend.
      </p>
    </AuthCenteredCard>
  );
}
