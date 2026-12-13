import type {
  DesktopOnlyRoleAccount,
  MockAuthUser,
  OtpPurpose,
  OtpValidationResult,
  PendingOtpSession,
  WebLoginOutcome,
  WebRoleDemoAccount,
  WebSupportedRole,
} from "../types/auth.types";
import { evaluatePasswordRules, isValidEmail, isValidPhoneVN } from "./auth.validation";

// Re-export giữ tương thích ngược cho CustomerContext / CustomerBookingScreen
export { evaluatePasswordRules, isValidEmail, isValidPhoneVN };

/** Các hằng số OTP mô phỏng (giá trị chính thức sẽ do Backend & cấu hình hệ thống quy định) */
export const MOCK_OTP_LENGTH = 6;
export const MOCK_OTP_VALID_CODE = "123456";
export const MOCK_OTP_EXPIRED_CODE = "000000";
export const MOCK_OTP_COOLDOWN_SECONDS = 60;
export const MOCK_OTP_TTL_MINUTES = 5;

export const DEMO_AUTH_STORAGE_KEY = "dpv_web_demo_customer_auth_v1";
export const DEMO_REMEMBER_EMAIL_KEY = "dpv_web_demo_auth_remember_email_v1";
export const DEMO_PENDING_OTP_KEY = "dpv_web_demo_auth_pending_otp_v1";

/** Tài khoản khách hàng mặc định — tương thích ngược với CustomerContext */
export const DEFAULT_MOCK_CUSTOMER: MockAuthUser = {
  id: "KH-2026-01",
  fullName: "Nguyễn Hoàng Nam",
  initials: "HN",
  email: "hoangnam.dev@gmail.com",
  phone: "0918 889 922",
  role: "KHACH_HANG",
};

/**
 * Danh sách hồ sơ mô phỏng cho 3 vai trò hoạt động trên Web.
 * TUYỆT ĐỐI KHÔNG lưu mật khẩu văn bản trong Mock Data.
 */
export const WEB_DEMO_ACCOUNTS: WebRoleDemoAccount[] = [
  {
    id: "KH-2026-01",
    fullName: "Nguyễn Hoàng Nam",
    initials: "HN",
    email: "hoangnam.dev@gmail.com",
    phone: "0918 889 922",
    role: "KHACH_HANG",
    roleLabel: "Khách hàng",
    targetRoute: "/customer/home",
    description: "Khám phá Tour, đặt chỗ và theo dõi đơn đặt trực tuyến.",
  },
  {
    id: "HDV-2026-01",
    fullName: "Nguyễn Tuấn Anh",
    initials: "TA",
    email: "tuananh.hdv@dpv.vn",
    phone: "0905 442 188",
    role: "HDV",
    roleLabel: "Hướng dẫn viên",
    targetRoute: "/guide/dashboard",
    description: "Xem Tour được phân công, cập nhật tiến độ và báo cáo sự cố.",
  },
  {
    id: "TB-2026-01",
    fullName: "Trần Minh Tuấn",
    initials: "MT",
    email: "minhtuan.tb@dpv.vn",
    phone: "0912 778 304",
    role: "TRUONG_BAN",
    roleLabel: "Trưởng ban",
    departmentName: "Ban Nội địa & Biển đảo",
    targetRoute: "/department-head/dashboard",
    description: "Quản lý nhân sự, HDV, Tour và đợt khởi hành thuộc phạm vi ban.",
  },
];

/** Các vai trò nội bộ chỉ sử dụng trên ứng dụng WPF Desktop */
export const DESKTOP_ONLY_DEMO_ACCOUNTS: DesktopOnlyRoleAccount[] = [
  {
    email: "admin@dpv.vn",
    fullName: "Nguyễn Quốc Bảo",
    role: "ADMIN",
    roleLabel: "Quản trị hệ thống (ADMIN)",
  },
  {
    email: "manager@dpv.vn",
    fullName: "Lê Thị Lan Anh",
    role: "QUAN_LY_TONG",
    roleLabel: "Quản lý tổng (QUAN_LY_TONG)",
  },
];

