import { AuthApiError, getApiBaseUrl, getStoredAccessToken } from "@/lib/api/auth-client";
import type {
  BookingDto,
  BookingInvoiceDto,
  CustomerProfileDto,
  PagedResult,
  PaymentTransactionDto,
  PublicDepartureCardDto,
  PublicDepartureDetailDto,
  PublicDepartureDto,
  PublicTourDto,
  WishlistItemDto,
} from "../types/customer-api.types";

async function request<T>(
  path: string,
  options: { method: "GET" | "POST" | "PUT" | "DELETE"; body?: unknown; auth?: boolean }
): Promise<T> {
  const headers: Record<string, string> = { Accept: "application/json" };
  if (options.body !== undefined) headers["Content-Type"] = "application/json";
  if (options.auth) {
    const token = getStoredAccessToken();
    if (token) headers.Authorization = `Bearer ${token}`;
  }

  let res: Response;
  try {
    res = await fetch(`${getApiBaseUrl()}${path}`, {
      method: options.method,
      headers,
      body: options.body !== undefined ? JSON.stringify(options.body) : undefined,
      cache: "no-store",
    });
  } catch {
    throw new AuthApiError(0, "NETWORK_ERROR", "Không thể kết nối tới Backend DPV.");
  }

  if (res.status === 204) return undefined as T;

  const text = await res.text();
  let parsed: unknown = null;
  if (text) {
    try {
      parsed = JSON.parse(text);
    } catch {
      parsed = null;
    }
  }

  if (!res.ok) {
    const err = (parsed ?? {}) as {
      code?: string;
      title?: string;
      detail?: string;
      message?: string;
      errors?: Record<string, string[]>;
      error?: { code?: string; title?: string; detail?: string; message?: string };
    };
    const nested = err.error;
    const validationMessage = err.errors ? Object.values(err.errors).flat().join(" ") : "";
    throw new AuthApiError(
      res.status,
      err.code || nested?.code || `HTTP_${res.status}`,
      err.title || err.detail || err.message || nested?.title || nested?.detail || nested?.message ||
        validationMessage || `Backend từ chối yêu cầu (HTTP ${res.status}).`
    );
  }

  return parsed as T;
}

export function fetchPublicToursApi(params: {
  search?: string;
  tourTypeId?: string;
  minPrice?: number;
  maxPrice?: number;
  page?: number;
  pageSize?: number;
}): Promise<PagedResult<PublicTourDto>> {
  const qs = new URLSearchParams();
  if (params.search?.trim()) qs.set("search", params.search.trim());
  if (params.tourTypeId?.trim()) qs.set("tourTypeId", params.tourTypeId.trim());
  if (params.minPrice !== undefined) qs.set("minPrice", String(params.minPrice));
  if (params.maxPrice !== undefined) qs.set("maxPrice", String(params.maxPrice));
  if (params.page) qs.set("page", String(params.page));
  if (params.pageSize) qs.set("pageSize", String(params.pageSize));
  const suffix = qs.toString() ? `?${qs.toString()}` : "";
  return request<PagedResult<PublicTourDto>>(`/api/v1/tours${suffix}`, { method: "GET" });
}

export function fetchPublicTourDetailApi(tourId: string): Promise<PublicTourDto> {
  return request<PublicTourDto>(`/api/v1/tours/${encodeURIComponent(tourId)}`, { method: "GET" });
}

export function fetchPublicTourDeparturesApi(tourId: string): Promise<PublicDepartureDto[]> {
  return request<PublicDepartureDto[]>(
    `/api/v1/tours/${encodeURIComponent(tourId)}/departures`,
    { method: "GET" }
  );
}

export function fetchPublicDeparturesApi(params: {
  search?: string;
  tourTypeId?: string;
  minPrice?: number;
  maxPrice?: number;
  fromDate?: string;
  toDate?: string;
  page?: number;
  pageSize?: number;
}): Promise<PagedResult<PublicDepartureCardDto>> {
  const qs = new URLSearchParams();
  if (params.search?.trim()) qs.set("search", params.search.trim());
  if (params.tourTypeId?.trim()) qs.set("tourTypeId", params.tourTypeId.trim());
  if (params.minPrice !== undefined) qs.set("minPrice", String(params.minPrice));
  if (params.maxPrice !== undefined) qs.set("maxPrice", String(params.maxPrice));
  if (params.fromDate?.trim()) qs.set("fromDate", params.fromDate.trim());
  if (params.toDate?.trim()) qs.set("toDate", params.toDate.trim());
  if (params.page) qs.set("page", String(params.page));
  if (params.pageSize) qs.set("pageSize", String(params.pageSize));
  const suffix = qs.toString() ? `?${qs.toString()}` : "";
  return request<PagedResult<PublicDepartureCardDto>>(`/api/v1/departures/public${suffix}`, {
    method: "GET",
  });
}

