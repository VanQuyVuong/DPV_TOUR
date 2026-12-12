import type {
  MockAuthUser,
  OtpValidationResult,
  PasswordRulesStatus,
} from "../types/auth.types";

export const MOCK_OTP_VALID_CODE = "123456";
export const MOCK_OTP_EXPIRED_CODE = "000000";
export const MOCK_OTP_COOLDOWN_SECONDS = 60;

export const DEFAULT_MOCK_CUSTOMER: MockAuthUser = {
  id: "KH-2026-01",
  fullName: "Nguyễn Hoàng Nam",
  initials: "HN",
  email: "hoangnam.dev@gmail.com",
  phone: "0918 889 922",
  role: "KHACH_HANG",
};

export const DEMO_AUTH_STORAGE_KEY = "dpv_web_demo_customer_auth_v1";

export function evaluatePasswordRules(password: string): PasswordRulesStatus {
  const minLength = password.length >= 8;
  const hasUppercase = /[A-Z]/.test(password);
  const hasDigit = /\d/.test(password);
  return {
    minLength,
    hasUppercase,
    hasDigit,
    isValid: minLength && hasUppercase && hasDigit,
  };
}

export function isValidEmail(email: string): boolean {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim());
}

export function validateMockOtpCode(code: string, forceExpired = false): OtpValidationResult {
  const cleaned = code.trim();
  if (forceExpired || cleaned === MOCK_OTP_EXPIRED_CODE) {
    return {
      status: "EXPIRED",
      message: "Mã OTP đã hết hạn (quá hiệu lực 5 phút mô phỏng). Vui lòng bấm Gửi lại mã.",
    };
  }

  if (cleaned === MOCK_OTP_VALID_CODE) {
    return {
      status: "VERIFIED",
      message: "Xác thực Email OTP thành công (mô phỏng).",
    };
  }

  return {
    status: "INVALID",
    message: `Mã OTP không hợp lệ. Vui lòng kiểm tra lại (mã hợp lệ mô phỏng: ${MOCK_OTP_VALID_CODE}).`,
  };
}

export function readStoredMockUser(): MockAuthUser | null {
  if (typeof window === "undefined") return null;
  try {
    const raw = window.sessionStorage.getItem(DEMO_AUTH_STORAGE_KEY);
    if (!raw) return null;
    return JSON.parse(raw) as MockAuthUser;
  } catch {
    return null;
  }
}

export function saveStoredMockUser(user: MockAuthUser | null): void {
  if (typeof window === "undefined") return;
  try {
    if (user) {
      window.sessionStorage.setItem(DEMO_AUTH_STORAGE_KEY, JSON.stringify(user));
    } else {
      window.sessionStorage.removeItem(DEMO_AUTH_STORAGE_KEY);
    }
  } catch {
    // Ignore storage errors in restricted environments
  }
}
