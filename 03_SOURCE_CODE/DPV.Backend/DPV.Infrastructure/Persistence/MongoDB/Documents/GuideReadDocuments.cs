using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// Isolated read-projection BSON documents for the HDV (Guide) module aligned with Schema V2.
/// Sensitive financial and customer-account fields are intentionally omitted and ignored.
/// </summary>
[BsonIgnoreExtraElements]
internal sealed class GuidePhanCongHdvDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("dot_khoi_hanh_id")]
    public ObjectId DotKhoiHanhId { get; set; }

    [BsonElement("nhan_su_id")]
    public ObjectId NhanSuId { get; set; }

    [BsonElement("vai_tro")]
    public string VaiTro { get; set; } = string.Empty;

    [BsonElement("ngay_phan_cong")]
    public DateTime NgayPhanCong { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;

    [BsonElement("ghi_chu")]
    public string? GhiChu { get; set; }
}

[BsonIgnoreExtraElements]
internal sealed class GuideDotKhoiHanhDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tour_id")]
    public ObjectId TourId { get; set; }

    [BsonElement("ma_dot")]
    public string MaDot { get; set; } = string.Empty;

    [BsonElement("ngay_khoi_hanh")]
    public DateTime NgayKhoiHanh { get; set; }

    [BsonElement("ngay_ket_thuc")]
    public DateTime NgayKetThuc { get; set; }

    [BsonElement("so_cho_toi_da")]
    public int SoChoToiDa { get; set; }

    [BsonElement("so_cho_da_dat")]
    public int SoChoDaDat { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
internal sealed class GuideTourDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ma_tour")]
    public string MaTour { get; set; } = string.Empty;

    [BsonElement("ten_tour")]
    public string TenTour { get; set; } = string.Empty;

    [BsonElement("mo_ta_ngan")]
    public string? MoTaNgan { get; set; }

    [BsonElement("mo_ta")]
    public string? MoTa { get; set; }

    [BsonElement("so_ngay")]
    public int SoNgay { get; set; }

    [BsonElement("so_dem")]
    public int SoDem { get; set; }

    [BsonElement("loai_tour_id")]
    public ObjectId LoaiTourId { get; set; }

    [BsonElement("ban_id")]
    public ObjectId BanId { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
internal sealed class GuideLoaiTourDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ma_loai_tour")]
    public string MaLoaiTour { get; set; } = string.Empty;

    [BsonElement("ten_loai_tour")]
    public string TenLoaiTour { get; set; } = string.Empty;

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
internal sealed class GuideTourDiaDiemDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tour_id")]
    public ObjectId TourId { get; set; }

    [BsonElement("dia_diem_id")]
    public ObjectId DiaDiemId { get; set; }

    [BsonElement("thu_tu")]
    public int ThuTu { get; set; }

    [BsonElement("ghi_chu")]
    public string? GhiChu { get; set; }
}

[BsonIgnoreExtraElements]
internal sealed class GuideLichTrinhDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("dot_khoi_hanh_id")]
    public ObjectId DotKhoiHanhId { get; set; }

    [BsonElement("ngay_thu")]
    public int NgayThu { get; set; }

    [BsonElement("tieu_de")]
    public string TieuDe { get; set; } = string.Empty;

    [BsonElement("noi_dung")]
    public string? NoiDung { get; set; }

    [BsonElement("dia_diem_id")]
    public ObjectId? DiaDiemId { get; set; }

    [BsonElement("gio_bat_dau")]
    public string? GioBatDau { get; set; }

    [BsonElement("gio_ket_thuc")]
    public string? GioKetThuc { get; set; }

    [BsonElement("thu_tu")]
    public int ThuTu { get; set; }
}

[BsonIgnoreExtraElements]
internal sealed class GuideDiaDiemDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tinh_thanh_id")]
    public ObjectId TinhThanhId { get; set; }

    [BsonElement("ten_dia_diem")]
    public string TenDiaDiem { get; set; } = string.Empty;

    [BsonElement("dia_chi")]
    public string? DiaChi { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
internal sealed class GuideTinhThanhDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ten_tinh_thanh")]
    public string TenTinhThanh { get; set; } = string.Empty;

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
internal sealed class GuideBanDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ma_ban")]
    public string MaBan { get; set; } = string.Empty;

    [BsonElement("ten_ban")]
    public string TenBan { get; set; } = string.Empty;

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
internal sealed class GuidePhanCongBanDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("nhan_su_id")]
    public ObjectId NhanSuId { get; set; }

    [BsonElement("ban_id")]
    public ObjectId BanId { get; set; }

    [BsonElement("vi_tri_trong_ban")]
    public string ViTriTrongBan { get; set; } = string.Empty;

    [BsonElement("ngay_bat_dau")]
    public DateTime NgayBatDau { get; set; }

    [BsonElement("ngay_ket_thuc")]
    public DateTime? NgayKetThuc { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
internal sealed class GuideBookingDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ma_booking")]
    public string MaBooking { get; set; } = string.Empty;

    [BsonElement("dot_khoi_hanh_id")]
    public ObjectId DotKhoiHanhId { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
internal sealed class GuideHanhKhachDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("booking_id")]
    public ObjectId BookingId { get; set; }

    [BsonElement("ho_ten")]
    public string HoTen { get; set; } = string.Empty;

    [BsonElement("gioi_tinh")]
    public string? GioiTinh { get; set; }

    [BsonElement("loai_hanh_khach")]
    public string LoaiHanhKhach { get; set; } = string.Empty;

    [BsonElement("so_giay_to")]
    public string? SoGiayTo { get; set; }

    [BsonElement("quoc_tich")]
    public string? QuocTich { get; set; }

    [BsonElement("so_dien_thoai")]
    public string? SoDienThoai { get; set; }

    [BsonElement("la_nguoi_lien_he")]
    public bool LaNguoiLienHe { get; set; }

    [BsonElement("ghi_chu")]
    public string? GhiChu { get; set; }
}

[BsonIgnoreExtraElements]
internal sealed class GuideTienTrinhTourDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("dot_khoi_hanh_id")]
    public ObjectId DotKhoiHanhId { get; set; }

    [BsonElement("nhan_su_id")]
    public ObjectId NhanSuId { get; set; }

    [BsonElement("lich_trinh_id")]
    public ObjectId? LichTrinhId { get; set; }

    [BsonElement("noi_dung")]
    public string NoiDung { get; set; } = string.Empty;

    [BsonElement("thoi_gian_cap_nhat")]
    public DateTime ThoiGianCapNhat { get; set; }
}
