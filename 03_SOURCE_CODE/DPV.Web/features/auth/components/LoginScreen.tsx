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
import { FormField } from "./FormField";
import { PasswordInput } from "./PasswordInput";

export function LoginScreen() {
  const router = useRouter();

  const [username, setUsername] = useState(() => getRememberedUsername());
  const [password, setPassword] = useState("");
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
      sidePanel={
        <>
          <div className="space-y-4">
            <span className="inline-flex items-center rounded-full bg-white/15 px-3 py-1 text-xs font-semibold">
              DPV TOUR • Xác thực thật (MongoDB + JWT)
            </span>
            <h1 className="text-3xl font-bold leading-tight">
              Đăng nhập &amp; phân luồng theo vai trò chính thức
            </h1>
            <p className="text-sm text-blue-100 leading-relaxed">
              Sử dụng tên đăng nhập (ten_dang_nhap) và mật khẩu. Sau khi đăng nhập, hệ thống gọi{" "}
              <code className="font-mono">/api/v1/auth/me</code> để xác định vai trò thực tế từ
              MongoDB và điều hướng đến đúng không gian vai trò được Backend bảo vệ.
            </p>
          </div>

          <div className="space-y-2.5 pt-8">
            <p className="text-[11px] font-bold uppercase tracking-wider text-blue-100">
              5 vai trò chính thức trong Schema V2
            </p>
            <div className="space-y-2">
              {(
                Object.entries(OFFICIAL_ROLE_ROUTES) as Array<
                  [keyof typeof OFFICIAL_ROLE_ROUTES, string]
                >
              ).map(([roleCode, route]) => (
                <div
                  key={roleCode}
                  className="rounded-2xl bg-white/12 backdrop-blur-xs px-3.5 py-2 text-xs flex items-center justify-between gap-2"
                >
                  <span className="font-bold">
                    {roleCode} — {OFFICIAL_ROLE_LABELS[roleCode]}
                  </span>
                  <span className="font-mono text-[11px] text-cyan-200">{route}</span>
                </div>
              ))}
            </div>
          </div>
        </>
      }
    >
      <div className="max-w-md mx-auto space-y-5">
        <div>
          <span className="inline-flex rounded-full bg-blue-50 border border-blue-100 px-3 py-1 text-[11px] font-bold text-blue-700 font-mono">
            DPVWEBAuthDangNhap • ĐĂNG NHẬP
          </span>
          <h2 className="mt-2.5 text-2xl font-bold text-slate-900">Đăng nhập hệ thống DPV</h2>
          <p className="mt-1 text-sm text-slate-500">
            Nhập tên đăng nhập và mật khẩu để truy cập đúng vai trò được phân quyền.
          </p>
        </div>

        {errorMessage ? (
          <AuthAlertBanner tone="ERROR" title="Đăng nhập không thành công" message={errorMessage} />
        ) : null}

        {successMessage ? (
          <AuthAlertBanner tone="SUCCESS" title="Xác thực thành công" message={successMessage} />
        ) : null}

        <form onSubmit={handleSubmit} className="space-y-4" noValidate>
          <FormField
            id="login-username"
            label="Tên đăng nhập"
            required
            error={fieldErrors.username}
          >
            <input
              id="login-username"
              type="text"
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
              placeholder="Nhập tên đăng nhập (VD: khachhang01)"
              className={`w-full rounded-xl border px-3.5 py-2.5 text-sm text-slate-900 placeholder:text-slate-400 focus:bg-white focus:outline-none disabled:opacity-60 ${
                fieldErrors.username
                  ? "border-red-300 bg-red-50/40 focus:border-red-500"
                  : "border-slate-200 bg-slate-50 focus:border-blue-500"
              }`}
            />
          </FormField>

          <FormField
            id="login-password"
            label="Mật khẩu"
            required
            error={fieldErrors.password}
          >
            <PasswordInput
              id="login-password"
              value={password}
              onChange={(val) => {
                setPassword(val);
                if (fieldErrors.password) {
                  setFieldErrors((prev) => ({ ...prev, password: undefined }));
                }
                if (errorMessage) setErrorMessage("");
              }}
              placeholder="Nhập mật khẩu của bạn"
              autoComplete="current-password"
              disabled={isSubmitting}
              hasError={Boolean(fieldErrors.password)}
            />
          </FormField>

          <div className="flex items-center justify-between gap-2">
            <label className="flex items-center gap-2 text-xs text-slate-600 cursor-pointer">
              <input
                type="checkbox"
                checked={rememberUsername}
                disabled={isSubmitting}
                onChange={(e) => setRememberUsername(e.target.checked)}
                className="h-4 w-4 rounded border-slate-300 text-blue-600"
              />
              Ghi nhớ tên đăng nhập (không lưu mật khẩu)
            </label>
          </div>

          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-60 disabled:cursor-not-allowed transition-colors cursor-pointer"
          >
            {isSubmitting ? "Đang xác thực với Backend..." : "Đăng nhập"}
          </button>
        </form>

        <p className="text-center text-sm text-slate-600">
          Chưa có tài khoản Khách hàng?{" "}
          <Link href="/auth/register" className="font-bold text-blue-700 hover:underline">
            Đăng ký ngay →
          </Link>
        </p>

        <p className="text-[11px] text-slate-400 text-center">
          API thực tế: <code className="font-mono">POST /api/v1/auth/login</code> &amp;{" "}
          <code className="font-mono">GET /api/v1/auth/me</code>
        </p>
      </div>
    </AuthSplitCard>
  );
}
