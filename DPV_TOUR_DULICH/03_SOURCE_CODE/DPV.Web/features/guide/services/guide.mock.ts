import type {
  AssignmentConfirmStatus,
  DepartureExecutionStatus,
  GuideAssignedDeparture,
  GuideAssignmentRole,
  GuideChecklistTask,
  GuideIncidentReport,
  GuideNotificationItem,
  GuideProfile,
  GuideStatusTone,
  IncidentCategoryCode,
  IncidentHandlingStatus,
  IncidentSeverityCode,
  ProgressMilestoneStatus,
} from "../types/guide.types";

export const MOCK_GUIDE_PROFILE: GuideProfile = {
  code: "HDV-8829",
  fullName: "Nguyễn Tuấn Anh",
  initials: "TA",
  cardNumber: "1012/HDV-TCDL",
  cardType: "Thẻ HDV Quốc Tế",
  departmentName: "Ban Tour Nội Địa & Biển Đảo",
  phone: "0912.888.765",
  rating: 4.95,
  completedTours: 142,
  monthlyDeparturesCount: 4,
};

export const OPS_HOTLINE_LABEL = "1900 6868 (Nhánh 3 — Trực điều hành 24/7)";

export const INCIDENT_CATEGORY_META: Record<IncidentCategoryCode, { label: string; shortLabel: string }> = {
  THOI_TIET: { label: "Thời tiết / Cấm cảng", shortLabel: "Thời tiết" },
  SUC_KHOE_KHACH: { label: "Y tế / Sức khỏe hành khách", shortLabel: "Sức khỏe" },
  PHUONG_TIEN: { label: "Phương tiện di chuyển", shortLabel: "Phương tiện" },
  LUU_TRU_AN_UONG: { label: "Nhà hàng / Khách sạn / Du thuyền", shortLabel: "Lưu trú & Ăn uống" },
  AN_NINH_KHAC: { label: "An ninh / Giấy tờ / Khác", shortLabel: "Khác" },
};

export const INCIDENT_SEVERITY_META: Record<
  IncidentSeverityCode,
  { label: string; shortLabel: string; description: string; tone: GuideStatusTone }
> = {
  NGHIEM_TRONG: {
    label: "Cấp 1 — Nghiêm trọng",
    shortLabel: "Nghiêm trọng",
    description: "Thiên tai, cấm cảng, tai nạn y tế, mất an toàn đoàn hoặc gián đoạn hành trình lớn.",
    tone: "ERROR",
  },
  TRUNG_BINH: {
    label: "Cấp 2 — Trung bình",
    shortLabel: "Trung bình",
    description: "Trễ lịch trình trên 60 phút, sự cố xe/tàu cần phương tiện dự phòng hoặc đổi bữa.",
    tone: "WARNING",
  },
  NHE: {
    label: "Cấp 3 — Nhẹ",
    shortLabel: "Nhẹ",
    description: "Say sóng nhẹ, trầy xước nhỏ, điều chỉnh giờ ăn/nghỉ nhỏ không ảnh hưởng an toàn.",
    tone: "INFO",
  },
};

export const INCIDENT_STATUS_META: Record<IncidentHandlingStatus, { label: string; tone: GuideStatusTone }> = {
  MOI_BAO_CAO: { label: "Mới báo cáo", tone: "WARNING" },
  DANG_XU_LY: { label: "Điều hành đang xử lý", tone: "ERROR" },
  DA_GIAI_QUYET: { label: "Đã giải quyết", tone: "SUCCESS" },
};

export const DEPARTURE_EXECUTION_META: Record<DepartureExecutionStatus, { label: string; tone: GuideStatusTone }> = {
  DANG_DI: { label: "Đang chạy", tone: "TEAL" },
  MO_DANG_KY: { label: "Sắp khởi hành", tone: "INFO" },
  DA_HOAN_THANH: { label: "Đã hoàn thành", tone: "SUCCESS" },
};

export const ASSIGNMENT_STATUS_META: Record<AssignmentConfirmStatus, { label: string; tone: GuideStatusTone }> = {
  DA_XAC_NHAN: { label: "Đã xác nhận phân công", tone: "SUCCESS" },
  CHO_XAC_NHAN: { label: "Chờ HDV xác nhận", tone: "WARNING" },
};

export const GUIDE_ROLE_META: Record<GuideAssignmentRole, { label: string; tone: GuideStatusTone }> = {
  HDV_CHINH: { label: "HDV Chính", tone: "INFO" },
  HDV_PHU: { label: "HDV Phụ", tone: "NEUTRAL" },
};

