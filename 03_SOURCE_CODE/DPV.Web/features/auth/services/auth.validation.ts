import type { PasswordRulesStatus } from "../types/auth.types";

export function isValidEmail(email: string): boolean {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim());
}

export function isValidUsername(username: string): boolean {
  const trimmed = username.trim();
  return trimmed.length >= 3 && trimmed.length <= 100 && !/\s/.test(trimmed);
}

export interface UsernameLoginFieldErrors {
  username?: string;
  password?: string;
}

export function validateUsernameLoginFields(
  username: string,
  password: string
): UsernameLoginFieldErrors {
  const errors: UsernameLoginFieldErrors = {};
  const trimmed = username.trim();
  if (!trimmed) {
    errors.username = "Vui lòng nhập tên đăng nhập.";
  } else if (!isValidUsername(trimmed)) {
    errors.username = "Tên đăng nhập phải từ 3 đến 100 ký tự và không chứa khoảng trắng.";
  }

  if (!password) {
    errors.password = "Vui lòng nhập mật khẩu.";
  }

  return errors;
}

export interface OtpRegisterFieldErrors {
  username?: string;
  email?: string;
  password?: string;
  confirmPassword?: string;
  agreedTerms?: string;
}

export function validateOtpRegisterFields(input: {
  username: string;
  email: string;
  password: string;
  confirmPassword: string;
  agreedTerms: boolean;
}): OtpRegisterFieldErrors {
  const errors: OtpRegisterFieldErrors = {};

  const trimmedUsername = input.username.trim();
  if (!trimmedUsername) {
    errors.username = "Vui lòng nhập tên đăng nhập.";
  } else if (!isValidUsername(trimmedUsername)) {
    errors.username = "Tên đăng nhập phải từ 3 đến 100 ký tự và không chứa khoảng trắng.";
  }

  if (!input.email.trim()) {
    errors.email = "Vui lòng nhập địa chỉ Email.";
  } else if (input.email.trim().length > 255 || !isValidEmail(input.email)) {
    errors.email = "Địa chỉ Email chưa đúng định dạng (VD: ten@email.com).";
  }

  const pwd = evaluatePasswordRules(input.password);
  if (!input.password) {
    errors.password = "Vui lòng nhập mật khẩu.";
  } else if (!pwd.isValid) {
    errors.password =
      "Mật khẩu cần tối thiểu 8 ký tự, gồm chữ in hoa, chữ thường và chữ số.";
  }

  if (!input.confirmPassword) {
    errors.confirmPassword = "Vui lòng xác nhận lại mật khẩu.";
  } else if (input.password !== input.confirmPassword) {
    errors.confirmPassword = "Mật khẩu xác nhận không trùng khớp.";
  }

  if (!input.agreedTerms) {
    errors.agreedTerms =
      "Vui lòng xác nhận đồng ý với Điều khoản sử dụng và Chính sách bảo mật.";
  }

  return errors;
}

/**
 * Kiểm tra định dạng số điện thoại liên hệ Việt Nam (9–15 ký tự số, cho phép khoảng trắng/dấu gạch).
 */
export function isValidPhoneVN(phone: string): boolean {
  const digits = phone.replace(/[\s.-]/g, "");
  return /^(\+84|84|0)?[35789]\d{8}$/.test(digits) || /^\d{9,11}$/.test(digits);
}

/**
 * Đánh giá độ mạnh mật khẩu trên giao diện (mô phỏng tiêu chuẩn giao diện;
 * chính sách mật khẩu chính thức sẽ được kiểm tra tại Backend).
 */
export function evaluatePasswordRules(password: string): PasswordRulesStatus {
  const minLength = password.length >= 8;
  const hasUppercase = /[A-Z]/.test(password);
  const hasLowercase = /[a-z]/.test(password);
  const hasDigit = /\d/.test(password);

  const score = (Number(minLength) +
    Number(hasUppercase) +
    Number(hasLowercase) +
    Number(hasDigit)) as 0 | 1 | 2 | 3 | 4;

  const level =
    password.length === 0
      ? "EMPTY"
      : score <= 2
        ? "WEAK"
        : score === 3
          ? "MEDIUM"
          : "STRONG";

  return {
    minLength,
    hasUppercase,
    hasLowercase,
    hasDigit,
    isValid: minLength && hasUppercase && hasLowercase && hasDigit,
    score,
    level,
  };
}

