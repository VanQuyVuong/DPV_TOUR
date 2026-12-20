"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useEffect, useState, type FormEvent } from "react";
import {
  AuthApiError,
  getPendingRegisterEmail,
  resendRegisterOtp,
  setPendingRegisterEmail,
  verifyRegisterOtp,
  type VerifyRegisterOtpResponse,
} from "@/lib/api/auth-client";
import { isValidEmail } from "../services/auth.validation";
import { AuthAlertBanner, AuthSplitCard, AuthStepProgress } from "./AuthCard";
import { AuthTravelShowcase } from "./AuthTravelShowcase";
import { FormField } from "./FormField";
import { OtpInput } from "./OtpInput";

const OTP_LENGTH = 6;
const DEFAULT_COOLDOWN_SECONDS = 60;

export function VerifyEmailOtpScreen() {
  const searchParams = useSearchParams();
  const queryEmail = searchParams.get("email") || "";
  const queryCooldown = Number.parseInt(searchParams.get("cooldown") || "", 10);

  const [email, setEmail] = useState(() => {
    if (isValidEmail(queryEmail)) {
      return queryEmail.trim().toLowerCase();
    }
    const stored = getPendingRegisterEmail();
    return isValidEmail(stored) ? stored : "";
  });

  const [otp, setOtp] = useState("");
  const [step, setStep] = useState<"ENTER_EMAIL" | "OTP" | "COMPLETED">(() =>
    isValidEmail(queryEmail) || isValidEmail(getPendingRegisterEmail()) ? "OTP" : "ENTER_EMAIL"
  );
  const [cooldownSeconds, setCooldownSeconds] = useState(() =>
    !Number.isNaN(queryCooldown) && queryCooldown > 0 ? queryCooldown : DEFAULT_COOLDOWN_SECONDS
  );
  const [emailError, setEmailError] = useState("");
  const [errorMessage, setErrorMessage] = useState("");
  const [infoMessage, setInfoMessage] = useState("");
  const [isVerifying, setIsVerifying] = useState(false);
  const [isResending, setIsResending] = useState(false);
  const [verifiedAccount, setVerifiedAccount] = useState<VerifyRegisterOtpResponse | null>(null);

  useEffect(() => {
    if (step !== "OTP" || cooldownSeconds <= 0) {
      return;
    }

    const timer = window.setInterval(() => {
      setCooldownSeconds((prev) => (prev > 0 ? prev - 1 : 0));
    }, 1000);

    return () => window.clearInterval(timer);
  }, [step, cooldownSeconds]);

  const handleConfirmEmail = (e: FormEvent) => {
    e.preventDefault();
    setEmailError("");
    setErrorMessage("");
    setInfoMessage("");

    if (!isValidEmail(email)) {
      setEmailError("Vui lòng nhập địa chỉ Email đã dùng khi đăng ký.");
      return;
    }

    const normalized = email.trim().toLowerCase();
    setEmail(normalized);
    setPendingRegisterEmail(normalized);
    setCooldownSeconds(0);
    setStep("OTP");
  };

  const handleVerifySubmit = async (e: FormEvent) => {
    e.preventDefault();
    setErrorMessage("");
    setInfoMessage("");

    const trimmedOtp = otp.trim();
    if (trimmedOtp.length !== OTP_LENGTH || !/^\d{6}$/.test(trimmedOtp)) {
      setErrorMessage("Vui lòng nhập đầy đủ mã OTP gồm 6 chữ số.");
      return;
    }

    setIsVerifying(true);
    try {
      const result = await verifyRegisterOtp({ email, otp: trimmedOtp });
      setPendingRegisterEmail(null);
      setVerifiedAccount(result);
      setOtp("");
      setStep("COMPLETED");
    } catch (err) {
      if (err instanceof AuthApiError) {
        setErrorMessage(err.message);
      } else {
        setErrorMessage("Không thể xác thực mã OTP. Vui lòng thử lại.");
      }
    } finally {
      setIsVerifying(false);
    }
  };

  const handleResendOtp = async () => {
    if (cooldownSeconds > 0 || isResending) {
      return;
    }

    setErrorMessage("");
    setInfoMessage("");
    setIsResending(true);

    try {
      const result = await resendRegisterOtp({ email });
      setCooldownSeconds(result.resendAfterSeconds || DEFAULT_COOLDOWN_SECONDS);
      setOtp("");
      const remainingNote =
        typeof result.remainingResends === "number"
          ? ` (còn ${result.remainingResends} lượt gửi trong giờ này)`
          : "";
      setInfoMessage(`${result.message}${remainingNote}`);
    } catch (err) {
      if (err instanceof AuthApiError) {
        if (err.retryAfterSeconds && err.retryAfterSeconds > 0 && err.code === "OTP_COOLDOWN_ACTIVE") {
          setCooldownSeconds(err.retryAfterSeconds);
        }
        setErrorMessage(err.message);
      } else {
        setErrorMessage("Không thể gửi lại mã OTP lúc này. Vui lòng thử lại.");
      }
    } finally {
      setIsResending(false);
    }
  };

  return (
    <AuthSplitCard
      sidePosition="left"
      sidePanel={<AuthTravelShowcase variant="otp" />}
    >
      <div className="max-w-md mx-auto space-y-5">
        <div>
          <p className="text-[11px] font-bold uppercase tracking-wider text-blue-600">
            XÁC THỰC EMAIL
          </p>
          <h1 className="mt-1 text-2xl font-bold text-slate-900">Xác thực Email đăng ký</h1>
          <p className="mt-1 text-sm text-slate-500">
            Nhập mã xác thực 6 chữ số đã gửi về hộp thư của bạn để kích hoạt tài khoản.
          </p>
        </div>
      <AuthStepProgress
        steps={["1. Thông tin", "2. Xác thực Email OTP", "3. Hoàn tất"]}
        currentIndex={step === "COMPLETED" ? 2 : 1}
      />

      {step === "ENTER_EMAIL" ? (
        <form onSubmit={handleConfirmEmail} className="space-y-4" noValidate>
          <AuthAlertBanner
            tone="INFO"
            title="Nhập Email đang chờ xác minh"
            message="Nhập lại địa chỉ Email bạn vừa dùng ở bước đăng ký để nhập mã OTP hoặc yêu cầu gửi lại mã."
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
              placeholder="khachhang@email.com"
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
            Tiếp tục nhập mã OTP →
          </button>
        </form>
      ) : null}

      {step === "OTP" ? (
        <form onSubmit={handleVerifySubmit} className="space-y-4" noValidate>
          <div className="rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-center text-xs text-slate-600">
            Mã OTP 6 chữ số đã được gửi tới{" "}
            <strong className="text-slate-900 break-all">{email}</strong> (hiệu lực 5 phút).
          </div>

          {errorMessage ? (
            <AuthAlertBanner tone="ERROR" title="Xác thực OTP thất bại" message={errorMessage} />
          ) : null}

          {infoMessage ? (
            <AuthAlertBanner tone="INFO" title="Thông báo OTP" message={infoMessage} />
          ) : null}

          <div className="space-y-2">
            <label className="block text-xs font-semibold text-slate-700 text-center">
              Nhập mã OTP gồm 6 chữ số
            </label>
            <OtpInput
              value={otp}
              onChange={(val) => {
                setOtp(val);
                if (errorMessage) setErrorMessage("");
              }}
              length={OTP_LENGTH}
              disabled={isVerifying}
              hasError={Boolean(errorMessage)}
            />
          </div>

          <button
            type="submit"
            disabled={isVerifying || otp.length < OTP_LENGTH}
            className="dpv-btn w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-60"
          >
            {isVerifying ? "Đang xác thực mã OTP..." : "Xác nhận OTP & Tạo tài khoản"}
          </button>

          <div className="flex items-center justify-between gap-2 pt-1 text-xs">
            <button
              type="button"
              onClick={() => {
                setErrorMessage("");
                setInfoMessage("");
                setStep("ENTER_EMAIL");
              }}
              className="font-semibold text-slate-600 hover:text-slate-900 cursor-pointer"
            >
              ← Đổi Email
            </button>

            <button
              type="button"
              disabled={cooldownSeconds > 0 || isResending}
              onClick={handleResendOtp}
              className="font-bold text-blue-700 hover:underline disabled:text-slate-400 disabled:no-underline cursor-pointer disabled:cursor-not-allowed"
            >
              {isResending
                ? "Đang gửi lại..."
                : cooldownSeconds > 0
                  ? `Gửi lại mã sau ${cooldownSeconds}s`
                  : "Gửi lại mã OTP"}
            </button>
          </div>
        </form>
      ) : null}

      {step === "COMPLETED" && verifiedAccount ? (
        <div className="rounded-2xl border border-emerald-200 bg-emerald-50/75 p-5 text-center space-y-3">
          <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-emerald-600 text-white text-xl font-bold">
            ✓
          </div>
          <h2 className="text-lg font-bold text-emerald-950">Đăng ký tài khoản thành công</h2>
          <p className="text-xs sm:text-sm text-emerald-900 leading-relaxed">
            Tài khoản <strong>{verifiedAccount.username}</strong> ({verifiedAccount.email}) đã được
            xác minh Email và gán vai trò <strong>{verifiedAccount.roles.join(", ")}</strong>. Vui
            lòng chuyển sang trang đăng nhập bằng tên đăng nhập và mật khẩu của bạn.
          </p>
          <div className="pt-2">
            <Link
              href="/auth/login"
              className="inline-flex w-full justify-center rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-bold text-white hover:bg-blue-700"
            >
              Đi tới trang Đăng nhập →
            </Link>
          </div>
        </div>
      ) : null}

      <p className="text-[11px] text-slate-400 text-center leading-relaxed">
        Mã OTP chỉ có hiệu lực trong 5 phút kể từ khi gửi. Kiểm tra cả thư mục Spam nếu chưa thấy email.
      </p>

      <div className="pt-3 border-t border-slate-100 flex items-center justify-between gap-2 text-xs">
        <Link href="/auth/register" className="font-semibold text-slate-600 hover:text-slate-900">
          ← Quay lại Đăng ký
        </Link>
        <Link href="/auth/login" className="font-bold text-blue-700 hover:underline">
          Về trang Đăng nhập
        </Link>
      </div>
      </div>
    </AuthSplitCard>
  );
}
