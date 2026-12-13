using DPV_DESKTOP.Models;
using DPV_DESKTOP.Models.DepartmentHead;

namespace DPV_DESKTOP.Services.DepartmentHead;

public interface IDepartmentHeadDemoDataService
{
    string HeadDisplayName { get; }
    string HeadInitials { get; }
    DepartmentInfoModel GetDepartment();
    IReadOnlyList<DepartmentPermissionItem> GetPermissions();
    IReadOnlyList<DepartmentStaffModel> GetStaff();
    IReadOnlyList<DepartmentGuideModel> GetGuides();
    IReadOnlyList<DepartmentTourModel> GetTours();
    IReadOnlyList<DepartmentDepartureModel> GetDepartures();
    IReadOnlyList<DepartmentRequestModel> GetRequests();
    IReadOnlyList<DepartmentMonthlyStat> GetMonthlyStats();
    IReadOnlyList<KpiMetricItem> GetDashboardKpis();
}

/// <summary>
/// Static mock data for the TRUONG_BAN UI template. Not real data, not connected to any Backend.
/// A single instance keeps state so simulated actions are reflected across screens.
/// </summary>
public sealed class DepartmentHeadDemoDataService : IDepartmentHeadDemoDataService
{
    private readonly List<DepartmentStaffModel> _staff;
    private readonly List<DepartmentGuideModel> _guides;
    private readonly List<DepartmentTourModel> _tours;
    private readonly List<DepartmentDepartureModel> _departures;
    private readonly List<DepartmentRequestModel> _requests;

    public DepartmentHeadDemoDataService()
    {
        _staff = BuildStaff();
        _guides = BuildGuides();
        _tours = BuildTours();
        _departures = BuildDepartures();
        _requests = BuildRequests();
    }

    public string HeadDisplayName => "Phạm Quốc Bảo";
    public string HeadInitials => "QB";

    public DepartmentInfoModel GetDepartment() => new(
        "BAN-NDBD",
        "Ban Nội Địa & Biển Đảo",
        "Phụ trách vận hành các tour nội địa, biển đảo và combo nghỉ dưỡng do công ty tổ chức.",
        HeadDisplayName,
        "bao.pq@dpvtour.demo",
        "0901 234 567",
        "Tầng 3 - Văn phòng DPV Tour (Demo)",
        "12/03/2022",
        "Đang hoạt động",
        "SUCCESS",
        "Nội địa • Biển đảo • Nghỉ dưỡng");

    public IReadOnlyList<DepartmentPermissionItem> GetPermissions() =>
    [
        new("Xem thông tin phòng ban được phân công", true, "Chỉ phòng ban của Trưởng ban"),
        new("Xem nhân sự và hướng dẫn viên thuộc ban", true, "Không xem dữ liệu ban khác"),
        new("Theo dõi Tour và đợt khởi hành được giao", true, "Chỉ xem trong phạm vi ban"),
        new("Đề xuất phân công hướng dẫn viên", true, "Chờ Quản lý tổng phê duyệt (cần xác minh ROLE_PERMISSION_MATRIX)"),
        new("Xử lý yêu cầu thuộc phạm vi phụ trách", true, "Yêu cầu vượt quyền chuyển cấp trên"),
        new("Tạo / xóa phòng ban", false, "Chỉ ADMIN"),
        new("Thay đổi quyền hạn nhân sự", false, "Chỉ ADMIN"),
        new("Tạo / sửa Tour toàn công ty", false, "Chỉ QUAN_LY_TONG")
    ];

    public IReadOnlyList<DepartmentStaffModel> GetStaff() => _staff;
    public IReadOnlyList<DepartmentGuideModel> GetGuides() => _guides;
    public IReadOnlyList<DepartmentTourModel> GetTours() => _tours;
    public IReadOnlyList<DepartmentDepartureModel> GetDepartures() => _departures;
    public IReadOnlyList<DepartmentRequestModel> GetRequests() => _requests;

    public IReadOnlyList<DepartmentMonthlyStat> GetMonthlyStats() =>
    [
        new("T07", 14, 312, 94.0, 58),
        new("T08", 18, 401, 92.5, 74),
        new("T09", 12, 268, 95.0, 50),
        new("T10", 20, 455, 91.0, 83),
        new("T11", 22, 496, 93.5, 92),
        new("T12", 24, 521, 90.0, 100)
    ];