export const MILESTONE_STATUS_META: Record<ProgressMilestoneStatus, { label: string; tone: GuideStatusTone }> = {
  CHUA_BAT_DAU: { label: "Chưa bắt đầu", tone: "NEUTRAL" },
  DANG_THUC_HIEN: { label: "Đang thực hiện", tone: "TEAL" },
  HOAN_THANH: { label: "Đã hoàn thành", tone: "SUCCESS" },
};

export const INITIAL_ASSIGNED_DEPARTURES: GuideAssignedDeparture[] = [
  {
    id: "DPV-DEP-2026-HL01",
    departureCode: "DPV-DEP-2026-HL01",
    tourCode: "DPV-TOUR-01",
    tourName: "Di Sản Vịnh Hạ Long – Du Thuyền 5 Sao Lan Hạ 3N2Đ",
    regionLabel: "Miền Bắc • Quảng Ninh",
    durationLabel: "3 Ngày 2 Đêm",
    startDate: "15/12/2026",
    endDate: "17/12/2026",
    startDateIso: "2026-12-15",
    currentDayLabel: "Ngày 2 / 3",
    meetingPoint: "Nhà Hát Lớn Hà Nội (Số 1 Tràng Tiền)",
    meetingTime: "07:30",
    transportSummary: "Xe Limousine 29 chỗ — BKS 29B-582.19 (Tài xế Hùng)",
    accommodationSummary: "Diamond Luxury Cruise 5★ — Cảng Tuần Châu Ô 12 (12 Cabin Đôi)",
    guestCount: 24,
    adultCount: 20,
    childCount: 4,
    guideRole: "HDV_CHINH",
    assignmentStatus: "DA_XAC_NHAN",
    executionStatus: "DANG_DI",
    coGuideSummary: "HDV Phụ: Lê Thu Thảo (HDV-4190 • 0987.332.119)",
    specialNotes: [
      "02 khách ăn chay trường (Cabin 301 & Cabin 204) — Bếp trưởng cruise đã xác nhận thực đơn riêng.",
      "01 khách dị ứng hải sản có vỏ (Cabin 204 — Nguyễn Mai Hoa).",
      "100% hành khách bắt buộc mặc áo phao cài khóa khi chuyển tàu tender sang vịnh Lan Hạ.",
      "Khách trưởng đoàn Cabin 301 đã có giấy phép flycam của BQL Vịnh lúc hoàng hôn.",
    ],
    coordinators: [
      { roleLabel: "Quản lý tổng điều hành", name: "Lê Thị Lan Anh", phone: "0901.234.888", note: "Phê duyệt đổi lịch & ứng cứu SOP" },
      { roleLabel: "Trưởng ban tuyến Biển Đảo", name: "Trần Minh Quân", phone: "0904.661.209", note: "Điều phối hậu cần & HDV phụ" },
      { roleLabel: "Tài xế xe Limousine 29B-582.19", name: "Bác Hùng", phone: "0912.345.678", note: "Đón tiễn Hà Nội ↔ Cảng Tuần Châu" },
      { roleLabel: "Điều phối bến Cảng Tuần Châu", name: "Đỗ Minh Quân", phone: "1900 6868 (Ext 14)", note: "Lệnh xuất bến TC-77826-HL" },
    ],
    itinerary: [
      {
        dayNumber: 1,
        dateLabel: "15/12/2026",
        title: "Hà Nội – Cảng Tuần Châu – Check-in Du thuyền 5 Sao",
        attractions: ["Cảng Quốc tế Tuần Châu", "Vịnh Hạ Long", "Hang Sáng Tối"],
        activities: [
          { time: "07:30", title: "Đón khách & điểm danh tại Nhà Hát Lớn", location: "Hà Nội", note: "Phát nước suối, thẻ đoàn & kiểm tra danh sách bảo hiểm." },
          { time: "11:45", title: "Check-in Cảng Tuần Châu & lên du thuyền", location: "Ô 12 Tuần Châu", note: "Hoàn tất thủ tục cảng vụ trước 12:00." },
          { time: "12:30", title: "Ăn trưa Buffet hải sản & nhận Cabin", location: "Nhà hàng Horizon tầng 2" },
          { time: "19:00", title: "Ăn tối thực đơn Set Menu trên du thuyền", location: "Diamond Luxury Cruise" },
        ],
      },
      {
        dayNumber: 2,
        dateLabel: "16/12/2026 (Hôm nay)",
        title: "Hang Sửng Sốt – Chèo Kayak Vịnh Lan Hạ – Sunset BBQ",
        attractions: ["Đảo Bồ Hòn", "Hang Sửng Sốt", "Vịnh Lan Hạ", "Đảo Ti Tốp"],
        activities: [
          { time: "06:30", title: "Tập Tai Chi bình minh & ăn sáng nhẹ", location: "Boong Sundeck" },
          { time: "09:00", title: "Cooking Class & Lounge Acoustic (tạm điều chỉnh do gió giật)", location: "Tầng 2 Du thuyền", note: "Đang chờ xác nhận chốt phương án từ Điều hành (#INC-2026-042)." },
          { time: "14:00", title: "Tham quan Hang Sửng Sốt & Chèo Kayak Lan Hạ", location: "Đảo Bồ Hòn", note: "Kiểm tra đủ 24/24 áo phao trước khi xuống tender." },
          { time: "18:30", title: "Tiệc nướng Sunset BBQ & Giao lưu đoàn", location: "Sundeck Du thuyền" },
        ],
      },
      {
        dayNumber: 3,
        dateLabel: "17/12/2026",
        title: "Vịnh Lan Hạ – Trả cabin – Xe đưa về Hà Nội",
        attractions: ["Làng chài Trà Báu", "Cảng Tuần Châu"],
        activities: [
          { time: "07:30", title: "Ngắm bình minh & ăn sáng Brunch", location: "Nhà hàng Horizon" },
          { time: "09:30", title: "Trả chìa khóa cabin & đối chiếu dịch vụ cá nhân", location: "Quầy lễ tân Cruise" },
          { time: "11:30", title: "Cập bến Tuần Châu – Lên xe Limousine về Hà Nội", location: "Cảng Tuần Châu" },
          { time: "17:30", title: "Trả đoàn tại điểm hẹn ban đầu – Kết thúc Tour", location: "Nhà Hát Lớn Hà Nội" },
        ],
      },
    ],
    passengers: [
      { id: "P1", index: 1, fullName: "Trần Anh Tuấn", roleLabel: "Trưởng đoàn", ageGroup: "Người lớn", cabinOrSeat: "Cabin 301", maskedIdNumber: "********1928", contactPhone: "0912.456.789", specialNote: "Khách VIP — Flycam đã cấp phép", isCheckedIn: true },
      { id: "P2", index: 2, fullName: "Phạm Thu Trang", roleLabel: "Thành viên", ageGroup: "Người lớn", cabinOrSeat: "Cabin 301", maskedIdNumber: "********4319", specialNote: "Ăn chay trường (suất riêng)", isCheckedIn: true },
      { id: "P3", index: 3, fullName: "Lê Hồng Phong", roleLabel: "Thành viên", ageGroup: "Người lớn", cabinOrSeat: "Cabin 208", maskedIdNumber: "********9920", specialNote: "Không dị ứng", isCheckedIn: true },
      { id: "P4", index: 4, fullName: "Nguyễn Mai Hoa", roleLabel: "Thành viên", ageGroup: "Người lớn", cabinOrSeat: "Cabin 204", maskedIdNumber: "********2884", specialNote: "Dị ứng hải sản có vỏ — Ăn chay tối", isCheckedIn: true },
      { id: "P5", index: 5, fullName: "Hoàng Minh Quân", roleLabel: "Thành viên", ageGroup: "Người lớn", cabinOrSeat: "Cabin 204", maskedIdNumber: "********7731", specialNote: "Hỗ trợ đăng ký kayak đôi", isCheckedIn: true },
      { id: "P6", index: 6, fullName: "Trần Gia Bảo", roleLabel: "Trẻ em đi cùng", ageGroup: "Trẻ em", cabinOrSeat: "Cabin 301", maskedIdNumber: "Trẻ em (8 tuổi)", specialNote: "Cần áo phao cỡ trẻ em", isCheckedIn: true },
    ],
    milestones: [
      {
        id: "M1",
        order: 1,
        dayLabel: "Ngày 1 (15/12)",
        scheduledTime: "07:30",
        title: "Đón đoàn 24 khách tại Nhà Hát Lớn Hà Nội",
        location: "Nhà Hát Lớn Hà Nội",
        status: "HOAN_THANH",
        completedAt: "15/12 07:35",
        guideNote: "Đủ 24/24 khách tập trung đúng giờ, khởi hành bằng xe Limousine 29B-582.19.",
        photos: [
          { id: "PH-1", caption: "Điểm danh đoàn trước giờ xuất phát", capturedAt: "15/12 07:32", tag: "Đón đoàn" },
        ],
      },
      {
        id: "M2",
        order: 2,
        dayLabel: "Ngày 1 (15/12)",
        scheduledTime: "11:45",
        title: "Cập Cảng Tuần Châu & Check-in Du thuyền 5 Sao",
        location: "Cảng Quốc tế Tuần Châu — Ô 12",
        status: "HOAN_THANH",
        completedAt: "15/12 11:52",
        guideNote: "Hoàn tất lệnh xuất bến TC-77826-HL, bàn giao đủ 12 cabin cho khách.",
        photos: [
          { id: "PH-2", caption: "Đoàn check-in tại sảnh Diamond Luxury", capturedAt: "15/12 11:50", tag: "Check-in" },
        ],
      },
      {
        id: "M3",
        order: 3,
        dayLabel: "Ngày 1 (15/12)",
        scheduledTime: "12:30",
        title: "Ăn trưa Buffet hải sản & phổ biến an toàn đường thủy",
        location: "Nhà hàng Horizon tầng 2",
        status: "HOAN_THANH",
        completedAt: "15/12 13:45",
        guideNote: "Đã xác nhận phục vụ đúng 2 suất ăn chay trường và 1 suất tránh hải sản có vỏ.",
        photos: [],
      },
      {
        id: "M4",
        order: 4,
        dayLabel: "Ngày 2 (Hôm nay)",
        scheduledTime: "14:00 – 16:30",
        title: "Tham quan Hang Sửng Sốt & Chèo Kayak Vịnh Lan Hạ",
        location: "Đảo Bồ Hòn, Vịnh Hạ Long",
        status: "DANG_THUC_HIEN",
        guideNote: "24/24 khách đã kiểm tra đủ áo phao tiêu chuẩn. Đang phối hợp điều chỉnh khung giờ kayak sau cảnh báo gió giật buổi sáng.",
        extraIssueNote: "Liên kết sự cố #INC-2026-042 — đang chờ chốt dỡ lệnh hạn chế mặt biển.",
        photos: [
          { id: "PH-3", caption: "Kiểm tra áo phao đoàn trước khi lên xuồng tender", capturedAt: "16/12 14:12", tag: "An toàn" },
          { id: "PH-4", caption: "Đoàn di chuyển vào tuyến tham quan Hang Sửng Sốt", capturedAt: "16/12 14:28", tag: "Hiện trường" },
        ],
      },
      {
        id: "M5",
        order: 5,
        dayLabel: "Ngày 2 (Tối nay)",
        scheduledTime: "18:30",
        title: "Tiệc nướng Sunset BBQ & Giao lưu đoàn trên Sundeck",
        location: "Boong Sundeck Du thuyền",
        status: "CHUA_BAT_DAU",
        guideNote: "Đã đặt trước hoa chúc mừng kỷ niệm cho Cabin 301 với quản lý nhà hàng.",
        photos: [],
      },
    ],
  },
  {
    id: "DPV-DEP-2026-SP04",
    departureCode: "DPV-DEP-2026-SP04",
    tourCode: "DPV-TOUR-04",
    tourName: "Khám Phá Sa Pa – Chinh Phục Đỉnh Fansipan 3N2Đ",
    regionLabel: "Miền Bắc • Lào Cai",
    durationLabel: "3 Ngày 2 Đêm",
    startDate: "18/12/2026",
    endDate: "20/12/2026",
    startDateIso: "2026-12-18",
    meetingPoint: "Công viên Thống Nhất — Cổng Trần Nhân Tông, Hà Nội",
    meetingTime: "06:30",
    transportSummary: "Xe Universe 35 chỗ — BKS 29F-018.42 (Tài xế Minh)",
    accommodationSummary: "Silk Path Grand Sa Pa 5★ (16 phòng Deluxe)",
    guestCount: 32,
    adultCount: 28,
    childCount: 4,
    guideRole: "HDV_CHINH",
    assignmentStatus: "CHO_XAC_NHAN",
    executionStatus: "MO_DANG_KY",
    coGuideSummary: "HDV Phụ: Chờ Ban bổ sung",
    specialNotes: [
      "Nhiệt độ dự kiến trên đỉnh Fansipan 6–9°C: nhắc khách mang áo giữ nhiệt trước 48h.",
      "Nhận bộ sơ cứu y tế độ cao + 04 bình oxy cá nhân tại văn phòng Điều hành trước ngày khởi hành.",
      "Đã giữ sẵn mã QR vé cáp treo Fansipan cho toàn bộ 32 hành khách.",
    ],
    coordinators: [
      { roleLabel: "Quản lý tổng điều hành", name: "Lê Thị Lan Anh", phone: "0901.234.888", note: "Chốt danh sách bảo hiểm đoàn" },
      { roleLabel: "Tài xế xe Universe 29F-018.42", name: "Anh Minh", phone: "0982.334.910", note: "Tuyến cao tốc Nội Bài – Lào Cai" },
    ],
    itinerary: [
      {
        dayNumber: 1,
        dateLabel: "18/12/2026",
        title: "Hà Nội – Sa Pa – Bản Cát Cát",
        attractions: ["Thị xã Sa Pa", "Bản Cát Cát"],
        activities: [
          { time: "06:30", title: "Đón đoàn tại Công viên Thống Nhất", location: "Hà Nội" },
          { time: "14:00", title: "Tham quan Bản Cát Cát & giao lưu văn hóa H'Mông", location: "Sa Pa" },
        ],
      },
      {
        dayNumber: 2,
        dateLabel: "19/12/2026",
        title: "Chinh phục Đỉnh Fansipan – Đèo Ô Quy Hồ",
        attractions: ["Tàu hỏa Mường Hoa", "Đỉnh Fansipan 3.143m", "Đèo Ô Quy Hồ"],
        activities: [
          { time: "07:30", title: "Di chuyển tàu hỏa Mường Hoa & cáp treo Fansipan", location: "Sun World Fansipan" },
          { time: "15:30", title: "Ngắm hoàng hôn Cổng Trời Ô Quy Hồ", location: "Ô Quy Hồ" },
        ],
      },
      {
        dayNumber: 3,
        dateLabel: "20/12/2026",
        title: "Nhà thờ Đá – Chợ Sa Pa – Về Hà Nội",
        attractions: ["Nhà thờ Đá Sa Pa"],
        activities: [
          { time: "08:30", title: "Tham quan Nhà thờ Đá & mua đặc sản Tây Bắc", location: "Trung tâm Sa Pa" },
          { time: "13:00", title: "Lên xe trở về Hà Nội", location: "Sa Pa → Hà Nội" },
        ],
      },
    ],
    passengers: [
      { id: "SP1", index: 1, fullName: "Đỗ Mạnh Cường", roleLabel: "Trưởng đoàn", ageGroup: "Người lớn", cabinOrSeat: "Ghế 01", maskedIdNumber: "********9911", contactPhone: "0903.222.888", specialNote: "Nhóm gia đình 6 người", isCheckedIn: false },
      { id: "SP2", index: 2, fullName: "Hoàng Ngọc Bích", roleLabel: "Thành viên", ageGroup: "Người lớn", cabinOrSeat: "Ghế 02", maskedIdNumber: "********4512", specialNote: "Đi cùng trẻ 6 tuổi, ưu tiên ghế đầu", isCheckedIn: false },
      { id: "SP3", index: 3, fullName: "Vũ Thành Nam", roleLabel: "Thành viên", ageGroup: "Người lớn", cabinOrSeat: "Ghế 05", maskedIdNumber: "********3104", specialNote: "Yêu cầu mượn gậy trekking", isCheckedIn: false },
    ],
    milestones: [
      { id: "SM1", order: 1, dayLabel: "Ngày 1 (18/12)", scheduledTime: "06:30", title: "Đón 32 khách tại Công viên Thống Nhất", location: "Hà Nội", status: "CHUA_BAT_DAU", guideNote: "Chuẩn bị danh sách điểm danh & áo khoác dự phòng.", photos: [] },
      { id: "SM2", order: 2, dayLabel: "Ngày 1 (18/12)", scheduledTime: "14:00", title: "Check-in Silk Path Grand & tham quan Bản Cát Cát", location: "Sa Pa", status: "CHUA_BAT_DAU", guideNote: "", photos: [] },
      { id: "SM3", order: 3, dayLabel: "Ngày 2 (19/12)", scheduledTime: "07:30", title: "Chinh phục Đỉnh Fansipan 3.143m", location: "Fansipan Legend", status: "CHUA_BAT_DAU", guideNote: "", photos: [] },
      { id: "SM4", order: 4, dayLabel: "Ngày 3 (20/12)", scheduledTime: "13:00", title: "Trả phòng & đưa đoàn về Hà Nội", location: "Sa Pa → Hà Nội", status: "CHUA_BAT_DAU", guideNote: "", photos: [] },
    ],
  },
  {
    id: "DPV-DEP-2026-PQ12",
    departureCode: "DPV-DEP-2026-PQ12",
    tourCode: "DPV-TOUR-25",
    tourName: "Phú Quốc Sunset – Cáp Treo Hòn Thơm 4N3Đ (Đoàn MICE)",
    regionLabel: "Miền Nam • Kiên Giang",
    durationLabel: "4 Ngày 3 Đêm",
    startDate: "26/12/2026",
    endDate: "29/12/2026",
    startDateIso: "2026-12-26",
    meetingPoint: "Sân bay Nội Bài — Quầy Vietnam Airlines T1",
    meetingTime: "08:00",
    transportSummary: "Bay VN1235 + Xe 45 chỗ đón tại Phú Quốc",
    accommodationSummary: "Premier Residences Phu Quoc Emerald Bay 5★",
    guestCount: 40,
    adultCount: 34,
    childCount: 6,
    guideRole: "HDV_PHU",
    assignmentStatus: "DA_XAC_NHAN",
    executionStatus: "MO_DANG_KY",
    coGuideSummary: "HDV Chính phụ trách: Hoàng Kim Ngân (HDV-2022-19 • 0938.112.400)",
    specialNotes: [
      "Vai trò HDV Phụ: hỗ trợ khóa đuôi đoàn, check-in hành lý sân bay và chăm sóc nhóm 6 trẻ nhỏ.",
      "Phối hợp bộ phận sự kiện chuẩn bị Gala Dinner bãi biển tối ngày 2.",
    ],
    coordinators: [
      { roleLabel: "HDV Chính trưởng đoàn", name: "Hoàng Kim Ngân", phone: "0938.112.400", note: "Phối hợp phân nhóm xe & chia phòng" },
      { roleLabel: "Điều hành đoàn MICE", name: "Phạm Quỳnh Chi", phone: "0909.882.441", note: "Hỗ trợ âm thanh & backdrop Gala" },
    ],
    itinerary: [
      {
        dayNumber: 1,
        dateLabel: "26/12/2026",
        title: "Bay Phú Quốc – Nhận phòng Resort – Sunset Town",
        attractions: ["Thị trấn Hoàng Hôn", "Cầu Hôn Kiss Bridge"],
        activities: [
          { time: "08:00", title: "Hỗ trợ làm thủ tục bay tại Nội Bài", location: "Ga Quốc nội T1" },
          { time: "16:30", title: "Ngắm hoàng hôn tại Thị trấn Hoàng Hôn", location: "An Thới, Phú Quốc" },
        ],
      },
      {
        dayNumber: 2,
        dateLabel: "27/12/2026",
        title: "Cáp treo Hòn Thơm – Công viên nước Aquatopia – Gala Dinner",
        attractions: ["Cáp treo 3 dây Hòn Thơm", "Bãi Sao"],
        activities: [
          { time: "08:30", title: "Trải nghiệm cáp treo vượt biển Hòn Thơm", location: "Ga An Thới" },
          { time: "18:30", title: "Gala Dinner doanh nghiệp bên bãi biển", location: "Emerald Bay" },
        ],
      },
    ],
    passengers: [
      { id: "PQ1", index: 1, fullName: "Nguyễn Hải Đăng", roleLabel: "Trưởng đoàn MICE", ageGroup: "Người lớn", cabinOrSeat: "Phòng 501", maskedIdNumber: "********6621", contactPhone: "0989.110.220", specialNote: "Điều phối lịch Gala với MC", isCheckedIn: false },
      { id: "PQ2", index: 2, fullName: "Trần Thanh Hằng", roleLabel: "Thành viên", ageGroup: "Người lớn", cabinOrSeat: "Phòng 502", maskedIdNumber: "********5108", specialNote: "Đi cùng 02 bé nhỏ, cần xe đẩy", isCheckedIn: false },
    ],
    milestones: [
      { id: "PM1", order: 1, dayLabel: "Ngày 1 (26/12)", scheduledTime: "08:00", title: "Hỗ trợ check-in sân bay Nội Bài cho 40 khách", location: "Sân bay Nội Bài", status: "CHUA_BAT_DAU", guideNote: "Phối hợp cùng HDV Chính Hoàng Kim Ngân.", photos: [] },
      { id: "PM2", order: 2, dayLabel: "Ngày 2 (27/12)", scheduledTime: "08:30", title: "Khởi hành tuyến Cáp treo Hòn Thơm", location: "Ga An Thới", status: "CHUA_BAT_DAU", guideNote: "", photos: [] },
    ],
  },
  {
    id: "DPV-DEP-2026-DNA02",
    departureCode: "DPV-DEP-2026-DNA02",
    tourCode: "TOUR-DN-3N4D",
    tourName: "Khám Phá Đà Nẵng – Phố Cổ Hội An – Bà Nà Hills 4N3Đ",
    regionLabel: "Miền Trung • Đà Nẵng",
    durationLabel: "4 Ngày 3 Đêm",
    startDate: "05/12/2026",
    endDate: "08/12/2026",
    startDateIso: "2026-12-05",
    meetingPoint: "Sân bay Quốc tế Đà Nẵng — Ga Đến",
    meetingTime: "08:30",
    transportSummary: "Xe 35 chỗ đối tác Đà Nẵng — BKS 43B-045.18",
    accommodationSummary: "Pullman Danang Beach Resort 5★",
    guestCount: 28,
    adultCount: 26,
    childCount: 2,
    guideRole: "HDV_CHINH",
    assignmentStatus: "DA_XAC_NHAN",
    executionStatus: "DA_HOAN_THANH",
    coGuideSummary: "Không có HDV phụ",
    ratingSummary: "4.96 / 5.0 (28/28 khách phản hồi hài lòng)",
    specialNotes: ["Đoàn đã hoàn tất hành trình an toàn và bàn giao báo cáo kết thúc tour."],
    coordinators: [
      { roleLabel: "Quản lý tổng điều hành", name: "Lê Thị Lan Anh", phone: "0901.234.888", note: "Đã nghiệm thu báo cáo đoàn" },
    ],
    itinerary: [
      {
        dayNumber: 1,
        dateLabel: "05/12/2026",
        title: "Đón đoàn Đà Nẵng – Bán đảo Sơn Trà – Biển Mỹ Khê",
        attractions: ["Chùa Linh Ứng", "Biển Mỹ Khê"],
        activities: [{ time: "08:30", title: "Đón đoàn tại sân bay Đà Nẵng", location: "Đà Nẵng" }],
      },
      {
        dayNumber: 2,
        dateLabel: "06/12/2026",
        title: "Bà Nà Hills – Cầu Vàng – Phố cổ Hội An",
        attractions: ["Bà Nà Hills", "Phố cổ Hội An"],
        activities: [{ time: "08:00", title: "Khám phá Bà Nà Hills & Cầu Vàng", location: "Đà Nẵng" }],
      },
    ],
    passengers: [
      { id: "DN1", index: 1, fullName: "Phạm Quốc Việt", roleLabel: "Trưởng đoàn", ageGroup: "Người lớn", cabinOrSeat: "Phòng 310", maskedIdNumber: "********8812", contactPhone: "0935.441.908", specialNote: "Đã gửi đánh giá 5 sao", isCheckedIn: true },
    ],
    milestones: [
      { id: "DM1", order: 1, dayLabel: "Ngày 1 (05/12)", scheduledTime: "08:30", title: "Đón đoàn tại Sân bay Đà Nẵng", location: "Đà Nẵng", status: "HOAN_THANH", completedAt: "05/12 08:40", guideNote: "Đủ 28/28 khách.", photos: [] },
      { id: "DM2", order: 2, dayLabel: "Ngày 4 (08/12)", scheduledTime: "16:30", title: "Tiễn đoàn sân bay — Kết thúc hành trình", location: "Sân bay Đà Nẵng", status: "HOAN_THANH", completedAt: "08/12 16:45", guideNote: "Hoàn thành an toàn, không tồn đọng sự cố.", photos: [] },
    ],
  },
];