export interface LoginFieldErrors {
  email?: string;
  password?: string;
}

export function validateLoginFields(email: string, password: string): LoginFieldErrors {
  const errors: LoginFieldErrors = {};
  if (!email.trim()) {
    errors.email = "Vui lòng nhập địa chỉ Email đăng nhập.";
  } else if (!isValidEmail(email)) {
    errors.email = "Địa chỉ Email chưa đúng định dạng (VD: ten@dpv.vn).";
  }

  if (!password) {
    errors.password = "Vui lòng nhập mật khẩu.";
  } else if (password.length < 6) {
    errors.password = "Mật khẩu cần tối thiểu 6 ký tự.";
  }
  return errors;
}

export interface RegisterFieldErrors {
  fullName?: string;
  email?: string;
  phone?: string;
  password?: string;
  confirmPassword?: string;
  agreedTerms?: string;
}

export function validateRegisterFields(input: {
  fullName: string;
  email: string;
  phone: string;
  password: string;
  confirmPassword: string;
  agreedTerms: boolean;
}): RegisterFieldErrors {
  const errors: RegisterFieldErrors = {};

  if (input.fullName.trim().length < 2) {
    errors.fullName = "Vui lòng nhập họ và tên đầy đủ (tối thiểu 2 ký tự).";
  }

  if (!input.email.trim()) {
    errors.email = "Vui lòng nhập địa chỉ Email.";
  } else if (!isValidEmail(input.email)) {
    errors.email = "Địa chỉ Email chưa đúng định dạng (VD: ten@email.com).";
  }

  if (!input.phone.trim()) {
    errors.phone = "Vui lòng nhập số điện thoại liên hệ.";
  } else if (!isValidPhoneVN(input.phone)) {
    errors.phone = "Số điện thoại chưa đúng định dạng (VD: 0918 889 922).";
  }

  const pwd = evaluatePasswordRules(input.password);
  if (!input.password) {
    errors.password = "Vui lòng nhập mật khẩu.";
  } else if (!pwd.isValid) {
    errors.password =
      "Mật khẩu cần tối thiểu 8 ký tự, gồm chữ in hoa, chữ thường và chữ số.";
  }

  if (!input.confirmPassword) {
    errors.confirmPassword = "Vui lòng xác nhận lại mật khẩu.";
  } else if (input.password !== input.confirmPassword) {
    errors.confirmPassword = "Mật khẩu xác nhận không trùng khớp.";
  }

  if (!input.agreedTerms) {
    errors.agreedTerms =
      "Vui lòng xác nhận đồng ý với Điều khoản sử dụng và Chính sách bảo mật.";
  }

  return errors;
}

export interface ResetPasswordFieldErrors {
  token?: string;
  newPassword?: string;
  confirmPassword?: string;
}

export function validateResetPasswordFields(input: {
  token: string;
  newPassword: string;
  confirmPassword: string;
}): ResetPasswordFieldErrors {
  const errors: ResetPasswordFieldErrors = {};

  if (!input.token.trim()) {
    errors.token = "Thiếu mã xác minh OTP / Token đặt lại mật khẩu.";
  }

  const pwd = evaluatePasswordRules(input.newPassword);
  if (!input.newPassword) {
    errors.newPassword = "Vui lòng nhập mật khẩu mới.";
  } else if (!pwd.isValid) {
    errors.newPassword =
      "Mật khẩu mới cần tối thiểu 8 ký tự, gồm chữ in hoa, chữ thường và chữ số.";
  }

  if (!input.confirmPassword) {
    errors.confirmPassword = "Vui lòng nhập lại mật khẩu mới.";
  } else if (input.newPassword !== input.confirmPassword) {
    errors.confirmPassword = "Xác nhận mật khẩu mới không trùng khớp.";
  }

  return errors;
}
