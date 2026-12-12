export interface MockAuthUser {
  id: string;
  fullName: string;
  initials: string;
  email: string;
  phone: string;
  role: "KHACH_HANG";
}

export type OtpVerificationStatus = "IDLE" | "SENT" | "VERIFIED" | "INVALID" | "EXPIRED";

export interface OtpValidationResult {
  status: "VERIFIED" | "INVALID" | "EXPIRED";
  message: string;
}

export interface PasswordRulesStatus {
  minLength: boolean;
  hasUppercase: boolean;
  hasDigit: boolean;
  isValid: boolean;
}