export const INITIAL_GUIDE_TASKS: GuideChecklistTask[] = [
  {
    id: "TSK-1",
    departureCode: "DPV-DEP-2026-HL01",
    title: "Kiểm tra danh sách 24/24 bảo hiểm du lịch Bảo Việt",
    detail: "Đối chiếu hợp đồng BV-9921 trước khi chuyển tàu tender.",
    dueLabel: "Đã hoàn tất 07:35",
    priority: "NORMAL",
    isDone: true,
  },
  {
    id: "TSK-2",
    departureCode: "DPV-DEP-2026-HL01",
    title: "Xác nhận thực đơn ăn chay & dị ứng hải sản với Bếp trưởng",
    detail: "2 suất chay trường (Cabin 301, 204) và tránh hải sản có vỏ cho Cabin 204.",
    dueLabel: "Đã hoàn tất 12:10",
    priority: "HIGH",
    isDone: true,
  },
  {
    id: "TSK-3",
    departureCode: "DPV-DEP-2026-HL01",
    title: "Kiểm đếm 24 áo phao cài khóa trước khi xuống xuồng kayak",
    detail: "Bắt buộc theo quy định an toàn Cảng vụ Tuần Châu (bao gồm 04 áo cỡ trẻ em).",
    dueLabel: "Trước 14:30 hôm nay",
    priority: "HIGH",
    isDone: false,
  },
  {
    id: "TSK-4",
    departureCode: "DPV-DEP-2026-SP04",
    title: "Xác nhận nhận phân công đợt Sa Pa – Fansipan (18/12)",
    detail: "Kiểm tra lịch rảnh và bấm xác nhận sẵn sàng trên mục Tour được phân công.",
    dueLabel: "Trước 17:00 hôm nay",
    priority: "NORMAL",
    isDone: false,
  },
];

