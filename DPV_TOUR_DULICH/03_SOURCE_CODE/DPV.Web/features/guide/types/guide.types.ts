export type GuideStatusTone = "INFO" | "SUCCESS" | "WARNING" | "ERROR" | "TEAL" | "NEUTRAL";

export type GuideAssignmentRole = "HDV_CHINH" | "HDV_PHU";

export type AssignmentConfirmStatus = "DA_XAC_NHAN" | "CHO_XAC_NHAN";

export type DepartureExecutionStatus = "DANG_DI" | "MO_DANG_KY" | "DA_HOAN_THANH";

export type ProgressMilestoneStatus = "CHUA_BAT_DAU" | "DANG_THUC_HIEN" | "HOAN_THANH";

export type IncidentCategoryCode =
  | "THOI_TIET"
  | "SUC_KHOE_KHACH"
  | "PHUONG_TIEN"
  | "LUU_TRU_AN_UONG"
  | "AN_NINH_KHAC";

export type IncidentSeverityCode = "NGHIEM_TRONG" | "TRUNG_BINH" | "NHE";

export type IncidentHandlingStatus = "MOI_BAO_CAO" | "DANG_XU_LY" | "DA_GIAI_QUYET";

export interface GuideProfile {
  code: string;
  fullName: string;
  initials: string;
  cardNumber: string;
  cardType: string;
  departmentName: string;
  phone: string;
  rating: number;
  completedTours: number;
  monthlyDeparturesCount: number;
}

export interface GuideItineraryDay {
  dayNumber: number;
  dateLabel: string;
  title: string;
  attractions: string[];
  activities: {
    time: string;
    title: string;
    location: string;
    note?: string;
  }[];
}

export interface GuidePassengerItem {
  id: string;
  index: number;
  fullName: string;
  roleLabel: string;
  ageGroup: "Người lớn" | "Trẻ em";
  cabinOrSeat: string;
  maskedIdNumber: string;
  contactPhone?: string;
  specialNote: string;
  isCheckedIn: boolean;
}

export interface GuideProgressPhoto {
  id: string;
  caption: string;
  capturedAt: string;
  tag: string;
}

export interface GuideProgressMilestone {
  id: string;
  order: number;
  dayLabel: string;
  scheduledTime: string;
  title: string;
  location: string;
  status: ProgressMilestoneStatus;
  completedAt?: string;
  guideNote: string;
  extraIssueNote?: string;
  photos: GuideProgressPhoto[];
}

export interface GuideCoordinatorContact {
  roleLabel: string;
  name: string;
  phone: string;
  note: string;
}

export interface GuideAssignedDeparture {
  id: string;
  departureCode: string;
  tourCode: string;
  tourName: string;
  regionLabel: string;
  durationLabel: string;
  startDate: string;
  endDate: string;
  startDateIso: string;
  currentDayLabel?: string;
  meetingPoint: string;
  meetingTime: string;
  transportSummary: string;
  accommodationSummary: string;
  guestCount: number;
  adultCount: number;
  childCount: number;
  guideRole: GuideAssignmentRole;
  assignmentStatus: AssignmentConfirmStatus;
  executionStatus: DepartureExecutionStatus;
  coGuideSummary: string;
  specialNotes: string[];
  coordinators: GuideCoordinatorContact[];
  itinerary: GuideItineraryDay[];
  passengers: GuidePassengerItem[];
  milestones: GuideProgressMilestone[];
  ratingSummary?: string;
}

export interface GuideChecklistTask {
  id: string;
  departureCode: string;
  title: string;
  detail: string;
  dueLabel: string;
  priority: "HIGH" | "NORMAL";
  isDone: boolean;
}

export interface GuideIncidentPhoto {
  id: string;
  fileName: string;
  capturedAt: string;
  sizeLabel: string;
}

export interface GuideIncidentReport {
  id: string;
  code: string;
  departureId: string;
  departureCode: string;
  tourName: string;
  category: IncidentCategoryCode;
  severity: IncidentSeverityCode;
  occurredAt: string;
  location: string;
  description: string;
  immediateAction: string;
  status: IncidentHandlingStatus;
  managerFeedback?: string;
  photos: GuideIncidentPhoto[];
  reportedAt: string;
}

export interface GuideNotificationItem {
  id: string;
  timeLabel: string;
  title: string;
  body: string;
  tone: GuideStatusTone;
  href: string;
  isRead: boolean;
}

export interface GuideToastMessage {
  id: string;
  title: string;
  message: string;
  tone: GuideStatusTone;
}

export interface CreateGuideIncidentInput {
  departureId: string;
  category: IncidentCategoryCode;
  severity: IncidentSeverityCode;
  occurredAt: string;
  location: string;
  description: string;
  immediateAction: string;
  photos: GuideIncidentPhoto[];
}

export interface UpdateMilestoneInput {
  departureId: string;
  milestoneId: string;
  status: ProgressMilestoneStatus;
  guideNote: string;
  extraIssueNote?: string;
  newPhotoCaption?: string;
}