    public IReadOnlyList<KpiMetricItem> GetDashboardKpis()
    {
        var needGuide = _departures.Count(d => d.NeedsGuide);
        var activeGuides = _guides.Count(g => g.AvailabilityKey == "DANG_DI_TOUR");
        var pending = _requests.Count(r => r.IsPending);

        return
        [
            new("Nhân sự trong ban", _staff.Count.ToString(), "người", "+1 tháng này", "Đang hoạt động " + _staff.Count(s => s.StatusKey == "HOAT_DONG"), "IconAccounts", "INFO", 88),
            new("Hướng dẫn viên", _guides.Count.ToString(), "HDV", $"{activeGuides} đang đi tour", "Sẵn sàng " + _guides.Count(g => g.AvailabilityKey == "SAN_SANG"), "IconAssignment", "TEAL", 72),
            new("Đợt khởi hành thiếu HDV", needGuide.ToString(), "đợt", "Cần xử lý sớm", $"Trong tổng {_departures.Count} đợt đang theo dõi", "IconTours", needGuide > 0 ? "ERROR" : "SUCCESS", 100.0 * needGuide / Math.Max(1, _departures.Count)),
            new("Yêu cầu cần xử lý", pending.ToString(), "yêu cầu", "Cập nhật hôm nay", "Gồm phân công, nghỉ phép, sự cố", "IconApprovals", pending > 0 ? "WARNING" : "SUCCESS", 100.0 * pending / Math.Max(1, _requests.Count))
        ];
    }

    private static List<DepartmentStaffModel> BuildStaff() =>
    [
        new() { Code = "NV-0101", FullName = "Trần Thu Hà", Initials = "TH", Position = "Điều hành tour", Email = "ha.tt@dpvtour.demo", Phone = "0912 100 101", JoinDate = "05/04/2022", StatusKey = "HOAT_DONG", StatusLabel = "Đang làm việc", StatusTone = "SUCCESS", WorkloadPercent = 85, CurrentFocus = "Điều hành 3 đợt khởi hành tuần này" },
        new() { Code = "NV-0102", FullName = "Lê Minh Khang", Initials = "MK", Position = "Điều hành tour", Email = "khang.lm@dpvtour.demo", Phone = "0912 100 102", JoinDate = "18/07/2022", StatusKey = "HOAT_DONG", StatusLabel = "Đang làm việc", StatusTone = "SUCCESS", WorkloadPercent = 70, CurrentFocus = "Theo dõi tour Phú Quốc 4N3Đ" },
        new() { Code = "NV-0103", FullName = "Nguyễn Bảo Ngọc", Initials = "BN", Position = "Chuyên viên sản phẩm", Email = "ngoc.nb@dpvtour.demo", Phone = "0912 100 103", JoinDate = "01/10/2022", StatusKey = "HOAT_DONG", StatusLabel = "Đang làm việc", StatusTone = "SUCCESS", WorkloadPercent = 60, CurrentFocus = "Cập nhật lịch trình combo Côn Đảo" },
        new() { Code = "NV-0104", FullName = "Võ Hoàng Phúc", Initials = "HP", Position = "Điều phối HDV", Email = "phuc.vh@dpvtour.demo", Phone = "0912 100 104", JoinDate = "22/02/2023", StatusKey = "HOAT_DONG", StatusLabel = "Đang làm việc", StatusTone = "SUCCESS", WorkloadPercent = 92, CurrentFocus = "Cân đối lịch HDV cuối tháng 12" },
        new() { Code = "NV-0105", FullName = "Đặng Mai Anh", Initials = "MA", Position = "Hỗ trợ vận hành", Email = "anh.dm@dpvtour.demo", Phone = "0912 100 105", JoinDate = "09/06/2023", StatusKey = "NGHI_PHEP", StatusLabel = "Nghỉ phép", StatusTone = "WARNING", WorkloadPercent = 0, CurrentFocus = "Nghỉ phép đến 15/12" },
        new() { Code = "NV-0106", FullName = "Bùi Quang Huy", Initials = "QH", Position = "Chuyên viên sản phẩm", Email = "huy.bq@dpvtour.demo", Phone = "0912 100 106", JoinDate = "14/11/2023", StatusKey = "HOAT_DONG", StatusLabel = "Đang làm việc", StatusTone = "SUCCESS", WorkloadPercent = 55, CurrentFocus = "Khảo sát điểm đến Lý Sơn" },
        new() { Code = "NV-0107", FullName = "Phan Thị Yến", Initials = "TY", Position = "Hỗ trợ vận hành", Email = "yen.pt@dpvtour.demo", Phone = "0912 100 107", JoinDate = "03/03/2024", StatusKey = "HOAT_DONG", StatusLabel = "Đang làm việc", StatusTone = "SUCCESS", WorkloadPercent = 48, CurrentFocus = "Xác nhận dịch vụ nhà cung cấp" },
        new() { Code = "NV-0108", FullName = "Hoàng Đức Long", Initials = "DL", Position = "Điều hành tour", Email = "long.hd@dpvtour.demo", Phone = "0912 100 108", JoinDate = "20/08/2024", StatusKey = "DA_KHOA", StatusLabel = "Tạm khóa", StatusTone = "ERROR", WorkloadPercent = 0, CurrentFocus = "Tài khoản đang tạm khóa (do ADMIN)" }
    ];

