import type {
  DepartmentDeparture,
  DepartmentGuide,
  DepartmentInfo,
  DepartmentMonthlyStat,
  DepartmentPermission,
  DepartmentRequest,
  DepartmentStaff,
  DepartmentTour,
} from "../types/department-head.types";

/**
 * Mock data for the TRUONG_BAN (Department Head) Web UI Template.
 * Mirrors the business semantics, statuses, and permission boundaries of the WPF Desktop template.
 * Demo data only — no Backend API or Database connection.
 */
export const MOCK_DEPARTMENT: DepartmentInfo = {
  code: "BAN-NDBD",
  name: "Ban Nội Địa & Biển Đảo",
  description:
    "Phụ trách vận hành các tour nội địa, biển đảo và combo nghỉ dưỡng do công ty tổ chức.",
  headName: "Phạm Quốc Bảo",
  headInitials: "QB",
  email: "bao.pq@dpvtour.demo",
  phone: "0901 234 567",
  office: "Tầng 3 - Văn phòng DPV Tour (Demo)",
  establishedDate: "12/03/2022",
  statusLabel: "Đang hoạt động",
  statusTone: "SUCCESS",
  scopeSummary: "Nội địa • Biển đảo • Nghỉ dưỡng",
};

export const MOCK_PERMISSIONS: DepartmentPermission[] = [
  { action: "Xem thông tin phòng ban được phân công", allowed: true, note: "Chỉ phòng ban của Trưởng ban" },
  { action: "Xem nhân sự và hướng dẫn viên thuộc ban", allowed: true, note: "Không xem dữ liệu ban khác" },
  { action: "Theo dõi Tour và đợt khởi hành được giao", allowed: true, note: "Chỉ xem trong phạm vi ban" },
  {
    action: "Đề xuất phân công hướng dẫn viên",
    allowed: true,
    note: "Chờ Quản lý tổng phê duyệt (cần xác minh ROLE_PERMISSION_MATRIX)",
  },
  { action: "Xử lý yêu cầu thuộc phạm vi phụ trách", allowed: true, note: "Yêu cầu vượt quyền chuyển cấp trên" },
  { action: "Tạo / xóa phòng ban", allowed: false, note: "Chỉ ADMIN" },
  { action: "Thay đổi quyền hạn nhân sự", allowed: false, note: "Chỉ ADMIN" },
  { action: "Tạo / sửa Tour toàn công ty", allowed: false, note: "Chỉ QUAN_LY_TONG" },
];

export const INITIAL_STAFF: DepartmentStaff[] = [
  { code: "NV-0101", fullName: "Trần Thu Hà", initials: "TH", position: "Điều hành tour", email: "ha.tt@dpvtour.demo", phone: "0912 100 101", joinDate: "05/04/2022", statusKey: "HOAT_DONG", statusLabel: "Đang làm việc", statusTone: "SUCCESS", workloadPercent: 85, currentFocus: "Điều hành 3 đợt khởi hành tuần này" },
  { code: "NV-0102", fullName: "Lê Minh Khang", initials: "MK", position: "Điều hành tour", email: "khang.lm@dpvtour.demo", phone: "0912 100 102", joinDate: "18/07/2022", statusKey: "HOAT_DONG", statusLabel: "Đang làm việc", statusTone: "SUCCESS", workloadPercent: 70, currentFocus: "Theo dõi tour Phú Quốc 4N3Đ" },
  { code: "NV-0103", fullName: "Nguyễn Bảo Ngọc", initials: "BN", position: "Chuyên viên sản phẩm", email: "ngoc.nb@dpvtour.demo", phone: "0912 100 103", joinDate: "01/10/2022", statusKey: "HOAT_DONG", statusLabel: "Đang làm việc", statusTone: "SUCCESS", workloadPercent: 60, currentFocus: "Cập nhật lịch trình combo Côn Đảo" },
  { code: "NV-0104", fullName: "Võ Hoàng Phúc", initials: "HP", position: "Điều phối HDV", email: "phuc.vh@dpvtour.demo", phone: "0912 100 104", joinDate: "22/02/2023", statusKey: "HOAT_DONG", statusLabel: "Đang làm việc", statusTone: "SUCCESS", workloadPercent: 92, currentFocus: "Cân đối lịch HDV cuối tháng 12" },
  { code: "NV-0105", fullName: "Đặng Mai Anh", initials: "MA", position: "Hỗ trợ vận hành", email: "anh.dm@dpvtour.demo", phone: "0912 100 105", joinDate: "09/06/2023", statusKey: "NGHI_PHEP", statusLabel: "Nghỉ phép", statusTone: "WARNING", workloadPercent: 0, currentFocus: "Nghỉ phép đến 15/12" },
  { code: "NV-0106", fullName: "Bùi Quang Huy", initials: "QH", position: "Chuyên viên sản phẩm", email: "huy.bq@dpvtour.demo", phone: "0912 100 106", joinDate: "14/11/2023", statusKey: "HOAT_DONG", statusLabel: "Đang làm việc", statusTone: "SUCCESS", workloadPercent: 55, currentFocus: "Khảo sát điểm đến Lý Sơn" },
  { code: "NV-0107", fullName: "Phan Thị Yến", initials: "TY", position: "Hỗ trợ vận hành", email: "yen.pt@dpvtour.demo", phone: "0912 100 107", joinDate: "03/03/2024", statusKey: "HOAT_DONG", statusLabel: "Đang làm việc", statusTone: "SUCCESS", workloadPercent: 48, currentFocus: "Xác nhận dịch vụ nhà cung cấp" },
  { code: "NV-0108", fullName: "Hoàng Đức Long", initials: "DL", position: "Điều hành tour", email: "long.hd@dpvtour.demo", phone: "0912 100 108", joinDate: "20/08/2024", statusKey: "DA_KHOA", statusLabel: "Tạm khóa", statusTone: "ERROR", workloadPercent: 0, currentFocus: "Tài khoản đang tạm khóa (do ADMIN)" },
];

