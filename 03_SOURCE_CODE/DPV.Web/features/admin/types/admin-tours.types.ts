export interface AdminTourItem {
  id: string;
  code: string;
  name: string;
  shortDescription?: string | null;
  days: number;
  nights: number;
  adultPrice: number;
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
    status: string;
    guideNames: string[] | null;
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