export const INITIAL_GUIDE_INCIDENTS: GuideIncidentReport[] = [
  {
    id: "INC-1",
    code: "INC-2026-042",
    departureId: "DPV-DEP-2026-HL01",
    departureCode: "DPV-DEP-2026-HL01",
    tourName: "Di Sản Vịnh Hạ Long – Du Thuyền 5 Sao Lan Hạ 3N2Đ",
    category: "THOI_TIET",
    severity: "NGHIEM_TRONG",
    occurredAt: "16/12/2026 08:45",
    location: "Khu vực Hang Sáng Tối — Vịnh Hạ Long",
    description:
      "Ban Quản lý Cảng Tuần Châu phát lệnh hạn chế hoạt động mặt biển từ 09:00 đến 12:00 do dông lốc cục bộ gió giật cấp 7. Toàn bộ 24 hành khách đang an toàn tuyệt đối trên du thuyền 5 sao, tâm lý ổn định.",
    immediateAction:
      "Đưa toàn bộ đoàn vào Lounge tầng 2 tổ chức Cooking Class tạm thời; chưa tự ý cam kết hoàn/đổi lịch chính thức, chờ phê duyệt từ Quản lý tổng.",
    status: "DANG_XU_LY",
    managerFeedback:
      "Quản lý tổng Lê Thị Lan Anh đã tiếp nhận (08:58): Đang thẩm định phương án bù kayak buổi chiều và gói chăm sóc khách. Đề nghị HDV giữ nguyên an toàn đoàn trên tàu.",
    photos: [
      { id: "IP-1", fileName: "cong-van-cam-tau-tuan-chau.jpg", capturedAt: "16/12 08:50", sizeLabel: "1.4 MB" },
      { id: "IP-2", fileName: "radar-gio-giat-cap7.png", capturedAt: "16/12 08:52", sizeLabel: "890 KB" },
    ],
    reportedAt: "16/12/2026 08:53",
  },
  {
    id: "INC-2",
    code: "INC-2026-038",
    departureId: "DPV-DEP-2026-DNA02",
    departureCode: "DPV-DEP-2026-DNA02",
    tourName: "Khám Phá Đà Nẵng – Phố Cổ Hội An – Bà Nà Hills 4N3Đ",
    category: "SUC_KHOE_KHACH",
    severity: "NHE",
    occurredAt: "06/12/2026 14:15",
    location: "Khu du lịch Bà Nà Hills — Làng Pháp",
    description: "01 khách lớn tuổi bị hạ đường huyết nhẹ do đi bộ lâu dưới nắng chiều.",
    immediateAction:
      "HDV đưa khách nghỉ tại phòng y tế Bà Nà, bổ sung nước điện giải và bố trí ghế nghỉ riêng. Sau 25 phút khách ổn định hoàn toàn.",
    status: "DA_GIAI_QUYET",
    managerFeedback: "Ban Điều hành đã ghi nhận biên bản chăm sóc khách và đóng sự cố.",
    photos: [
      { id: "IP-3", fileName: "xac-nhan-y-te-bana.jpg", capturedAt: "06/12 14:40", sizeLabel: "620 KB" },
    ],
    reportedAt: "06/12/2026 14:30",
  },
];