export const INITIAL_GUIDES: DepartmentGuide[] = [
  { code: "HDV-201", fullName: "Nguyễn Văn Tâm", initials: "VT", languages: "Việt, Anh", specialty: "Biển đảo", rating: 4.9, toursThisYear: 41, availabilityKey: "DANG_DI_TOUR", availabilityLabel: "Đang đi tour", availabilityTone: "INFO", currentAssignment: "DEP-PQ-1204 • Phú Quốc 4N3Đ", phone: "0933 201 201" },
  { code: "HDV-202", fullName: "Lý Thị Hồng Nhung", initials: "HN", languages: "Việt, Anh, Hàn", specialty: "Nghỉ dưỡng", rating: 4.8, toursThisYear: 37, availabilityKey: "SAN_SANG", availabilityLabel: "Sẵn sàng", availabilityTone: "SUCCESS", currentAssignment: "Chưa có lịch", phone: "0933 202 202" },
  { code: "HDV-203", fullName: "Trịnh Quốc Việt", initials: "QV", languages: "Việt, Anh", specialty: "Văn hóa - lịch sử", rating: 4.7, toursThisYear: 33, availabilityKey: "SAN_SANG", availabilityLabel: "Sẵn sàng", availabilityTone: "SUCCESS", currentAssignment: "Chưa có lịch", phone: "0933 203 203" },
  { code: "HDV-204", fullName: "Đỗ Thanh Tú", initials: "TT", languages: "Việt, Nhật", specialty: "Biển đảo", rating: 4.9, toursThisYear: 29, availabilityKey: "DANG_DI_TOUR", availabilityLabel: "Đang đi tour", availabilityTone: "INFO", currentAssignment: "DEP-CD-1208 • Côn Đảo 3N2Đ", phone: "0933 204 204" },
  { code: "HDV-205", fullName: "Mai Phương Thảo", initials: "PT", languages: "Việt, Anh, Trung", specialty: "Nội địa tổng hợp", rating: 4.6, toursThisYear: 25, availabilityKey: "NGHI_PHEP", availabilityLabel: "Nghỉ phép", availabilityTone: "WARNING", currentAssignment: "Nghỉ phép đến 20/12", phone: "0933 205 205" },
  { code: "HDV-206", fullName: "Lương Gia Bảo", initials: "GB", languages: "Việt, Anh", specialty: "Mạo hiểm - trekking", rating: 4.8, toursThisYear: 31, availabilityKey: "SAN_SANG", availabilityLabel: "Sẵn sàng", availabilityTone: "SUCCESS", currentAssignment: "Chưa có lịch", phone: "0933 206 206" },
];

