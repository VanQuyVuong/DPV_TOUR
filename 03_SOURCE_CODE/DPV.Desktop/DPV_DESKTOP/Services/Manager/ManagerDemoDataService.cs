using DPV_DESKTOP.Models.Manager;

namespace DPV_DESKTOP.Services.Manager;

/// <summary>
/// Mock Data Service cho vai trò QUAN_LY_TONG trên Desktop UI Template.
/// Không kết nối Backend API hay MongoDB trong giai đoạn Template.
/// </summary>
public interface IManagerDemoDataService
{
    IReadOnlyList<ManagerTourModel> GetTours();
    ManagerTourModel? GetTourByCode(string code);
    void AddTour(ManagerTourModel tour);

    IReadOnlyList<ManagerDepartureModel> GetDepartures();
    IReadOnlyList<ManagerDepartureModel> GetDeparturesByTour(string tourCode);
    ManagerDepartureModel? GetDepartureByCode(string code);
    void AddDeparture(ManagerDepartureModel departure);

    IReadOnlyList<GuideCandidateModel> GetGuideCandidates();

    IReadOnlyList<CustomTourRequestModel> GetCustomTourRequests();
    CustomTourRequestModel? GetCustomTourRequestByCode(string code);

    IReadOnlyList<IncidentModel> GetIncidents();
    IReadOnlyList<DepartmentProposalSummary> GetDepartmentProposals();
    IReadOnlyList<string> GetDepartmentOptions();
    IReadOnlyList<string> GetTourTypeOptions();
    IReadOnlyList<string> GetCancellationPolicyOptions();
}

public sealed class ManagerDemoDataService : IManagerDemoDataService
{
    private readonly List<ManagerTourModel> _tours;
    private readonly List<ManagerDepartureModel> _departures;
    private readonly List<GuideCandidateModel> _guides;
    private readonly List<CustomTourRequestModel> _customRequests;
    private readonly List<IncidentModel> _incidents;
    private readonly List<DepartmentProposalSummary> _departmentProposals;

    public ManagerDemoDataService()
    {
        _tours = SeedTours();
        _departures = SeedDepartures();
        _guides = SeedGuides();
        _customRequests = SeedCustomTourRequests();
        _incidents = SeedIncidents();
        _departmentProposals =
        [
            new("BAN-DANANG", "Ban Tour Khu Vực Đà Nẵng – Quảng Nam", "Lê Thị Lan Anh (QUAN_LY_TONG)", "11/12/2026 13:50", "Chờ ADMIN phê duyệt", "WARNING", "Gắn với TOUR-DN-3N4D và TOUR-QN-2N3D")
        ];
    }