    private static List<DepartmentGuideModel> BuildGuides() =>
    [
        new() { Code = "HDV-201", FullName = "Nguyễn Văn Tâm", Initials = "VT", Languages = "Việt, Anh", Specialty = "Biển đảo", Rating = 4.9, ToursThisYear = 41, AvailabilityKey = "DANG_DI_TOUR", AvailabilityLabel = "Đang đi tour", AvailabilityTone = "INFO", CurrentAssignment = "DEP-PQ-1204 • Phú Quốc 4N3Đ", Phone = "0933 201 201" },
        new() { Code = "HDV-202", FullName = "Lý Thị Hồng Nhung", Initials = "HN", Languages = "Việt, Anh, Hàn", Specialty = "Nghỉ dưỡng", Rating = 4.8, ToursThisYear = 37, AvailabilityKey = "SAN_SANG", AvailabilityLabel = "Sẵn sàng", AvailabilityTone = "SUCCESS", Phone = "0933 202 202" },
        new() { Code = "HDV-203", FullName = "Trịnh Quốc Việt", Initials = "QV", Languages = "Việt, Anh", Specialty = "Văn hóa - lịch sử", Rating = 4.7, ToursThisYear = 33, AvailabilityKey = "SAN_SANG", AvailabilityLabel = "Sẵn sàng", AvailabilityTone = "SUCCESS", Phone = "0933 203 203" },
        new() { Code = "HDV-204", FullName = "Đỗ Thanh Tú", Initials = "TT", Languages = "Việt, Nhật", Specialty = "Biển đảo", Rating = 4.9, ToursThisYear = 29, AvailabilityKey = "DANG_DI_TOUR", AvailabilityLabel = "Đang đi tour", AvailabilityTone = "INFO", CurrentAssignment = "DEP-CD-1208 • Côn Đảo 3N2Đ", Phone = "0933 204 204" },
        new() { Code = "HDV-205", FullName = "Mai Phương Thảo", Initials = "PT", Languages = "Việt, Anh, Trung", Specialty = "Nội địa tổng hợp", Rating = 4.6, ToursThisYear = 25, AvailabilityKey = "NGHI_PHEP", AvailabilityLabel = "Nghỉ phép", AvailabilityTone = "WARNING", CurrentAssignment = "Nghỉ phép đến 20/12", Phone = "0933 205 205" },
        new() { Code = "HDV-206", FullName = "Lương Gia Bảo", Initials = "GB", Languages = "Việt, Anh", Specialty = "Mạo hiểm - trekking", Rating = 4.8, ToursThisYear = 31, AvailabilityKey = "SAN_SANG", AvailabilityLabel = "Sẵn sàng", AvailabilityTone = "SUCCESS", Phone = "0933 206 206" }
    ];