export const INITIAL_TOURS: DepartmentTour[] = [
  { code: "TOUR-PQ-4N3D", name: "Phú Quốc 4N3Đ - Nghỉ dưỡng đảo ngọc", destination: "Phú Quốc", duration: "4 ngày 3 đêm", price: "8.900.000đ", statusKey: "DANG_BAN", statusLabel: "Đang bán", statusTone: "SUCCESS", activeDepartures: 4, highlights: "Grand World, câu cá, lặn ngắm san hô" },
  { code: "TOUR-CD-3N2D", name: "Côn Đảo 3N2Đ - Hành trình tâm linh", destination: "Côn Đảo", duration: "3 ngày 2 đêm", price: "7.450.000đ", statusKey: "DANG_BAN", statusLabel: "Đang bán", statusTone: "SUCCESS", activeDepartures: 2, highlights: "Nghĩa trang Hàng Dương, Hòn Bảy Cạnh" },
  { code: "TOUR-LS-3N2D", name: "Lý Sơn 3N2Đ - Vương quốc tỏi", destination: "Lý Sơn", duration: "3 ngày 2 đêm", price: "4.990.000đ", statusKey: "DANG_BAN", statusLabel: "Đang bán", statusTone: "SUCCESS", activeDepartures: 3, highlights: "Cổng Tò Vò, đảo Bé, cắm trại" },
  { code: "TOUR-NT-2N1D", name: "Nha Trang 2N1Đ - Biển xanh cuối tuần", destination: "Nha Trang", duration: "2 ngày 1 đêm", price: "2.790.000đ", statusKey: "TAM_DUNG", statusLabel: "Tạm dừng", statusTone: "NEUTRAL", activeDepartures: 0, highlights: "Vinpearl, 4 đảo, hải sản địa phương" },
  { code: "TOUR-HL-2N1D", name: "Vịnh Hạ Long 2N1Đ - Du thuyền 5 sao", destination: "Hạ Long", duration: "2 ngày 1 đêm", price: "5.200.000đ", statusKey: "CHO_DUYET", statusLabel: "Chờ duyệt", statusTone: "WARNING", activeDepartures: 0, highlights: "Du thuyền qua đêm, hang Sửng Sốt" },
];

export const INITIAL_DEPARTURES: DepartmentDeparture[] = [
  { code: "DEP-PQ-1204", tourCode: "TOUR-PQ-4N3D", tourName: "Phú Quốc 4N3Đ", startDate: "04/12/2026", endDate: "07/12/2026", booked: 28, capacity: 30, statusLabel: "Đang diễn ra", statusTone: "INFO", daysUntilStart: -8, guideName: "Nguyễn Văn Tâm", assignmentKey: "DA_PHAN_CONG", assignmentLabel: "Đã phân công", assignmentTone: "SUCCESS" },
  { code: "DEP-CD-1208", tourCode: "TOUR-CD-3N2D", tourName: "Côn Đảo 3N2Đ", startDate: "08/12/2026", endDate: "10/12/2026", booked: 22, capacity: 25, statusLabel: "Đang diễn ra", statusTone: "INFO", daysUntilStart: -4, guideName: "Đỗ Thanh Tú", assignmentKey: "DA_PHAN_CONG", assignmentLabel: "Đã phân công", assignmentTone: "SUCCESS" },
  { code: "DEP-LS-1218", tourCode: "TOUR-LS-3N2D", tourName: "Lý Sơn 3N2Đ", startDate: "18/12/2026", endDate: "20/12/2026", booked: 18, capacity: 28, statusLabel: "Sắp khởi hành", statusTone: "WARNING", daysUntilStart: 6, guideName: "", assignmentKey: "THIEU_HDV", assignmentLabel: "Thiếu HDV", assignmentTone: "ERROR" },
  { code: "DEP-PQ-1222", tourCode: "TOUR-PQ-4N3D", tourName: "Phú Quốc 4N3Đ", startDate: "22/12/2026", endDate: "25/12/2026", booked: 30, capacity: 30, statusLabel: "Đã đủ chỗ", statusTone: "SUCCESS", daysUntilStart: 10, guideName: "Lý Thị Hồng Nhung", assignmentKey: "CHO_PHE_DUYET", assignmentLabel: "Chờ phê duyệt", assignmentTone: "WARNING" },
  { code: "DEP-LS-1226", tourCode: "TOUR-LS-3N2D", tourName: "Lý Sơn 3N2Đ", startDate: "26/12/2026", endDate: "28/12/2026", booked: 12, capacity: 28, statusLabel: "Đang mở bán", statusTone: "SUCCESS", daysUntilStart: 14, guideName: "", assignmentKey: "THIEU_HDV", assignmentLabel: "Thiếu HDV", assignmentTone: "ERROR" },
  { code: "DEP-PQ-1230", tourCode: "TOUR-PQ-4N3D", tourName: "Phú Quốc 4N3Đ - Tết Dương lịch", startDate: "30/12/2026", endDate: "02/01/2027", booked: 26, capacity: 30, statusLabel: "Đang mở bán", statusTone: "SUCCESS", daysUntilStart: 18, guideName: "", assignmentKey: "THIEU_HDV", assignmentLabel: "Thiếu HDV", assignmentTone: "ERROR" },
  { code: "DEP-CD-0105", tourCode: "TOUR-CD-3N2D", tourName: "Côn Đảo 3N2Đ", startDate: "05/01/2027", endDate: "07/01/2027", booked: 9, capacity: 25, statusLabel: "Đang mở bán", statusTone: "SUCCESS", daysUntilStart: 24, guideName: "Lương Gia Bảo", assignmentKey: "DA_PHAN_CONG", assignmentLabel: "Đã phân công", assignmentTone: "SUCCESS" },
];

