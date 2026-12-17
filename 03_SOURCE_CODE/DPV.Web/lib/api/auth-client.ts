export type OfficialRoleCode =
  | "ADMIN"
  | "QUAN_LY_TONG"
  | "TRUONG_BAN"
  | "HDV"
  | "KHACH_HANG";

export const OFFICIAL_ROLE_CODES: readonly OfficialRoleCode[] = [
  "ADMIN",
  "QUAN_LY_TONG",
  "TRUONG_BAN",
  "HDV",
  "KHACH_HANG",
] as const;

export const OFFICIAL_ROLE_ROUTES: Record<OfficialRoleCode, string> = {
  ADMIN: "/role/admin",
  QUAN_LY_TONG: "/role/quan-ly-tong",
  TRUONG_BAN: "/role/truong-ban",
  HDV: "/role/hdv",
  KHACH_HANG: "/role/khach-hang",
};

export const OFFICIAL_ROLE_LABELS: Record<OfficialRoleCode, string> = {
  ADMIN: "Quản trị viên",
  QUAN_LY_TONG: "Quản lý tổng",
  TRUONG_BAN: "Trưởng ban",
  HDV: "Hướng dẫn viên",
  KHACH_HANG: "Khách hàng",
};

const OFFICIAL_ROLE_WORKSPACE_ENDPOINTS: Record<OfficialRoleCode, string> = {
  ADMIN: "/api/v1/workspaces/admin",
  QUAN_LY_TONG: "/api/v1/workspaces/quan-ly-tong",
  TRUONG_BAN: "/api/v1/workspaces/truong-ban",
  HDV: "/api/v1/workspaces/hdv",
  KHACH_HANG: "/api/v1/workspaces/khach-hang",
};

export function isOfficialRoleCode(role: string): role is OfficialRoleCode {
  return (OFFICIAL_ROLE_CODES as readonly string[]).includes(role);
}

export function getValidOfficialRoles(roles: readonly string[] | undefined): OfficialRoleCode[] {
  if (!roles || roles.length === 0) {
    return [];
  }

  const seen = new Set<OfficialRoleCode>();
  const valid: OfficialRoleCode[] = [];
  for (const role of roles) {
    if (isOfficialRoleCode(role) && !seen.has(role)) {
      seen.add(role);
      valid.push(role);
    }
  }
  return valid;
}

export interface ApiErrorPayload {
  type?: string;
  title?: string;
  status?: number;
  code?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
  lockedUntilUtc?: string;
  retryAfterSeconds?: number;
}

export class AuthApiError extends Error {
  public readonly status: number;
  public readonly code: string;
  public readonly fieldErrors?: Record<string, string[]>;
  public readonly lockedUntilUtc?: string;
  public readonly retryAfterSeconds?: number;

  constructor(
    status: number,
    code: string,
    message: string,
    options?: {
      fieldErrors?: Record<string, string[]>;
      lockedUntilUtc?: string;
      retryAfterSeconds?: number;
    }
  ) {
    super(message);
    this.name = "AuthApiError";
    this.status = status;
    this.code = code;
    this.fieldErrors = options?.fieldErrors;
    this.lockedUntilUtc = options?.lockedUntilUtc;
    this.retryAfterSeconds = options?.retryAfterSeconds;
  }
}

export interface RequestRegisterOtpResponse {
  email: string;
  otpExpiresInSeconds: number;
  resendAfterSeconds: number;
  registrationExpiresAtUtc: string;
  message: string;
}

export interface VerifyRegisterOtpResponse {
  accountId: string;
  username: string;
  email: string;
  roles: string[];
  status: string;
  emailVerified: boolean;
  message: string;
}

export interface ResendRegisterOtpResponse {
  email: string;
  otpExpiresInSeconds: number;
  resendAfterSeconds: number;
  remainingResends?: number;
  message: string;
}

export interface AuthenticatedUserResponse {
  accountId: string;
  username: string;
  email: string;
  roles: string[];
  status: string;
  emailVerified: boolean;
}

export interface LoginResponse {
  accessToken: string;
  tokenType: string;
  expiresInSeconds: number;
  user: AuthenticatedUserResponse;
}

export interface CurrentUserResponse {
  accountId: string;
  username: string;
  email: string;
  roles: string[];
  status: string;
  emailVerified: boolean;
  lastLoginAtUtc?: string | null;
}

export interface RoleWorkspaceAccessResponse {
  roleCode: OfficialRoleCode;
  roleDisplayName: string;
  accountId: string;
  username: string;
  activeRoles: string[];
}

const DEFAULT_API_BASE_URL = "http://localhost:5078";

export function getApiBaseUrl(): string {
  const configured = process.env.NEXT_PUBLIC_API_BASE_URL?.trim();
  if (!configured) {
    return DEFAULT_API_BASE_URL;
  }
  return configured.replace(/\/+$/, "");
}

