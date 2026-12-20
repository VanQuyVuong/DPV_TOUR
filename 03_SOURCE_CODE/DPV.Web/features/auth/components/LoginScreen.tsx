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
  OFFICIAL_ROLE_LABELS,
  OFFICIAL_ROLE_ROUTES,
  clearAuthSession,
  fetchCurrentUser,
  getRememberedUsername,
  getValidOfficialRoles,
  loginWithUsername,
  setRememberedUsername,
  setStoredAccessToken,
} from "@/lib/api/auth-client";
import {
  validateUsernameLoginFields,
  type UsernameLoginFieldErrors,
} from "../services/auth.validation";
import { AuthAlertBanner, AuthSplitCard } from "./AuthCard";
import { AuthTravelShowcase } from "./AuthTravelShowcase";
import { UiverseAuthStyles } from "./UiverseAuthStyles";

export function LoginScreen() {
  const router = useRouter();

  const [username, setUsername] = useState(() => getRememberedUsername());
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [rememberUsername, setRememberUsername] = useState(true);
  const [fieldErrors, setFieldErrors] = useState<UsernameLoginFieldErrors>({});
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");
  const [successMessage, setSuccessMessage] = useState("");

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setErrorMessage("");
    setSuccessMessage("");

    const errors = validateUsernameLoginFields(username, password);
    setFieldErrors(errors);
    if (errors.username || errors.password) {
      return;
    }

    setIsSubmitting(true);
    try {
      const loginResult = await loginWithUsername({ username, password });
      setStoredAccessToken(loginResult.accessToken);

      // Gọi GET /api/v1/auth/me để lấy vai trò thực tế do Backend xác thực từ MongoDB.
      const currentUser = await fetchCurrentUser(loginResult.accessToken);
      const validRoles = getValidOfficialRoles(currentUser.roles);

      if (validRoles.length === 0) {
        clearAuthSession();
        setErrorMessage(
          "Tài khoản hiện không có vai trò hợp lệ trong hệ thống. Vui lòng liên hệ quản trị viên."
        );
        return;
      }

      setRememberedUsername(rememberUsername ? currentUser.username : null);
      setPassword("");

      if (validRoles.length === 1) {
        const role = validRoles[0];
        setSuccessMessage(
          `Đăng nhập thành công (${currentUser.username} — ${OFFICIAL_ROLE_LABELS[role]}). Đang chuyển hướng...`
        );
        router.push(OFFICIAL_ROLE_ROUTES[role]);
        return;
      }

      setSuccessMessage(
        `Đăng nhập thành công (${currentUser.username}). Vui lòng chọn vai trò làm việc...`
      );
      router.push("/role/select");
    } catch (err) {
      clearAuthSession();
      if (err instanceof AuthApiError) {
        if (err.fieldErrors) {
          setFieldErrors((prev) => ({
            ...prev,
            username: err.fieldErrors?.username?.[0] ?? prev.username,
            password: err.fieldErrors?.password?.[0] ?? prev.password,
          }));
        }

        if (err.code === "ACCOUNT_LOCKED" && err.lockedUntilUtc) {
          const unlockAt = new Date(err.lockedUntilUtc).toLocaleString("vi-VN");
          setErrorMessage(`${err.message} (Mở khóa lúc: ${unlockAt})`);
        } else {
          setErrorMessage(err.message);
        }
      } else {
        setErrorMessage("Đăng nhập thất bại. Vui lòng thử lại sau.");
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <AuthSplitCard
      sidePosition="left"
      sidePanel={<AuthTravelShowcase variant="login" />}
    >
      <UiverseAuthStyles />
      <form onSubmit={handleSubmit} className="dpv-uiverse-form" noValidate>
        <p className="dpv-uiverse-title">Đăng nhập</p>
        <p className="dpv-uiverse-message">
          Đăng nhập hệ thống DPV để tiếp tục trải nghiệm và quản lý hành trình.
        </p>

        {errorMessage ? (
          <AuthAlertBanner tone="ERROR" title="Đăng nhập không thành công" message={errorMessage} />
        ) : null}

        {successMessage ? (
          <AuthAlertBanner tone="SUCCESS" title="Xác thực thành công" message={successMessage} />
        ) : null}

        <div className="dpv-uiverse-field">
          <label className="dpv-uiverse-label" htmlFor="login-username">
            <input
              id="login-username"
              type="text"
              required
              placeholder=" "
              autoComplete="username"
              value={username}
              disabled={isSubmitting}
              aria-invalid={Boolean(fieldErrors.username)}
              onChange={(e) => {
                setUsername(e.target.value);
                if (fieldErrors.username) {
                  setFieldErrors((prev) => ({ ...prev, username: undefined }));
                }
                if (errorMessage) setErrorMessage("");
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
          <label className="dpv-uiverse-label" htmlFor="login-password">
            <input
              id="login-password"
              type={showPassword ? "text" : "password"}
              required
              placeholder=" "
              autoComplete="current-password"
              value={password}
              disabled={isSubmitting}
              aria-invalid={Boolean(fieldErrors.password)}
              onChange={(e) => {
                setPassword(e.target.value);
                if (fieldErrors.password) {
                  setFieldErrors((prev) => ({ ...prev, password: undefined }));
                }
                if (errorMessage) setErrorMessage("");
              }}
              className={`dpv-uiverse-input dpv-uiverse-input-toggle ${
                fieldErrors.password ? "dpv-uiverse-input-error" : ""
              }`}
            />
            <span className="dpv-uiverse-span">Mật khẩu</span>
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

        <div className="flex items-center justify-between gap-2 pt-1">
          <label className="flex items-center gap-2 text-xs text-slate-600 cursor-pointer">
            <input
              type="checkbox"
              checked={rememberUsername}
              disabled={isSubmitting}
              onChange={(e) => setRememberUsername(e.target.checked)}
              className="h-4 w-4 rounded border-slate-300 text-blue-600"
            />
            Ghi nhớ tên đăng nhập
          </label>
        </div>

        <button type="submit" disabled={isSubmitting} className="dpv-uiverse-submit">
          {isSubmitting ? "Đang đăng nhập..." : "Đăng nhập"}
        </button>

        <p className="dpv-uiverse-signin">
          Chưa có tài khoản Khách hàng?{" "}
          <Link href="/auth/register">Đăng ký ngay</Link>
        </p>
      </form>
    </AuthSplitCard>
  );
}