export function getDefaultRouteForWebRole(role: WebSupportedRole): string {
  switch (role) {
    case "HDV":
      return "/guide/dashboard";
    case "TRUONG_BAN":
      return "/department-head/dashboard";
    case "KHACH_HANG":
    default:
      return "/customer/home";
  }
}

export function getRoleDisplayLabel(role: MockAuthUser["role"]): string {
  switch (role) {
    case "KHACH_HANG":
      return "Khách hàng";
    case "HDV":
      return "Hướng dẫn viên";
    case "TRUONG_BAN":
      return "Trưởng ban";
    case "QUAN_LY_TONG":
      return "Quản lý tổng";
    case "ADMIN":
      return "Quản trị hệ thống";
  }
}

/**
 * Mô phỏng đăng nhập Web (không xác thực mật khẩu thật, không lưu mật khẩu).
 * Tự động phân luồng điều hướng đúng theo vai trò hoặc hiển thị thông báo nền tảng Desktop.
 */
export function simulateWebLogin(params: {
  email: string;
  simulateInvalid?: boolean;
  preferredNext?: string | null;
}): WebLoginOutcome {
  if (params.simulateInvalid) {
    return {
      status: "INVALID_CREDENTIALS",
      message: "Email hoặc mật khẩu không chính xác (trạng thái lỗi đăng nhập mô phỏng).",
    };
  }

  const normalized = params.email.trim().toLowerCase();

  // Nhận diện tài khoản nội bộ Desktop-only để tránh điều hướng tới route Web giả
  const desktopAccount = DESKTOP_ONLY_DEMO_ACCOUNTS.find(
    (acc) => acc.email.toLowerCase() === normalized
  );
  if (desktopAccount) {
    return {
      status: "DESKTOP_ONLY_ROLE",
      role: desktopAccount.role,
      roleLabel: desktopAccount.roleLabel,
      fullName: desktopAccount.fullName,
      message: `Tài khoản ${desktopAccount.roleLabel} chỉ sử dụng trên ứng dụng DPV Desktop (WPF) nội bộ và không có Dashboard Web. Vui lòng mở ứng dụng DPV Desktop để đăng nhập.`,
    };
  }

  // Khớp 1 trong 3 vai trò Web
  const matchedWebAccount = WEB_DEMO_ACCOUNTS.find(
    (acc) => acc.email.toLowerCase() === normalized
  );

  if (matchedWebAccount) {
    const user: MockAuthUser = {
      id: matchedWebAccount.id,
      fullName: matchedWebAccount.fullName,
      initials: matchedWebAccount.initials,
      email: matchedWebAccount.email,
      phone: matchedWebAccount.phone,
      role: matchedWebAccount.role,
      departmentName: matchedWebAccount.departmentName,
    };
    const safeNext =
      matchedWebAccount.role === "KHACH_HANG" &&
      params.preferredNext &&
      params.preferredNext.startsWith("/customer")
        ? params.preferredNext
        : matchedWebAccount.targetRoute;

    return {
      status: "AUTHENTICATED",
      user,
      targetRoute: safeNext,
      roleLabel: matchedWebAccount.roleLabel,
      message: `Đăng nhập mô phỏng thành công (${matchedWebAccount.roleLabel}: ${user.fullName}). Đang chuyển tới ${safeNext}...`,
    };
  }

  // Email bất kỳ hợp lệ khác → mặc định mô phỏng phiên Khách hàng
  const inferredName = normalized.split("@")[0].replace(/[._-]+/g, " ");
  const displayName = inferredName
    .split(" ")
    .filter(Boolean)
    .map((word) => word[0].toUpperCase() + word.slice(1))
    .join(" ");

  const fallbackUser: MockAuthUser = {
    ...DEFAULT_MOCK_CUSTOMER,
    fullName: displayName || DEFAULT_MOCK_CUSTOMER.fullName,
    initials: (displayName || "KH").slice(0, 2).toUpperCase(),
    email: params.email.trim(),
    role: "KHACH_HANG",
  };

  const targetRoute =
    params.preferredNext && params.preferredNext.startsWith("/customer")
      ? params.preferredNext
      : "/customer/home";

  return {
    status: "AUTHENTICATED",
    user: fallbackUser,
    targetRoute,
    roleLabel: "Khách hàng",
    message: `Đăng nhập mô phỏng thành công (Khách hàng: ${fallbackUser.fullName}). Đang chuyển trang...`,
  };
}

