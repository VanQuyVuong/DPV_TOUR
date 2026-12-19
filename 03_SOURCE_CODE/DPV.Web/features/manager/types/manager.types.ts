export interface ManagerLookupOption {
  id: string;
  code: string;
  name: string;
  extra?: string | null;
}

export interface ManagerPlaceLookup {
  placeId: string;
  placeName: string;
  provinceName?: string | null;
}

export interface ManagerStaffLookup {
  staffProfileId: string;
  staffCode: string;
  fullName: string;
  roles: string[];
}

export interface ManagerLookupsResponse {
  departments: ManagerLookupOption[];
  tourTypes: ManagerLookupOption[];
  places: ManagerPlaceLookup[];
  departmentHeadCandidates: ManagerStaffLookup[];
  guideCandidates: ManagerStaffLookup[];
}

export interface ManagerDepartmentSummary {
  departmentId: string;
  code: string;
  name: string;
  description?: string | null;
  domainArea?: string | null;
  status: string;
  createdAtUtc: string;
  tourCount: number;
  activeStaffCount: number;
  leaderName?: string | null;
}

export interface PagedManagerDepartmentsResponse {
  items: ManagerDepartmentSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface ManagerDepartmentAssignment {
  assignmentId: string;
  staffProfileId: string;
  staffCode: string;
  staffName: string;
  position: string;
  startDateUtc: string;
  endDateUtc?: string | null;
  status: string;
  note?: string | null;
}

export interface ManagerDepartmentDetail {
  departmentId: string;
  code: string;
  name: string;
  description?: string | null;
  domainArea?: string | null;
  status: string;
  createdAtUtc: string;
  tourCount: number;
  assignments: ManagerDepartmentAssignment[];
}

export interface ManagerTourSummary {
  tourId: string;
  code: string;
  name: string;
  departmentId: string;
  departmentName: string;
  tourTypeId: string;
  tourTypeName: string;
  days: number;
  nights: number;
  adultPrice: number;
  status: string;
  createdByName: string;
  createdAtUtc: string;
  departureCount: number;
  coverImageUrl?: string | null;
}

export interface PagedManagerToursResponse {
  items: ManagerTourSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface ManagerTourPlace {
  placeId: string;
  placeName: string;
  provinceName?: string | null;
  order: number;
  note?: string | null;
}

export interface ManagerTourImage {
  url: string;
  title?: string | null;
  caption?: string | null;
  placement: string;
  order: number;
}

export interface ManagerTourDepartureBrief {
  departureId: string;
  code: string;
  startDateUtc: string;
  endDateUtc: string;
  maxCapacity: number;
  bookedSeats: number;
  adultPrice: number;
  status: string;
}

export interface ManagerTourHistoryItem {
  auditLogId: string;
  action: string;
  actorName?: string | null;
  previousStatus?: string | null;
  newStatus?: string | null;
  reason?: string | null;
  occurredAtUtc: string;
}

export interface ManagerTourDetail {
  tourId: string;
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
  departmentId: string;
  departmentName: string;
  tourTypeId: string;
  tourTypeName: string;
  status: string;
  createdByStaffId: string;
  createdByName: string;
  createdAtUtc: string;
  reviewerName?: string | null;
  reviewedAtUtc?: string | null;
  rejectionReason?: string | null;
  places: ManagerTourPlace[];
  departures: ManagerTourDepartureBrief[];
  history: ManagerTourHistoryItem[];
  allowedActions: string[];
  coverImageUrl?: string | null;
  images: ManagerTourImage[];
}

export interface ManagerTourActionResponse {
  tourId: string;
  code: string;
  previousStatus: string;
  status: string;
  occurredAtUtc: string;
  message: string;
}

export interface ManagerDepartureSummary {
  departureId: string;
  code: string;
  tourId: string;
  tourCode: string;
  tourName: string;
  departmentId: string;
  departmentName: string;
  startDateUtc: string;
  endDateUtc: string;
  maxCapacity: number;
  bookedSeats: number;
  availableSeats: number;
  adultPrice: number;
  childPrice?: number | null;
  infantPrice?: number | null;
  status: string;
  createdAtUtc: string;
  activeGuideCount: number;
}

export interface PagedManagerDeparturesResponse {
  items: ManagerDepartureSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface ManagerDepartureItineraryItem {
  itineraryId: string;
  dayNumber: number;
  title: string;
  content?: string | null;
  placeId?: string | null;
  placeName?: string | null;
  startTime?: string | null;
  endTime?: string | null;
  order: number;
}

export interface ManagerDepartureGuideAssignment {
  assignmentId: string;
  staffProfileId: string;
  staffCode: string;
  staffName: string;
  role: string;
  assignedAtUtc: string;
  status: string;
  note?: string | null;
}

export interface ManagerDepartureDetail {
  departureId: string;
  code: string;
  tourId: string;
  tourCode: string;
  tourName: string;
  departmentId: string;
  departmentName: string;
  startDateUtc: string;
  endDateUtc: string;
  maxCapacity: number;
  bookedSeats: number;
  availableSeats: number;
  adultPrice: number;
  childPrice?: number | null;
  infantPrice?: number | null;
  status: string;
  createdAtUtc: string;
  itinerary: ManagerDepartureItineraryItem[];
  guideAssignments: ManagerDepartureGuideAssignment[];
  allowedTransitions: string[];
  canEdit: boolean;
}

export interface ManagerDashboardResponse {
  totalDepartments: number;
  activeDepartments: number;
  tourCountsByStatus: Record<string, number>;
  totalTours: number;
  upcomingDepartureCount: number;
  seatsBooked: number;
  seatsCapacity: number;
  recentTours: ManagerTourSummary[];
  upcomingDepartures: ManagerDepartureSummary[];
  staffFullName?: string | null;
  hasStaffProfile: boolean;
}

export interface ManagerTourPayload {
  code?: string;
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
  departmentId: string;
  coverImageUrl?: string | null;
  images: Array<{
    url: string;
    title?: string | null;
    caption?: string | null;
    placement: string;
    order: number;
  }>;
  places: Array<{
    placeId: string;
    order: number;
    note?: string | null;
  }>;
}

export interface ManagerItineraryInputItem {
  dayNumber: number;
  title: string;
  content?: string | null;
  placeId?: string | null;
  startTime?: string | null;
  endTime?: string | null;
  order: number;
}
