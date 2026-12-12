"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useState, type FormEvent } from "react";
import {
  DESKTOP_ONLY_DEMO_ACCOUNTS,
  WEB_DEMO_ACCOUNTS,
  readRememberedEmail,
  saveRememberedEmail,
  saveStoredMockUser,
  simulateWebLogin,
} from "../services/auth.mock";
import { validateLoginFields, type LoginFieldErrors } from "../services/auth.validation";
import { AuthAlertBanner, AuthSplitCard } from "./AuthCard";
import { FormField } from "./FormField";
import { PasswordInput } from "./PasswordInput";

export function LoginScreen() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const nextParam = searchParams.get("next");

  const [email, setEmail] = useState(() => readRememberedEmail());
  const [password, setPassword] = useState("");
  const [rememberAccount, setRememberAccount] = useState(true);
  const [simulateError, setSimulateError] = useState(false);
  const [fieldErrors, setFieldErrors] = useState<LoginFieldErrors>({});
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");
  const [desktopNotice, setDesktopNotice] = useState<{
    roleLabel: string;
    fullName: string;
    message: string;
  } | null>(null);
  const [successMessage, setSuccessMessage] = useState("");

  const handleSelectDemoEmail = (selectedEmail: string) => {
    setEmail(selectedEmail);
    setSimulateError(false);
    setFieldErrors((prev) => ({ ...prev, email: undefined }));
    setErrorMessage("");
    setDesktopNotice(null);
  };

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    setErrorMessage("");
    setDesktopNotice(null);
    setSuccessMessage("");

    const errors = validateLoginFields(email, password);
    setFieldErrors(errors);
    if (errors.email || errors.password) {
      return;
    }

    setIsSubmitting(true);
    window.setTimeout(() => {
      const outcome = simulateWebLogin({
        email,
        simulateInvalid: simulateError,
        preferredNext: nextParam,
      });

      setIsSubmitting(false);

      if (outcome.status === "INVALID_CREDENTIALS") {
        setErrorMessage(outcome.message);
        return;
      }

      if (outcome.status === "DESKTOP_ONLY_ROLE") {
        setDesktopNotice({
          roleLabel: outcome.roleLabel,
          fullName: outcome.fullName,
          message: outcome.message,
        });
        return;
      }

      // Chỉ lưu thông tin phiên không nhạy cảm và email ghi nhớ (không lưu mật khẩu)
      saveRememberedEmail(rememberAccount ? outcome.user.email : null);
      saveStoredMockUser(outcome.user);
      setPassword("");
      setSuccessMessage(outcome.message);

      window.setTimeout(() => {
        router.push(outcome.targetRoute);
      }, 350);
    }, 350);
  };

  return (
    <AuthSplitCard
      sidePosition="left"
      sidePanel={
        <>
          <div className="space-y-4">
            <span className="inline-flex items-center rounded-full bg-white/15 px-3 py-1 text-xs font-semibold">
              Shared Auth • Nền tảng Web DPV
            </span>
            <h1 className="text-3xl font-bold leading-tight">
              Một cổng đăng nhập, phân luồng đúng theo vai trò
            </h1>
            <p className="text-sm text-blue-100 leading-relaxed">
              Đăng nhập dùng chung trên Web cho Khách hàng, Hướng dẫn viên và Trưởng ban. Hệ thống tự động
              điều hướng tới đúng khu vực làm việc theo quyền hạn sau khi xác thực.
            </p>
          </div>

          <div className="space-y-2.5 pt-8">
            <p className="text-[11px] font-bold uppercase tracking-wider text-blue-100">
              Định tuyến vai trò Web hiện hành
            </p>
            <div className="space-y-2">
              {WEB_DEMO_ACCOUNTS.map((acc) => (
                <div key={acc.id} className="rounded-2xl bg-white/12 backdrop-blur-xs px-3.5 py-2.5">
                  <div className="flex items-center justify-between gap-2 text-xs font-bold">
                    <span>{acc.roleLabel}</span>
                    <span className="font-mono text-[11px] text-cyan-200">{acc.targetRoute}</span>
                  </div>
                  <p className="text-[11px] text-blue-100 mt-0.5">{acc.description}</p>
                </div>
              ))}
            </div>
            <p className="text-[11px] text-blue-100/90 pt-1">
              ADMIN &amp; QUAN_LY_TONG đăng nhập trên ứng dụng nội bộ DPV Desktop (WPF).
            </p>
          </div>
        </>
      }
    >
      <div className="max-w-md mx-auto space-y-5">
        <div>
          <span className="inline-flex rounded-full bg-blue-50 border border-blue-100 px-3 py-1 text-[11px] font-bold text-blue-700 font-mono">
            DPVWEBAuthDangNhap • WEB SHARED AUTH
          </span>
          <h2 className="mt-2.5 text-2xl font-bold text-slate-900">Đăng nhập hệ thống DPV</h2>
          <p className="mt-1 text-sm text-slate-500">
            Nhập Email và mật khẩu để truy cập đúng khu vực theo vai trò của bạn.
          </p>
        </div>

        {errorMessage ? (
          <AuthAlertBanner tone="ERROR" title="Đăng nhập không thành công" message={errorMessage} />
        ) : null}

        {desktopNotice ? (
          <AuthAlertBanner
            tone="WARNING"
            title={`Tài khoản nội bộ Desktop: ${desktopNotice.fullName} (${desktopNotice.roleLabel})`}
            message={desktopNotice.message}
          >
            <p className="text-[11px] text-amber-800">
              Gợi ý: Chạy project WPF tại <code className="font-mono">03_SOURCE_CODE/DPV.Desktop</code> để
              đăng nhập bằng giao diện <code className="font-mono">DPVDESKAuthDangNhap</code>.
            </p>
          </AuthAlertBanner>
        ) : null}

        {successMessage ? (
          <AuthAlertBanner tone="SUCCESS" title="Xác thực mô phỏng thành công" message={successMessage} />
        ) : null}

        <form onSubmit={handleSubmit} className="space-y-4" noValidate>
          <FormField id="login-email" label="Địa chỉ Email" required error={fieldErrors.email}>
            <input
              id="login-email"
              type="email"
              autoComplete="email"
              value={email}
              disabled={isSubmitting}
              aria-invalid={Boolean(fieldErrors.email)}
              onChange={(e) => {
                setEmail(e.target.value);
                if (fieldErrors.email) setFieldErrors((prev) => ({ ...prev, email: undefined }));
              }}
              placeholder="vidu@dpv.vn"
              className={`w-full rounded-xl border px-3.5 py-2.5 text-sm text-slate-900 placeholder:text-slate-400 focus:bg-white focus:outline-none disabled:opacity-60 ${
                fieldErrors.email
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
            rightSlot={
              <Link href="/auth/forgot-password" className="text-xs font-semibold text-blue-700 hover:underline">
                Quên mật khẩu?
              </Link>
            }
          >
            <PasswordInput
              id="login-password"
              value={password}
              onChange={(val) => {
                setPassword(val);
                if (fieldErrors.password) setFieldErrors((prev) => ({ ...prev, password: undefined }));
              }}
              placeholder="Nhập mật khẩu của bạn"
              autoComplete="current-password"
              disabled={isSubmitting}
              hasError={Boolean(fieldErrors.password)}
            />
          </FormField>

          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2">
            <label className="flex items-center gap-2 text-xs text-slate-600 cursor-pointer">
              <input
                type="checkbox"
                checked={rememberAccount}
                disabled={isSubmitting}
                onChange={(e) => setRememberAccount(e.target.checked)}
                className="h-4 w-4 rounded border-slate-300 text-blue-600"
              />
              Ghi nhớ Email đăng nhập (không lưu mật khẩu)
            </label>
          </div>

          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-60 disabled:cursor-not-allowed transition-colors cursor-pointer"
          >
            {isSubmitting ? "Đang xác thực vai trò (Mô phỏng)..." : "Đăng nhập"}
          </button>
        </form>

        {/* Role Routing Demo Selector (no plaintext password stored) */}
        <div className="rounded-2xl border border-slate-200 bg-slate-50 p-3.5 space-y-2.5">
          <div className="flex flex-wrap items-center justify-between gap-1">
            <p className="text-[11px] font-bold text-slate-600 uppercase">
              Chọn nhanh Email theo vai trò (Mock Data)
            </p>
            <span className="text-[11px] text-slate-400">API tham chiếu: POST /api/auth/login</span>
          </div>

          <div className="flex flex-wrap gap-1.5">
            {WEB_DEMO_ACCOUNTS.map((acc) => (
              <button
                key={acc.id}
                type="button"
                onClick={() => handleSelectDemoEmail(acc.email)}
                className="rounded-lg border border-blue-200 bg-white px-2.5 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-50 cursor-pointer"
              >
                {acc.roleLabel}
              </button>
            ))}
            {DESKTOP_ONLY_DEMO_ACCOUNTS.map((acc) => (
              <button
                key={acc.role}
                type="button"
                onClick={() => handleSelectDemoEmail(acc.email)}
                className="rounded-lg border border-amber-200 bg-white px-2.5 py-1.5 text-xs font-semibold text-amber-800 hover:bg-amber-50 cursor-pointer"
              >
                {acc.role} (Desktop)
              </button>
            ))}
          </div>

          <div className="flex items-center justify-between gap-2 pt-1 border-t border-slate-200/70">
            <label className="flex items-center gap-2 text-[11px] text-slate-600 cursor-pointer">
              <input
                type="checkbox"
                checked={simulateError}
                onChange={(e) => setSimulateError(e.target.checked)}
                className="h-3.5 w-3.5 rounded border-slate-300 text-red-600"
              />
              Mô phỏng phản hồi sai thông tin đăng nhập
            </label>
          </div>
          <p className="text-[11px] text-slate-500 leading-relaxed">
            Nhập bất kỳ mật khẩu ≥ 6 ký tự để thử điều hướng. Giao diện không lưu mật khẩu dạng văn bản
            trong Mock Data hoặc trình duyệt.
          </p>
        </div>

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
