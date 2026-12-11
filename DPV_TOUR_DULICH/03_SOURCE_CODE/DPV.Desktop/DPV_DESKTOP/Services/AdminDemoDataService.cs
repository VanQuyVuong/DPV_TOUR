using DPV_DESKTOP.Models;

namespace DPV_DESKTOP.Services;

/// <summary>
/// Cung cấp dữ liệu mẫu (DEMO) phục vụ minh họa ADMIN Desktop UI Template.
/// Không kết nối Backend API hoặc MongoDB trong giai đoạn Template.
/// </summary>
public interface IAdminDemoDataService
{
    IReadOnlyList<KpiMetricItem> GetDashboardKpis(string periodKey);
    IReadOnlyList<WeeklyChartPoint> GetDashboardWeeklyTrend(string periodKey);
    IReadOnlyList<PendingTourItem> GetPendingTours();
    IReadOnlyList<DepartmentWorkloadItem> GetDepartmentWorkloads();
    IReadOnlyList<RecentAuditItem> GetRecentAudits();
    IReadOnlyList<AccountDemoItem> GetAccounts();
    IReadOnlyList<DepartmentDemoItem> GetDepartments();
    IReadOnlyList<MasterCategoryDemoItem> GetMasterCategories();
    IReadOnlyList<KpiMetricItem> GetReportKpis(string periodKey);
    IReadOnlyList<WeeklyChartPoint> GetReportWeeklyFinance(string periodKey);
    IReadOnlyList<RevenueSegmentDemoItem> GetRevenueSegments(string periodKey);
    IReadOnlyList<TourPerformanceDemoItem> GetTourPerformance();
}

public sealed class AdminDemoDataService : IAdminDemoDataService
{
    public IReadOnlyList<KpiMetricItem> GetDashboardKpis(string periodKey)
    {
        var multiplier = periodKey switch
        {
            "Hôm nay" => 0.08,
            "7 ngày qua" => 0.28,
            "Quý này" => 2.85,
            _ => 1.0
        };

        var bookings = Math.Max(18, (int)Math.Round(864 * multiplier));
        var revenueBillion = Math.Round(6.84 * multiplier, 2);

        return
        [
            new("TỔNG TÀI KHOẢN ACTIVE", "1.248", "tài khoản", "+12%", "1.150 Khách • 42 HDV • 36 NV • 20 QL/TB", "IconAccounts", "INFO", 88),
            new("TOUR CHỜ PHÊ DUYỆT", "04", "sản phẩm mới", "Cần duyệt", "Gồm đề xuất từ QUAN_LY_TONG (Đà Nẵng & Quảng Nam)", "IconApprovals", "WARNING", 40),
            new("BOOKING & DOANH THU (DEMO)", bookings.ToString("N0"), "đơn đặt", "+18.4%", $"Giá trị ước tính: {revenueBillion:0.00} Tỷ VNĐ", "IconReports", "SUCCESS", 91),
            new("PHÒNG BAN VẬN HÀNH", "07", "phòng / ban", "06 chính thức", "01 đề xuất mới chờ ADMIN phê duyệt", "IconDepartments", "TEAL", 86)
        ];
    }

    public IReadOnlyList<WeeklyChartPoint> GetDashboardWeeklyTrend(string periodKey)
    {
        var scale = periodKey switch
        {
            "Hôm nay" => 0.45,
            "7 ngày qua" => 0.72,
            "Quý này" => 1.0,
            _ => 0.90
        };

        return
        [
            new("Tuần 1", "01–07", 1.45 * scale, 96 * scale, 182, 64 * scale, "1.45 Tỷ đ • 182 bookings"),
            new("Tuần 2", "08–14", 1.88 * scale, 128 * scale, 224, 88 * scale, "1.88 Tỷ đ • 224 bookings"),
            new("Tuần 3 ★", "15–21", 2.34 * scale, 162 * scale, 312, 118 * scale, "2.34 Tỷ đ • 312 bookings (Cao điểm)", true),
            new("Tuần 4", "22–28", 1.92 * scale, 134 * scale, 246, 94 * scale, "1.92 Tỷ đ • 246 bookings"),
            new("Tuần 5", "Dự báo", 1.56 * scale, 108 * scale, 198, 76 * scale, "1.56 Tỷ đ • Dự báo")
        ];
    }

