import type { TourImageItemDto } from "@/lib/media/tour-media";

export type TourStatusCode =
  | "NHAP"
  | "CHO_DUYET"
  | "DA_DUYET"
  | "TU_CHOI"
  | "CONG_KHAI"
  | "NGUNG_BAN";

export type DepartureStatusCode =
  | "MOI_TAO"
  | "MO_DANG_KY"
  | "DA_DAY"
  | "DONG_DANG_KY"
  | "DA_KHOI_HANH"
  | "DANG_DI"
  | "DA_HOAN_THANH"
  | "DA_HUY";

export interface AssignedDepartment {
  departmentId: string;
  code: string;
  name: string;
}

export interface TourReviewSummary {
  tourId: string;
  code: string;
  name: string;
  departmentId: string;
  departmentName: string;
  tourTypeName: string;
  days: number;
  nights: number;
  adultPrice: number;
  createdByName: string;
  createdAtUtc: string;
  status: string;
  activeDepartureCount: number;
}

export interface PagedDepartmentToursResponse {
  items: TourReviewSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface DepartmentDepartureSummary {
  departureId: string;
  code: string;
  tourId: string;
  tourCode: string;
  tourName: string;
  startDateUtc: string;
  endDateUtc: string;
  capacity: number;
  bookedSeats: number;
  availableSeats: number;
  status: string;
  bookingCount: number;
  guestCount: number;
}

export interface PagedDepartmentDeparturesResponse {
  items: DepartmentDepartureSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface DepartmentHeadDashboardResponse {
  departments: AssignedDepartment[];
  tourCountsByStatus: Record<string, number>;
  pendingReviewCount: number;
  pendingReviews: TourReviewSummary[];
  upcomingDepartures: DepartmentDepartureSummary[];
  seatsBooked: number;
  seatsCapacity: number;
}

export interface TourPlaceDetail {
  placeId: string;
  placeName: string;
  provinceName: string | null;
  order: number;
  note: string | null;
}

export interface TourDepartureBrief {
  departureId: string;
  code: string;
  startDateUtc: string;
  endDateUtc: string;
  maxCapacity: number;
  bookedSeats: number;
  adultPrice: number;
  status: string;
}

export interface TourReviewHistoryItem {
  auditLogId: string;
  action: string;
  actorName: string | null;
  previousStatus: string | null;
  newStatus: string | null;
  reason: string | null;
  occurredAtUtc: string;
}

export interface TourLastReview {
  reviewerName: string | null;
  reviewedAtUtc: string | null;
  rejectionReason: string | null;
}

export interface TourReviewDetailResponse {
  tourId: string;
  code: string;
  name: string;
  shortDescription: string | null;
  description: string | null;
  days: number;
  nights: number;
  adultPrice: number;
  childPrice: number | null;
  infantPrice: number | null;
  minGuests: number;
  maxGuests: number | null;
  departmentId: string;
  departmentName: string;
  tourTypeId: string;
  tourTypeName: string;
  status: string;
  coverImageUrl?: string | null;
  images?: TourImageItemDto[] | null;
  createdByStaffId: string;
  createdByName: string;
  createdAtUtc: string;
  lastReview: TourLastReview;
  places: TourPlaceDetail[];
  departuresSummary: TourDepartureBrief[];
  reviewHistory: TourReviewHistoryItem[];
  allowedActions: string[];
}

export interface TourReviewActionResponse {
  tourId: string;
  code: string;
  previousStatus: string;
  status: string;
  reviewerName: string;
  reviewedAtUtc: string;
  reason: string | null;
  auditLogId: string;
  message: string;
}