    private static List<DepartmentTourModel> BuildTours() =>
    [
        new() { Code = "TOUR-PQ-4N3D", Name = "Phú Quốc 4N3Đ - Nghỉ dưỡng đảo ngọc", Destination = "Phú Quốc", Duration = "4 ngày 3 đêm", Price = "8.900.000đ", StatusKey = "DANG_BAN", StatusLabel = "Đang bán", StatusTone = "SUCCESS", ActiveDepartures = 4, Highlights = "Grand World, câu cá, lặn ngắm san hô" },
        new() { Code = "TOUR-CD-3N2D", Name = "Côn Đảo 3N2Đ - Hành trình tâm linh", Destination = "Côn Đảo", Duration = "3 ngày 2 đêm", Price = "7.450.000đ", StatusKey = "DANG_BAN", StatusLabel = "Đang bán", StatusTone = "SUCCESS", ActiveDepartures = 2, Highlights = "Nghĩa trang Hàng Dương, Hòn Bảy Cạnh" },
        new() { Code = "TOUR-LS-3N2D", Name = "Lý Sơn 3N2Đ - Vương quốc tỏi", Destination = "Lý Sơn", Duration = "3 ngày 2 đêm", Price = "4.990.000đ", StatusKey = "DANG_BAN", StatusLabel = "Đang bán", StatusTone = "SUCCESS", ActiveDepartures = 3, Highlights = "Cổng Tò Vò, đảo Bé, cắm trại" },
        new() { Code = "TOUR-NT-2N1D", Name = "Nha Trang 2N1Đ - Biển xanh cuối tuần", Destination = "Nha Trang", Duration = "2 ngày 1 đêm", Price = "2.790.000đ", StatusKey = "TAM_DUNG", StatusLabel = "Tạm dừng", StatusTone = "NEUTRAL", ActiveDepartures = 0, Highlights = "Vinpearl, 4 đảo, hải sản địa phương" },
        new() { Code = "TOUR-HL-2N1D", Name = "Vịnh Hạ Long 2N1Đ - Du thuyền 5 sao", Destination = "Hạ Long", Duration = "2 ngày 1 đêm", Price = "5.200.000đ", StatusKey = "CHO_DUYET", StatusLabel = "Chờ duyệt", StatusTone = "WARNING", ActiveDepartures = 0, Highlights = "Du thuyền qua đêm, hang Sửng Sốt" }
    ];

    private static List<DepartmentDepartureModel> BuildDepartures()
    {
        var list = new List<DepartmentDepartureModel>
        {
            new() { Code = "DEP-PQ-1204", TourCode = "TOUR-PQ-4N3D", TourName = "Phú Quốc 4N3Đ", StartDate = "04/12/2026", EndDate = "07/12/2026", Booked = 28, Capacity = 30, StatusLabel = "Đang diễn ra", StatusTone = "INFO", DaysUntilStart = -8 },
            new() { Code = "DEP-CD-1208", TourCode = "TOUR-CD-3N2D", TourName = "Côn Đảo 3N2Đ", StartDate = "08/12/2026", EndDate = "10/12/2026", Booked = 22, Capacity = 25, StatusLabel = "Đang diễn ra", StatusTone = "INFO", DaysUntilStart = -4 },
            new() { Code = "DEP-LS-1218", TourCode = "TOUR-LS-3N2D", TourName = "Lý Sơn 3N2Đ", StartDate = "18/12/2026", EndDate = "20/12/2026", Booked = 18, Capacity = 28, StatusLabel = "Sắp khởi hành", StatusTone = "WARNING", DaysUntilStart = 6 },
            new() { Code = "DEP-PQ-1222", TourCode = "TOUR-PQ-4N3D", TourName = "Phú Quốc 4N3Đ", StartDate = "22/12/2026", EndDate = "25/12/2026", Booked = 30, Capacity = 30, StatusLabel = "Đã đủ chỗ", StatusTone = "SUCCESS", DaysUntilStart = 10 },
            new() { Code = "DEP-LS-1226", TourCode = "TOUR-LS-3N2D", TourName = "Lý Sơn 3N2Đ", StartDate = "26/12/2026", EndDate = "28/12/2026", Booked = 12, Capacity = 28, StatusLabel = "Đang mở bán", StatusTone = "SUCCESS", DaysUntilStart = 14 },
            new() { Code = "DEP-PQ-1230", TourCode = "TOUR-PQ-4N3D", TourName = "Phú Quốc 4N3Đ - Tết Dương lịch", StartDate = "30/12/2026", EndDate = "02/01/2027", Booked = 26, Capacity = 30, StatusLabel = "Đang mở bán", StatusTone = "SUCCESS", DaysUntilStart = 18 },
            new() { Code = "DEP-CD-0105", TourCode = "TOUR-CD-3N2D", TourName = "Côn Đảo 3N2Đ", StartDate = "05/01/2027", EndDate = "07/01/2027", Booked = 9, Capacity = 25, StatusLabel = "Đang mở bán", StatusTone = "SUCCESS", DaysUntilStart = 24 }
        };

        list[0].SetAssignment("DA_PHAN_CONG", "Đã phân công", "SUCCESS", "Nguyễn Văn Tâm");
        list[1].SetAssignment("DA_PHAN_CONG", "Đã phân công", "SUCCESS", "Đỗ Thanh Tú");
        list[2].SetAssignment("THIEU_HDV", "Thiếu HDV", "ERROR", string.Empty);
        list[3].SetAssignment("CHO_PHE_DUYET", "Chờ phê duyệt", "WARNING", "Lý Thị Hồng Nhung");
        list[4].SetAssignment("THIEU_HDV", "Thiếu HDV", "ERROR", string.Empty);
        list[5].SetAssignment("THIEU_HDV", "Thiếu HDV", "ERROR", string.Empty);
        list[6].SetAssignment("DA_PHAN_CONG", "Đã phân công", "SUCCESS", "Lương Gia Bảo");
        return list;
    }

