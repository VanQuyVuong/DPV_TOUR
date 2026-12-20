import type { TourImageItemDto } from "@/lib/media/tour-media";

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface PublicTourDestinationDto {
  placeId: string;
  placeName: string;
  provinceName?: string | null;
  order: number;
  note?: string | null;
}

export interface PublicTourDto {
  id: string;
  code: string;
  name: string;
  shortDescription?: string | null;
  description?: string | null;
  days: number;
  nights: number;
  adultPrice: number;
  childPrice?: number | null;
  infantPrice?: number | null;
  minGuests: number;
  maxGuests?: number | null;
  tourTypeId: string;
  tourTypeName?: string | null;
  departmentId: string;
  status: string;
  openDepartureCount: number;
  destinations: PublicTourDestinationDto[];
  coverImageUrl?: string | null;
  images?: TourImageItemDto[] | null;
}

export interface PublicDepartureItineraryDto {
  id: string;
  dayNumber: number;
  title: string;
  content?: string | null;
  placeId?: string | null;
  placeName?: string | null;
  startTime?: string | null;
  endTime?: string | null;
  order: number;
}

export interface PublicDepartureCardDto {
  departureId: string;
  departureCode: string;
  startDateUtc: string;
  endDateUtc: string;
  maxSeats: number;
  bookedSeats: number;
  remainingSeats: number;
  adultPrice: number;
  childPrice?: number | null;
  infantPrice?: number | null;
  status: string;
  tourId: string;
  tourCode: string;
  tourName: string;
  shortDescription?: string | null;
  days: number;
  nights: number;
  tourTypeId: string;
  tourTypeName?: string | null;
  coverImageUrl?: string | null;
  galleryCount: number;
}

export interface PublicDepartureDetailDto {
  departureId: string;
  departureCode: string;
  startDateUtc: string;
  endDateUtc: string;
  maxSeats: number;
  bookedSeats: number;
  remainingSeats: number;
  adultPrice: number;
  childPrice?: number | null;
  infantPrice?: number | null;
  status: string;
  tourId: string;
  tourCode: string;
  tourName: string;
  shortDescription?: string | null;
  description?: string | null;
  days: number;
  nights: number;
  minGuests: number;
  maxGuests?: number | null;
  tourTypeId: string;
  tourTypeName?: string | null;
  coverImageUrl?: string | null;
  images: TourImageItemDto[];
  destinations: PublicTourDestinationDto[];
  itinerary: PublicDepartureItineraryDto[];
  otherDepartures: PublicDepartureDto[];
}

export interface PublicDepartureDto {
  id: string;
  tourId: string;
  code: string;
  startDateUtc: string;
  endDateUtc: string;
  maxSeats: number;
  bookedSeats: number;
  remainingSeats: number;
  adultPrice: number;
  childPrice?: number | null;
  infantPrice?: number | null;
  status: string;
}

export interface WishlistItemDto {
  id: string;
  tourId: string;
  createdAtUtc: string;
  tour?: PublicTourDto | null;
}

export interface CustomerProfileDto {
  id: string;
  accountId: string;
  customerCode: string;
  fullName: string;
  dateOfBirthUtc?: string | null;
  gender?: string | null;
  phone?: string | null;
  address?: string | null;
  nationality?: string | null;
  createdAtUtc: string;
}

export interface BookingPassengerDto {
  id: string;
  fullName: string;
  dateOfBirthUtc?: string | null;
  gender?: string | null;
  passengerType: "NGUOI_LON" | "TRE_EM" | "EM_BE" | string;
  documentNumber?: string | null;
  nationality?: string | null;
  phone?: string | null;
  email?: string | null;
  isContactPerson: boolean;
  note?: string | null;
}

export interface PaymentTransactionDto {
  id: string;
  bookingId: string;
  transactionCode: string;
  amount: number;
  paymentMethod: string;
  paymentType: string;
  status: string;
  paidAtUtc?: string | null;
  note?: string | null;
  idempotencyKey?: string | null;
}

export interface BookingDto {
  id: string;
  code: string;
  customerId: string;
  departureId: string;
  bookedAtUtc: string;
  holdExpiresAtUtc?: string | null;
  adultCount: number;
  childCount: number;
  infantCount: number;
  totalGuests: number;
  adultUnitPrice: number;
  childUnitPrice?: number | null;
  infantUnitPrice?: number | null;
  totalAmount: number;
  status: string;
  paymentStatus: string;
  note?: string | null;
  currency: string;
  passengers: BookingPassengerDto[];
  payments: PaymentTransactionDto[];
}

export interface BookingInvoiceDto {
  bookingId: string;
  bookingCode: string;
  bookingStatus: string;
  paymentStatus: string;
  customerCode: string;
  customerName: string;
  customerPhone?: string | null;
  tourCode: string;
  tourName: string;
  departureCode: string;
  startDateUtc: string;
  endDateUtc: string;
  adultCount: number;
  childCount: number;
  infantCount: number;
  totalGuests: number;
  adultUnitPrice: number;
  childUnitPrice?: number | null;
  infantUnitPrice?: number | null;
  totalAmount: number;
  currency: string;
  transactionCode?: string | null;
  paymentMethod?: string | null;
  paidAtUtc?: string | null;
  qrPayload: string;
  passengers: BookingPassengerDto[];
}

export interface CartItem {
  tourId: string;
  tourCode: string;
  tourName: string;
  departureId: string;
  departureCode: string;
  startDateUtc: string;
  endDateUtc?: string | null;
  coverImageUrl?: string | null;
  adultPrice: number;
  childPrice: number;
  infantPrice: number;
  adultCount: number;
  childCount: number;
  infantCount: number;
}