export const INITIAL_GUIDE_NOTIFICATIONS: GuideNotificationItem[] = [
  {
    id: "NTF-1",
    timeLabel: "08:58 hôm nay",
    title: "Phản hồi sự cố #INC-2026-042",
    body: "Quản lý tổng đang duyệt phương án đổi giờ kayak cho đoàn DPV-DEP-2026-HL01.",
    tone: "ERROR",
    href: "/guide/incidents",
    isRead: false,
  },
  {
    id: "NTF-2",
    timeLabel: "08:15 hôm nay",
    title: "Phân công mới cần xác nhận",
    body: "Bạn được gán HDV Chính cho đợt DPV-DEP-2026-SP04 (Sa Pa – Fansipan, 18/12).",
    tone: "WARNING",
    href: "/guide/assigned-tours",
    isRead: false,
  },
  {
    id: "NTF-3",
    timeLabel: "Hôm qua 19:00",
    title: "Lưu ý phục vụ khách VIP Cabin 301",
    body: "Phòng Điều hành đã đặt hoa tươi chúc mừng kỷ niệm cho gia đình anh Trần Anh Tuấn lúc 19:00 tối ngày 2.",
    tone: "INFO",
    href: "/guide/assigned-tours/DPV-DEP-2026-HL01",
    isRead: false,
  },
  {
    id: "NTF-4",
    timeLabel: "09/12 10:20",
    title: "Đã nghiệm thu đoàn DPV-DEP-2026-DNA02",
    body: "Đoàn Đà Nẵng – Hội An đạt đánh giá 4.96/5.0 từ 28 hành khách.",
    tone: "SUCCESS",
    href: "/guide/assigned-tours/DPV-DEP-2026-DNA02",
    isRead: true,
  },
];
