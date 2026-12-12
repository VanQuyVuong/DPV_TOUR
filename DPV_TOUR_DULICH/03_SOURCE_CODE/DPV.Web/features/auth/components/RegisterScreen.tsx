"use client";

import Link from "next/link";
import { useState, type FormEvent } from "react";
import {
  DEFAULT_MOCK_CUSTOMER,
  evaluatePasswordRules,
  isValidEmail,
  saveStoredMockUser,
} from "../services/auth.mock";
import { EmailOtpStep } from "./EmailOtpStep";

type RegisterStep = "FORM" | "OTP" | "COMPLETED";

export function RegisterScreen() {
  const [step, setStep] = useState<RegisterStep>("FORM");
  const [fullName, setFullName] = useState("");
  const [phone, setPhone] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [agreedTerms, setAgreedTerms] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");

  const passwordRules = evaluatePasswordRules(password);

  const handleContinueToOtp = (e: FormEvent) => {
    e.preventDefault();
    setErrorMessage("");

    if (fullName.trim().length < 2) {
      setErrorMessage("Vui lòng nhập họ và tên hợp lệ.");
      return;
    }

    if (!/^[0-9\s+.-]{9,15}$/.test(phone.trim())) {
      setErrorMessage("Vui lòng nhập số điện thoại liên hệ hợp lệ (9–15 chữ số).");
      return;
    }

    if (!isValidEmail(email)) {
      setErrorMessage("Địa chỉ Email chưa đúng định dạng (VD: ten@email.com).");
      return;
    }

    if (!passwordRules.isValid) {
      setErrorMessage("Mật khẩu cần tối thiểu 8 ký tự, gồm ít nhất 1 chữ in hoa và 1 chữ số.");
      return;
    }

    if (password !== confirmPassword) {
      setErrorMessage("Mật khẩu xác nhận không khớp.");
      return;
    }

    if (!agreedTerms) {
      setErrorMessage("Vui lòng xác nhận đồng ý với Điều khoản dịch vụ & Chính sách bảo mật.");
      return;
    }

    setStep("OTP");
  };

  const handleOtpVerified = () => {
    const parts = fullName.trim().split(/\s+/);
    const initials = parts
      .slice(-2)
      .map((p) => p[0]?.toUpperCase() ?? "")
      .join("");

    saveStoredMockUser({
      ...DEFAULT_MOCK_CUSTOMER,
      fullName: fullName.trim(),
      initials: initials || "KH",
      email: email.trim(),
      phone: phone.trim(),
    });
    setStep("COMPLETED");
  };

  return (
    <div className="rounded-3xl border border-slate-200 bg-white shadow-sm overflow-hidden grid grid-cols-1 lg:grid-cols-12">
      {/* Left Form / OTP Flow */}
      <div className="lg:col-span-7 p-6 sm:p-8 lg:p-10">
        <div className="max-w-lg mx-auto space-y-5">
          <div>
            <span className="inline-flex rounded-full bg-blue-50 border border-blue-100 px-3 py-1 text-xs font-bold text-blue-700">
              ĐĂNG KÝ THÀNH VIÊN • DPVWEBAUTHDangKy
            </span>
            <h1 className="mt-2.5 text-2xl font-bold text-slate-900">Tạo tài khoản khách hàng DPV</h1>
            <p className="mt-1 text-sm text-slate-500">
              Hoàn tất thông tin và xác thực Email OTP để đặt Tour và quản lý đơn đặt trực tuyến.
            </p>
          </div>

          {/* 3-Step Indicator */}
          <ol className="grid grid-cols-3 gap-2 text-center text-xs">
            {[
              { key: "FORM", label: "1. Thông tin" },
              { key: "OTP", label: "2. Xác thực OTP" },
              { key: "COMPLETED", label: "3. Hoàn tất" },
            ].map((item, idx) => {
              const stepIdx = step === "FORM" ? 0 : step === "OTP" ? 1 : 2;
              const active = idx === stepIdx;
              const done = idx < stepIdx;
              return (
                <li
                  key={item.key}
                  className={`rounded-xl border px-2 py-2 font-semibold ${
                    active
                      ? "border-blue-600 bg-blue-50 text-blue-800"
                      : done
                        ? "border-emerald-200 bg-emerald-50 text-emerald-800"
                        : "border-slate-200 bg-slate-50 text-slate-500"
                  }`}
                >
                  {item.label}
                </li>
              );
            })}
          </ol>

          {step === "FORM" ? (
            <form onSubmit={handleContinueToOtp} className="space-y-4">
              {errorMessage ? (
                <div
                  role="alert"
                  className="rounded-xl border border-red-200 bg-red-50 px-3.5 py-2.5 text-xs font-semibold text-red-800"
                >
                  {errorMessage}
                </div>
              ) : null}

              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3.5">
                <div>
                  <label htmlFor="reg-fullname" className="block text-xs font-bold text-slate-700">
                    Họ và tên <span className="text-red-600">*</span>
                  </label>
                  <input
                    id="reg-fullname"
                    type="text"
                    value={fullName}
                    onChange={(e) => setFullName(e.target.value)}
                    placeholder="Nguyễn Hoàng Nam"
                    className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                  />
                </div>
                <div>
                  <label htmlFor="reg-phone" className="block text-xs font-bold text-slate-700">
                    Số điện thoại <span className="text-red-600">*</span>
                  </label>
                  <input
                    id="reg-phone"
                    type="tel"
                    value={phone}
                    onChange={(e) => setPhone(e.target.value)}
                    placeholder="0918 889 922"
                    className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                  />
                </div>
              </div>

              <div>
                <label htmlFor="reg-email" className="block text-xs font-bold text-slate-700">
                  Địa chỉ Email nhận mã OTP <span className="text-red-600">*</span>
                </label>
                <input
                  id="reg-email"
                  type="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  placeholder="example@email.com"
                  className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                />
              </div>

              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3.5">
                <div>
                  <label htmlFor="reg-password" className="block text-xs font-bold text-slate-700">
                    Mật khẩu <span className="text-red-600">*</span>
                  </label>
                  <input
                    id="reg-password"
                    type="password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    placeholder="Tối thiểu 8 ký tự"
                    className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                  />
                </div>
                <div>
                  <label htmlFor="reg-confirm" className="block text-xs font-bold text-slate-700">
                    Xác nhận mật khẩu <span className="text-red-600">*</span>
                  </label>
                  <input
                    id="reg-confirm"
                    type="password"
                    value={confirmPassword}
                    onChange={(e) => setConfirmPassword(e.target.value)}
                    placeholder="Nhập lại mật khẩu"
                    className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                  />
                </div>
              </div>

              <div className="flex flex-wrap gap-3 text-[11px] font-semibold">
                <span className={passwordRules.minLength ? "text-emerald-700" : "text-slate-400"}>
                  {passwordRules.minLength ? "✓" : "○"} Tối thiểu 8 ký tự
                </span>
                <span className={passwordRules.hasUppercase ? "text-emerald-700" : "text-slate-400"}>
                  {passwordRules.hasUppercase ? "✓" : "○"} Có chữ in hoa
                </span>
                <span className={passwordRules.hasDigit ? "text-emerald-700" : "text-slate-400"}>
                  {passwordRules.hasDigit ? "✓" : "○"} Có chữ số
                </span>
              </div>

              <label className="flex items-start gap-2.5 text-xs text-slate-600 cursor-pointer">
                <input
                  type="checkbox"
                  checked={agreedTerms}
                  onChange={(e) => setAgreedTerms(e.target.checked)}
                  className="mt-0.5 h-4 w-4 rounded border-slate-300 text-blue-600"
                />
                <span>
                  Tôi đồng ý với Điều khoản sử dụng dịch vụ và Chính sách bảo vệ thông tin khách hàng của DPV
                  TourDuLich.
                </span>
              </label>

              <button
                type="submit"
                className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 transition-colors"
              >
                Gửi mã xác thực Email OTP →
              </button>
            </form>
          ) : null}

          {step === "OTP" ? (
            <EmailOtpStep
              email={email}
              purposeLabel="Đăng ký tài khoản"
              submitLabel="Xác nhận OTP & Hoàn tất đăng ký"
              onVerified={handleOtpVerified}
              onBack={() => setStep("FORM")}
            />
          ) : null}

          {step === "COMPLETED" ? (
            <div className="rounded-2xl border border-emerald-200 bg-emerald-50/70 p-6 text-center space-y-3">
              <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-emerald-600 text-white text-xl font-bold">
                ✓
              </div>
              <h2 className="text-lg font-bold text-emerald-950">Đăng ký tài khoản thành công (Mô phỏng)</h2>
              <p className="text-xs sm:text-sm text-emerald-900 leading-relaxed">
                Email <strong>{email}</strong> đã được xác thực OTP. Bạn có thể bắt đầu khám phá các chương trình Tour
                và theo dõi đơn đặt ngay bây giờ.
              </p>
              <div className="pt-2 flex flex-col sm:flex-row justify-center gap-2.5">
                <Link
                  href="/customer/home"
                  className="rounded-xl bg-blue-600 px-5 py-2.5 text-sm font-bold text-white hover:bg-blue-700"
                >
                  Khám phá Tour ngay
                </Link>
                <Link
                  href="/auth/login"
                  className="rounded-xl border border-slate-200 bg-white px-5 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
                >
                  Về trang Đăng nhập
                </Link>
              </div>
            </div>
          ) : null}

          {step !== "COMPLETED" ? (
            <p className="text-center text-sm text-slate-600">
              Đã có tài khoản DPV?{" "}
              <Link href="/auth/login" className="font-bold text-blue-700 hover:underline">
                Đăng nhập ngay →
              </Link>
            </p>
          ) : null}
        </div>
      </div>

      {/* Right Benefits Column */}
      <div className="hidden lg:flex lg:col-span-5 flex-col justify-between bg-slate-50 border-l border-slate-200 p-8">
        <div className="space-y-4">
          <span className="inline-flex rounded-full bg-blue-100 px-3 py-1 text-xs font-bold text-blue-800">
            Đặc quyền thành viên DPV
          </span>
          <h2 className="text-2xl font-bold text-slate-900 leading-snug">
            Đặt Tour rõ ràng, theo dõi hành trình trọn vẹn
          </h2>
          <p className="text-sm text-slate-600 leading-relaxed">
            Tài khoản khách hàng giúp bạn lưu giữ hồ sơ đặt chỗ, quản lý danh sách hành khách và theo dõi trạng thái đơn
            đặt độc lập với trạng thái thanh toán.
          </p>
        </div>

        <ul className="space-y-3 pt-6">
          {[
            { title: "Xác thực Email OTP an toàn", desc: "Bảo vệ tài khoản ngay từ bước đăng ký với mã 6 số có thời hạn." },
            { title: "Theo dõi đơn đặt trực tuyến", desc: "Tra cứu mã đơn, lịch khởi hành và thông tin hành khách mọi lúc." },
            { title: "Hỗ trợ khách hàng 24/7", desc: "Đội ngũ tư vấn DPV luôn đồng hành trước và trong suốt chuyến đi." },
          ].map((item) => (
            <li key={item.title} className="rounded-2xl border border-slate-200 bg-white p-4">
              <p className="text-sm font-bold text-slate-900">{item.title}</p>
              <p className="mt-1 text-xs text-slate-500 leading-relaxed">{item.desc}</p>
            </li>
          ))}
        </ul>
      </div>
    </div>
  );
}
