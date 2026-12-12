"use client";

import { useEffect, useState } from "react";
import {
  MOCK_OTP_COOLDOWN_SECONDS,
  MOCK_OTP_EXPIRED_CODE,
  MOCK_OTP_VALID_CODE,
  validateMockOtpCode,
} from "../services/auth.mock";
import type { OtpVerificationStatus } from "../types/auth.types";

interface EmailOtpStepProps {
  email: string;
  purposeLabel: string;
  submitLabel: string;
  onVerified: (otpCode: string) => void;
  onBack?: () => void;
}

export function EmailOtpStep({
  email,
  purposeLabel,
  submitLabel,
  onVerified,
  onBack,
}: EmailOtpStepProps) {
  const [otpCode, setOtpCode] = useState("");
  const [status, setStatus] = useState<OtpVerificationStatus>("SENT");
  const [statusMessage, setStatusMessage] = useState(
    `Mã xác thực OTP 6 số đã được gửi tới ${email} (mô phỏng — không gửi Email thật).`
  );
  const [cooldown, setCooldown] = useState(MOCK_OTP_COOLDOWN_SECONDS);
  const [forceExpired, setForceExpired] = useState(false);

  useEffect(() => {
    if (cooldown <= 0) return;
    const timer = window.setInterval(() => {
      setCooldown((prev) => (prev <= 1 ? 0 : prev - 1));
    }, 1000);
    return () => window.clearInterval(timer);
  }, [cooldown]);

  const handleVerify = () => {
    const cleaned = otpCode.trim();
    if (!/^\d{6}$/.test(cleaned)) {
      setStatus("INVALID");
      setStatusMessage("Vui lòng nhập đủ 6 chữ số của mã OTP.");
      return;
    }

    const result = validateMockOtpCode(cleaned, forceExpired);
    setStatus(result.status);
    setStatusMessage(result.message);

    if (result.status === "VERIFIED") {
      onVerified(cleaned);
    }
  };

  const handleResend = () => {
    setForceExpired(false);
    setOtpCode("");
    setStatus("SENT");
    setCooldown(MOCK_OTP_COOLDOWN_SECONDS);
    setStatusMessage(
      `Đã gửi lại mã OTP mới tới ${email} (mã hợp lệ mô phỏng: ${MOCK_OTP_VALID_CODE}).`
    );
  };

  const handleSimulateExpire = () => {
    setForceExpired(true);
    setCooldown(0);
    setStatus("EXPIRED");
    setStatusMessage("Mã OTP hiện tại đã hết hiệu lực (trạng thái mô phỏng hết hạn). Bấm 'Gửi lại mã' để nhận mã mới.");
  };

  return (
    <div className="space-y-4">
      {/* Status Banner (Clear text, not color-only) */}
      <div
        role="status"
        className={`rounded-xl border px-3.5 py-2.5 text-xs leading-relaxed ${
          status === "INVALID" || status === "EXPIRED"
            ? "border-red-200 bg-red-50 text-red-800"
            : status === "VERIFIED"
              ? "border-emerald-200 bg-emerald-50 text-emerald-800"
              : "border-blue-200 bg-blue-50 text-blue-900"
        }`}
      >
        <p className="font-bold">
          {status === "SENT"
            ? "Trạng thái OTP: Đã gửi mã thành công (Mô phỏng)"
            : status === "INVALID"
              ? "Trạng thái OTP: Mã không hợp lệ"
              : status === "EXPIRED"
                ? "Trạng thái OTP: Mã đã hết hạn"
                : "Trạng thái OTP: Đã xác thực"}
        </p>
        <p className="mt-0.5">{statusMessage}</p>
      </div>

      <div>
        <div className="flex items-center justify-between gap-2">
          <label htmlFor="email-otp-input" className="block text-xs font-bold text-slate-700">
            Mã xác thực Email OTP (6 số) <span className="text-red-600">*</span>
          </label>
          {cooldown > 0 ? (
            <span className="text-xs font-semibold text-slate-500">
              Gửi lại mã sau {cooldown}s
            </span>
          ) : (
            <button
              type="button"
              onClick={handleResend}
              className="text-xs font-bold text-blue-700 hover:underline"
            >
              Gửi lại mã OTP
            </button>
          )}
        </div>

        <input
          id="email-otp-input"
          type="text"
          inputMode="numeric"
          maxLength={6}
          value={otpCode}
          onChange={(e) => setOtpCode(e.target.value.replace(/\D/g, ""))}
          placeholder="Nhập 6 chữ số (VD: 123456)"
          className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-4 py-3 text-center text-lg font-bold tracking-[0.45em] text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
        />
      </div>

      {/* QA Simulation Helpers for OTP states */}
      <div className="rounded-xl border border-slate-200 bg-slate-50 p-3 space-y-2">
        <p className="text-[11px] font-bold text-slate-500 uppercase">
          Trợ giúp kiểm thử OTP mô phỏng ({purposeLabel})
        </p>
        <div className="flex flex-wrap gap-1.5">
          <button
            type="button"
            onClick={() => {
              setForceExpired(false);
              setOtpCode(MOCK_OTP_VALID_CODE);
            }}
            className="rounded-lg border border-emerald-200 bg-white px-2.5 py-1 text-[11px] font-semibold text-emerald-700 hover:bg-emerald-50"
          >
            Điền mã hợp lệ ({MOCK_OTP_VALID_CODE})
          </button>
          <button
            type="button"
            onClick={() => {
              setForceExpired(false);
              setOtpCode("999999");
            }}
            className="rounded-lg border border-amber-200 bg-white px-2.5 py-1 text-[11px] font-semibold text-amber-800 hover:bg-amber-50"
          >
            Thử mã sai (999999)
          </button>
          <button
            type="button"
            onClick={handleSimulateExpire}
            className="rounded-lg border border-red-200 bg-white px-2.5 py-1 text-[11px] font-semibold text-red-700 hover:bg-red-50"
          >
            Mô phỏng hết hạn ({MOCK_OTP_EXPIRED_CODE})
          </button>
        </div>
      </div>

      <div className="flex flex-col sm:flex-row gap-2">
        {onBack ? (
          <button
            type="button"
            onClick={onBack}
            className="rounded-xl border border-slate-200 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
          >
            ← Đổi Email
          </button>
        ) : null}
        <button
          type="button"
          onClick={handleVerify}
          className="flex-1 rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-bold text-white shadow-xs hover:bg-blue-700 transition-colors"
        >
          {submitLabel}
        </button>
      </div>
    </div>
  );
}