export function fetchPublicDepartureDetailApi(
  departureId: string
): Promise<PublicDepartureDetailDto> {
  return request<PublicDepartureDetailDto>(
    `/api/v1/departures/public/${encodeURIComponent(departureId)}`,
    { method: "GET" }
  );
}

export function fetchWishlistApi(): Promise<WishlistItemDto[]> {
  return request<WishlistItemDto[]>("/api/v1/customer/wishlist", { method: "GET", auth: true });
}

export function addWishlistApi(tourId: string): Promise<WishlistItemDto> {
  return request<WishlistItemDto>(`/api/v1/customer/wishlist/${encodeURIComponent(tourId)}`, {
    method: "POST",
    auth: true,
  });
}

export function removeWishlistApi(tourId: string): Promise<void> {
  return request<void>(`/api/v1/customer/wishlist/${encodeURIComponent(tourId)}`, {
    method: "DELETE",
    auth: true,
  });
}

export function fetchCustomerProfileApi(): Promise<CustomerProfileDto> {
  return request<CustomerProfileDto>("/api/v1/customer/profile", { method: "GET", auth: true });
}

export function updateCustomerProfileApi(input: {
  fullName: string;
  dateOfBirthUtc?: string | null;
  gender?: string | null;
  phone?: string | null;
  address?: string | null;
  nationality?: string | null;
}): Promise<CustomerProfileDto> {
  return request<CustomerProfileDto>("/api/v1/customer/profile", {
    method: "PUT",
    body: input,
    auth: true,
  });
}

export function createBookingApi(input: {
  departureId: string;
  note?: string;
  passengers: Array<{
    fullName: string;
    passengerType: "NGUOI_LON" | "TRE_EM" | "EM_BE";
    dateOfBirthUtc?: string | null;
    gender?: string | null;
    nationality?: string | null;
    documentNumber?: string | null;
    isContactPerson: boolean;
    phone?: string | null;
    email?: string | null;
    note?: string | null;
  }>;
}): Promise<BookingDto> {
  return request<BookingDto>("/api/v1/bookings", { method: "POST", body: input, auth: true });
}

export function fetchMyBookingsApi(): Promise<BookingDto[]> {
  return request<BookingDto[]>("/api/v1/bookings", { method: "GET", auth: true });
}

export function fetchMyBookingDetailApi(bookingId: string): Promise<BookingDto> {
  return request<BookingDto>(`/api/v1/bookings/${encodeURIComponent(bookingId)}`, {
    method: "GET",
    auth: true,
  });
}

export function simulateBookingPaymentApi(
  bookingId: string,
  input: { paymentMethod: string; outcome: "THANH_CONG" | "THAT_BAI"; idempotencyKey: string }
): Promise<PaymentTransactionDto> {
  return request<PaymentTransactionDto>(
    `/api/v1/bookings/${encodeURIComponent(bookingId)}/payments/simulate`,
    { method: "POST", body: input, auth: true }
  );
}

export function fetchBookingInvoiceApi(bookingId: string): Promise<BookingInvoiceDto> {
  return request<BookingInvoiceDto>(
    `/api/v1/bookings/${encodeURIComponent(bookingId)}/invoice`,
    { method: "GET", auth: true }
  );
}

export interface BookingCancellationPreviewDto {
  bookingId: string;
  bookingCode: string;
  currentStatus: string;
  paymentStatus: string;
  departureStartUtc: string;
  canCancel: boolean;
  hoursBeforeDeparture: number;
  feePercent: number;
  refundPercent: number;
  totalAmount: number;
  feeAmount: number;
  refundAmount: number;
  tierLabel: string;
  reasonIfBlocked?: string | null;
}

export interface CancelMyBookingResultDto {
  bookingId: string;
  bookingCode: string;
  newStatus: string;
  paymentStatus: string;
  feePercent: number;
  refundPercent: number;
  feeAmount: number;
  refundAmount: number;
  cancelledAtUtc: string;
  reason: string;
  tierLabel: string;
}

export function fetchBookingCancellationPreviewApi(
  bookingId: string
): Promise<BookingCancellationPreviewDto> {
  return request<BookingCancellationPreviewDto>(
    `/api/v1/bookings/${encodeURIComponent(bookingId)}/cancellation-preview`,
    { method: "GET", auth: true }
  );
}

export function cancelMyBookingApi(
  bookingId: string,
  reason: string
): Promise<CancelMyBookingResultDto> {
  return request<CancelMyBookingResultDto>(
    `/api/v1/bookings/${encodeURIComponent(bookingId)}/cancel`,
    { method: "POST", body: { reason }, auth: true }
  );
}

export function formatVnd(amount: number): string {
  return `${Math.round(amount).toLocaleString("vi-VN")} ₫`;
}
