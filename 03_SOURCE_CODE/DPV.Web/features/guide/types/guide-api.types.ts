export type GuideScheduleScope = "ACTIVE_UPCOMING" | "COMPLETED" | "ALL";

export type GuideDepartureStatusCode =
  | "MOI_TAO"
  | "MO_DANG_KY"
  | "DA_DAY"
  | "DONG_DANG_KY"
  | "DA_KHOI_HANH"
  | "DANG_DI"
  | "DA_HOAN_THANH"
  | "DA_HUY";

export type GuideAssignmentRoleCode = "HDV" | "HDV_CHINH" | "HDV_PHU";

export interface GuideStaffProfile {
  staffProfileId: string;
  staffCode: string;
  fullName: string;
  status: string;
}

export interface GuideAssignedDepartureItem {
  departureId: string;
  departureCode: string;
  tourId: string;
  tourCode: string;
  tourName: string;
  tourTypeName: string | null;
  departmentName: string | null;
  durationDays: number;
  durationNights: number;
  startDateUtc: string;
  endDateUtc: string;
  departureStatus: string;
  maxCapacity: number;
  bookedCount: number;
  assignmentId: string;
  guideRole: string;
  assignmentStatus: string;
  assignedAtUtc: string;
  assignmentNote: string | null;
}

export interface PagedGuideDeparturesResponse {
  hasStaffProfile: boolean;
  guideProfile: GuideStaffProfile | null;
  items: GuideAssignedDepartureItem[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface GuideDeparturesFilterParams {
  scope?: GuideScheduleScope;
  departureStatus?: string;
  guideRole?: string;
  search?: string;
  page?: number;
  pageSize?: number;
}

export interface GuideMyAssignment {
  assignmentId: string;
  guideRole: string;
  assignmentStatus: string;
  assignedAtUtc: string;
  note: string | null;
}

export interface GuideCoGuideItem {
  staffCode: string;
  fullName: string;
  guideRole: string;
  phoneNumber: string | null;
}

export interface GuideDepartmentContactItem {
  roleLabel: string;
  fullName: string;
  phoneNumber: string | null;
}

export interface GuideItineraryItem {
  itineraryId: string;
  dayNumber: number;
  order: number;
  title: string;
  content: string | null;
  startTime: string | null;
  endTime: string | null;
  placeName: string | null;
  placeAddress: string | null;
  provinceName: string | null;
}

export interface GuideTourPlaceItem {
  order: number;
  placeName: string;
  provinceName: string | null;
  note: string | null;
}

export interface GuideOperationalNoteItem {
  noteId: string;
  authorName: string;
  itineraryId: string | null;
  content: string;
  updatedAtUtc: string;
}

export interface GuideDepartureDetailResponse {
  departureId: string;
  departureCode: string;
  departureStatus: string;
  startDateUtc: string;
  endDateUtc: string;
  maxCapacity: number;
  bookedCount: number;
  tourId: string;
  tourCode: string;
  tourName: string;
  tourTypeName: string | null;
  shortDescription: string | null;
  description: string | null;
  durationDays: number;
  durationNights: number;
  departmentName: string | null;
  myAssignment: GuideMyAssignment;
  coGuides: GuideCoGuideItem[];
  departmentContacts: GuideDepartmentContactItem[];
  itinerary: GuideItineraryItem[];
  tourPlaces: GuideTourPlaceItem[];
  operationalNotes: GuideOperationalNoteItem[];
}

export interface GuideDeparturePassengersHeader {
  departureId: string;
  departureCode: string;
  tourName: string;
  startDateUtc: string;
  endDateUtc: string;
  totalConfirmedBookings: number;
  totalPassengers: number;
}

export interface GuidePassengerItem {
  passengerId: string;
  bookingCode: string;
  fullName: string;
  passengerType: string;
  gender: string | null;
  nationality: string | null;
  isContactPerson: boolean;
  contactPhone: string | null;
  maskedDocumentNumber: string | null;
  specialNote: string | null;
}

export interface PagedGuidePassengersResponse {
  departure: GuideDeparturePassengersHeader;
  items: GuidePassengerItem[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface GuidePassengersFilterParams {
  search?: string;
  passengerType?: string;
  page?: number;
  pageSize?: number;
}
