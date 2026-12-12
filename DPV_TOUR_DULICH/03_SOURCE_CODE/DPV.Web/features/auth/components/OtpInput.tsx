"use client";

import { useRef, type ClipboardEvent, type KeyboardEvent } from "react";
import { MOCK_OTP_LENGTH } from "../services/auth.mock";

interface OtpInputProps {
  value: string;
  onChange: (value: string) => void;
  length?: number;
  disabled?: boolean;
  hasError?: boolean;
  idPrefix?: string;
}

export function OtpInput({
  value,
  onChange,
  length = MOCK_OTP_LENGTH,
  disabled = false,
  hasError = false,
  idPrefix = "otp-digit",
}: OtpInputProps) {
  const inputRefs = useRef<Array<HTMLInputElement | null>>([]);
  const digits = Array.from({ length }, (_, idx) => value[idx] ?? "");

  const updateAt = (index: number, digit: string) => {
    const next = [...digits];
    next[index] = digit;
    onChange(next.join("").slice(0, length));
  };

  const handleInputChange = (index: number, raw: string) => {
    const numeric = raw.replace(/\D/g, "");
    if (!numeric) {
      updateAt(index, "");
      return;
    }

    // Nếu người dùng dán hoặc gõ nhiều số vào 1 ô
    if (numeric.length > 1) {
      const next = [...digits];
      for (let i = 0; i < numeric.length && index + i < length; i++) {
        next[index + i] = numeric[i];
      }
      onChange(next.join("").slice(0, length));
      const focusIdx = Math.min(index + numeric.length, length - 1);
      inputRefs.current[focusIdx]?.focus();
      return;
    }

    updateAt(index, numeric[0]);
    if (index < length - 1) {
      inputRefs.current[index + 1]?.focus();
    }
  };

  const handleKeyDown = (index: number, e: KeyboardEvent<HTMLInputElement>) => {
    if (e.key === "Backspace") {
      if (digits[index]) {
        e.preventDefault();
        updateAt(index, "");
      } else if (index > 0) {
        e.preventDefault();
        updateAt(index - 1, "");
        inputRefs.current[index - 1]?.focus();
      }
    } else if (e.key === "ArrowLeft" && index > 0) {
      e.preventDefault();
      inputRefs.current[index - 1]?.focus();
    } else if (e.key === "ArrowRight" && index < length - 1) {
      e.preventDefault();
      inputRefs.current[index + 1]?.focus();
    }
  };

  const handlePaste = (e: ClipboardEvent<HTMLInputElement>) => {
    e.preventDefault();
    const pasted = e.clipboardData.getData("text").replace(/\D/g, "").slice(0, length);
    if (!pasted) return;
    onChange(pasted);
    const focusIdx = Math.min(pasted.length, length - 1);
    inputRefs.current[focusIdx]?.focus();
  };

  return (
    <div
      className="grid gap-2 sm:gap-2.5"
      style={{ gridTemplateColumns: `repeat(${length}, minmax(0, 1fr))` }}
      role="group"
      aria-label={`Nhập ${length} chữ số mã OTP`}
    >
      {digits.map((digit, index) => (
        <input
          key={index}
          ref={(el) => {
            inputRefs.current[index] = el;
          }}
          id={`${idPrefix}-${index + 1}`}
          type="text"
          inputMode="numeric"
          autoComplete={index === 0 ? "one-time-code" : "off"}
          maxLength={length}
          value={digit}
          disabled={disabled}
          aria-label={`Chữ số OTP thứ ${index + 1}`}
          aria-invalid={hasError}
          onChange={(e) => handleInputChange(index, e.target.value)}
          onKeyDown={(e) => handleKeyDown(index, e)}
          onPaste={handlePaste}
          className={`h-12 sm:h-13 w-full rounded-xl border text-center text-lg font-extrabold tracking-normal focus:outline-none focus:ring-2 disabled:opacity-60 ${
            hasError
              ? "border-red-300 bg-red-50/50 text-red-800 focus:border-red-500 focus:ring-red-100"
              : "border-slate-300 bg-slate-50 text-slate-900 focus:border-blue-600 focus:bg-white focus:ring-blue-100"
          }`}
        />
      ))}
    </div>
  );
}
