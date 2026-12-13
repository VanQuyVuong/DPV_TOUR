"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState, type FormEvent } from "react";
import { savePendingOtpSession } from "../services/auth.mock";
import {
  evaluatePasswordRules,
  validateRegisterFields,
  type RegisterFieldErrors,
} from "../services/auth.validation";
import { AuthAlertBanner, AuthSplitCard, AuthStepProgress } from "./AuthCard";
import { FormField } from "./FormField";
import { PasswordInput } from "./PasswordInput";
import { PasswordStrength } from "./PasswordStrength";

export function RegisterScreen() {
  const router = useRouter();

  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  const [phone, setPhone] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [agreedTerms, setAgreedTerms] = useState(false);
  const [fieldErrors, setFieldErrors] = useState<RegisterFieldErrors>({});
  const [isSubmitting, setIsSubmitting] = useState(false);

  const passwordRules = evaluatePasswordRules(password);
  const hasAnyError = Object.values(fieldErrors).some(Boolean);

  const clearFieldError = (field: keyof RegisterFieldErrors) => {
    if (fieldErrors[field]) {
      setFieldErrors((prev) => ({ ...prev, [field]: undefined }));
    }
  };

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    const errors = validateRegisterFields({
      fullName,
      email,
      phone,
      password,
      confirmPassword,
      agreedTerms,
    });
    setFieldErrors(errors);

    if (Object.values(errors).some(Boolean)) {
      return;
    }

    setIsSubmitting(true);
    window.setTimeout(() => {
      // Chỉ lưu ngữ cảnh xác minh Email OTP không nhạy cảm — TUYỆT ĐỐI không lưu mật khẩu
      savePendingOtpSession({
        email: email.trim(),
        fullName: fullName.trim(),
        phone: phone.trim(),
        purpose: "REGISTER_EMAIL",
      });
      setPassword("");
      setConfirmPassword("");
      setIsSubmitting(false);
      router.push(`/auth/verify-email?email=${encodeURIComponent(email.trim())}`);
    }, 350);
  };

  return (
    <AuthSplitCard
      sidePosition="right"
      sidePanel={
        <>
          <div className="space-y-4">
            <span className="inline-flex rounded-full bg-blue-100 px-3 py-1 text-xs font-bold text-blue-800">
              Đăng ký Khách hàng • Web
            </span>
            <h2 className="text-2xl font-bold text-slate-900 leading-snug">
              Khởi tạo tài khoản &amp; xác minh Email OTP
            </h2>
            <p className="text-sm text-slate-600 leading-relaxed">
              Chức năng tự đăng ký áp dụng cho nền tảng Web/Mobile (Khách hàng). Các vai trò nội bộ như
              ADMIN, QUAN_LY_TONG và TRUONG_BAN được cấp tài khoản qua quản trị hệ thống, không tự đăng
              ký trên Desktop.
            </p>
          </div>

          <ul className="space-y-3 pt-6">
            {[
              {
                title: "Bước 1 — Nhập thông tin hồ sơ",
                desc: "Kiểm tra hợp lệ Họ tên, Email, Số điện thoại và chính sách mật khẩu ngay tại từng trường.",
              },
              {
                title: "Bước 2 — Xác thực Email OTP riêng biệt",
                desc: "Điều hướng sang DPVWEBAuthXacThucOTP để xác minh quyền sở hữu Email bằng mã 6 chữ số mô phỏng.",
              },
              {
                title: "Bước 3 — Hoàn tất & Đăng nhập",
                desc: "Không tự tạo tài khoản thật hay lưu mật khẩu văn bản trên trình duyệt trong giai đoạn Template.",
              },
            ].map((item) => (
              <li key={item.title} className="rounded-2xl border border-slate-200 bg-white p-4">
                <p className="text-sm font-bold text-slate-900">{item.title}</p>
                <p className="mt-1 text-xs text-slate-500 leading-relaxed">{item.desc}</p>
              </li>
            ))}
          </ul>

          <p className="text-[11px] text-slate-400 pt-4">
            API tham chiếu: <code className="font-mono">POST /api/auth/register</code> (luồng OTP bổ sung sẽ thống nhất với Backend).
          </p>
        </>
      }
    >
      <div className="max-w-lg mx-auto space-y-5">
        <div>
          <span className="inline-flex rounded-full bg-blue-50 border border-blue-100 px-3 py-1 text-[11px] font-bold text-blue-700 font-mono">
            DPVWEBAuthDangKy • ĐĂNG KÝ WEB
          </span>
          <h1 className="mt-2.5 text-2xl font-bold text-slate-900">Tạo tài khoản DPV</h1>
          <p className="mt-1 text-sm text-slate-500">
            Điền thông tin bên dưới để nhận mã xác thực Email OTP mô phỏng.
          </p>
        </div>

        <AuthStepProgress
          steps={["1. Thông tin", "2. Xác thực Email OTP", "3. Hoàn tất"]}
          currentIndex={0}
        />

        {hasAnyError ? (
          <AuthAlertBanner
            tone="ERROR"
            title="Thông tin đăng ký chưa hợp lệ"
            message="Vui lòng kiểm tra lại các trường đang được đánh dấu lỗi bên dưới."
          />
        ) : null}

        <form onSubmit={handleSubmit} className="space-y-4" noValidate>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3.5">
            <FormField id="reg-fullname" label="Họ và tên" required error={fieldErrors.fullName}>
              <input
                id="reg-fullname"
                type="text"
                autoComplete="name"
                value={fullName}
                disabled={isSubmitting}
                aria-invalid={Boolean(fieldErrors.fullName)}
                onChange={(e) => {
                  setFullName(e.target.value);
                  clearFieldError("fullName");
                }}
                placeholder="Nguyễn Hoàng Nam"
                className={`w-full rounded-xl border px-3.5 py-2.5 text-sm text-slate-900 focus:bg-white focus:outline-none ${
                  fieldErrors.fullName
                    ? "border-red-300 bg-red-50/40 focus:border-red-500"
                    : "border-slate-200 bg-slate-50 focus:border-blue-500"
                }`}
              />
            </FormField>

            <FormField id="reg-phone" label="Số điện thoại" required error={fieldErrors.phone}>
              <input
                id="reg-phone"
                type="tel"
                autoComplete="tel"
                value={phone}
                disabled={isSubmitting}
                aria-invalid={Boolean(fieldErrors.phone)}
                onChange={(e) => {
                  setPhone(e.target.value);
                  clearFieldError("phone");
                }}
                placeholder="0918 889 922"
                className={`w-full rounded-xl border px-3.5 py-2.5 text-sm text-slate-900 focus:bg-white focus:outline-none ${
                  fieldErrors.phone
                    ? "border-red-300 bg-red-50/40 focus:border-red-500"
                    : "border-slate-200 bg-slate-50 focus:border-blue-500"
                }`}
              />
            </FormField>
          </div>

          <FormField
            id="reg-email"
            label="Địa chỉ Email"
            required
            error={fieldErrors.email}
            hint="Mã xác thực Email OTP mô phỏng sẽ được gửi tới địa chỉ này."
          >
            <input
              id="reg-email"
              type="email"
              autoComplete="email"
              value={email}
              disabled={isSubmitting}
              aria-invalid={Boolean(fieldErrors.email)}
              onChange={(e) => {
                setEmail(e.target.value);
                clearFieldError("email");
              }}
              placeholder="khachhang@email.com"
              className={`w-full rounded-xl border px-3.5 py-2.5 text-sm text-slate-900 focus:bg-white focus:outline-none ${
                fieldErrors.email
                  ? "border-red-300 bg-red-50/40 focus:border-red-500"
                  : "border-slate-200 bg-slate-50 focus:border-blue-500"
              }`}
            />
          </FormField>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3.5">
            <FormField id="reg-password" label="Mật khẩu" required error={fieldErrors.password}>
              <PasswordInput
                id="reg-password"
                value={password}
                onChange={(val) => {
                  setPassword(val);
                  clearFieldError("password");
                }}
                placeholder="Tối thiểu 8 ký tự"
                autoComplete="new-password"
                disabled={isSubmitting}
                hasError={Boolean(fieldErrors.password)}
              />
            </FormField>

            <FormField
              id="reg-confirm-password"
              label="Xác nhận mật khẩu"
              required
              error={fieldErrors.confirmPassword}
            >
              <PasswordInput
                id="reg-confirm-password"
                value={confirmPassword}
                onChange={(val) => {
                  setConfirmPassword(val);
                  clearFieldError("confirmPassword");
                }}
                placeholder="Nhập lại mật khẩu"
                autoComplete="new-password"
                disabled={isSubmitting}
                hasError={Boolean(fieldErrors.confirmPassword)}
              />
            </FormField>
          </div>

          <PasswordStrength rules={passwordRules} />

          <div>
            <label className="flex items-start gap-2.5 text-xs text-slate-600 cursor-pointer">
              <input
                type="checkbox"
                checked={agreedTerms}
                disabled={isSubmitting}
                onChange={(e) => {
                  setAgreedTerms(e.target.checked);
                  clearFieldError("agreedTerms");
                }}
                className="mt-0.5 h-4 w-4 rounded border-slate-300 text-blue-600"
              />
              <span>
                Tôi đồng ý với Điều khoản sử dụng dịch vụ và Chính sách bảo mật thông tin của DPV
                TourDuLich.
              </span>
            </label>
            {fieldErrors.agreedTerms ? (
              <p role="alert" className="mt-1 text-xs font-medium text-red-600">
                {fieldErrors.agreedTerms}
              </p>
            ) : null}
          </div>

          <div className="flex flex-wrap items-center justify-between gap-2 text-xs">
            <button
              type="button"
              onClick={() => {
                setFullName("Nguyễn Hoàng Nam");
                setPhone("0918 889 922");
                setEmail("hoangnam.dev@gmail.com");
                setAgreedTerms(true);
                setFieldErrors({});
              }}
              className="font-semibold text-blue-700 hover:underline cursor-pointer"
            >
              Điền nhanh thông tin hồ sơ mẫu (không điền mật khẩu)
            </button>
          </div>

          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-60 transition-colors cursor-pointer"
          >
            {isSubmitting
              ? "Đang gửi yêu cầu xác minh Email (Mô phỏng)..."
              : "Tiếp tục xác thực Email OTP →"}
          </button>
        </form>

        <p className="text-center text-sm text-slate-600">
          Đã có tài khoản DPV?{" "}
          <Link href="/auth/login" className="font-bold text-blue-700 hover:underline">
            Đăng nhập ngay →
          </Link>
        </p>
      </div>
    </AuthSplitCard>
  );
}
