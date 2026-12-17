namespace DPV.Infrastructure.Persistence.MongoDB.Configuration;

/// <summary>
/// Official DPV TOUR MongoDB collection names (Schema V2).
/// </summary>
public static class MongoCollectionNames
{
    public const string TaiKhoan = "TAI_KHOAN";
    public const string VaiTro = "VAI_TRO";
    public const string Quyen = "QUYEN";
    public const string TaiKhoanVaiTro = "TAI_KHOAN_VAI_TRO";
    public const string VaiTroQuyen = "VAI_TRO_QUYEN";
    public const string LichSuVaiTro = "LICH_SU_VAI_TRO";
    public const string DangKyChoXacMinh = "DANG_KY_CHO_XAC_MINH";
    public const string HoSoNhanSu = "HO_SO_NHAN_SU";
    public const string KhachHang = "KHACH_HANG";
    public const string NhatKyHeThong = "NHAT_KY_HE_THONG";
    public const string Ban = "BAN";
    public const string PhanCongBan = "PHAN_CONG_BAN";
    public const string LoaiTour = "LOAI_TOUR";
    public const string Tour = "TOUR";
    public const string TourDiaDiem = "TOUR_DIA_DIEM";
    public const string DotKhoiHanh = "DOT_KHOI_HANH";
    public const string Booking = "BOOKING";
    public const string QuocGia = "QUOC_GIA";
    public const string TinhThanh = "TINH_THANH";
    public const string DiaDiem = "DIA_DIEM";
    public const string NgonNgu = "NGON_NGU";
    public const string PhanCongHdv = "PHAN_CONG_HDV";
    public const string LichTrinh = "LICH_TRINH";
    public const string HanhKhach = "HANH_KHACH";
    public const string TienTrinhTour = "TIEN_TRINH_TOUR";

    // Preserved from origin/develop (CUS-03..CUS-05; pending alignment to Schema V2 TOUR/DOT_KHOI_HANH/KHACH_HANG/BOOKING).
    public const string Tours = "tours";
    public const string Departures = "departures";
    public const string CustomerProfiles = "customer_profiles";
    public const string Bookings = "bookings";
}
