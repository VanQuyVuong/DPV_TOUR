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
              DPV TOUR DU LỊCH
            </span>
            <h1 className="text-3xl font-bold leading-tight">
              Chào mừng bạn quay lại DPV TOUR
            </h1>
            <p className="text-sm text-blue-100 leading-relaxed">
              Đăng nhập bằng tên đăng nhập và mật khẩu của bạn. Hệ thống sẽ tự động đưa bạn đến
              đúng trang làm việc hoặc trang đặt tour phù hợp.
            </p>
          </div>

          <div className="space-y-2.5 pt-8">
            <p className="text-[11px] font-bold uppercase tracking-wider text-blue-100">
              Tiện ích khi đăng nhập
            </p>
            <div className="space-y-2.5">
              <div className="rounded-2xl bg-white/12 px-4 py-3 text-xs leading-relaxed">
                <p className="font-bold text-white">Khách hàng</p>
                <p className="mt-0.5 text-blue-100">
                  Lưu tour yêu thích, đặt chỗ trực tuyến và theo dõi lịch trình chuyến đi của bạn.
                </p>
              </div>
              <div className="rounded-2xl bg-white/12 px-4 py-3 text-xs leading-relaxed">
                <p className="font-bold text-white">Đội ngũ điều hành &amp; Hướng dẫn viên</p>
                <p className="mt-0.5 text-blue-100">
                  Truy cập nhanh công việc quản trị, phê duyệt tour và lịch dẫn đoàn được phân công.
                </p>
              </div>
            </div>
          </div>
        </>
      }
    >
      <div className="max-w-md mx-auto space-y-5">
        <div>
          <h2 className="text-2xl font-bold text-slate-900">Đăng nhập hệ thống DPV</h2>
          <p className="mt-1 text-sm text-slate-500">
            Nhập tên đăng nhập và mật khẩu để tiếp tục.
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
              Ghi nhớ tên đăng nhập
            </label>
          </div>

          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-60 disabled:cursor-not-allowed transition-colors cursor-pointer"
          >
            {isSubmitting ? "Đang đăng nhập..." : "Đăng nhập"}
          </button>
        </form>

        <p className="text-center text-sm text-slate-600">
          Chưa có tài khoản Khách hàng?{" "}
          <Link href="/auth/register" className="font-bold text-blue-700 hover:underline">
            Đăng ký ngay →
          </Link>
        </p>
      </div>
    </AuthSplitCard>
  );
}