export const INITIAL_REQUESTS: DepartmentRequest[] = [
  { code: "REQ-2412-031", typeKey: "PHAN_CONG_HDV", typeLabel: "Phân công HDV", title: "Đợt DEP-LS-1218 còn 6 ngày khởi hành chưa có HDV", detail: "Cần chọn HDV phù hợp (biển đảo, tiếng Anh) cho đợt Lý Sơn 18/12.", requestedBy: "Hệ thống cảnh báo", createdAt: "Hôm nay 08:10", priorityLabel: "Khẩn", priorityTone: "ERROR", requiresUpperApproval: false, statusKey: "CHO_XU_LY", statusLabel: "Chờ xử lý", statusTone: "WARNING" },
  { code: "REQ-2412-030", typeKey: "NGHI_PHEP", typeLabel: "Nghỉ phép", title: "HDV Mai Phương Thảo xin nghỉ phép 14-20/12", detail: "Lý do: việc gia đình. Không trùng đợt khởi hành đã phân công.", requestedBy: "Mai Phương Thảo (HDV)", createdAt: "Hôm qua 16:45", priorityLabel: "Trung bình", priorityTone: "WARNING", requiresUpperApproval: false, statusKey: "CHO_XU_LY", statusLabel: "Chờ xử lý", statusTone: "WARNING" },
  { code: "REQ-2412-029", typeKey: "SU_CO", typeLabel: "Sự cố", title: "Chậm chuyến tàu cao tốc Côn Đảo ngày 08/12", detail: "Đoàn DEP-CD-1208 chậm 90 phút. HDV đã thông báo khách, cần xác nhận phương án.", requestedBy: "Đỗ Thanh Tú (HDV)", createdAt: "08/12 09:20", priorityLabel: "Cao", priorityTone: "ERROR", requiresUpperApproval: true, statusKey: "CHO_XU_LY", statusLabel: "Chờ xử lý", statusTone: "WARNING" },
  { code: "REQ-2412-028", typeKey: "DIEU_CHINH", typeLabel: "Điều chỉnh lịch", title: "Đề xuất đổi HDV đợt DEP-PQ-1222", detail: "Đổi từ Trịnh Quốc Việt sang Lý Thị Hồng Nhung do trùng lịch đào tạo.", requestedBy: "Võ Hoàng Phúc (Điều phối HDV)", createdAt: "07/12 14:05", priorityLabel: "Trung bình", priorityTone: "WARNING", requiresUpperApproval: true, statusKey: "CHO_XU_LY", statusLabel: "Chờ xử lý", statusTone: "WARNING" },
  { code: "REQ-2412-027", typeKey: "PHAN_CONG_HDV", typeLabel: "Phân công HDV", title: "Đợt DEP-PQ-1230 (Tết Dương lịch) chưa có HDV", detail: "Đợt đông khách, nên chọn HDV có đánh giá từ 4.8 trở lên.", requestedBy: "Hệ thống cảnh báo", createdAt: "06/12 10:00", priorityLabel: "Cao", priorityTone: "ERROR", requiresUpperApproval: false, statusKey: "CHO_XU_LY", statusLabel: "Chờ xử lý", statusTone: "WARNING" },
];

export const MOCK_MONTHLY_STATS: DepartmentMonthlyStat[] = [
  { month: "T07", departures: 14, guests: 312, onTimeRate: 94.0, barPercent: 58 },
  { month: "T08", departures: 18, guests: 401, onTimeRate: 92.5, barPercent: 74 },
  { month: "T09", departures: 12, guests: 268, onTimeRate: 95.0, barPercent: 50 },
  { month: "T10", departures: 20, guests: 455, onTimeRate: 91.0, barPercent: 83 },
  { month: "T11", departures: 22, guests: 496, onTimeRate: 93.5, barPercent: 92 },
  { month: "T12", departures: 24, guests: 521, onTimeRate: 90.0, barPercent: 100 },
];

export const MOCK_NOTIFICATIONS = [
  { id: "n1", time: "08:10", text: "Đợt DEP-LS-1218 khởi hành sau 6 ngày nhưng chưa có HDV." },
  { id: "n2", time: "Hôm qua", text: "HDV Mai Phương Thảo gửi yêu cầu nghỉ phép 14–20/12." },
  { id: "n3", time: "08/12", text: "Sự cố chậm tàu cao tốc Côn Đảo (DEP-CD-1208) chờ xác nhận phương án." },
];
