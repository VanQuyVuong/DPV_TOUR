export type CustomerTone = "INFO" | "SUCCESS" | "WARNING" | "ERROR" | "TEAL" | "NEUTRAL";

/** Bộ state chuẩn của BOOKING (độc lập hoàn toàn với PaymentStatus) */
export type BookingStatus =
  | "CHO_THANH_TOAN"
  | "DA_THANH_TOAN"
  | "DA_XAC_NHAN"
  | "HOAN_THANH"
  | "DA_HUY"
  | "HET_HAN";

/** Bộ state chuẩn của THANH_TOAN (không dùng CHUA_THANH_TOAN hay HOAN_TIEN) */
export type PaymentStatus = "CHO_THANH_TOAN" | "DANG_XU_LY" | "THANH_CONG" | "THAT_BAI";

export type PaymentMethodCode =
  | "VNPAY_QR"
  | "MOMO"
  | "ZALOPAY"
  | "BANK_TRANSFER"
  | "MOCK_SANDBOX";

export type DepartureSaleStatus = "MO_DANG_KY" | "DA_DAY" | "DONG_DANG_KY";

export type TourCategoryName =
  | "Tour Trong Nước"
  | "Tour Biển Đảo"
  | "Tour Khám Phá & Trekking"
  | "Tour Quốc Tế";

export interface TourItineraryDay {
  dayNumber: number;
  title: string;
  meals: string;
  attractions: string[];
  details: { time: string; title: string; description: string }[];
}

export interface TourCancellationPolicyRow {
  windowLabel: string;
  feeNote: string;
  refundNote: string;
}

export interface TourReviewItem {
  id: string;
  authorName: string;
  dateLabel: string;
  rating: number;
  comment: string;
}

/** Entity TOUR — sản phẩm / nội dung Tour (tách biệt với DOT_KHOI_HANH) */
export interface TourProduct {
  id: string;
  code: string;
  name: string;
  country: string;
  province: string;
  destinations: string[];
  category: TourCategoryName;
  durationLabel: string;
  days: number;
  nights: number;
  departureCity: string;
  transportLabel: string;
  hotelLabel: string;
  rating: number;
  reviewCount: number;
  isFeatured: boolean;
  badgeText?: string;
  visualGradient: string;
  visualAccentLabel: string;
  summary: string;
  highlights: string[];
  itinerary: TourItineraryDay[];
  includedServices: string[];
  excludedServices: string[];
  cancellationPolicies: TourCancellationPolicyRow[];
  reviews: TourReviewItem[];
  publishStatus: "CONG_KHAI";
}

/** Entity DOT_KHOI_HANH — lịch khởi hành cụ thể của một TOUR */
export interface TourDeparture {
  id: string;
  code: string;
  tourId: string;
  startDate: string;
  endDate: string;
  startDateIso: string;
  meetingTime: string;
  meetingPoint: string;
  adultPrice: number;
  childPrice: number;
  infantPrice: number;
  totalSeats: number;
  remainingSeats: number;
  status: DepartureSaleStatus;
}

export interface BookingPassenger {
  id: string;
  fullName: string;
  passengerType: "NGUOI_LON" | "TRE_EM" | "EM_BE";
  gender: "Nam" | "Nữ" | "Khác";
  dateOfBirth: string;
  idNumber: string;
  note?: string;
}

export interface BookingHistoryEvent {
  id: string;
  timestamp: string;
  title: string;
  detail: string;
}

export interface CustomerBooking {
  id: string;
  bookingCode: string;
  customerId: string;
  tourId: string;
  tourCode: string;
  tourName: string;
  tourDuration: string;
  tourGradient: string;
  departureId: string;
  departureCode: string;
  startDate: string;
  endDate: string;
  meetingTime: string;
  meetingPoint: string;
  contactName: string;
  contactPhone: string;
  contactEmail: string;
  specialRequest: string;
  passengers: BookingPassenger[];
  adultCount: number;
  childCount: number;
  infantCount: number;
  adultUnitPrice: number;
  childUnitPrice: number;
  infantUnitPrice: number;
  estimatedTotal: number;
  bookingStatus: BookingStatus;
  paymentStatus: PaymentStatus;
  paymentMethod?: PaymentMethodCode;
  paymentRef?: string;
  paymentNote?: string;
  createdAt: string;
  holdDeadlineHint?: string;
  history: BookingHistoryEvent[];
}

export interface CreateCustomerBookingInput {
  tourId: string;
  departureId: string;
  contactName: string;
  contactPhone: string;
  contactEmail: string;
  specialRequest: string;
  passengers: Omit<BookingPassenger, "id">[];
}

export interface CustomerToast {
  id: string;
  title: string;
  message: string;
  tone: CustomerTone;
}