export async function apiRequest<T>(
  path: string,
  options: {
    method: "GET" | "POST" | "PUT" | "PATCH" | "DELETE";
    body?: unknown;
    accessToken?: string;
  }
): Promise<T> {
  const headers: Record<string, string> = {
    Accept: "application/json",
  };

  if (options.body !== undefined) {
    headers["Content-Type"] = "application/json";
  }

  if (options.accessToken) {
    headers.Authorization = `Bearer ${options.accessToken}`;
  }

  let response: Response;
  try {
    response = await fetch(`${getApiBaseUrl()}${path}`, {
      method: options.method,
      headers,
      body: options.body !== undefined ? JSON.stringify(options.body) : undefined,
      cache: "no-store",
    });
  } catch {
    throw new AuthApiError(
      0,
      "NETWORK_ERROR",
      "Không thể kết nối tới máy chủ Backend. Vui lòng kiểm tra DPV_BACKEND đang chạy."
    );
  }

  const text = await response.text();
  let parsed: unknown = null;
  if (text) {
    try {
      parsed = JSON.parse(text);
    } catch {
      parsed = null;
    }
  }

  if (!response.ok) {
    const errPayload = (parsed ?? {}) as ApiErrorPayload;
    const retryHeader = response.headers.get("Retry-After");
    const retryFromHeader = retryHeader ? Number.parseInt(retryHeader, 10) : undefined;
    const retryAfterSeconds =
      errPayload.retryAfterSeconds ??
      (retryFromHeader && !Number.isNaN(retryFromHeader) ? retryFromHeader : undefined);

    const fallbackMessage =
      response.status === 401
        ? "Phiên đăng nhập không hợp lệ hoặc đã hết hạn."
        : response.status === 403
          ? "Bạn không có quyền truy cập tài nguyên này."
          : "Yêu cầu không thành công. Vui lòng thử lại.";

    throw new AuthApiError(
      response.status,
      errPayload.code || `HTTP_${response.status}`,
      errPayload.title || fallbackMessage,
      {
        fieldErrors: errPayload.errors,
        lockedUntilUtc: errPayload.lockedUntilUtc,
        retryAfterSeconds,
      }
    );
  }

  return parsed as T;
}

export function requestRegisterOtp(input: {
  username: string;
  email: string;
  password: string;
}): Promise<RequestRegisterOtpResponse> {
  return apiRequest<RequestRegisterOtpResponse>("/api/v1/auth/register/request-otp", {
    method: "POST",
    body: {
      username: input.username.trim(),
      email: input.email.trim(),
      password: input.password,
    },
  });
}

export function verifyRegisterOtp(input: {
  email: string;
  otp: string;
}): Promise<VerifyRegisterOtpResponse> {
  return apiRequest<VerifyRegisterOtpResponse>("/api/v1/auth/register/verify-otp", {
    method: "POST",
    body: {
      email: input.email.trim(),
      otp: input.otp.trim(),
    },
  });
}

export function resendRegisterOtp(input: { email: string }): Promise<ResendRegisterOtpResponse> {
  return apiRequest<ResendRegisterOtpResponse>("/api/v1/auth/register/resend-otp", {
    method: "POST",
    body: {
      email: input.email.trim(),
    },
  });
}

export function loginWithUsername(input: {
  username: string;
  password: string;
}): Promise<LoginResponse> {
  return apiRequest<LoginResponse>("/api/v1/auth/login", {
    method: "POST",
    body: {
      username: input.username.trim(),
      password: input.password,
    },
  });
}

export function fetchCurrentUser(accessToken: string): Promise<CurrentUserResponse> {
  return apiRequest<CurrentUserResponse>("/api/v1/auth/me", {
    method: "GET",
    accessToken,
  });
}

export function fetchRoleWorkspaceAccess(
  roleCode: OfficialRoleCode,
  accessToken: string
): Promise<RoleWorkspaceAccessResponse> {
  return apiRequest<RoleWorkspaceAccessResponse>(OFFICIAL_ROLE_WORKSPACE_ENDPOINTS[roleCode], {
    method: "GET",
    accessToken,
  });
}

// Client storage keys (never store plaintext passwords).
const ACCESS_TOKEN_KEY = "dpv_auth_access_token";
const PENDING_REGISTER_EMAIL_KEY = "dpv_auth_pending_register_email";
const REMEMBERED_USERNAME_KEY = "dpv_auth_remembered_username";

export function getStoredAccessToken(): string | null {
  if (typeof window === "undefined") return null;
  try {
    return window.sessionStorage.getItem(ACCESS_TOKEN_KEY);
  } catch {
    return null;
  }
}

export function setStoredAccessToken(token: string | null): void {
  if (typeof window === "undefined") return;
  try {
    if (!token) {
      window.sessionStorage.removeItem(ACCESS_TOKEN_KEY);
    } else {
      window.sessionStorage.setItem(ACCESS_TOKEN_KEY, token);
    }
  } catch {
    // Ignore storage restriction errors.
  }
}

export function clearAuthSession(): void {
  setStoredAccessToken(null);
}

export function getPendingRegisterEmail(): string {
  if (typeof window === "undefined") return "";
  try {
    return window.sessionStorage.getItem(PENDING_REGISTER_EMAIL_KEY) ?? "";
  } catch {
    return "";
  }
}

export function setPendingRegisterEmail(email: string | null): void {
  if (typeof window === "undefined") return;
  try {
    if (!email) {
      window.sessionStorage.removeItem(PENDING_REGISTER_EMAIL_KEY);
    } else {
      window.sessionStorage.setItem(PENDING_REGISTER_EMAIL_KEY, email.trim().toLowerCase());
    }
  } catch {
    // Ignore storage restriction errors.
  }
}

export function getRememberedUsername(): string {
  if (typeof window === "undefined") return "";
  try {
    return window.localStorage.getItem(REMEMBERED_USERNAME_KEY) ?? "";
  } catch {
    return "";
  }
}

export function setRememberedUsername(username: string | null): void {
  if (typeof window === "undefined") return;
  try {
    if (!username) {
      window.localStorage.removeItem(REMEMBERED_USERNAME_KEY);
    } else {
      window.localStorage.setItem(REMEMBERED_USERNAME_KEY, username.trim());
    }
  } catch {
    // Ignore storage restriction errors.
  }
}
