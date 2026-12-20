/*
 * From Uiverse.io by Yaya12085 - https://uiverse.io/Yaya12085/short-turtle-53
 * MIT License, Copyright (c) Yaya12085 (Yaya Mohamed)
 */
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
import { AuthTravelShowcase } from "./AuthTravelShowcase";
import { PasswordStrength } from "./PasswordStrength";
import { UiverseAuthStyles } from "./UiverseAuthStyles";

export function RegisterScreen() {
  const router = useRouter();

  const [username, setUsername] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [agreedTerms, setAgreedTerms] = useState(false);
  const [fieldErrors, setFieldErrors] = useState<OtpRegisterFieldErrors>({});
  const [serverError, setServerError] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);

  const passwordRules = evaluatePasswordRules(password);
  const isPasswordRuleInvalid =
    password.length > 0 &&
    !(
      passwordRules.minLength &&
      passwordRules.hasUppercase &&
      passwordRules.hasLowercase &&
      passwordRules.hasDigit
    );
  const isConfirmMismatch =
    confirmPassword.length > 0 && confirmPassword !== password;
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
      sidePanel={<AuthTravelShowcase variant="register" />}
    >
      <UiverseAuthStyles />
      <form onSubmit={handleSubmit} className="dpv-uiverse-form dpv-uiverse-form-compact" noValidate>
        <p className="dpv-uiverse-title">Đăng ký</p>
        <p className="dpv-uiverse-message">
          Tạo tài khoản DPV ngay để đặt tour và nhận mã xác thực qua Email.
        </p>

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

        <div className="dpv-uiverse-field">
          <label className="dpv-uiverse-label" htmlFor="reg-username">
            <input
              id="reg-username"
              type="text"
              required
              placeholder=" "
              autoComplete="username"
              value={username}
              disabled={isSubmitting}
              aria-invalid={Boolean(fieldErrors.username)}
              onChange={(e) => {
                setUsername(e.target.value);
                clearFieldError("username");
              }}
              className={`dpv-uiverse-input ${fieldErrors.username ? "dpv-uiverse-input-error" : ""}`}
            />
            <span className="dpv-uiverse-span">Tên đăng nhập</span>
          </label>
          {fieldErrors.username ? (
            <p role="alert" className="text-xs font-medium text-red-600">
              {fieldErrors.username}
            </p>
          ) : null}
        </div>

        <div className="dpv-uiverse-field">
          <label className="dpv-uiverse-label" htmlFor="reg-email">
            <input
              id="reg-email"
              type="email"
              required
              placeholder=" "
              autoComplete="email"
              value={email}
              disabled={isSubmitting}
              aria-invalid={Boolean(fieldErrors.email)}
              onChange={(e) => {
                setEmail(e.target.value);
                clearFieldError("email");
              }}
              className={`dpv-uiverse-input ${fieldErrors.email ? "dpv-uiverse-input-error" : ""}`}
            />
            <span className="dpv-uiverse-span">Địa chỉ Email</span>
          </label>
          {fieldErrors.email ? (
            <p role="alert" className="text-xs font-medium text-red-600">
              {fieldErrors.email}
            </p>
          ) : null}
        </div>

        <div className="dpv-uiverse-flex">
          <div className="dpv-uiverse-field">
            <label className="dpv-uiverse-label" htmlFor="reg-password">
              <input
                id="reg-password"
                type={showPassword ? "text" : "password"}
                required
                placeholder=" "
                autoComplete="new-password"
                value={password}
                disabled={isSubmitting}
                aria-invalid={Boolean(fieldErrors.password)}
                onChange={(e) => {
                  setPassword(e.target.value);
                  clearFieldError("password");
                }}
                className={`dpv-uiverse-input dpv-uiverse-input-toggle ${
                  fieldErrors.password || isPasswordRuleInvalid ? "dpv-uiverse-input-error" : ""
                }`}
              />
              <span className="dpv-uiverse-span">
                {isPasswordRuleInvalid ? "Không đáp ứng" : "Mật khẩu"}
              </span>
              <button
                type="button"
                onClick={() => setShowPassword((prev) => !prev)}
                disabled={isSubmitting}
                className="dpv-uiverse-pwd-btn"
                aria-label={showPassword ? "Ẩn mật khẩu" : "Hiện mật khẩu"}
              >
                {showPassword ? "Ẩn" : "Hiện"}
              </button>
            </label>
            {fieldErrors.password ? (
              <p role="alert" className="text-xs font-medium text-red-600">
                {fieldErrors.password}
              </p>
            ) : null}
          </div>

          <div className="dpv-uiverse-field">
            <label className="dpv-uiverse-label" htmlFor="reg-confirm-password">
              <input
                id="reg-confirm-password"
                type={showConfirmPassword ? "text" : "password"}
                required
                placeholder=" "
                autoComplete="new-password"
                value={confirmPassword}
                disabled={isSubmitting}
                aria-invalid={Boolean(fieldErrors.confirmPassword)}
                onChange={(e) => {
                  setConfirmPassword(e.target.value);
                  clearFieldError("confirmPassword");
                }}
                className={`dpv-uiverse-input dpv-uiverse-input-toggle ${
                  fieldErrors.confirmPassword || isConfirmMismatch ? "dpv-uiverse-input-error" : ""
                }`}
              />
              <span className="dpv-uiverse-span">
                {isConfirmMismatch ? "Mật khẩu không khớp" : "Xác nhận mật khẩu"}
              </span>
              <button
                type="button"
                onClick={() => setShowConfirmPassword((prev) => !prev)}
                disabled={isSubmitting}
                className="dpv-uiverse-pwd-btn"
                aria-label={showConfirmPassword ? "Ẩn mật khẩu" : "Hiện mật khẩu"}
              >
                {showConfirmPassword ? "Ẩn" : "Hiện"}
              </button>
            </label>
            {fieldErrors.confirmPassword ? (
              <p role="alert" className="text-xs font-medium text-red-600">
                {fieldErrors.confirmPassword}
              </p>
            ) : null}
          </div>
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
              Tôi đồng ý với{" "}
              <Link
                href="/terms"
                onClick={(e) => e.stopPropagation()}
                className="font-semibold text-blue-600 underline hover:text-blue-700"
              >
                Điều khoản sử dụng
              </Link>{" "}
              dịch vụ và Chính sách bảo mật thông tin của DPV TourDuLich.
            </span>
          </label>
          {fieldErrors.agreedTerms ? (
            <p role="alert" className="mt-1 text-xs font-medium text-red-600">
              {fieldErrors.agreedTerms}
            </p>
          ) : null}
        </div>

        <button type="submit" disabled={isSubmitting} className="dpv-uiverse-submit">
          {isSubmitting ? "Đang gửi mã OTP qua Email..." : "Gửi mã xác thực Email OTP"}
        </button>

        <p className="dpv-uiverse-signin">
          Đã có tài khoản DPV? <Link href="/auth/login">Đăng nhập ngay</Link>
        </p>
      </form>
    </AuthSplitCard>
  );
}
