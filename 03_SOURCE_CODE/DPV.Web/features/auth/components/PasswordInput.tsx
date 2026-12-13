"use client";

import { useState } from "react";

interface PasswordInputProps {
  id: string;
  value: string;
  onChange: (value: string) => void;
  placeholder?: string;
  autoComplete?: string;
  disabled?: boolean;
  hasError?: boolean;
}

export function PasswordInput({
  id,
  value,
  onChange,
  placeholder = "Nhập mật khẩu",
  autoComplete = "current-password",
  disabled = false,
  hasError = false,
}: PasswordInputProps) {
  const [visible, setVisible] = useState(false);

  return (
    <div className="relative">
      <input
        id={id}
        type={visible ? "text" : "password"}
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder={placeholder}
        autoComplete={autoComplete}
        disabled={disabled}
        aria-invalid={hasError}
        className={`w-full rounded-xl border px-3.5 py-2.5 pr-16 text-sm text-slate-900 placeholder:text-slate-400 focus:bg-white focus:outline-none disabled:opacity-60 disabled:cursor-not-allowed ${
          hasError
            ? "border-red-300 bg-red-50/40 focus:border-red-500"
            : "border-slate-200 bg-slate-50 focus:border-blue-500"
        }`}
      />
      <button
        type="button"
        onClick={() => setVisible((prev) => !prev)}
        disabled={disabled}
        aria-label={visible ? "Ẩn mật khẩu" : "Hiển thị mật khẩu"}
        className="absolute right-2 top-1/2 -translate-y-1/2 rounded-lg px-2.5 py-1 text-xs font-semibold text-slate-600 hover:bg-slate-200/70 disabled:opacity-50 cursor-pointer"
      >
        {visible ? "Ẩn" : "Hiện"}
      </button>
    </div>
  );
}