    public IReadOnlyList<ManagerTourModel> GetTours() => _tours;
    public ManagerTourModel? GetTourByCode(string code) =>
        _tours.FirstOrDefault(t => t.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

    public void AddTour(ManagerTourModel tour) => _tours.Insert(0, tour);

    public IReadOnlyList<ManagerDepartureModel> GetDepartures() => _departures;
    public IReadOnlyList<ManagerDepartureModel> GetDeparturesByTour(string tourCode) =>
        _departures.Where(d => d.TourCode.Equals(tourCode, StringComparison.OrdinalIgnoreCase)).ToList();

    public ManagerDepartureModel? GetDepartureByCode(string code) =>
        _departures.FirstOrDefault(d => d.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

    public void AddDeparture(ManagerDepartureModel departure)
    {
        _departures.Insert(0, departure);
        var tour = GetTourByCode(departure.TourCode);
        if (tour is not null)
            tour.LinkedDeparturesCount = _departures.Count(d => d.TourCode == tour.Code);
    }

    public IReadOnlyList<GuideCandidateModel> GetGuideCandidates() => _guides;

    public IReadOnlyList<CustomTourRequestModel> GetCustomTourRequests() => _customRequests;
    public CustomTourRequestModel? GetCustomTourRequestByCode(string code) =>
        _customRequests.FirstOrDefault(r => r.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<IncidentModel> GetIncidents() => _incidents;
    public IReadOnlyList<DepartmentProposalSummary> GetDepartmentProposals() => _departmentProposals;

    public IReadOnlyList<string> GetDepartmentOptions() =>
    [
        "Ban Tour Nội Địa & Biển Đảo",
        "Ban Tour Quốc Tế (Outbound)",
        "Ban Sự Kiện & Đoàn Doanh Nghiệp (MICE)",
        "Ban Tour Khu Vực Đà Nẵng – Quảng Nam (Chờ duyệt)"
    ];

    public IReadOnlyList<string> GetTourTypeOptions() =>
    [
        "Tour Nghỉ Dưỡng Biển Đảo",
        "Tour Di Sản & Văn Hóa",
        "Tour Khám Phá Thiên Nhiên",
        "Tour Quốc Tế (Outbound)",
        "Tour Thiết Kế Riêng / MICE"
    ];

    public IReadOnlyList<string> GetCancellationPolicyOptions() =>
    [
        "Chính sách tiêu chuẩn DPV (Hủy trước 7 ngày hoàn 100%)",
        "Chính sách Outbound (Hủy trước 15 ngày hoàn 80%)",
        "Chính sách MICE / Đoàn riêng (Theo hợp đồng)"
    ];

    private static List<ManagerTourModel> SeedTours() =>
    [
        new()
        {
            Code = "TOUR-DN-3N4D",
            Name = "Khám Phá Đà Nẵng – Bà Nà Hills – Sơn Trà 3N4Đ",
            TourType = "Tour Nghỉ Dưỡng Biển Đảo",
            DepartmentName = "Ban Tour Khu Vực Đà Nẵng – Quảng Nam (Chờ duyệt)",
            DestinationsSummary = "Đà Nẵng • Bà Nà Hills • Bán đảo Sơn Trà • Biển Mỹ Khê",
            DurationText = "3 Ngày 4 Đêm",
            Days = 3, Nights = 4, MinGuests = 12, MaxGuests = 30,
            ReferenceAdultPrice = 5490000m,
            StatusCode = "CHO_DUYET",
            StatusLabel = "Chờ ADMIN duyệt",
            StatusTone = "WARNING",
            CreatedBy = "Lê Thị Lan Anh",
            CreatedByRole = "QUAN_LY_TONG",
            CreatedAt = "11/12/2026 14:00",
            SubmittedBy = "Lê Thị Lan Anh (11/12/2026 14:20)",
            ApprovedBy = "Đang chờ ADMIN xem xét",
            ApprovedAt = "—",
            UpdatedAt = "11/12/2026 14:20",
            LinkedDeparturesCount = 1,
            Description = "Sản phẩm chiến lược phát triển thị trường Đà Nẵng do QUAN_LY_TONG khởi tạo song song với đề xuất thành lập Ban Đà Nẵng.",
            Destinations = ["Bà Nà Hills & Cầu Vàng", "Bán đảo Sơn Trà – Chùa Linh Ứng", "Bãi biển Mỹ Khê", "Cầu Rồng & Sông Hàn"],
            Itinerary =
            [
                new(1, "Đón đoàn Đà Nẵng – Bán đảo Sơn Trà – Biển Mỹ Khê", "08:00 – 20:00", "Đà Nẵng", "Đón khách tại sân bay Đà Nẵng, tham quan Chùa Linh Ứng, tắm biển Mỹ Khê và thưởng thức ẩm thực biển."),
                new(2, "Khu du lịch Bà Nà Hills – Cầu Vàng – Làng Pháp", "07:30 – 17:30", "Bà Nà Hills", "Trải nghiệm tuyến cáp treo kỷ lục, check-in Cầu Vàng, buffet trưa và vui chơi Fantasy Park."),
                new(3, "Ngũ Hành Sơn – Mua sắm đặc sản – Tiễn đoàn", "08:00 – 16:00", "Đà Nẵng", "Tham quan danh thắng Ngũ Hành Sơn, làng đá Non Nước, tiễn sân bay kết thúc hành trình.")
            ],
            CancellationRules =
            [
                new("Trước ≥ 7 ngày", "Hoàn 100%", "Không áp dụng cho giai đoạn lễ Tết"),
                new("Trước 3 – 6 ngày", "Hoàn 50%", "Khấu trừ chi phí giữ chỗ khách sạn & xe"),
                new("Trong vòng 48 giờ", "Hoàn 0%", "Đã chốt vé và bảo hiểm đoàn")
            ],
            History =
            [
                new("11/12/2026 14:00", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Khởi tạo TOUR bản nháp (NHAP)"),
                new("11/12/2026 14:20", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Gửi yêu cầu phê duyệt lên ADMIN (NHAP → CHO_DUYET)", "Đề xuất kèm thành lập Ban Đà Nẵng")
            ]
        },
        new()
        {
            Code = "TOUR-QN-2N3D",
            Name = "Di Sản Quảng Nam – Phố Cổ Hội An – Mỹ Sơn 2N3Đ",
            TourType = "Tour Di Sản & Văn Hóa",
            DepartmentName = "Ban Tour Khu Vực Đà Nẵng – Quảng Nam (Chờ duyệt)",
            DestinationsSummary = "Hội An • Rừng Dừa Bảy Mẫu • Thánh địa Mỹ Sơn",
            DurationText = "2 Ngày 3 Đêm",
            Days = 2, Nights = 3, MinGuests = 10, MaxGuests = 28,
            ReferenceAdultPrice = 3890000m,
            StatusCode = "CHO_DUYET",
            StatusLabel = "Chờ ADMIN duyệt",
            StatusTone = "WARNING",
            CreatedBy = "Lê Thị Lan Anh",
            CreatedByRole = "QUAN_LY_TONG",
            CreatedAt = "11/12/2026 14:05",
            SubmittedBy = "Lê Thị Lan Anh (11/12/2026 14:22)",
            ApprovedBy = "Đang chờ ADMIN xem xét",
            ApprovedAt = "—",
            UpdatedAt = "11/12/2026 14:22",
            LinkedDeparturesCount = 0,
            Description = "Hành trình kết nối hai di sản văn hóa thế giới Hội An và Mỹ Sơn với trải nghiệm thuyền thúng Rừng Dừa Bảy Mẫu.",
            Destinations = ["Phố cổ Hội An", "Rừng Dừa Bảy Mẫu", "Thánh địa Mỹ Sơn"],
            Itinerary =
            [
                new(1, "Rừng Dừa Bảy Mẫu – Phố Cổ Hội An Đêm Đèn Lồng", "08:30 – 21:00", "Hội An", "Trải nghiệm thuyền thúng, tham quan Chùa Cầu, thả hoa đăng sông Hoài."),
                new(2, "Thánh địa Mỹ Sơn – Làng gốm Thanh Hà – Tiễn đoàn", "07:30 – 16:30", "Quảng Nam", "Khám phá quần thể đền tháp Chăm Pa cổ và nghệ nhân gốm truyền thống.")
            ],
            CancellationRules =
            [
                new("Trước ≥ 7 ngày", "Hoàn 100%", "Miễn phí hủy"),
                new("Trước 3 – 6 ngày", "Hoàn 50%", "Phí đặt dịch vụ"),
                new("Trong vòng 48 giờ", "Hoàn 0%", "Không hoàn hủy")
            ],
            History =
            [
                new("11/12/2026 14:05", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Khởi tạo TOUR bản nháp (NHAP)"),
                new("11/12/2026 14:22", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Gửi yêu cầu phê duyệt lên ADMIN (NHAP → CHO_DUYET)")
            ]
        },
        new()
        {
            Code = "DPV-TOUR-01",
            Name = "Di Sản Vịnh Hạ Long – Du Thuyền 5 Sao Lan Hạ 3N2Đ",
            TourType = "Tour Nghỉ Dưỡng Biển Đảo",
            DepartmentName = "Ban Tour Nội Địa & Biển Đảo",
            DestinationsSummary = "Hà Nội • Vịnh Hạ Long • Vịnh Lan Hạ • Hang Sửng Sốt",
            DurationText = "3 Ngày 2 Đêm",
            Days = 3, Nights = 2, MinGuests = 15, MaxGuests = 28,
            ReferenceAdultPrice = 3290000m,
            StatusCode = "CONG_KHAI",
            StatusLabel = "Đang công khai",
            StatusTone = "SUCCESS",
            CreatedBy = "Lê Thị Lan Anh",
            CreatedByRole = "QUAN_LY_TONG",
            CreatedAt = "02/10/2026 09:00",
            SubmittedBy = "Lê Thị Lan Anh (02/10/2026 10:15)",
            ApprovedBy = "Trần Đăng Khoa (ADMIN)",
            ApprovedAt = "02/10/2026 15:30",
            UpdatedAt = "05/12/2026 11:00",
            LinkedDeparturesCount = 2,
            Description = "Sản phẩm chủ lực tuyến Bắc Bộ với du thuyền 5 sao cabin ban công riêng, chèo kayak Hang Sáng Tối và tiệc sunset trên boong.",
            Destinations = ["Cảng Tuần Châu", "Hang Sửng Sốt", "Đảo Ti Tốp", "Vịnh Lan Hạ"],
            Itinerary =
            [
                new(1, "Hà Nội – Cảng Tuần Châu – Check-in Du thuyền 5 Sao", "07:30 – 21:00", "Vịnh Hạ Long", "Xe Limousine đón tại Nhà Hát Lớn, ăn trưa hải sản, chèo kayak Hang Sáng Tối."),
                new(2, "Hang Sửng Sốt – Đảo Ti Tốp – Cooking Class", "06:30 – 20:30", "Vịnh Lan Hạ", "Tập Tai Chi bình minh, tham quan Hang Sửng Sốt, leo đỉnh Ti Tốp và gala dinner."),
                new(3, "Vịnh Lan Hạ – Trả cabin – Về Hà Nội", "07:00 – 18:00", "Hà Nội", "Dùng brunch trên tàu, cập bến Tuần Châu, xe đưa khách về điểm đón ban đầu.")
            ],
            CancellationRules =
            [
                new("Trước ≥ 7 ngày", "Hoàn 100%", "Áp dụng đặt cọc trực tiếp"),
                new("Trước 3 – 6 ngày", "Hoàn 50%", "Phí giữ cabin du thuyền"),
                new("Trong vòng 48 giờ", "Hoàn 0%", "Đã chốt lệnh xuất bến & bảo hiểm")
            ],
            History =
            [
                new("02/10/2026 09:00", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Tạo TOUR (NHAP)"),
                new("02/10/2026 15:30", "Trần Đăng Khoa", "ADMIN", "Phê duyệt & Công khai TOUR (DA_DUYET → CONG_KHAI)")
            ]
        },
        new()
        {
            Code = "DPV-TOUR-04",
            Name = "Khám Phá Sa Pa – Chinh Phục Đỉnh Fansipan 3N2Đ",
            TourType = "Tour Khám Phá Thiên Nhiên",
            DepartmentName = "Ban Tour Nội Địa & Biển Đảo",
            DestinationsSummary = "Sa Pa • Bản Cát Cát • Đỉnh Fansipan • Đèo Ô Quy Hồ",
            DurationText = "3 Ngày 2 Đêm",
            Days = 3, Nights = 2, MinGuests = 12, MaxGuests = 32,
            ReferenceAdultPrice = 2850000m,
            StatusCode = "CONG_KHAI",
            StatusLabel = "Đang công khai",
            StatusTone = "SUCCESS",
            CreatedBy = "Trần Đăng Khoa",
            CreatedByRole = "ADMIN",
            CreatedAt = "18/09/2026 10:00",
            SubmittedBy = "ADMIN tạo trực tiếp",
            ApprovedBy = "Trần Đăng Khoa (ADMIN)",
            ApprovedAt = "18/09/2026 10:00",
            UpdatedAt = "01/12/2026 16:40",
            LinkedDeparturesCount = 1,
            Description = "Hành trình chinh phục nóc nhà Đông Dương kết hợp tìm hiểu văn hóa bản H'Mông tại Bản Cát Cát.",
            Destinations = ["Thị xã Sa Pa", "Bản Cát Cát", "Cáp treo Fansipan"],
            Itinerary =
            [
                new(1, "Hà Nội – Sa Pa – Bản Cát Cát", "06:30 – 19:00", "Sa Pa", "Di chuyển cao tốc Nội Bài – Lào Cai, tham quan Bản Cát Cát."),
                new(2, "Chinh phục Đỉnh Fansipan – Đèo Ô Quy Hồ", "07:30 – 17:30", "Fansipan", "Đi tàu hỏa leo núi Mường Hoa, cáp treo lên đỉnh 3.143m."),
                new(3, "Nhà thờ Đá – Chợ Sa Pa – Về Hà Nội", "08:00 – 18:30", "Hà Nội", "Mua sắm đặc sản Tây Bắc và trở về Hà Nội.")
            ],
            CancellationRules = [new("Trước ≥ 7 ngày", "Hoàn 100%", "Tiêu chuẩn")],
            History = [new("18/09/2026 10:00", "Trần Đăng Khoa", "ADMIN", "ADMIN khởi tạo trực tiếp & Công khai")]
        },
        new()
        {
            Code = "DPV-TOUR-12",
            Name = "Mùa Thu Vàng Nhật Bản: Tokyo – Phú Sĩ – Kyoto 6N5Đ",
            TourType = "Tour Quốc Tế (Outbound)",
            DepartmentName = "Ban Tour Quốc Tế (Outbound)",
            DestinationsSummary = "Tokyo • Núi Phú Sĩ • Kyoto • Osaka",
            DurationText = "6 Ngày 5 Đêm",
            Days = 6, Nights = 5, MinGuests = 15, MaxGuests = 25,
            ReferenceAdultPrice = 32900000m,
            StatusCode = "DA_DUYET",
            StatusLabel = "Đã duyệt",
            StatusTone = "INFO",
            CreatedBy = "Lê Thị Lan Anh",
            CreatedByRole = "QUAN_LY_TONG",
            CreatedAt = "10/11/2026 11:00",
            SubmittedBy = "Lê Thị Lan Anh (11/11/2026 09:00)",
            ApprovedBy = "Trần Đăng Khoa (ADMIN)",
            ApprovedAt = "12/11/2026 10:30",
            UpdatedAt = "12/11/2026 10:30",
            LinkedDeparturesCount = 1,
            Description = "Hành trình cung đường vàng Nhật Bản với tàu Shinkansen, tắm khoáng Onsen và trải nghiệm trà đạo Kyoto.",
            Destinations = ["Tokyo Asakusa", "Núi Phú Sĩ", "Chùa Thanh Thủy Kyoto", "Lâu đài Osaka"],
            Itinerary = [new(1, "Bay Hà Nội – Narita (Tokyo)", "22:00 – 07:00", "Tokyo", "Nghỉ đêm trên máy bay Vietnam Airlines.")],
            CancellationRules = [new("Trước ≥ 15 ngày", "Hoàn 80%", "Trừ phí hồ sơ visa đã nộp")],
            History =
            [
                new("10/11/2026 11:00", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Khởi tạo TOUR Outbound"),
                new("12/11/2026 10:30", "Trần Đăng Khoa", "ADMIN", "Đã phê duyệt (CHO_DUYET → DA_DUYET)")
            ]
        },
        new()
        {
            Code = "DPV-TOUR-19",
            Name = "Khám Phá Hà Giang – Đèo Mã Pí Lèng – Sông Nho Quế 3N2Đ",
            TourType = "Tour Khám Phá Thiên Nhiên",
            DepartmentName = "Ban Tour Nội Địa & Biển Đảo",
            DestinationsSummary = "Hà Giang • Đồng Văn • Mã Pí Lèng • Nho Quế",
            DurationText = "3 Ngày 2 Đêm",
            Days = 3, Nights = 2, MinGuests = 10, MaxGuests = 22,
            ReferenceAdultPrice = 3150000m,
            StatusCode = "TU_CHOI",
            StatusLabel = "Bị từ chối",
            StatusTone = "ERROR",
            CreatedBy = "Lê Thị Lan Anh",
            CreatedByRole = "QUAN_LY_TONG",
            CreatedAt = "02/12/2026 09:20",
            SubmittedBy = "Lê Thị Lan Anh (02/12/2026 15:00)",
            ApprovedBy = "Trần Đăng Khoa (ADMIN)",
            ApprovedAt = "03/12/2026 09:10",
            RejectionReason = "Cần bổ sung phương án xe trung chuyển 16 chỗ đạt chuẩn đường đèo và cập nhật chính sách bảo hiểm địa hình cao trước khi gửi duyệt lại.",
            UpdatedAt = "03/12/2026 09:10",
            LinkedDeparturesCount = 0,
            Description = "Hành trình cao nguyên đá Đồng Văn, check-in cột cờ Lũng Cú và du thuyền hẻm Tu Sản.",
            Destinations = ["Cổng trời Quản Bạ", "Phố cổ Đồng Văn", "Đèo Mã Pí Lèng", "Sông Nho Quế"],
            Itinerary = [new(1, "Hà Nội – TP. Hà Giang – Quản Bạ – Yên Minh", "06:00 – 18:00", "Hà Giang", "Khởi hành sáng sớm, dừng chân Cổng trời Quản Bạ.")],
            CancellationRules = [new("Trước ≥ 7 ngày", "Hoàn 100%", "Tiêu chuẩn")],
            History =
            [
                new("02/12/2026 15:00", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Gửi duyệt TOUR (NHAP → CHO_DUYET)"),
                new("03/12/2026 09:10", "Trần Đăng Khoa", "ADMIN", "Từ chối (CHO_DUYET → TU_CHOI)", "Yêu cầu bổ sung phương án xe đường đèo và bảo hiểm.")
            ]
        },
        new()
        {
            Code = "DPV-TOUR-25",
            Name = "Phú Quốc Sunset – Cáp Treo Hòn Thơm 4N3Đ (Nháp)",
            TourType = "Tour Nghỉ Dưỡng Biển Đảo",
            DepartmentName = "Ban Tour Nội Địa & Biển Đảo",
            DestinationsSummary = "Phú Quốc • Hòn Thơm • Sunset Town • Bãi Sao",
            DurationText = "4 Ngày 3 Đêm",
            Days = 4, Nights = 3, MinGuests = 12, MaxGuests = 30,
            ReferenceAdultPrice = 5190000m,
            StatusCode = "NHAP",
            StatusLabel = "Bản nháp",
            StatusTone = "NEUTRAL",
            CreatedBy = "Lê Thị Lan Anh",
            CreatedByRole = "QUAN_LY_TONG",
            CreatedAt = "11/12/2026 16:00",
            SubmittedBy = "Chưa gửi duyệt",
            ApprovedBy = "—",
            ApprovedAt = "—",
            UpdatedAt = "11/12/2026 16:00",
            LinkedDeparturesCount = 0,
            Description = "Bản nháp đang hoàn thiện lịch trình ngày 3 và đơn giá khách sạn đối tác mùa cao điểm.",
            Destinations = ["Thị trấn Hoàng Hôn", "Cáp treo Hòn Thơm", "Bãi Sao"],
            Itinerary = [new(1, "Bay Phú Quốc – Nhận phòng Resort – Sunset Town", "10:00 – 20:00", "Phú Quốc", "Đón sân bay, ngắm hoàng hôn Cầu Hôn.")],
            CancellationRules = [new("Trước ≥ 7 ngày", "Hoàn 100%", "Tiêu chuẩn")],
            History = [new("11/12/2026 16:00", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Lưu bản nháp mới (NHAP)")]
        }
    ];

    private static List<ManagerDepartureModel> SeedDepartures() =>
    [
        new()
        {
            Code = "DPV-DEP-2026-HL01",
            TourCode = "DPV-TOUR-01",
            TourName = "Di Sản Vịnh Hạ Long – Du Thuyền 5 Sao Lan Hạ 3N2Đ",
            DepartmentName = "Ban Tour Nội Địa & Biển Đảo",
            Region = "Miền Bắc",
            StartDate = new DateTime(2026, 12, 15),
            EndDate = new DateTime(2026, 12, 17),
            PickupTime = "07:30",
            PickupPoint = "Nhà Hát Lớn Hà Nội (Số 1 Tràng Tiền)",
            TransportInfo = "Xe Limousine 29 chỗ – BKS 29B-582.19 (Tài xế Hùng: 0912.345.678)",
            HotelOrCruiseInfo = "Diamond Luxury Cruise 5★ – 12 Cabin Đôi Ban Công (Cảng Tuần Châu Ô 12)",
            MaxCapacity = 28,
            MinCapacity = 15,
            BookedSeats = 24,
            AdultPrice = 3490000m,
            ChildPrice = 2690000m,
            InfantPrice = 150000m,
            SingleSupplementPrice = 1200000m,
            EstimatedCost = 58600000m,
            StatusCode = "DANG_DI",
            StatusLabel = "Đang chạy",
            StatusTone = "TEAL",
            PrimaryGuideCode = "HDV-8829",
            PrimaryGuideName = "Nguyễn Tuấn Anh",
            AssistantGuideCode = "HDV-4190",
            AssistantGuideName = "Lê Thu Thảo",
            RequiredGuideQualification = "Thẻ Quốc tế / Nội địa + Tiếng Anh",
            ManagerNote = "Nhóm khách VIP Cabin 301 đã được Ban Quản lý Vịnh cấp phép bay flycam lúc hoàng hôn tại Đảo Ti Tốp.",
            Passengers =
            [
                new(1, "Trần Anh Tuấn", "Trưởng đoàn", "1982 (Nam)", "001082001928", "0912.456.789", "Cabin 301", "VIP – Flycam đã cấp phép"),
                new(2, "Phạm Thu Trang", "Khách", "1985 (Nữ)", "001185004319", "0983.112.445", "Cabin 301", "Ăn chay trường"),
                new(3, "Lê Hồng Phong", "Khách", "1988 (Nam)", "038088019920", "0904.778.990", "Cabin 208", "Không dị ứng"),
                new(4, "Nguyễn Mai Hoa", "Khách", "1990 (Nữ)", "001190012884", "0978.665.221", "Cabin 204", "Dị ứng hải sản có vỏ")
            ],
            Checklist =
            [
                new("Bảo hiểm du lịch Bảo Việt", "Đã cấp đơn 24/24 khách (hạn mức 100tr/vụ)", true),
                new("Lệnh xuất bến Cảng Tuần Châu", "Mã số cấp phép Cảng vụ: TC-77826-HL", true),
                new("Xác nhận thực đơn ăn kiêng", "Bếp trưởng cruise đã xác nhận 2 suất chay", true),
                new("Kiểm tra áo phao & bộ y tế", "Đã kiểm định trước khi nhổ neo", true)
            ],
            ProgressLogs =
            [
                new("Mốc 1: Đón đoàn tại Hà Nội", "15/12 07:35", "HDV Nguyễn Tuấn Anh", "Đủ 24/24 khách, khởi hành đúng giờ.", true),
                new("Mốc 2: Lên Du thuyền Diamond Luxury", "15/12 11:50", "HDV Nguyễn Tuấn Anh", "Nhận 12 cabin, ăn trưa hải sản.", true),
                new("Mốc 3: Tham quan Hang Sửng Sốt", "16/12 09:10", "HDV Nguyễn Tuấn Anh", "Tạm điều chỉnh giờ kayak do cảnh báo gió giật (#INC-2026-042).", true),
                new("Mốc 4: Gala Dinner & Sunset", "16/12 18:30", "Dự kiến", "Chưa diễn ra", false),
                new("Mốc 5: Cập bến & Trả đoàn Hà Nội", "17/12 18:00", "Dự kiến", "Chưa diễn ra", false)
            ],
            Expenses =
            [
                new("Thuê Du thuyền & 12 Cabin 5★", "Diamond Luxury Cruise", 36000000m, 36000000m, "Đã thanh toán"),
                new("Ẩm thực 6 bữa chính & Gala", "Diamond Kitchen", 12600000m, 12600000m, "Đã chốt"),
                new("Xe Limousine 29 chỗ khứ hồi", "Ban Vận Chuyển DPV", 6500000m, 6500000m, "Nội bộ"),
                new("Bảo hiểm, vé thắng cảnh & công tác phí HDV", "Bảo Việt & BQL Vịnh", 3500000m, 3500000m, "Đã chi"),
                new("Phát sinh chăm sóc khách do đổi lịch thời tiết", "Quỹ dự phòng rủi ro", 0m, 2800000m, "Chờ duyệt (#INC-2026-042)")
            ]
        },
        new()
        {
            Code = "DPV-DEP-2026-SP04",
            TourCode = "DPV-TOUR-04",
            TourName = "Khám Phá Sa Pa – Chinh Phục Đỉnh Fansipan 3N2Đ",
            DepartmentName = "Ban Tour Nội Địa & Biển Đảo",
            Region = "Miền Bắc",
            StartDate = new DateTime(2026, 12, 18),
            EndDate = new DateTime(2026, 12, 20),
            PickupTime = "06:30",
            PickupPoint = "Công viên Thống Nhất – Hà Nội",
            TransportInfo = "Xe Universe 35 chỗ – BKS 29F-018.42",
            HotelOrCruiseInfo = "Silk Path Grand Sa Pa 5★ (16 phòng Deluxe)",
            MaxCapacity = 32,
            MinCapacity = 15,
            BookedSeats = 32,
            AdultPrice = 2890000m,
            ChildPrice = 2190000m,
            InfantPrice = 0m,
            SingleSupplementPrice = 950000m,
            EstimatedCost = 62000000m,
            StatusCode = "DA_DAY",
            StatusLabel = "Đã đầy (Chưa HDV)",
            StatusTone = "ERROR",
            PrimaryGuideCode = string.Empty,
            PrimaryGuideName = "KHẨN: Chưa gán HDV chính",
            AssistantGuideCode = string.Empty,
            AssistantGuideName = "Chưa gán HDV phụ",
            RequiredGuideQualification = "Thẻ HDV còn hạn ≥ 6 tháng + kinh nghiệm trekking",
            ManagerNote = "Khởi hành trong < 72h, cần gán HDV chính gấp.",
            Passengers =
            [
                new(1, "Đỗ Mạnh Cường", "Trưởng đoàn", "1986 (Nam)", "001086009911", "0903.222.888", "Ghế 01", "Nhóm gia đình 6 người"),
                new(2, "Hoàng Ngọc Bích", "Khách", "1992 (Nữ)", "024192004512", "0918.554.321", "Ghế 02", "Có trẻ nhỏ 6 tuổi")
            ],
            Checklist =
            [
                new("Bảo hiểm du lịch đoàn 32 khách", "Đang chờ danh sách cuối từ Sales", false),
                new("Vé cáp treo Fansipan đặt trước", "Đã giữ mã QR cho 32 khách", true),
                new("Phân công HDV Chính", "CHƯA PHÂN CÔNG — Cần xử lý ngay", false)
            ],
            ProgressLogs = [new("Chuẩn bị khởi hành", "Trước 18/12", "Điều hành", "Chờ gán HDV và chốt bảo hiểm", false)],
            Expenses = [new("Khách sạn 5★ Sa Pa (2 đêm)", "Silk Path Grand", 38400000m, 38400000m, "Đã cọc 50%")]
        },
        new()
        {
            Code = "DPV-DEP-2026-DN08",
            TourCode = "TOUR-DN-3N4D",
            TourName = "Khám Phá Đà Nẵng – Bà Nà Hills – Sơn Trà 3N4Đ",
            DepartmentName = "Ban Tour Khu Vực Đà Nẵng – Quảng Nam (Chờ duyệt)",
            Region = "Miền Trung",
            StartDate = new DateTime(2026, 12, 22),
            EndDate = new DateTime(2026, 12, 25),
            PickupTime = "08:00",
            PickupPoint = "Sân bay Quốc tế Đà Nẵng",
            TransportInfo = "Xe 35 chỗ đối tác Đà Nẵng",
            HotelOrCruiseInfo = "Pullman Danang Beach Resort 5★",
            MaxCapacity = 30,
            MinCapacity = 12,
            BookedSeats = 18,
            AdultPrice = 5490000m,
            ChildPrice = 4150000m,
            InfantPrice = 200000m,
            SingleSupplementPrice = 1500000m,
            EstimatedCost = 64000000m,
            StatusCode = "MO_DANG_KY",
            StatusLabel = "Mở bán",
            StatusTone = "SUCCESS",
            PrimaryGuideCode = string.Empty,
            PrimaryGuideName = "Chưa gán HDV chính",
            AssistantGuideCode = string.Empty,
            AssistantGuideName = "Chưa gán HDV phụ",
            RequiredGuideQualification = "Thẻ Nội địa chuyên tuyến Miền Trung",
            ManagerNote = "Đợt dự kiến triển khai ngay sau khi ADMIN phê duyệt TOUR-DN-3N4D.",
            Passengers = [new(1, "Nguyễn Đức Thắng", "Khách", "1989 (Nam)", "048089001122", "0935.111.222", "Phòng 402", "Đặt sớm")],
            Checklist = [new("Xác nhận phòng Pullman", "Đã giữ 15 phòng", true)],
            ProgressLogs = [new("Đang mở bán", "Hiện tại", "Hệ thống", "Còn 12 chỗ trống", false)],
            Expenses = [new("Dự toán lưu trú & vé Bà Nà", "Đối tác miền Trung", 64000000m, 0m, "Dự toán")]
        },
        new()
        {
            Code = "DPV-DEP-2026-JP02",
            TourCode = "DPV-TOUR-12",
            TourName = "Mùa Thu Vàng Nhật Bản: Tokyo – Phú Sĩ – Kyoto 6N5Đ",
            DepartmentName = "Ban Tour Quốc Tế (Outbound)",
            Region = "Quốc Tế",
            StartDate = new DateTime(2026, 12, 26),
            EndDate = new DateTime(2026, 12, 31),
            PickupTime = "20:00",
            PickupPoint = "Ga Quốc tế T2 – Sân bay Nội Bài",
            TransportInfo = "Vietnam Airlines VN310 + Xe du lịch 45 chỗ tại Nhật",
            HotelOrCruiseInfo = "Keio Plaza Tokyo 4★ & Onsen Kawaguchiko",
            MaxCapacity = 25,
            MinCapacity = 15,
            BookedSeats = 20,
            AdultPrice = 34900000m,
            ChildPrice = 29900000m,
            InfantPrice = 4500000m,
            SingleSupplementPrice = 6500000m,
            EstimatedCost = 490000000m,
            StatusCode = "MO_DANG_KY",
            StatusLabel = "Mở bán",
            StatusTone = "INFO",
            PrimaryGuideCode = "HDV-3305",
            PrimaryGuideName = "Phạm Minh Thư",
            AssistantGuideCode = string.Empty,
            AssistantGuideName = "Chưa gán HDV phụ",
            RequiredGuideQualification = "Thẻ Quốc tế + JLPT N2 + Visa Nhật",
            ManagerNote = "Hồ sơ visa 20/20 khách đã nộp Đại sứ quán.",
            Passengers = [new(1, "BS. Trần Hoàng Quân", "Khách VIP", "1978 (Nam)", "P09281726", "0913.554.882", "Ghế 12A", "VIP Diamond")],
            Checklist = [new("Hồ sơ Visa Nhật Bản", "20/20 bộ đạt chuẩn", true)],
            ProgressLogs = [new("Hoàn tất nộp Visa", "10/12", "Ban Outbound", "Dự kiến trả kết quả 18/12", true)],
            Expenses = [new("Vé máy bay khứ hồi & Land tour Nhật", "Đối tác Tokyo", 490000000m, 245000000m, "Đã cọc 50%")]
        }
    ];

    private static List<GuideCandidateModel> SeedGuides() =>
    [
        new()
        {
            Code = "HDV-8829", FullName = "Nguyễn Tuấn Anh", Initials = "TA",
            DepartmentName = "Ban Tour Nội Địa & Biển Đảo", Region = "Miền Bắc",
            CardType = "Thẻ HDV Quốc Tế (Hạn 2028)", Languages = "Tiếng Việt, Tiếng Anh (C1)",
            Specialties = "Du thuyền 5★, Tuyến Hạ Long – Tây Bắc", Rating = 4.95, CompletedTours = 142,
            IsActive = true, Phone = "0912.888.765", HasScheduleConflict = false,
            AvailabilityNote = "Trống lịch 18/12 – 26/12 (Sẵn sàng)", AvailabilityTone = "SUCCESS"
        },
        new()
        {
            Code = "HDV-4190", FullName = "Lê Thu Thảo", Initials = "TT",
            DepartmentName = "Ban Tour Nội Địa & Biển Đảo", Region = "Miền Bắc",
            CardType = "Thẻ HDV Nội Địa (Hạn 2027)", Languages = "Tiếng Việt, Tiếng Anh (B2)",
            Specialties = "Sơ cứu Chữ Thập Đỏ, Chăm sóc người cao tuổi & đoàn gia đình", Rating = 4.88, CompletedTours = 98,
            IsActive = true, Phone = "0987.332.119", HasScheduleConflict = false,
            AvailabilityNote = "Trống lịch – Phù hợp HDV Chính/Phụ", AvailabilityTone = "SUCCESS"
        },
        new()
        {
            Code = "HDV-5512", FullName = "Đặng Quốc Bảo", Initials = "QB",
            DepartmentName = "Ban Tour Khu Vực Đà Nẵng – Quảng Nam (Chờ duyệt)", Region = "Miền Trung",
            CardType = "Thẻ HDV Nội Địa (Hạn 2028)", Languages = "Tiếng Việt, Tiếng Anh (B2)",
            Specialties = "Chuyên tuyến Đà Nẵng – Hội An – Huế – Trekking Fansipan", Rating = 4.91, CompletedTours = 115,
            IsActive = true, Phone = "0905.774.221", HasScheduleConflict = false,
            AvailabilityNote = "Trống lịch – Khớp tuyến Miền Trung & Tây Bắc", AvailabilityTone = "SUCCESS"
        },
        new()
        {
            Code = "HDV-3305", FullName = "Phạm Minh Thư", Initials = "MT",
            DepartmentName = "Ban Tour Quốc Tế (Outbound)", Region = "Quốc Tế",
            CardType = "Thẻ HDV Quốc Tế + JLPT N2", Languages = "Tiếng Việt, Tiếng Nhật, Tiếng Anh",
            Specialties = "Tour Leader Nhật Bản – Hàn Quốc", Rating = 4.94, CompletedTours = 86,
            IsActive = true, Phone = "0962.441.209", HasScheduleConflict = false,
            AvailabilityNote = "Trống lịch 14/12 – 24/12", AvailabilityTone = "SUCCESS"
        },
        new()
        {
            Code = "HDV-1102", FullName = "Trần Văn Bình", Initials = "VB",
            DepartmentName = "Ban Tour Nội Địa & Biển Đảo", Region = "Miền Trung",
            CardType = "Thẻ HDV Quốc Tế (Hạn 2027)", Languages = "Tiếng Việt, Tiếng Anh, Tiếng Trung",
            Specialties = "Đoàn MICE quy mô lớn", Rating = 4.92, CompletedTours = 210,
            IsActive = true, Phone = "0914.339.880", HasScheduleConflict = true,
            ConflictDetail = "Đang dẫn đoàn DPV-DEP-2026-DNA02 tại Đà Nẵng – Hội An (16/12 – 21/12/2026).",
            AvailabilityNote = "BẬN TRÙNG LỊCH (Không thể gán)", AvailabilityTone = "ERROR"
        }
    ];

    private static List<CustomTourRequestModel> SeedCustomTourRequests() =>
    [
        new()
        {
            Code = "REQ-2026-089",
            CustomerOrOrgName = "Tập Đoàn VinaTech Corp",
            ContactPerson = "Anh Hoàng Long",
            ContactPhone = "0988.112.334",
            CustomerSegment = "Đoàn MICE Doanh nghiệp",
            DestinationSummary = "Đà Nẵng – Hội An – Bà Nà Hills (4N3Đ)",
            ExpectedDates = "20/12/2026 – 23/12/2026",
            AdultCount = 45, ChildCount = 0,
            ExpectedBudget = 350000000m,
            QuotedTotal = 338500000m,
            SpecialRequirements = "Gala Dinner bãi biển Mỹ Khê + Teambuilding bãi biển + Khách sạn 5 sao chuẩn quốc tế (Pullman hoặc Sheraton) + Backdrop thương hiệu VinaTech.",
            SubmittedAt = "Hôm nay 09:15",
            SlaHint = "Cần báo giá gấp (còn 45 phút)",
            AssignedDepartment = "Ban Sự Kiện & Đoàn Doanh Nghiệp (MICE)",
            ProposedGuide = "Đặng Quốc Bảo (HDV-5512)",
            StatusCode = "CHO_BAO_GIA",
            StatusLabel = "Chờ duyệt báo giá",
            StatusTone = "WARNING",
            DepartmentFeedback = "Trưởng ban MICE đã khảo sát Pullman Danang còn đủ 23 phòng Twin; đề xuất HDV Đặng Quốc Bảo + 01 MC sự kiện.",
            ManagerNote = "Ưu tiên đàm phán giữ phòng trước 15/12 và kiểm tra biên lợi nhuận ≥ 18%.",
            RequestedPlaces = ["Bãi biển Mỹ Khê (Teambuilding & Gala)", "Bà Nà Hills & Cầu Vàng", "Phố cổ Hội An"],
            QuotationItems =
            [
                new("Lưu trú Pullman Danang 5★ (23 phòng x 3 đêm)", 69, 3200000m, "Gồm buffet sáng"),
                new("Gala Dinner bãi biển + Âm thanh ánh sáng + Backdrop", 45, 1150000m, "Thực đơn hải sản cao cấp"),
                new("Vé cáp treo Bà Nà Hills & buffet trưa", 45, 1250000m, "Giá đoàn doanh nghiệp"),
                new("Xe 45 chỗ đời mới + HDV + Bảo hiểm MICE", 1, 19700000m, "Trọn gói 4 ngày")
            ],
            History =
            [
                new("11/12 09:15", "Anh Hoàng Long", "KHACH_HANG", "Gửi yêu cầu Tour riêng qua Portal B2B"),
                new("11/12 09:30", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Phân công Ban MICE xử lý"),
                new("11/12 11:10", "Phạm Quỳnh Chi", "TRUONG_BAN", "Gửi bảng chiết tính chi phí & đề xuất HDV")
            ]
        },
        new()
        {
            Code = "REQ-2026-092",
            CustomerOrOrgName = "Gia đình BS. Trần Hoàng Quân",
            ContactPerson = "BS. Trần Hoàng Quân",
            ContactPhone = "0913.554.882",
            CustomerSegment = "Khách VIP Diamond",
            DestinationSummary = "Tokyo – Núi Phú Sĩ – Kyoto (6N5Đ)",
            ExpectedDates = "10/01/2027 – 15/01/2027",
            AdultCount = 6, ChildCount = 2,
            ExpectedBudget = 260000000m,
            QuotedTotal = 252000000m,
            SpecialRequirements = "Xe riêng Alphard, khách sạn Onsen phòng riêng có bồn tắm nước nóng nhìn ra núi Phú Sĩ, thực đơn ít dầu mỡ cho người lớn tuổi.",
            SubmittedAt = "Hôm qua 16:40",
            SlaHint = "Đã có phản hồi Ban Outbound",
            AssignedDepartment = "Ban Tour Quốc Tế (Outbound)",
            ProposedGuide = "Phạm Minh Thư (HDV-3305)",
            StatusCode = "DA_BAO_GIA",
            StatusLabel = "Đã gửi báo giá",
            StatusTone = "INFO",
            DepartmentFeedback = "Đã khóa phòng Ryokan tại Kawaguchiko; đề xuất HDV Phạm Minh Thư (JLPT N2).",
            ManagerNote = "Chờ khách xác nhận để phát hành link đặt cọc 50%.",
            RequestedPlaces = ["Tokyo Ginza", "Hồ Kawaguchiko – Phú Sĩ", "Kyoto Arashiyama"],
            QuotationItems =
            [
                new("Vé máy bay khứ hồi hạng Phổ thông đặc biệt", 8, 18500000m, "Vietnam Airlines"),
                new("Land tour riêng xe Alphard + Ryokan Onsen 5★", 8, 13000000m, "Trọn gói ăn uống & vé tham quan")
            ],
            History =
            [
                new("10/12 16:40", "BS. Trần Hoàng Quân", "KHACH_HANG", "Tạo yêu cầu Tour riêng gia đình"),
                new("10/12 17:15", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Phân công Ban Outbound"),
                new("11/12 10:00", "Lê Thị Lan Anh", "QUAN_LY_TONG", "Duyệt & gửi báo giá 252.000.000 đ cho khách")
            ]
        },
        new()
        {
            Code = "REQ-2026-101",
            CustomerOrOrgName = "Tập thể Giáo viên THPT Chuyên",
            ContactPerson = "Thầy Nguyễn Minh Tuấn",
            ContactPhone = "0936.889.410",
            CustomerSegment = "Đoàn trường học",
            DestinationSummary = "Quảng Nam – Hội An – Cù Lao Chàm (3N2Đ)",
            ExpectedDates = "05/01/2027 – 07/01/2027",
            AdultCount = 24, ChildCount = 0,
            ExpectedBudget = 96000000m,
            QuotedTotal = 0m,
            SpecialRequirements = "Kết hợp tham quan di sản văn hóa và hội thảo chuyên đề buổi sáng tại khách sạn.",
            SubmittedAt = "15 phút trước",
            SlaHint = "Mới tiếp nhận — Chưa phân Ban",
            AssignedDepartment = "Chưa phân công",
            ProposedGuide = "Chưa đề xuất",
            StatusCode = "MOI_TAO",
            StatusLabel = "Mới tiếp nhận",
            StatusTone = "WARNING",
            DepartmentFeedback = "Chờ QUAN_LY_TONG phân công Ban chuyên trách.",
            ManagerNote = string.Empty,
            RequestedPlaces = ["Phố cổ Hội An", "Cù Lao Chàm", "Thánh địa Mỹ Sơn"],
            QuotationItems = [],
            History = [new("11/12 23:55", "Thầy Nguyễn Minh Tuấn", "KHACH_HANG", "Gửi yêu cầu Tour riêng mới")]
        }
    ];

    private static List<IncidentModel> SeedIncidents() =>
    [
        new()
        {
            Code = "INC-2026-042",
            DepartureCode = "DPV-DEP-2026-HL01",
            TourSummary = "Vịnh Hạ Long 3N2Đ – Diamond Luxury (24 khách)",
            ReportedByGuide = "HDV Nguyễn Tuấn Anh",
            GuidePhone = "0912.888.765",
            ReportedAt = "Hôm nay 08:45",
            Category = "Thiên tai / Thời tiết bất khả kháng",
            SeverityCode = "NGHIEM_TRONG",
            SeverityLabel = "Nghiêm trọng (Cấp 1)",
            SeverityTone = "ERROR",
            SituationSummary = "Ban Quản lý Cảng Tuần Châu phát lệnh hạn chế hoạt động mặt biển từ 09:00 đến 12:00 do dông lốc cục bộ gió giật cấp 7 khu vực Hang Sáng Tối. Toàn bộ 24 hành khách an toàn tuyệt đối trên du thuyền 5 sao, tâm lý ổn định.",
            OriginalItineraryPlan = "• 08:30 – 11:30: Chèo kayak Hang Sáng Tối & tắm biển đảo Ti Tốp (bị gián đoạn do lệnh cấm biển).\n• 12:00: Ăn trưa hải sản trên boong tàu ngoài trời.\n• 14:00 – 16:30: Tham quan Hang Sửng Sốt theo lịch cố định.",
            ProposedAdjustedPlan = "• 08:30 – 11:30: Chuyển sang Cooking Class ẩm thực Hạ Long & thư giãn Lounge Acoustic trong nhà có mái che.\n• 12:00: Buffet hải sản cao cấp tại nhà hàng chính tầng 2 du thuyền.\n• 13:30 – 16:30: Bù giờ chèo kayak Hang Sáng Tối sau khi dỡ lệnh cấm biển & ngắm hoàng hôn vịnh.",
            EstimatedExtraBudget = 2800000m,
            BudgetNote = "Tài trợ 100% đồ uống welcome cao cấp & voucher Foot Massage 30 phút cho 24 khách (trích Quỹ dự phòng rủi ro vận hành).",
            StatusCode = "DANG_XU_LY",
            StatusLabel = "Chờ duyệt đổi lịch",
            StatusTone = "ERROR",
            ResolutionNote = "Đang chờ QUAN_LY_TONG phê duyệt phương án đổi lịch trình và gửi thông báo tới 24 khách."
        },
        new()
        {
            Code = "INC-2026-039",
            DepartureCode = "DPV-DEP-2026-SP04",
            TourSummary = "Sa Pa – Fansipan 3N2Đ (32 khách)",
            ReportedByGuide = "HDV Lê Thu Thảo",
            GuidePhone = "0987.332.119",
            ReportedAt = "Hôm qua 15:20",
            Category = "Sức khỏe hành khách",
            SeverityCode = "NHE",
            SeverityLabel = "Nhẹ (Cấp 3)",
            SeverityTone = "INFO",
            SituationSummary = "01 khách nữ bị trẹo cổ chân nhẹ khi đi bộ bậc đá tại Bản Cát Cát. HDV phụ đã sơ cứu chườm lạnh và đưa xe điện chở về khách sạn nghỉ ngơi.",
            OriginalItineraryPlan = "Đi bộ trọn tuyến 2km qua Bản Cát Cát.",
            ProposedAdjustedPlan = "Bố trí xe điện riêng đưa khách về khách sạn, các khách còn lại tiếp tục lịch trình bình thường.",
            EstimatedExtraBudget = 450000m,
            BudgetNote = "Chi phí xe điện y tế và băng gạc sơ cứu.",
            StatusCode = "DA_GIAI_QUYET",
            StatusLabel = "Đã xử lý xong",
            StatusTone = "SUCCESS",
            ItineraryChangeApproved = true,
            ResolutionNote = "Khách đã ổn định sức khỏe, đánh giá hài lòng 5/5 với tốc độ hỗ trợ của HDV."
        },
        new()
        {
            Code = "INC-2026-037",
            DepartureCode = "DPV-DEP-2026-DN08",
            TourSummary = "Đà Nẵng – Hội An 3N4Đ (18 khách)",
            ReportedByGuide = "HDV Đặng Quốc Bảo",
            GuidePhone = "0905.774.221",
            ReportedAt = "09/12/2026 11:10",
            Category = "Phương tiện vận chuyển",
            SeverityCode = "TRUNG_BINH",
            SeverityLabel = "Trung bình (Cấp 2)",
            SeverityTone = "WARNING",
            SituationSummary = "Xe 35 chỗ bị thủng lốp trên đường di chuyển từ Bà Nà về trung tâm Đà Nẵng. Ban Điều hành đã điều xe dự phòng đến đón sau 20 phút.",
            OriginalItineraryPlan = "Di chuyển thẳng về nhà hàng ăn trưa lúc 12:00.",
            ProposedAdjustedPlan = "Chuyển khách sang xe dự phòng 29 chỗ, lùi giờ ăn trưa 20 phút và phục vụ nước mát trên xe.",
            EstimatedExtraBudget = 1200000m,
            BudgetNote = "Chi phí điều xe dự phòng khẩn cấp.",
            StatusCode = "DA_GIAI_QUYET",
            StatusLabel = "Đã điều xe thay thế",
            StatusTone = "SUCCESS",
            ItineraryChangeApproved = true,
            ResolutionNote = "Hoàn tất chuyển xe an toàn trong 20 phút, không ảnh hưởng lịch trình buổi chiều."
        }
    ];
}
