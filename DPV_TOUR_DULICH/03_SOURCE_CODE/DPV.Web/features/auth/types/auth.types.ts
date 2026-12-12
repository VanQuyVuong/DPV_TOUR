export type AuthRole = "KHACH_HANG" | "HDV" | "TRUONG_BAN" | "QUAN_LY_TONG" | "ADMIN";

export type WebSupportedRole = "KHACH_HANG" | "HDV" | "TRUONG_BAN";

/** Ngữ cảnh OTP tách biệt hoàn toàn giữa Đăng ký và Đặt lại mật khẩu */
export type OtpPurpose = "REGISTER_EMAIL" | "RESET_PASSWORD";

export type OtpVerificationStatus = "IDLE" | "SENT" | "VERIFIED" | "INVALID" | "EXPIRED";

export type PasswordStrengthLevel = "EMPTY" | "WEAK" | "MEDIUM" | "STRONG";

/**
 * Thông tin phiên người dùng mô phỏng trên Web.
 * TUYỆT ĐỐI KHÔNG chứa mật khẩu dạng văn bản.
 */
export interface MockAuthUser {
  id: string;
  fullName: string;
  initials: string;
  email: string;
  phone: string;
  role: AuthRole;
  departmentName?: string;
}

export interface WebRoleDemoAccount extends MockAuthUser {
  role: WebSupportedRole;
  roleLabel: string;
  targetRoute: string;
  description: string;
}

export interface DesktopOnlyRoleAccount {
  email: string;
  fullName: string;
  role: "ADMIN" | "QUAN_LY_TONG";
  roleLabel: string;
}

export interface OtpValidationResult {
  status: "VERIFIED" | "INVALID" | "EXPIRED";
  message: string;
  mockResetToken?: string;
}

/** Trạng thái phiên OTP tạm thời giữa các màn hình Auth (không lưu mật khẩu) */
export interface PendingOtpSession {
  email: string;
  purpose: OtpPurpose;
  fullName?: string;
  phone?: string;
  verifiedAt?: string;
  verifiedToken?: string;
}

export interface PasswordRulesStatus {
  minLength: boolean;
  hasUppercase: boolean;
  hasLowercase: boolean;
  hasDigit: boolean;
  isValid: boolean;
  score: 0 | 1 | 2 | 3 | 4;
  level: PasswordStrengthLevel;
}

export type WebLoginOutcome =
  | {
      status: "AUTHENTICATED";
      user: MockAuthUser;
      targetRoute: string;
      roleLabel: string;
      message: string;
    }
  | {
      status: "DESKTOP_ONLY_ROLE";
      role: "ADMIN" | "QUAN_LY_TONG";
      roleLabel: string;
      fullName: string;
      message: string;
    }
  | {
      status: "INVALID_CREDENTIALS";
      message: string;
    };

/**
 * Hợp đồng tham chiếu API (chỉ dùng để đồng bộ cấu trúc tích hợp Backend về sau,
 * không gọi API thật trong giai đoạn Frontend Template).
 *
 * API hiện có theo UX/UI Master Spec:
 * - POST /api/auth/login
 * - POST /api/auth/register
 * - POST /api/auth/forgot-password
 * - POST /api/auth/reset-password
 *
 * Lưu ý: Các API gửi/xác thực Email OTP bổ sung cần thống nhất chính thức với Backend.
 */
export interface LoginApiRequestRef {
  email: string;
  matKhau: string;
}

export interface RegisterApiRequestRef {
  hoTen: string;
  email: string;
  soDienThoai: string;
  matKhau: string;
}

export interface ForgotPasswordApiRequestRef {
  email: string;
}

export interface ResetPasswordApiRequestRef {
  token: string;
  matKhauMoi: string;
}
