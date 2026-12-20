using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

[BsonIgnoreExtraElements]
public sealed class CustomerTourV2Document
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

    [BsonElement("gia_nguoi_lon")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal GiaNguoiLon { get; set; }

    [BsonElement("gia_tre_em")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? GiaTreEm { get; set; }

    [BsonElement("gia_em_be")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? GiaEmBe { get; set; }

    [BsonElement("so_nguoi_toi_thieu")]
    public int SoNguoiToiThieu { get; set; }

    [BsonElement("so_nguoi_toi_da")]
    public int? SoNguoiToiDa { get; set; }

    [BsonElement("loai_tour_id")]
    public ObjectId LoaiTourId { get; set; }

    [BsonElement("ban_id")]
    public ObjectId BanId { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;

    [BsonElement("ngay_tao")]
    public DateTime NgayTao { get; set; }

    [BsonElement("anh_bia")]
    public string? AnhBia { get; set; }

    [BsonElement("hinh_anh")]
    public List<TourImageEmbeddedDocument>? HinhAnh { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class TourImageEmbeddedDocument
{
    [BsonElement("url")]
    public string Url { get; set; } = string.Empty;

    [BsonElement("tieu_de")]
    public string? TieuDe { get; set; }

    [BsonElement("mo_ta")]
    public string? MoTa { get; set; }

    [BsonElement("vi_tri")]
    public string ViTri { get; set; } = "GALLERY";

    [BsonElement("thu_tu")]
    public int ThuTu { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class CustomerLichTrinhV2Document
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
public sealed class CustomerLoaiTourV2Document
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ten_loai_tour")]
    public string TenLoaiTour { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
public sealed class CustomerTourDiaDiemV2Document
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
public sealed class CustomerDiaDiemV2Document
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tinh_thanh_id")]
    public ObjectId TinhThanhId { get; set; }

    [BsonElement("ten_dia_diem")]
    public string TenDiaDiem { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
public sealed class CustomerTinhThanhV2Document
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ten_tinh_thanh")]
    public string TenTinhThanh { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
public sealed class CustomerDotKhoiHanhV2Document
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

    [BsonElement("gia_nguoi_lon")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal GiaNguoiLon { get; set; }

    [BsonElement("gia_tre_em")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? GiaTreEm { get; set; }

    [BsonElement("gia_em_be")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? GiaEmBe { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;

    [BsonElement("ngay_tao")]
    public DateTime NgayTao { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class CustomerKhachHangV2Document
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tai_khoan_id")]
    public ObjectId TaiKhoanId { get; set; }

    [BsonElement("ma_khach_hang")]
    public string MaKhachHang { get; set; } = string.Empty;

    [BsonElement("ho_ten")]
    public string HoTen { get; set; } = string.Empty;

    [BsonElement("ngay_sinh")]
    public DateTime? NgaySinh { get; set; }

    [BsonElement("gioi_tinh")]
    public string? GioiTinh { get; set; }

    [BsonElement("so_dien_thoai")]
    public string? SoDienThoai { get; set; }

    [BsonElement("dia_chi")]
    public string? DiaChi { get; set; }

    [BsonElement("quoc_tich")]
    public string? QuocTich { get; set; }

    [BsonElement("ngay_tao")]
    public DateTime NgayTao { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class CustomerCounterDocument
{
    [BsonId]
    public string Id { get; set; } = string.Empty;

    [BsonElement("seq")]
    public long Seq { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class CustomerBookingV2Document
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ma_booking")]
    public string MaBooking { get; set; } = string.Empty;

    [BsonElement("khach_hang_id")]
    public ObjectId KhachHangId { get; set; }

    [BsonElement("dot_khoi_hanh_id")]
    public ObjectId DotKhoiHanhId { get; set; }

    [BsonElement("chinh_sach_huy_id")]
    public ObjectId? ChinhSachHuyId { get; set; }

    [BsonElement("thoi_gian_dat")]
    public DateTime ThoiGianDat { get; set; }

    [BsonElement("thoi_gian_het_han_giu_cho")]
    public DateTime? ThoiGianHetHanGiuCho { get; set; }

    [BsonElement("so_nguoi_lon")]
    public int SoNguoiLon { get; set; }

    [BsonElement("so_tre_em")]
    public int SoTreEm { get; set; }

    [BsonElement("so_em_be")]
    public int SoEmBe { get; set; }

    [BsonElement("tong_so_nguoi")]
    public int TongSoNguoi { get; set; }

    [BsonElement("gia_nguoi_lon")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal GiaNguoiLon { get; set; }

    [BsonElement("gia_tre_em")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? GiaTreEm { get; set; }

    [BsonElement("gia_em_be")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? GiaEmBe { get; set; }

    [BsonElement("tong_tien")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TongTien { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;

    [BsonElement("payment_status")]
    public string PaymentStatus { get; set; } = string.Empty;

    [BsonElement("ghi_chu")]
    public string? GhiChu { get; set; }

    [BsonElement("currency")]
    public string Currency { get; set; } = "VND";

    [BsonElement("capacity_seats")]
    public int CapacitySeats { get; set; }

    [BsonElement("price_snapshot_at")]
    public DateTime PriceSnapshotAt { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class CustomerHanhKhachV2Document
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("booking_id")]
    public ObjectId BookingId { get; set; }

    [BsonElement("ho_ten")]
    public string HoTen { get; set; } = string.Empty;

    [BsonElement("ngay_sinh")]
    public DateTime? NgaySinh { get; set; }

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

    [BsonElement("email")]
    public string? Email { get; set; }

    [BsonElement("la_nguoi_lien_he")]
    public bool LaNguoiLienHe { get; set; }

    [BsonElement("ghi_chu")]
    public string? GhiChu { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class CustomerThanhToanV2Document
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("booking_id")]
    public ObjectId BookingId { get; set; }

    [BsonElement("ma_giao_dich")]
    public string MaGiaoDich { get; set; } = string.Empty;

    [BsonElement("so_tien")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal SoTien { get; set; }

    [BsonElement("phuong_thuc")]
    public string PhuongThuc { get; set; } = string.Empty;

    [BsonElement("loai_thanh_toan")]
    public string LoaiThanhToan { get; set; } = string.Empty;

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;

    [BsonElement("thoi_gian_thanh_toan")]
    public DateTime? ThoiGianThanhToan { get; set; }

    [BsonElement("du_lieu_giao_dich")]
    public BsonDocument? DuLieuGiaoDich { get; set; }

    [BsonElement("ghi_chu")]
    public string? GhiChu { get; set; }

    [BsonElement("provider_reference")]
    public string? ProviderReference { get; set; }

    [BsonElement("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class CustomerTourYeuThichV2Document
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("khach_hang_id")]
    public ObjectId KhachHangId { get; set; }

    [BsonElement("tour_id")]
    public ObjectId TourId { get; set; }

    [BsonElement("ngay_tao")]
    public DateTime NgayTao { get; set; }
}