    public IReadOnlyList<PendingTourItem> GetPendingTours() =>
    [
        new("TOUR-DN-3N4D", "Khám Phá Đà Nẵng – Bà Nà – Sơn Trà 3N4Đ", "Nội Địa", "5.490.000 đ", "Ban Tour Đà Nẵng (Đề xuất)", "Lê Thị Lan Anh", "QUAN_LY_TONG", "14:20 Hôm nay", "CHO_DUYET", "Chờ duyệt"),
        new("TOUR-QN-2N3D", "Di Sản Quảng Nam – Hội An – Mỹ Sơn 2N3Đ", "Nội Địa", "3.890.000 đ", "Ban Tour Đà Nẵng (Đề xuất)", "Lê Thị Lan Anh", "QUAN_LY_TONG", "14:05 Hôm nay", "CHO_DUYET", "Chờ duyệt"),
        new("TOUR-VN-PQ4N3D", "Thiên Đường Biển Đảo Phú Quốc 4N3Đ", "Nội Địa", "5.890.000 đ", "Ban Tour Nội Địa", "Nguyễn Văn Huy", "QUAN_LY_TONG", "11:45 Hôm nay", "CHO_DUYET", "Chờ duyệt"),
        new("TOUR-INT-JPN5N", "Tokyo – Núi Phú Sĩ Mùa Lá Đỏ 5N4Đ", "Quốc Tế", "32.500.000 đ", "Ban Tour Quốc Tế", "Lê Mai Hương", "QUAN_LY_TONG", "09:15 Hôm nay", "CHO_DUYET", "Chờ duyệt")
    ];

    public IReadOnlyList<DepartmentWorkloadItem> GetDepartmentWorkloads() =>
    [
        new("Ban Tour Nội Địa & Biển Đảo", 24, "Đang điều hành: 18 tour • 18 HDV", "Công suất 88%", 88, "INFO"),
        new("Ban Tour Quốc Tế (Outbound)", 16, "Đang điều hành: 12 tour • 12 HDV đa ngữ", "Công suất 72%", 72, "TEAL"),
        new("Ban Điều Hành Vận Chuyển", 18, "Điều phối: 45 xe đối tác & vé máy bay", "Cao điểm 92%", 92, "WARNING"),
        new("Ban Chăm Sóc Khách Hàng", 12, "Hỗ trợ 24/7 • CSAT 4.88 / 5.0", "Ổn định 68%", 68, "SUCCESS")
    ];

    public IReadOnlyList<RecentAuditItem> GetRecentAudits() =>
    [
        new("14:20", "Phê duyệt", "WARNING", "Lê Thị Lan Anh (QUAN_LY_TONG) gửi duyệt 02 Tour khu vực Đà Nẵng – Quảng Nam", "Trạng thái: NHAP → CHO_DUYET"),
        new("10:45", "Phân quyền", "INFO", "Trần Đăng Khoa (ADMIN) cập nhật quyền vai trò cho tài khoản minhdan.dept", "Vai trò: TRUONG_BAN • Ban Tour Nội Địa"),
        new("09:30", "Bảo mật", "ERROR", "Khóa tạm thời tài khoản tam_spammer99 do phát hiện spam đăng nhập", "Chính sách Soft-Lock • Không xóa cứng"),
        new("08:15", "Danh mục", "TEAL", "Cập nhật dữ liệu điểm đến Bà Nà Hills & Cầu Vàng (DIA_DIEM)", "Đồng bộ Master Data mẫu")
    ];