export function generateMockResetToken(email: string): string {
  const prefix = email
    .trim()
    .replace(/[^a-zA-Z0-9]/g, "")
    .slice(0, 4)
    .toUpperCase();
  return `DPV-RST-${prefix || "USER"}-2026-MOCK`;
}

export function validateMockOtpCode(
  code: string,
  forceExpired = false,
  purpose: OtpPurpose = "REGISTER_EMAIL",
  email = ""
): OtpValidationResult {
  const cleaned = code.trim();
  const contextLabel =
    purpose === "RESET_PASSWORD" ? "đặt lại mật khẩu" : "xác minh email đăng ký";

  if (forceExpired || cleaned === MOCK_OTP_EXPIRED_CODE) {
    return {
      status: "EXPIRED",
      message: `Mã OTP ${contextLabel} đã hết hạn (giá trị mô phỏng: hiệu lực ${MOCK_OTP_TTL_MINUTES} phút). Vui lòng bấm Gửi lại mã.`,
    };
  }

  if (cleaned === MOCK_OTP_VALID_CODE) {
    return {
      status: "VERIFIED",
      message: `Xác thực OTP ${contextLabel} thành công (mô phỏng).`,
      mockResetToken:
        purpose === "RESET_PASSWORD" ? generateMockResetToken(email) : undefined,
    };
  }

  return {
    status: "INVALID",
    message: `Mã OTP ${contextLabel} không hợp lệ. Vui lòng kiểm tra lại (mã hợp lệ mô phỏng: ${MOCK_OTP_VALID_CODE}).`,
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
    // Bỏ qua lỗi bộ nhớ phiên trên môi trường hạn chế
  }
}

export function readRememberedEmail(): string {
  if (typeof window === "undefined") return "";
  try {
    return window.localStorage.getItem(DEMO_REMEMBER_EMAIL_KEY) ?? "";
  } catch {
    return "";
  }
}

export function saveRememberedEmail(email: string | null): void {
  if (typeof window === "undefined") return;
  try {
    if (email && email.trim()) {
      window.localStorage.setItem(DEMO_REMEMBER_EMAIL_KEY, email.trim());
    } else {
      window.localStorage.removeItem(DEMO_REMEMBER_EMAIL_KEY);
    }
  } catch {
    // Bỏ qua lỗi lưu trữ cục bộ
  }
}

export function savePendingOtpSession(session: PendingOtpSession | null): void {
  if (typeof window === "undefined") return;
  try {
    if (session) {
      window.sessionStorage.setItem(DEMO_PENDING_OTP_KEY, JSON.stringify(session));
    } else {
      window.sessionStorage.removeItem(DEMO_PENDING_OTP_KEY);
    }
  } catch {
    // Bỏ qua lỗi lưu trữ
  }
}

export function readPendingOtpSession(expectedPurpose?: OtpPurpose): PendingOtpSession | null {
  if (typeof window === "undefined") return null;
  try {
    const raw = window.sessionStorage.getItem(DEMO_PENDING_OTP_KEY);
    if (!raw) return null;
    const parsed = JSON.parse(raw) as PendingOtpSession;
    if (expectedPurpose && parsed.purpose !== expectedPurpose) return null;
    return parsed;
  } catch {
    return null;
  }
}
