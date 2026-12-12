"use client";

import Link from "next/link";
import { useState, type FormEvent } from "react";
import { isValidEmail } from "../services/auth.mock";

export function ForgotPasswordScreen() {
  const [email, setEmail] = useState("");
  const [errorMessage, setErrorMessage] = useState("");
  const [isSent, setIsSent] = useState(false);

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    setErrorMessage("");

    if (!isValidEmail(email)) {
      setErrorMessage("Vui lòng nhập địa chỉ Email hợp lệ (VD: vidu@dpv.vn).");
      return;
    }

    setIsSent(true);
  };

  return (
    <div className="max-w-md mx-auto rounded-3xl border border-slate-200 bg-white p-6 sm:p-8 shadow-sm space-y-5">
      <div className="text-center space-y-2">
        <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-2xl bg-blue-50 text-blue-700 border border-blue-100 font-bold text-lg">
          OTP
        </div>
        <p className="text-[11px] font-bold tracking-wider text-blue-700 uppercase">
          DPVWEBAUTHQuenMatKhau
        </p>
        <h1 className="text-2xl font-bold text-slate-900">Quên mật khẩu?</h1>
        <p className="text-xs sm:text-sm text-slate-500 leading-relaxed">
          Nhập địa chỉ Email liên kết với tài khoản. Hệ thống sẽ gửi mã xác thực OTP 6 số để bạn đặt lại mật khẩu mới.
        </p>
      </div>

      {!isSent ? (
        <form onSubmit={handleSubmit} className="space-y-4">
          {errorMessage ? (
            <div
              role="alert"
              className="rounded-xl border border-red-200 bg-red-50 px-3.5 py-2.5 text-xs font-semibold text-red-800"
            >
              {errorMessage}
            </div>
          ) : null}

          <div>
            <label htmlFor="forgot-email" className="block text-xs font-bold text-slate-700 uppercase">
              Địa chỉ Email đã đăng ký <span className="text-red-600">*</span>
            </label>
            <input
              id="forgot-email"
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="hoangnam.dev@gmail.com"
              className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
            />
          </div>

          <button
            type="submit"
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 transition-colors"
          >
            Gửi mã xác thực OTP →
          </button>
        </form>
      ) : (
        <div className="space-y-4">
          <div
            role="status"
            className="rounded-2xl border border-emerald-200 bg-emerald-50 p-4 text-xs sm:text-sm text-emerald-950 leading-relaxed space-y-1.5"
          >
            <p className="font-bold text-emerald-800">Đã tiếp nhận yêu cầu gửi mã OTP (Mô phỏng)</p>
            <p>
              Nếu địa chỉ <strong>{email}</strong> tồn tại trong hệ thống DPV, mã xác thực Email OTP 6 số đã được gửi
              (không tiết lộ trạng thái tồn tại của tài khoản).
            </p>
          </div>

          <Link
            href={`/auth/reset-password?email=${encodeURIComponent(email.trim())}`}
            className="block w-full text-center rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 transition-colors"
          >
            Nhập mã OTP &amp; Đặt lại mật khẩu →
          </Link>

          <button
            type="button"
            onClick={() => setIsSent(false)}
            className="w-full rounded-xl border border-slate-200 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
          >
            Nhập địa chỉ Email khác
          </button>
        </div>
      )}

      <div className="pt-3 border-t border-slate-100 flex items-center justify-between gap-2 text-xs">
        <Link href="/auth/login" className="font-semibold text-slate-600 hover:text-slate-900">
          ← Quay lại Đăng nhập
        </Link>
        <Link href="/auth/reset-password" className="font-bold text-blue-700 hover:underline">
          Đã có mã OTP?
        </Link>
      </div>
    </div>
  );
}
