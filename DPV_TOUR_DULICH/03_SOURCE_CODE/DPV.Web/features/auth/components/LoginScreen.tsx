"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useState, type FormEvent } from "react";
import { DEFAULT_MOCK_CUSTOMER, saveStoredMockUser } from "../services/auth.mock";

export function LoginScreen() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const nextUrl = searchParams.get("next") || "/customer/home";

  const [identifier, setIdentifier] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [rememberMe, setRememberMe] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");
  const [successMessage, setSuccessMessage] = useState("");

  const fillDemoCustomer = () => {
    setIdentifier(DEFAULT_MOCK_CUSTOMER.email);
    setPassword("DpvTour2026");
    setErrorMessage("");
  };

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    setErrorMessage("");
    setSuccessMessage("");

    if (!identifier.trim()) {
      setErrorMessage("Vui lòng nhập Email hoặc Số điện thoại đăng nhập.");
      return;
    }

    if (password.length < 6) {
      setErrorMessage("Mật khẩu phải có tối thiểu 6 ký tự.");
      return;
    }

    if (password === "sai123") {
      setErrorMessage("Email/SĐT hoặc mật khẩu không chính xác (trạng thái lỗi mô phỏng).");
      return;
    }

    setIsSubmitting(true);
    window.setTimeout(() => {
      const user = identifier.trim().toLowerCase() === DEFAULT_MOCK_CUSTOMER.email
        ? DEFAULT_MOCK_CUSTOMER
        : {
            ...DEFAULT_MOCK_CUSTOMER,
            email: identifier.includes("@") ? identifier.trim() : DEFAULT_MOCK_CUSTOMER.email,
            phone: identifier.includes("@") ? DEFAULT_MOCK_CUSTOMER.phone : identifier.trim(),
          };
      saveStoredMockUser(user);
      setIsSubmitting(false);
      setSuccessMessage(`Đăng nhập mô phỏng thành công với tài khoản ${user.fullName}. Đang chuyển trang...`);
      router.push(nextUrl.startsWith("/") ? nextUrl : "/customer/home");
    }, 350);
  };

  return (
    <div className="rounded-3xl border border-slate-200 bg-white shadow-sm overflow-hidden grid grid-cols-1 lg:grid-cols-12">
      {/* Left Brand Showcase */}
      <div className="hidden lg:flex lg:col-span-5 flex-col justify-between bg-gradient-to-br from-blue-700 via-blue-600 to-cyan-600 p-8 text-white">
        <div className="space-y-4">
          <span className="inline-flex items-center rounded-full bg-white/15 px-3 py-1 text-xs font-semibold">
            Trải nghiệm du lịch DPV Tour
          </span>
          <h1 className="text-3xl font-bold leading-tight">
            Khám phá hành trình, kết nối trải nghiệm
          </h1>
          <p className="text-sm text-blue-100 leading-relaxed">
            Đăng nhập để quản lý đơn đặt Tour, theo dõi lịch khởi hành và nhận thông tin cập nhật tức thì cho chuyến đi
            của bạn.
          </p>
        </div>

        <div className="space-y-3 pt-8">
          <div className="grid grid-cols-2 gap-3">
            <div className="rounded-2xl bg-white/15 backdrop-blur-xs p-3.5">
              <p className="text-lg font-bold">Minh bạch</p>
              <p className="text-xs text-blue-100 mt-0.5">Tách bạch Tour &amp; Đợt khởi hành</p>
            </div>
            <div className="rounded-2xl bg-white/15 backdrop-blur-xs p-3.5">
              <p className="text-lg font-bold">An tâm</p>
              <p className="text-xs text-blue-100 mt-0.5">Theo dõi trạng thái đơn rõ ràng</p>
            </div>
          </div>
          <p className="text-xs text-blue-100">Hỗ trợ khách hàng 24/7 • Hotline 1900 6868</p>
        </div>
      </div>

      {/* Right Login Form */}
      <div className="lg:col-span-7 p-6 sm:p-8 lg:p-10">
        <div className="max-w-md mx-auto space-y-6">
          <div>
            <span className="inline-flex rounded-full bg-blue-50 border border-blue-100 px-3 py-1 text-xs font-bold text-blue-700">
              KHÁCH HÀNG • DPVWEBAUTHDangNhap
            </span>
            <h2 className="mt-2.5 text-2xl font-bold text-slate-900">Đăng nhập DPV</h2>
            <p className="mt-1 text-sm text-slate-500">
              Chào mừng bạn quay trở lại, tiếp tục theo dõi và đặt hành trình yêu thích.
            </p>
          </div>

          {errorMessage ? (
            <div
              role="alert"
              className="rounded-xl border border-red-200 bg-red-50 px-3.5 py-2.5 text-xs font-semibold text-red-800"
            >
              Lỗi đăng nhập: {errorMessage}
            </div>
          ) : null}

          {successMessage ? (
            <div
              role="status"
              className="rounded-xl border border-emerald-200 bg-emerald-50 px-3.5 py-2.5 text-xs font-semibold text-emerald-800"
            >
              {successMessage}
            </div>
          ) : null}

          <form onSubmit={handleSubmit} className="space-y-4">
            <div>
              <label htmlFor="login-identifier" className="block text-xs font-bold text-slate-700">
                Email hoặc Số điện thoại <span className="text-red-600">*</span>
              </label>
              <input
                id="login-identifier"
                type="text"
                value={identifier}
                onChange={(e) => setIdentifier(e.target.value)}
                placeholder="vidu@email.com hoặc 0918 889 922"
                className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
              />
            </div>

            <div>
              <div className="flex items-center justify-between gap-2">
                <label htmlFor="login-password" className="block text-xs font-bold text-slate-700">
                  Mật khẩu <span className="text-red-600">*</span>
                </label>
                <Link href="/auth/forgot-password" className="text-xs font-semibold text-blue-700 hover:underline">
                  Quên mật khẩu?
                </Link>
              </div>
              <div className="relative mt-1.5">
                <input
                  id="login-password"
                  type={showPassword ? "text" : "password"}
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  placeholder="Nhập mật khẩu của bạn"
                  className="w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 pr-16 text-sm text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
                />
                <button
                  type="button"
                  onClick={() => setShowPassword((prev) => !prev)}
                  className="absolute right-2.5 top-1/2 -translate-y-1/2 rounded-lg px-2 py-1 text-xs font-semibold text-slate-600 hover:bg-slate-200/70"
                >
                  {showPassword ? "Ẩn" : "Hiện"}
                </button>
              </div>
            </div>

            <label className="flex items-center gap-2 text-xs text-slate-600 cursor-pointer">
              <input
                type="checkbox"
                checked={rememberMe}
                onChange={(e) => setRememberMe(e.target.checked)}
                className="h-4 w-4 rounded border-slate-300 text-blue-600"
              />
              Ghi nhớ phiên đăng nhập trên trình duyệt này
            </label>

            <button
              type="submit"
              disabled={isSubmitting}
              className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-60 disabled:cursor-not-allowed transition-colors"
            >
              {isSubmitting ? "Đang xác thực (Mô phỏng)..." : "Đăng nhập ngay"}
            </button>
          </form>

          {/* Demo Customer Quick Fill */}
          <div className="rounded-2xl border border-slate-200 bg-slate-50 p-3.5 space-y-2">
            <div className="flex items-center justify-between gap-2">
              <p className="text-[11px] font-bold text-slate-500 uppercase">Tài khoản thử nghiệm UI Template</p>
              <span className="text-[11px] text-slate-400">Không kết nối Auth thật</span>
            </div>
            <div className="flex flex-wrap gap-2">
              <button
                type="button"
                onClick={fillDemoCustomer}
                className="rounded-lg border border-blue-200 bg-white px-3 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-50"
              >
                Điền Khách hàng mẫu ({DEFAULT_MOCK_CUSTOMER.fullName})
              </button>
              <button
                type="button"
                onClick={() => {
                  setIdentifier(DEFAULT_MOCK_CUSTOMER.email);
                  setPassword("sai123");
                }}
                className="rounded-lg border border-red-200 bg-white px-3 py-1.5 text-xs font-semibold text-red-700 hover:bg-red-50"
              >
                Thử trạng thái sai mật khẩu
              </button>
            </div>
          </div>

          <p className="text-center text-sm text-slate-600">
            Chưa có tài khoản DPV?{" "}
            <Link href="/auth/register" className="font-bold text-blue-700 hover:underline">
              Đăng ký ngay →
            </Link>
          </p>
        </div>
      </div>
    </div>
  );
}
