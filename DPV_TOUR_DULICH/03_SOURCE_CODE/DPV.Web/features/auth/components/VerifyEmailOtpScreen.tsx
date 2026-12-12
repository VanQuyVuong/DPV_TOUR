"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useState, type FormEvent } from "react";
import {
  readPendingOtpSession,
  savePendingOtpSession,
} from "../services/auth.mock";
import { isValidEmail } from "../services/auth.validation";
import { AuthAlertBanner, AuthCenteredCard, AuthStepProgress } from "./AuthCard";
import { EmailOtpStep } from "./EmailOtpStep";
import { FormField } from "./FormField";

export function VerifyEmailOtpScreen() {
  const searchParams = useSearchParams();
  const queryEmail = searchParams.get("email") || "";
  const pending = readPendingOtpSession("REGISTER_EMAIL");
  const initialEmail = isValidEmail(queryEmail)
    ? queryEmail.trim()
    : pending?.email && isValidEmail(pending.email)
      ? pending.email
      : "";

  const [email, setEmail] = useState(initialEmail);
  const [step, setStep] = useState<"ENTER_EMAIL" | "OTP" | "COMPLETED">(() =>
    initialEmail ? "OTP" : "ENTER_EMAIL"
  );
  const [emailError, setEmailError] = useState("");
  const [registeredFullName] = useState(pending?.fullName || "");

  const handleConfirmEmail = (e: FormEvent) => {
    e.preventDefault();
    setEmailError("");
    if (!isValidEmail(email)) {
      setEmailError("Vui lòng nhập địa chỉ Email hợp lệ để gửi mã OTP đăng ký.");
      return;
    }
    savePendingOtpSession({
      email: email.trim(),
      fullName: registeredFullName || undefined,
      purpose: "REGISTER_EMAIL",
    });
    setStep("OTP");
  };

  const handleVerified = () => {
    savePendingOtpSession(null);
    setStep("COMPLETED");
  };

  return (
    <AuthCenteredCard
      screenCode="DPVWEBAuthXacThucOTP"
      badgeIcon="OTP"
      title="Xác thực Email đăng ký"
      subtitle="Nhập mã xác thực OTP 6 chữ số mô phỏng để hoàn tất xác minh địa chỉ Email cho tài khoản mới."
      footer={
        <div className="flex items-center justify-between gap-2 text-xs">
          <Link href="/auth/register" className="font-semibold text-slate-600 hover:text-slate-900">
            ← Quay lại Đăng ký
          </Link>
          <Link href="/auth/login" className="font-bold text-blue-700 hover:underline">
            Về trang Đăng nhập
          </Link>
        </div>
      }
    >
      <AuthStepProgress
        steps={["1. Thông tin", "2. Xác thực Email OTP", "3. Hoàn tất"]}
        currentIndex={step === "COMPLETED" ? 2 : 1}
      />

      {step === "ENTER_EMAIL" ? (
        <form onSubmit={handleConfirmEmail} className="space-y-4" noValidate>
          <AuthAlertBanner
            tone="INFO"
            title="Chưa có thông tin Email đăng ký"
            message="Nhập địa chỉ Email bạn vừa đăng ký để mô phỏng nhận mã xác thực Email OTP."
          />

          <FormField id="verify-email-input" label="Địa chỉ Email đăng ký" required error={emailError}>
            <input
              id="verify-email-input"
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
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 transition-colors cursor-pointer"
          >
            Gửi mã xác thực Email OTP (Mô phỏng) →
          </button>
        </form>
      ) : null}

      {step === "OTP" ? (
        <div className="space-y-4">
          {registeredFullName ? (
            <p className="text-xs text-slate-600 text-center">
              Hồ sơ đăng ký: <strong className="text-slate-900">{registeredFullName}</strong>
            </p>
          ) : null}

          <EmailOtpStep
            email={email}
            purpose="REGISTER_EMAIL"
            purposeLabel="Xác minh Email đăng ký"
            submitLabel="Xác nhận OTP & Hoàn tất đăng ký"
            onVerified={handleVerified}
            onBack={() => setStep("ENTER_EMAIL")}
            backLabel="← Đổi Email"
          />
        </div>
      ) : null}

      {step === "COMPLETED" ? (
        <div className="rounded-2xl border border-emerald-200 bg-emerald-50/75 p-5 text-center space-y-3">
          <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-emerald-600 text-white text-xl font-bold">
            ✓
          </div>
          <h2 className="text-lg font-bold text-emerald-950">
            Xác minh Email &amp; Đăng ký thành công (Mô phỏng)
          </h2>
          <p className="text-xs sm:text-sm text-emerald-900 leading-relaxed">
            Địa chỉ <strong>{email}</strong> đã hoàn tất xác thực Email OTP mô phỏng. Không có tài khoản
            thật hay Email thật nào được tạo trong giai đoạn UI Template.
          </p>
          <div className="pt-2 flex flex-col sm:flex-row gap-2">
            <Link
              href="/auth/login"
              className="flex-1 rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-bold text-white hover:bg-blue-700"
            >
              Đi tới Đăng nhập →
            </Link>
            <Link
              href="/customer/home"
              className="flex-1 rounded-xl border border-slate-200 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
            >
              Khám phá Tour
            </Link>
          </div>
        </div>
      ) : null}

      <p className="text-[11px] text-slate-400 text-center leading-relaxed">
        Lưu ý tích hợp: Endpoint gửi &amp; xác thực OTP đăng ký cần thống nhất chính thức với Backend.
      </p>
    </AuthCenteredCard>
  );
}
