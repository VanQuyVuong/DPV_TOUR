export type StatusTone = "SUCCESS" | "WARNING" | "ERROR" | "INFO" | "NEUTRAL";

export interface DepartmentInfo {
  code: string;
  name: string;
  description: string;
  headName: string;
  headInitials: string;
  email: string;
  phone: string;
  office: string;
  establishedDate: string;
  statusLabel: string;
  statusTone: StatusTone;
  scopeSummary: string;
}

export interface DepartmentPermission {
  action: string;
  allowed: boolean;
  note: string;
}

export type StaffStatusKey = "HOAT_DONG" | "NGHI_PHEP" | "DA_KHOA";

export interface DepartmentStaff {
  code: string;
  fullName: string;
  initials: string;
  position: string;
  email: string;
  phone: string;
  joinDate: string;
  statusKey: StaffStatusKey;
  statusLabel: string;
  statusTone: StatusTone;
  workloadPercent: number;
  currentFocus: string;
}

export type GuideAvailabilityKey = "SAN_SANG" | "DANG_DI_TOUR" | "NGHI_PHEP";

export interface DepartmentGuide {
  code: string;
  fullName: string;
  initials: string;
  languages: string;
  specialty: string;
  rating: number;
  toursThisYear: number;
  availabilityKey: GuideAvailabilityKey;
  availabilityLabel: string;
  availabilityTone: StatusTone;
  currentAssignment: string;
  phone: string;
}

export type TourStatusKey = "DANG_BAN" | "TAM_DUNG" | "CHO_DUYET";

export interface DepartmentTour {
  code: string;
  name: string;
  destination: string;
  duration: string;
  price: string;
  statusKey: TourStatusKey;
  statusLabel: string;
  statusTone: StatusTone;
  activeDepartures: number;
  highlights: string;
}

export type AssignmentKey = "DA_PHAN_CONG" | "CHO_PHE_DUYET" | "THIEU_HDV";

export interface DepartmentDeparture {
  code: string;
  tourCode: string;
  tourName: string;
  startDate: string;
  endDate: string;
  booked: number;
  capacity: number;
  statusLabel: string;
  statusTone: StatusTone;
  daysUntilStart: number;
  guideName: string;
  assignmentKey: AssignmentKey;
  assignmentLabel: string;
  assignmentTone: StatusTone;
}

export type RequestTypeKey = "PHAN_CONG_HDV" | "NGHI_PHEP" | "SU_CO" | "DIEU_CHINH";
export type RequestStatusKey = "CHO_XU_LY" | "CHO_PHE_DUYET" | "DA_XU_LY";

export interface DepartmentRequest {
  code: string;
  typeKey: RequestTypeKey;
  typeLabel: string;
  title: string;
  detail: string;
  requestedBy: string;
  createdAt: string;
  priorityLabel: string;
  priorityTone: StatusTone;
  requiresUpperApproval: boolean;
  statusKey: RequestStatusKey;
  statusLabel: string;
  statusTone: StatusTone;
}

export interface DepartmentMonthlyStat {
  month: string;
  departures: number;
  guests: number;
  onTimeRate: number;
  barPercent: number;
}

export interface ToastMessage {
  id: string;
  title: string;
  message: string;
  tone: StatusTone;
}