    public IReadOnlyList<AccountDemoItem> GetAccounts() =>
    [
        new() { Id = "ACC-001", Username = "hoangkhoa.admin", FullName = "Trần Đăng Khoa", Initials = "TK", Email = "hoangkhoa@dpvtravel.com", Phone = "0912 345 678", RoleCode = "ADMIN", DepartmentName = "Ban Giám Đốc (HQ Hà Nội)", StatusCode = "HOAT_DONG", StatusLabel = "Hoạt động", CreatedDate = "12/01/2024", AvatarTone = "DARK" },
        new() { Id = "ACC-002", Username = "lelan.manager", FullName = "Lê Thị Lan Anh", Initials = "LA", Email = "lanthi.le@dpvtravel.com", Phone = "0988 234 567", RoleCode = "QUAN_LY_TONG", DepartmentName = "Khối Điều Hành Tour", StatusCode = "HOAT_DONG", StatusLabel = "Hoạt động", CreatedDate = "15/03/2024", AvatarTone = "INFO" },
        new() { Id = "ACC-003", Username = "minhdang.dept", FullName = "Trần Minh Đăng", Initials = "MĐ", Email = "minhdang@dpvtravel.com", Phone = "0904 112 334", RoleCode = "TRUONG_BAN", DepartmentName = "Ban Tour Nội Địa & Biển Đảo", StatusCode = "HOAT_DONG", StatusLabel = "Hoạt động", CreatedDate = "02/06/2024", AvatarTone = "INFO" },
        new() { Id = "ACC-004", Username = "lanhuong.intl", FullName = "Vũ Thị Lan Hương", Initials = "LH", Email = "lanhuong@dpvtravel.com", Phone = "0909 556 778", RoleCode = "TRUONG_BAN", DepartmentName = "Ban Tour Quốc Tế (Outbound)", StatusCode = "HOAT_DONG", StatusLabel = "Hoạt động", CreatedDate = "10/06/2024", AvatarTone = "INFO" },
        new() { Id = "ACC-005", Username = "tuananh.guide", FullName = "Nguyễn Tuấn Anh", Initials = "TA", Email = "tuananh.guide@dpvtravel.com", Phone = "0971 889 900", RoleCode = "HDV", DepartmentName = "Ban Tour Nội Địa & Biển Đảo", StatusCode = "HOAT_DONG", StatusLabel = "Hoạt động", CreatedDate = "20/07/2024", AvatarTone = "TEAL" },
        new() { Id = "ACC-006", Username = "minhthu.guide", FullName = "Phạm Minh Thư", Initials = "MT", Email = "minhthu.guide@dpvtravel.com", Phone = "0962 441 209", RoleCode = "HDV", DepartmentName = "Ban Tour Quốc Tế (Outbound)", StatusCode = "HOAT_DONG", StatusLabel = "Hoạt động", CreatedDate = "05/08/2024", AvatarTone = "TEAL" },
        new() { Id = "ACC-007", Username = "namnguyen.cus", FullName = "Nguyễn Hoàng Nam", Initials = "HN", Email = "hoangnam.dev@gmail.com", Phone = "0935 999 123", RoleCode = "KHACH_HANG", DepartmentName = "—", StatusCode = "HOAT_DONG", StatusLabel = "Hoạt động", CreatedDate = "10/08/2024", AvatarTone = "NEUTRAL" },
        new() { Id = "ACC-008", Username = "tam_spammer99", FullName = "Vũ Văn Tạm", Initials = "VT", Email = "spammer99@tempmail.com", Phone = "Chưa xác thực SĐT", RoleCode = "KHACH_HANG", DepartmentName = "—", StatusCode = "DA_KHOA", StatusLabel = "Đã khóa", CreatedDate = "28/10/2025", AvatarTone = "ERROR" }
    ];

