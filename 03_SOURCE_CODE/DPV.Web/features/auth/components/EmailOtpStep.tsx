"use client";

import { useEffect, useState } from "react";
import {
  MOCK_OTP_COOLDOWN_SECONDS,
  MOCK_OTP_EXPIRED_CODE,
  MOCK_OTP_LENGTH,
  MOCK_OTP_TTL_MINUTES,
  MOCK_OTP_VALID_CODE,
  validateMockOtpCode,
} from "../services/auth.mock";
import type { OtpPurpose, OtpVerificationStatus } from "../types/auth.types";
import { AuthAlertBanner } from "./AuthCard";
import { OtpInput } from "./OtpInput";

interface EmailOtpStepProps {
  email: string;
  purpose?: OtpPurpose;
  purposeLabel: string;
  submitLabel: string;
  onVerified: (otpCode: string, mockResetToken?: string) => void;
  onBack?: () => void;
  backLabel?: string;
}

export function EmailOtpStep({
  email,
  purpose = "REGISTER_EMAIL",
  purposeLabel,
  submitLabel,
  onVerified,
  onBack,
  backLabel = "← Đổi Email",
}: EmailOtpStepProps) {
  const [otpCode, setOtpCode] = useState("");
  const [status, setStatus] = useState<OtpVerificationStatus>("SENT");
  const [statusMessage, setStatusMessage] = useState(
    `Mã OTP ${MOCK_OTP_LENGTH} chữ số (giá trị mô phỏng) đã được gửi tới ${email}. Không gửi Email thật trong giai đoạn Template.`
  );
  const [cooldown, setCooldown] = useState(MOCK_OTP_COOLDOWN_SECONDS);
  const [forceExpired, setForceExpired] = useState(false);
  const [isVerifying, setIsVerifying] = useState(false);

  useEffect(() => {
    if (cooldown <= 0) return;
    const timer = window.setInterval(() => {
      setCooldown((prev) => (prev <= 1 ? 0 : prev - 1));
    }, 1000);
    return () => window.clearInterval(timer);
  }, [cooldown]);

  const isCodeComplete = otpCode.replace(/\D/g, "").length === MOCK_OTP_LENGTH;

  const handleVerify = () => {
    const cleaned = otpCode.replace(/\D/g, "");
    if (cleaned.length < MOCK_OTP_LENGTH) {
      setStatus("INVALID");
      setStatusMessage(`Vui lòng nhập đủ ${MOCK_OTP_LENGTH} chữ số của mã OTP trước khi xác nhận.`);
      return;
    }

    setIsVerifying(true);
    window.setTimeout(() => {
      const result = validateMockOtpCode(cleaned, forceExpired, purpose, email);
      setIsVerifying(false);
      setStatus(result.status);
      setStatusMessage(result.message);

      if (result.status === "VERIFIED") {
        onVerified(cleaned, result.mockResetToken);
      }
    }, 300);
  };

  const handleResend = () => {
    setForceExpired(false);
    setOtpCode("");
    setStatus("SENT");
    setCooldown(MOCK_OTP_COOLDOWN_SECONDS);
    setStatusMessage(
      `Đã gửi lại mã OTP mới (${purposeLabel}) tới ${email} — mã hợp lệ mô phỏng: ${MOCK_OTP_VALID_CODE}.`
    );
  };

  const handleSimulateExpire = () => {
    setForceExpired(true);
    setCooldown(0);
    setStatus("EXPIRED");
    setStatusMessage(
      `Mã OTP hiện tại đã hết hiệu lực (${MOCK_OTP_TTL_MINUTES} phút mô phỏng). Bấm "Gửi lại mã OTP" để nhận mã mới.`
    );
  };

  const bannerTone =
    status === "INVALID" || status === "EXPIRED"
      ? "ERROR"
      : status === "VERIFIED"
        ? "SUCCESS"
        : "INFO";

  const bannerTitle =
    status === "SENT"
      ? `Đã gửi mã OTP (${purposeLabel} • Mô phỏng)`
      : status === "INVALID"
        ? "Mã OTP không hợp lệ"
        : status === "EXPIRED"
          ? "Mã OTP đã hết hạn"
          : "Xác thực Email OTP thành công";

  return (
    <div className="space-y-4">
      {/* Context Badge separating Register OTP vs Reset Password OTP */}
      <div className="rounded-2xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 flex flex-wrap items-center justify-between gap-2 text-xs">
        <div className="min-w-0">
          <p className="text-[11px] font-semibold text-slate-500">Email nhận mã xác thực</p>
          <p className="font-bold text-slate-900 truncate">{email}</p>
        </div>
        <span
          className={`rounded-full px-2.5 py-0.5 text-[11px] font-bold border ${
            purpose === "RESET_PASSWORD"
              ? "bg-amber-50 text-amber-800 border-amber-200"
              : "bg-blue-50 text-blue-700 border-blue-200"
          }`}
        >
          {purpose === "RESET_PASSWORD" ? "Ngữ cảnh: Đặt lại mật khẩu" : "Ngữ cảnh: Xác minh đăng ký"}
        </span>
      </div>

      {/* Status Banner (Text + semantic styling) */}
      <AuthAlertBanner tone={bannerTone} title={bannerTitle} message={statusMessage} />

      {/* 6-box OTP Input */}
      <div className="space-y-2">
        <div className="flex items-center justify-between gap-2">
          <span className="text-xs font-bold text-slate-700">
            Nhập mã OTP ({MOCK_OTP_LENGTH} chữ số mô phỏng) <span className="text-red-600">*</span>
          </span>
          {cooldown > 0 ? (
            <span className="text-xs font-semibold text-slate-500">
              Gửi lại sau {cooldown}s (mô phỏng)
            </span>
          ) : (
            <button
              type="button"
              onClick={handleResend}
              disabled={isVerifying}
              className="text-xs font-bold text-blue-700 hover:underline disabled:opacity-50 cursor-pointer"
            >
              Gửi lại mã OTP
            </button>
          )}
        </div>

        <OtpInput
          value={otpCode}
          onChange={(val) => {
            setOtpCode(val);
            if (status === "INVALID") {
              setStatus("SENT");
            }
          }}
          disabled={isVerifying}
          hasError={status === "INVALID" || status === "EXPIRED"}
          idPrefix={purpose === "RESET_PASSWORD" ? "reset-otp" : "register-otp"}
        />

        <p className="text-[11px] text-slate-500">
          Hỗ trợ tự chuyển ô, phím Backspace xóa lùi và dán trực tiếp chuỗi {MOCK_OTP_LENGTH} chữ số.
          Độ dài &amp; thời hạn OTP là giá trị mô phỏng — chính thức sẽ thống nhất với Backend.
        </p>
      </div>

      {/* QA Simulation Helpers */}
      <div className="rounded-xl border border-slate-200 bg-slate-50 p-3 space-y-2">
        <p className="text-[11px] font-bold text-slate-500 uppercase">
          Công cụ mô phỏng trạng thái OTP ({purposeLabel})
        </p>
        <div className="flex flex-wrap gap-1.5">
          <button
            type="button"
            onClick={() => {
              setForceExpired(false);
              setOtpCode(MOCK_OTP_VALID_CODE);
            }}
            className="rounded-lg border border-emerald-200 bg-white px-2.5 py-1 text-[11px] font-semibold text-emerald-700 hover:bg-emerald-50 cursor-pointer"
          >
            Điền mã hợp lệ ({MOCK_OTP_VALID_CODE})
          </button>
          <button
            type="button"
            onClick={() => {
              setForceExpired(false);
              setOtpCode("999999");
            }}
            className="rounded-lg border border-amber-200 bg-white px-2.5 py-1 text-[11px] font-semibold text-amber-800 hover:bg-amber-50 cursor-pointer"
          >
            Thử mã sai (999999)
          </button>
          <button
            type="button"
            onClick={handleSimulateExpire}
            className="rounded-lg border border-red-200 bg-white px-2.5 py-1 text-[11px] font-semibold text-red-700 hover:bg-red-50 cursor-pointer"
          >
            Mô phỏng hết hạn ({MOCK_OTP_EXPIRED_CODE})
          </button>
          {otpCode ? (
            <button
              type="button"
              onClick={() => setOtpCode("")}
              className="rounded-lg border border-slate-200 bg-white px-2.5 py-1 text-[11px] font-semibold text-slate-600 hover:bg-slate-100 cursor-pointer"
            >
              Xóa trắng
            </button>
          ) : null}
        </div>
      </div>

      {/* Action Buttons */}
      <div className="flex flex-col-reverse sm:flex-row gap-2">
        {onBack ? (
          <button
            type="button"
            onClick={onBack}
            disabled={isVerifying}
            className="rounded-xl border border-slate-200 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 cursor-pointer"
          >
            {backLabel}
          </button>
        ) : null}
        <button
          type="button"
          onClick={handleVerify}
          disabled={!isCodeComplete || isVerifying}
          className="flex-1 rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed transition-colors cursor-pointer"
        >
          {isVerifying ? "Đang xác minh OTP (Mô phỏng)..." : submitLabel}
        </button>
      </div>
    </div>
  );
}
