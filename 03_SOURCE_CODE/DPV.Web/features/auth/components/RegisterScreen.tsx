"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState, type FormEvent } from "react";
import {
  AuthApiError,
  requestRegisterOtp,
  setPendingRegisterEmail,
} from "@/lib/api/auth-client";
import {
  evaluatePasswordRules,
  validateOtpRegisterFields,
  type OtpRegisterFieldErrors,
} from "../services/auth.validation";
import { AuthAlertBanner, AuthSplitCard, AuthStepProgress } from "./AuthCard";
import { FormField } from "./FormField";
import { PasswordInput } from "./PasswordInput";
import { PasswordStrength } from "./PasswordStrength";

export function RegisterScreen() {
  const router = useRouter();

  const [username, setUsername] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [agreedTerms, setAgreedTerms] = useState(false);
  const [fieldErrors, setFieldErrors] = useState<OtpRegisterFieldErrors>({});
  const [serverError, setServerError] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);

  const passwordRules = evaluatePasswordRules(password);
  const hasAnyFieldError = Object.values(fieldErrors).some(Boolean);

  const clearFieldError = (field: keyof OtpRegisterFieldErrors) => {
    if (fieldErrors[field]) {
      setFieldErrors((prev) => ({ ...prev, [field]: undefined }));
    }
    if (serverError) {
      setServerError("");
    }
  };

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setServerError("");

    const errors = validateOtpRegisterFields({
      username,
      email,
      password,
      confirmPassword,
      agreedTerms,
    });
    setFieldErrors(errors);

    if (Object.values(errors).some(Boolean)) {
      return;
    }

    setIsSubmitting(true);
    try {
      const result = await requestRegisterOtp({
        username,
        email,
        password,
      });

      // Chỉ lưu email chuẩn hóa vào sessionStorage, tuyệt đối không lưu mật khẩu.
      setPendingRegisterEmail(result.email);
      setPassword("");
      setConfirmPassword("");
      router.push(
        `/auth/verify-email?email=${encodeURIComponent(result.email)}&cooldown=${result.resendAfterSeconds}`
      );
    } catch (err) {
      if (err instanceof AuthApiError) {
        if (err.fieldErrors) {
          setFieldErrors((prev) => ({
            ...prev,
            username: err.fieldErrors?.username?.[0] ?? prev.username,
            email: err.fieldErrors?.email?.[0] ?? prev.email,
            password: err.fieldErrors?.password?.[0] ?? prev.password,
          }));
        }
        setServerError(err.message);
      } else {
        setServerError("Không thể gửi yêu cầu đăng ký. Vui lòng thử lại sau.");
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <AuthSplitCard
      sidePosition="right"
      sidePanel={
        <>
          <div className="space-y-4">
            <span className="inline-flex rounded-full bg-blue-100 px-3 py-1 text-xs font-bold text-blue-800">
              Đăng ký Khách hàng • Email OTP
            </span>
            <h2 className="text-2xl font-bold text-slate-900 leading-snug">
              Khởi tạo tài khoản &amp; xác minh Email OTP
            </h2>
            <p className="text-sm text-slate-600 leading-relaxed">
              Đăng ký công khai áp dụng cho vai trò Khách hàng (KHACH_HANG). Tài khoản chính thức trong
              MongoDB chỉ được khởi tạo sau khi bạn xác minh Email OTP thành công.
            </p>
          </div>

          <ul className="space-y-3 pt-6">
            {[
              {
                title: "Bước 1 — Nhập tên đăng nhập, Email và mật khẩu",
                desc: "Backend kiểm tra hợp lệ và gửi mã OTP 6 chữ số đến hộp thư Email của bạn.",
              },
              {
                title: "Bước 2 — Xác thực mã OTP (hiệu lực 5 phút)",
                desc: "Nhập đúng mã OTP để Backend tạo đồng thời TAI_KHOAN và TAI_KHOAN_VAI_TRO (KHACH_HANG) trong MongoDB Transaction.",
              },
              {
                title: "Bước 3 — Đăng nhập thủ công",
                desc: "Sau khi đăng ký thành công, chuyển sang trang Đăng nhập bằng tên đăng nhập và mật khẩu vừa tạo.",
              },
            ].map((item) => (
              <li key={item.title} className="rounded-2xl border border-slate-200 bg-white p-4">
                <p className="text-sm font-bold text-slate-900">{item.title}</p>
                <p className="mt-1 text-xs text-slate-500 leading-relaxed">{item.desc}</p>
              </li>
            ))}
          </ul>

          <p className="text-[11px] text-slate-400 pt-4">
            API thực tế: <code className="font-mono">POST /api/v1/auth/register/request-otp</code>
          </p>
        </>
      }
    >
      <div className="max-w-lg mx-auto space-y-5">
        <div>
          <span className="inline-flex rounded-full bg-blue-50 border border-blue-100 px-3 py-1 text-[11px] font-bold text-blue-700 font-mono">
            DPVWEBAuthDangKy • ĐĂNG KÝ KHÁCH HÀNG
          </span>
          <h1 className="mt-2.5 text-2xl font-bold text-slate-900">Tạo tài khoản DPV</h1>
          <p className="mt-1 text-sm text-slate-500">
            Nhập tên đăng nhập, địa chỉ Email và mật khẩu để nhận mã xác thực OTP qua Email.
          </p>
        </div>

        <AuthStepProgress
          steps={["1. Thông tin", "2. Xác thực Email OTP", "3. Hoàn tất"]}
          currentIndex={0}
        />

        {serverError ? (
          <AuthAlertBanner
            tone="ERROR"
            title="Không thể gửi mã OTP"
            message={serverError}
          />
        ) : hasAnyFieldError ? (
          <AuthAlertBanner
            tone="ERROR"
            title="Thông tin đăng ký chưa hợp lệ"
            message="Vui lòng kiểm tra lại các trường đang được đánh dấu lỗi bên dưới."
          />
        ) : null}

        <form onSubmit={handleSubmit} className="space-y-4" noValidate>
          <FormField
            id="reg-username"
            label="Tên đăng nhập"
            required
            error={fieldErrors.username}
            hint="Từ 3 đến 100 ký tự, không chứa khoảng trắng. Dùng để đăng nhập sau khi xác minh."
          >
            <input
              id="reg-username"
              type="text"
              autoComplete="username"
              value={username}
              disabled={isSubmitting}
              aria-invalid={Boolean(fieldErrors.username)}
              onChange={(e) => {
                setUsername(e.target.value);
                clearFieldError("username");
              }}
              placeholder="khachhang01"
              className={`w-full rounded-xl border px-3.5 py-2.5 text-sm text-slate-900 focus:bg-white focus:outline-none ${
                fieldErrors.username
                  ? "border-red-300 bg-red-50/40 focus:border-red-500"
                  : "border-slate-200 bg-slate-50 focus:border-blue-500"
              }`}
            />
          </FormField>

          <FormField
            id="reg-email"
            label="Địa chỉ Email"
            required
            error={fieldErrors.email}
            hint="Mã OTP 6 chữ số sẽ được gửi tới hộp thư này."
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

          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-60 transition-colors cursor-pointer"
          >
            {isSubmitting ? "Đang gửi mã OTP qua Email..." : "Gửi mã xác thực Email OTP →"}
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
