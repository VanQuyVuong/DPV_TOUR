"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useState, type FormEvent } from "react";
import { evaluatePasswordRules, isValidEmail } from "../services/auth.mock";
import { EmailOtpStep } from "./EmailOtpStep";

type ResetStep = "EMAIL" | "OTP" | "NEW_PASSWORD" | "COMPLETED";

export function ResetPasswordScreen() {
  const searchParams = useSearchParams();
  const initialEmail = searchParams.get("email") || "";

  const [email, setEmail] = useState(initialEmail);
  const [step, setStep] = useState<ResetStep>(() => (isValidEmail(initialEmail) ? "OTP" : "EMAIL"));
  const [verifiedOtp, setVerifiedOtp] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");

  const rules = evaluatePasswordRules(newPassword);

  const handleSendEmailOtp = (e: FormEvent) => {
    e.preventDefault();
    setErrorMessage("");
    if (!isValidEmail(email)) {
      setErrorMessage("Vui lòng nhập địa chỉ Email hợp lệ để nhận mã OTP.");
      return;
    }
    setStep("OTP");
  };

  const handleUpdatePassword = (e: FormEvent) => {
    e.preventDefault();
    setErrorMessage("");

    if (!rules.isValid) {
      setErrorMessage("Mật khẩu mới cần tối thiểu 8 ký tự, gồm ít nhất 1 chữ in hoa và 1 chữ số.");
      return;
    }

    if (newPassword !== confirmPassword) {
      setErrorMessage("Xác nhận mật khẩu mới không khớp.");
      return;
    }

    setStep("COMPLETED");
  };

  const stepIndex =
    step === "EMAIL" ? 0 : step === "OTP" ? 1 : step === "NEW_PASSWORD" ? 2 : 3;

  return (
    <div className="max-w-md mx-auto rounded-3xl border border-slate-200 bg-white p-6 sm:p-8 shadow-sm space-y-5">
      <div className="text-center space-y-2">
        <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-2xl bg-blue-50 text-blue-700 border border-blue-100 font-bold text-lg">
          KEY
        </div>
        <p className="text-[11px] font-bold tracking-wider text-blue-700 uppercase">
          DPVWEBAUTHDatLaiMatKhau
        </p>
        <h1 className="text-2xl font-bold text-slate-900">Đặt lại mật khẩu mới</h1>
        <p className="text-xs sm:text-sm text-slate-500 leading-relaxed">
          Xác thực mã Email OTP dùng một lần và thiết lập mật khẩu mới cho tài khoản DPV của bạn.
        </p>
      </div>

      {/* Step progress */}
      <ol className="grid grid-cols-3 gap-1.5 text-center text-[11px]">
        {[
          { label: "1. Email", idx: 0 },
          { label: "2. Mã OTP", idx: 1 },
          { label: "3. Mật khẩu mới", idx: 2 },
        ].map((item) => (
          <li
            key={item.label}
            className={`rounded-lg border py-1.5 font-semibold ${
              stepIndex === item.idx
                ? "border-blue-600 bg-blue-50 text-blue-800"
                : stepIndex > item.idx
                  ? "border-emerald-200 bg-emerald-50 text-emerald-800"
                  : "border-slate-200 bg-slate-50 text-slate-500"
            }`}
          >
            {item.label}
          </li>
        ))}
      </ol>

      {step === "EMAIL" ? (
        <form onSubmit={handleSendEmailOtp} className="space-y-4">
          {errorMessage ? (
            <div
              role="alert"
              className="rounded-xl border border-red-200 bg-red-50 px-3.5 py-2.5 text-xs font-semibold text-red-800"
            >
              {errorMessage}
            </div>
          ) : null}

          <div>
            <label htmlFor="reset-email" className="block text-xs font-bold text-slate-700">
              Email nhận mã OTP <span className="text-red-600">*</span>
            </label>
            <input
              id="reset-email"
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="hoangnam.dev@gmail.com"
              className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
            />
          </div>

          <button
            type="submit"
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700"
          >
            Gửi mã Email OTP →
          </button>
        </form>
      ) : null}

      {step === "OTP" ? (
        <EmailOtpStep
          email={email}
          purposeLabel="Đặt lại mật khẩu"
          submitLabel="Xác thực OTP & Tiếp tục"
          onVerified={(code) => {
            setVerifiedOtp(code);
            setStep("NEW_PASSWORD");
          }}
          onBack={() => setStep("EMAIL")}
        />
      ) : null}

      {step === "NEW_PASSWORD" ? (
        <form onSubmit={handleUpdatePassword} className="space-y-4">
          <div className="rounded-xl border border-emerald-200 bg-emerald-50 px-3.5 py-2 text-xs text-emerald-900">
            ✓ Đã xác thực Email OTP (<code>{verifiedOtp}</code>) cho <strong>{email}</strong>.
          </div>

          {errorMessage ? (
            <div
              role="alert"
              className="rounded-xl border border-red-200 bg-red-50 px-3.5 py-2.5 text-xs font-semibold text-red-800"
            >
              {errorMessage}
            </div>
          ) : null}

          <div>
            <label htmlFor="reset-new-password" className="block text-xs font-bold text-slate-700">
              Mật khẩu mới <span className="text-red-600">*</span>
            </label>
            <div className="relative mt-1.5">
              <input
                id="reset-new-password"
                type={showPassword ? "text" : "password"}
                value={newPassword}
                onChange={(e) => setNewPassword(e.target.value)}
                placeholder="Tối thiểu 8 ký tự"
                className="w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 pr-16 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
              />
              <button
                type="button"
                onClick={() => setShowPassword((prev) => !prev)}
                className="absolute right-2.5 top-1/2 -translate-y-1/2 rounded-lg px-2 py-1 text-xs font-semibold text-slate-600 hover:bg-slate-200/70"
              >
                {showPassword ? "Ẩn" : "Hiện"}
              </button>
            </div>
            <div className="mt-2 flex flex-wrap gap-3 text-[11px] font-semibold">
              <span className={rules.minLength ? "text-emerald-700" : "text-slate-400"}>
                {rules.minLength ? "✓" : "○"} Từ 8 ký tự
              </span>
              <span className={rules.hasUppercase ? "text-emerald-700" : "text-slate-400"}>
                {rules.hasUppercase ? "✓" : "○"} Chữ hoa
              </span>
              <span className={rules.hasDigit ? "text-emerald-700" : "text-slate-400"}>
                {rules.hasDigit ? "✓" : "○"} Chữ số
              </span>
            </div>
          </div>

          <div>
            <label htmlFor="reset-confirm-password" className="block text-xs font-bold text-slate-700">
              Xác nhận mật khẩu mới <span className="text-red-600">*</span>
            </label>
            <input
              id="reset-confirm-password"
              type={showPassword ? "text" : "password"}
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              placeholder="Nhập lại mật khẩu mới"
              className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
            />
          </div>

          <button
            type="submit"
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700"
          >
            Cập nhật mật khẩu mới
          </button>
        </form>
      ) : null}

      {step === "COMPLETED" ? (
        <div className="rounded-2xl border border-emerald-200 bg-emerald-50 p-5 text-center space-y-3">
          <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-emerald-600 text-white text-xl font-bold">
            ✓
          </div>
          <h2 className="text-lg font-bold text-emerald-950">Đặt lại mật khẩu thành công (Mô phỏng)</h2>
          <p className="text-xs text-emerald-900 leading-relaxed">
            Mã OTP dùng một lần đã được đánh dấu sử dụng. Vui lòng đăng nhập lại bằng mật khẩu mới của bạn.
          </p>
          <Link
            href="/auth/login"
            className="inline-block w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-bold text-white hover:bg-blue-700"
          >
            Đi tới trang Đăng nhập →
          </Link>
        </div>
      ) : null}

      {step !== "COMPLETED" ? (
        <div className="pt-3 border-t border-slate-100 text-center">
          <Link href="/auth/login" className="text-xs font-semibold text-blue-700 hover:underline">
            ← Quay về trang Đăng nhập
          </Link>
        </div>
      ) : null}
    </div>
  );
}