    private static List<DepartmentRequestModel> BuildRequests() =>
    [
        new() { Code = "REQ-2412-031", TypeKey = "PHAN_CONG_HDV", TypeLabel = "Phân công HDV", Title = "Đợt DEP-LS-1218 còn 6 ngày khởi hành chưa có HDV", Detail = "Cần chọn HDV phù hợp (biển đảo, tiếng Anh) cho đợt Lý Sơn 18/12.", RequestedBy = "Hệ thống cảnh báo", CreatedAt = "Hôm nay 08:10", PriorityLabel = "Khẩn", PriorityTone = "ERROR" },
        new() { Code = "REQ-2412-030", TypeKey = "NGHI_PHEP", TypeLabel = "Nghỉ phép", Title = "HDV Mai Phương Thảo xin nghỉ phép 14-20/12", Detail = "Lý do: việc gia đình. Không trùng đợt khởi hành đã phân công.", RequestedBy = "Mai Phương Thảo (HDV)", CreatedAt = "Hôm qua 16:45", PriorityLabel = "Trung bình", PriorityTone = "WARNING" },
        new() { Code = "REQ-2412-029", TypeKey = "SU_CO", TypeLabel = "Sự cố", Title = "Chậm chuyến tàu cao tốc Côn Đảo ngày 08/12", Detail = "Đoàn DEP-CD-1208 chậm 90 phút. HDV đã thông báo khách, cần xác nhận phương án.", RequestedBy = "Đỗ Thanh Tú (HDV)", CreatedAt = "08/12 09:20", PriorityLabel = "Cao", PriorityTone = "ERROR", RequiresUpperApproval = true },
        new() { Code = "REQ-2412-028", TypeKey = "DIEU_CHINH", TypeLabel = "Điều chỉnh lịch", Title = "Đề xuất đổi HDV đợt DEP-PQ-1222", Detail = "Đổi từ Trịnh Quốc Việt sang Lý Thị Hồng Nhung do trùng lịch đào tạo.", RequestedBy = "Võ Hoàng Phúc (Điều phối HDV)", CreatedAt = "07/12 14:05", PriorityLabel = "Trung bình", PriorityTone = "WARNING", RequiresUpperApproval = true },
        new() { Code = "REQ-2412-027", TypeKey = "PHAN_CONG_HDV", TypeLabel = "Phân công HDV", Title = "Đợt DEP-PQ-1230 (Tết Dương lịch) chưa có HDV", Detail = "Đợt đông khách, nên chọn HDV có đánh giá từ 4.8 trở lên.", RequestedBy = "Hệ thống cảnh báo", CreatedAt = "06/12 10:00", PriorityLabel = "Cao", PriorityTone = "ERROR" }
    ];
}