    public IReadOnlyList<DepartmentDemoItem> GetDepartments() =>
    [
        new() { Code = "BAN-NOIDIA", Name = "Ban Tour Nội Địa & Biển Đảo", Region = "Hà Nội (HQ)", ManagerName = "Trần Minh Đăng", ManagerUsername = "minhdang.dept", StaffCount = 24, GuideCount = 18, ActiveTourCount = 18, StatusCode = "CHINH_THUC", StatusLabel = "Đang hoạt động", CreatedBy = "Trần Đăng Khoa", CreatedByRole = "ADMIN", ApprovedBy = "Trần Đăng Khoa", IconKey = "IconDepartments", ScopeDescription = "Chuyên trách khảo sát, vận hành, kiểm soát chất lượng các tour nội địa miền Bắc, miền Trung và biển đảo." },
        new() { Code = "BAN-OUTBOUND", Name = "Ban Tour Quốc Tế (Outbound)", Region = "TP. Hồ Chí Minh", ManagerName = "Vũ Thị Lan Hương", ManagerUsername = "lanhuong.intl", StaffCount = 16, GuideCount = 12, ActiveTourCount = 12, StatusCode = "CHINH_THUC", StatusLabel = "Đang hoạt động", CreatedBy = "Trần Đăng Khoa", CreatedByRole = "ADMIN", ApprovedBy = "Trần Đăng Khoa", IconKey = "IconTours", ScopeDescription = "Điều hành tour Châu Á, Châu Âu, Úc, Mỹ; phối hợp visa và đội ngũ HDV đa ngữ." },
        new() { Code = "BAN-VANCHUYEN", Name = "Ban Điều Hành Xe & Vận Chuyển", Region = "Hà Nội (HQ)", ManagerName = "Lê Tuấn Anh", ManagerUsername = "tuananh.fleet", StaffCount = 18, GuideCount = 0, ActiveTourCount = 45, StatusCode = "CHINH_THUC", StatusLabel = "Đang hoạt động", CreatedBy = "Trần Đăng Khoa", CreatedByRole = "ADMIN", ApprovedBy = "Trần Đăng Khoa", IconKey = "IconAssignment", ScopeDescription = "Quản lý hợp đồng 45 xe du lịch 29–45 chỗ, Dcar và điều phối vé máy bay đối tác." },
        new() { Code = "BAN-CSKH", Name = "Ban Chăm Sóc Khách Hàng & Hotline", Region = "Hà Nội & TP.HCM", ManagerName = "Nguyễn Hoàng Nam", ManagerUsername = "hoangnam.cskh", StaffCount = 12, GuideCount = 0, ActiveTourCount = 0, StatusCode = "CHINH_THUC", StatusLabel = "Đang hoạt động", CreatedBy = "Trần Đăng Khoa", CreatedByRole = "ADMIN", ApprovedBy = "Trần Đăng Khoa", IconKey = "IconAccounts", ScopeDescription = "Trực ca luân phiên 24/7, xử lý hỗ trợ booking, phản hồi và đánh giá khách hàng." },
        new() { Code = "BAN-MICE", Name = "Ban Sự Kiện & Đoàn Doanh Nghiệp (MICE)", Region = "TP. Hồ Chí Minh", ManagerName = "Phạm Quỳnh Chi", ManagerUsername = "quynhchi.mice", StaffCount = 14, GuideCount = 6, ActiveTourCount = 8, StatusCode = "CHINH_THUC", StatusLabel = "Đang hoạt động", CreatedBy = "Lê Thị Lan Anh", CreatedByRole = "QUAN_LY_TONG", ApprovedBy = "Trần Đăng Khoa", IconKey = "IconCategories", ScopeDescription = "Thiết kế tour riêng, team building và hội nghị cho doanh nghiệp quy mô > 300 khách." },
        new() { Code = "BAN-TAICHINH", Name = "Ban Kế Toán & Đối Soát Doanh Thu", Region = "Hà Nội (HQ)", ManagerName = "Đặng Thu Trang", ManagerUsername = "thutrang.finance", StaffCount = 14, GuideCount = 0, ActiveTourCount = 0, StatusCode = "CHINH_THUC", StatusLabel = "Đang hoạt động", CreatedBy = "Trần Đăng Khoa", CreatedByRole = "ADMIN", ApprovedBy = "Trần Đăng Khoa", IconKey = "IconReports", ScopeDescription = "Đối soát giao dịch thanh toán, hủy booking và quy trình hoàn tiền nội bộ." },
        new() { Code = "BAN-DANANG", Name = "Ban Tour Khu Vực Đà Nẵng – Quảng Nam", Region = "Đà Nẵng", ManagerName = "Chưa phân công Trưởng ban", ManagerUsername = "pending", StaffCount = 6, GuideCount = 4, ActiveTourCount = 2, StatusCode = "CHO_PHE_DUYET", StatusLabel = "Chờ phê duyệt", CreatedBy = "Lê Thị Lan Anh", CreatedByRole = "QUAN_LY_TONG", ApprovedBy = "Chờ ADMIN duyệt", IconKey = "IconApprovals", ScopeDescription = "Đề xuất thành lập bởi QUAN_LY_TONG nhằm phát triển tuyến Đà Nẵng 3N4Đ và Quảng Nam 2N3Đ." }
    ];

