export interface AdminTourItem {
  id: string;
  code: string;
  name: string;
  shortDescription?: string | null;
  days: number;
  nights: number;
  adultPrice: number;
  childPrice?: number | null;
  infantPrice?: number | null;
  tourTypeName?: string | null;
  departmentId: string;
  status: string;
  openDepartureCount: number;
  coverImageUrl?: string | null;
}

export interface AdminToursPage {
  items: AdminTourItem[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface AdminTourDetail {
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
  departmentHeadName: string | null;
  tourTypeId: string;
  tourTypeName: string;
  status: string;
  createdByStaffId: string;
  createdByName: string;
  createdAtUtc: string;
  lastReview: { reviewerName: string | null; reviewedAtUtc: string | null; rejectionReason: string | null };
  places: { placeId: string; placeName: string; provinceName: string | null; order: number; note: string | null }[];
  departuresSummary: {
    departureId: string;
    code: string;
    startDateUtc: string;
    endDateUtc: string;
    maxCapacity: number;
    bookedSeats: number;
    adultPrice: number;
  childPrice?: number | null;
  infantPrice?: number | null;
    status: string;
    guideNames: string[] | null;
    itinerary: { day: number; title: string; content: string | null; placeName: string | null; startTime: string | null; endTime: string | null }[] | null;
  }[];
  reviewHistory: {
    auditLogId: string;
    action: string;
    actorName: string | null;
    previousStatus: string | null;
    newStatus: string | null;
    reason: string | null;
    occurredAtUtc: string;
  }[];
  allowedActions: string[];
  coverImageUrl: string | null;
  images: { url: string; title: string | null; caption: string | null; placement: string; order: number }[] | null;
}

export interface AdminTourWritePayload {
  code: string;
  name: string;
  shortDescription: string;
  description: string;
  days: number;
  nights: number;
  adultPrice: number;
  childPrice: number | null;
  infantPrice: number | null;
  minGuests: number;
  maxGuests: number | null;
  tourTypeId: string;
  departmentId: string;
  coverImageUrl: string | null;
  placeIds: string[];
  images: { url: string; title: string | null; caption: string | null; placement: string; order: number }[];
}

export interface AdminTourWriteResult {
  tourId: string;
  code: string;
  name: string;
  status: string;
  message: string;
}

export interface AdminTourDeleteResult {
  tourId: string;
  retired: boolean;
  status: string;
  message: string;
}