    public IReadOnlyList<MasterCategoryDemoItem> GetMasterCategories() =>
    [
        // QUOC_GIA
        new() { CategoryKey = "QUOC_GIA", Code = "VN", Name = "Việt Nam", GroupOrParent = "Đông Nam Á", Classification = "Nội địa", LinkedTourCount = 42, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Thị trường du lịch nội địa trọng điểm." },
        new() { CategoryKey = "QUOC_GIA", Code = "JP", Name = "Nhật Bản", GroupOrParent = "Đông Á", Classification = "Quốc tế", LinkedTourCount = 12, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Tuyến Tokyo, Osaka, Kyoto, Phú Sĩ." },
        new() { CategoryKey = "QUOC_GIA", Code = "TH", Name = "Thái Lan", GroupOrParent = "Đông Nam Á", Classification = "Quốc tế", LinkedTourCount = 9, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Tuyến Bangkok – Pattaya – Phuket." },
        // TINH_THANH
        new() { CategoryKey = "TINH_THANH", Code = "TT-DN", Name = "Đà Nẵng", GroupOrParent = "Việt Nam", Classification = "Miền Trung", LinkedTourCount = 18, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Trung tâm du lịch biển đảo và nghỉ dưỡng miền Trung." },
        new() { CategoryKey = "TINH_THANH", Code = "TT-QN", Name = "Quảng Nam", GroupOrParent = "Việt Nam", Classification = "Miền Trung", LinkedTourCount = 11, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Phố cổ Hội An, Thánh địa Mỹ Sơn, Cù Lao Chàm." },
        new() { CategoryKey = "TINH_THANH", Code = "TT-QNI", Name = "Quảng Ninh", GroupOrParent = "Việt Nam", Classification = "Miền Bắc", LinkedTourCount = 14, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Vịnh Hạ Long, Yên Tử, Cô Tô." },
        new() { CategoryKey = "TINH_THANH", Code = "TT-KG", Name = "Kiên Giang (Phú Quốc)", GroupOrParent = "Việt Nam", Classification = "Miền Nam", LinkedTourCount = 12, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Quần đảo An Thới, Hòn Thơm, Nam Đảo." },
        // DIA_DIEM
        new() { CategoryKey = "DIA_DIEM", Code = "DD-QN-01", Name = "Vịnh Hạ Long & Hang Sửng Sốt", GroupOrParent = "Quảng Ninh", Classification = "Di sản thiên nhiên", LinkedTourCount = 14, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Tuyến du thuyền 5 sao vịnh Hạ Long và tham quan hang Sửng Sốt." },
        new() { CategoryKey = "DIA_DIEM", Code = "DD-DN-02", Name = "Bà Nà Hills & Cầu Vàng", GroupOrParent = "Đà Nẵng", Classification = "Khu nghỉ dưỡng cao cấp", LinkedTourCount = 18, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Điểm nhấn tuyến Đà Nẵng 3N4Đ, cáp treo và Cầu Vàng." },
        new() { CategoryKey = "DIA_DIEM", Code = "DD-LC-05", Name = "Đỉnh Fansipan & Bản Cát Cát", GroupOrParent = "Lào Cai (Sa Pa)", Classification = "Leo núi & Bản sắc", LinkedTourCount = 9, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Trải nghiệm nóc nhà Đông Dương và văn hóa bản địa." },
        new() { CategoryKey = "DIA_DIEM", Code = "DD-KG-08", Name = "Cáp Treo Hòn Thơm & Bãi Sao", GroupOrParent = "Kiên Giang", Classification = "Biển đảo", LinkedTourCount = 12, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Tuyến cáp treo vượt biển dài nhất thế giới." },
        new() { CategoryKey = "DIA_DIEM", Code = "DD-QN-19", Name = "Bãi tắm Soi Sim (Bảo trì bến tàu)", GroupOrParent = "Quảng Ninh", Classification = "Bãi biển", LinkedTourCount = 0, StatusCode = "INACTIVE", StatusLabel = "Tạm dừng", UpdatedBy = "Trần Đăng Khoa", Description = "Tạm ngừng đón khách du lịch để bảo trì bến tàu." },
        // LOAI_TOUR
        new() { CategoryKey = "LOAI_TOUR", Code = "LT-NGHIDUONG", Name = "Tour Nghỉ Dưỡng Biển Đảo", GroupOrParent = "Master Data", Classification = "Sản phẩm chủ lực", LinkedTourCount = 21, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Nghỉ dưỡng resort 4–5 sao kết hợp trải nghiệm biển." },
        new() { CategoryKey = "LOAI_TOUR", Code = "LT-DISAN", Name = "Tour Di Sản & Văn Hóa", GroupOrParent = "Master Data", Classification = "Văn hóa", LinkedTourCount = 16, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Khám phá di sản UNESCO miền Trung và miền Bắc." },
        new() { CategoryKey = "LOAI_TOUR", Code = "LT-MICE", Name = "Tour Thiết Kế Riêng / MICE", GroupOrParent = "Master Data", Classification = "Doanh nghiệp", LinkedTourCount = 8, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Tour theo yêu cầu riêng cho đoàn doanh nghiệp." },
        // NGON_NGU
        new() { CategoryKey = "NGON_NGU", Code = "VI", Name = "Tiếng Việt", GroupOrParent = "Ngôn ngữ HDV", Classification = "Bản địa", LinkedTourCount = 48, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Ngôn ngữ chính cho toàn bộ tuyến nội địa." },
        new() { CategoryKey = "NGON_NGU", Code = "EN", Name = "Tiếng Anh", GroupOrParent = "Ngôn ngữ HDV", Classification = "Quốc tế", LinkedTourCount = 24, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Yêu cầu bắt buộc cho tuyến Outbound & khách quốc tế." },
        new() { CategoryKey = "NGON_NGU", Code = "JA", Name = "Tiếng Nhật", GroupOrParent = "Ngôn ngữ HDV", Classification = "Chuyên tuyến", LinkedTourCount = 10, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Phục vụ tuyến Nhật Bản và đoàn khách Nhật." },
        // CHUYEN_MON_HDV
        new() { CategoryKey = "CHUYEN_MON_HDV", Code = "CM-NOIDIA", Name = "HDV Nội Địa Chuyên Tuyến Biển Đảo", GroupOrParent = "Năng lực HDV", Classification = "Cấp cao", LinkedTourCount = 18, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Am hiểu tuyến Đà Nẵng, Phú Quốc, Nha Trang, Hạ Long." },
        new() { CategoryKey = "CHUYEN_MON_HDV", Code = "CM-OUTBOUND", Name = "HDV Quốc Tế (Tour Leader)", GroupOrParent = "Năng lực HDV", Classification = "Quốc tế", LinkedTourCount = 12, StatusCode = "ACTIVE", StatusLabel = "Đang dùng", UpdatedBy = "Trần Đăng Khoa", Description = "Có thẻ HDV quốc tế và kinh nghiệm xuất nhập cảnh." }
    ];

    public IReadOnlyList<KpiMetricItem> GetReportKpis(string periodKey)
    {
        var factor = periodKey switch
        {
            "Hôm nay" => 0.05,
            "7 ngày qua" => 0.25,
            "Quý 4/2026" => 2.9,
            "Năm 2026" => 10.6,
            _ => 1.0
        };

        var rev = Math.Round(6.84 * factor, 2);
        var cost = Math.Round(4.12 * factor, 2);
        var bookings = Math.Max(24, (int)Math.Round(864 * factor));
        var departures = Math.Max(6, (int)Math.Round(184 * factor));

        return
        [
            new("DOANH THU BOOKING", $"{rev:0.00} Tỷ", "VNĐ", "+18.4%", "Dữ liệu mẫu tổng hợp theo kỳ", "IconReports", "INFO"),
            new("TỔNG SỐ BOOKING", bookings.ToString("N0"), "đơn đặt", "94.2% thanh toán", "Giá trị TB ~ 7.917.000 đ/đơn", "IconApprovals", "SUCCESS"),
            new("TOUR & DEPARTURE", "48", "Tour Catalog", $"{departures} đợt chạy", "Phân tách riêng Tour & Đợt khởi hành", "IconTours", "TEAL"),
            new("TỶ LỆ LẤP ĐẦY CHỖ", "87.6%", "Occupancy", "+3.2%", "Công suất TB 26/30 khách/đợt", "IconAccounts", "INFO", 87.6),
            new("CHI PHÍ VẬN HÀNH", $"{cost:0.00} Tỷ", "VNĐ", "Biên LN 39.7%", "Vé máy bay, KS, Tàu, HDV, Xe", "IconDepartments", "WARNING")
        ];
    }

    public IReadOnlyList<WeeklyChartPoint> GetReportWeeklyFinance(string periodKey)
    {
        var scale = periodKey switch
        {
            "Hôm nay" => 0.55,
            "7 ngày qua" => 0.75,
            "Quý 4/2026" => 1.0,
            "Năm 2026" => 1.0,
            _ => 0.92
        };

        return
        [
            new("Tuần 1", "1.45 Tỷ đ", 1.45, 118 * scale, 0.88, 72 * scale, "Doanh thu 1.45 Tỷ • Chi phí 0.88 Tỷ"),
            new("Tuần 2", "1.68 Tỷ đ", 1.68, 136 * scale, 1.02, 84 * scale, "Doanh thu 1.68 Tỷ • Chi phí 1.02 Tỷ"),
            new("Tuần 3 ★", "1.98 Tỷ đ", 1.98, 162 * scale, 1.15, 96 * scale, "Doanh thu 1.98 Tỷ • Chi phí 1.15 Tỷ", true),
            new("Tuần 4", "1.73 Tỷ đ", 1.73, 142 * scale, 1.07, 88 * scale, "Doanh thu 1.73 Tỷ • Chi phí 1.07 Tỷ")
        ];
    }

    public IReadOnlyList<RevenueSegmentDemoItem> GetRevenueSegments(string periodKey) =>
    [
        new("Tour Biển Đảo Cao Cấp", 42, "2.87 Tỷ đ", "INFO"),
        new("Tour Khám Phá Núi Tây Bắc", 28, "1.92 Tỷ đ", "TEAL"),
        new("Tour Quốc Tế Châu Á", 20, "1.37 Tỷ đ", "SUCCESS"),
        new("Tour Thiết Kế Riêng (VIP / MICE)", 10, "0.68 Tỷ đ", "WARNING")
    ];

    public IReadOnlyList<TourPerformanceDemoItem> GetTourPerformance() =>
    [
        new("DPV-TOUR-01", "Di Sản Vịnh Hạ Long – Du Thuyền 5 Sao", "Ban Tour Nội Địa & Biển Đảo", 32, 896, "2.947.840.000 đ", "4.95 / 5.0 ★", "ACTIVE", "Hoạt động mạnh"),
        new("DPV-TOUR-12", "Mùa Thu Vàng Tokyo – Núi Phú Sĩ 6N5Đ", "Ban Tour Quốc Tế (Outbound)", 8, 192, "2.600.000.000 đ", "4.92 / 5.0 ★", "ACTIVE", "Hoạt động mạnh"),
        new("DPV-TOUR-18", "Thiên Đường Biển Đảo Phú Quốc Sunset", "Ban Tour Nội Địa & Biển Đảo", 18, 486, "2.308.500.000 đ", "4.90 / 5.0 ★", "HOAT_DONG", "Đạt chỉ tiêu"),
        new("DPV-TOUR-04", "Khám Phá Sapa – Chinh Phục Fansipan", "Ban Tour Nội Địa & Biển Đảo", 24, 640, "1.824.000.000 đ", "4.88 / 5.0 ★", "HOAT_DONG", "Đạt chỉ tiêu"),
        new("DPV-TOUR-22", "Đà Nẵng – Hội An – Bà Nà Hills 3N4Đ", "Ban Tour Khu Vực Đà Nẵng – Quảng Nam", 6, 168, "922.320.000 đ", "4.85 / 5.0 ★", "CHO_DUYET", "Mới đề xuất")
    ];
}
