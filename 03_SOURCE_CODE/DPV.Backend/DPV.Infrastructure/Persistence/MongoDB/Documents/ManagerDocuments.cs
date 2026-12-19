using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

[BsonIgnoreExtraElements]
public sealed class ManagerBanDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ma_ban")]
    public string MaBan { get; set; } = string.Empty;

    [BsonElement("ten_ban")]
    public string TenBan { get; set; } = string.Empty;

    [BsonElement("mo_ta")]
    public string? MoTa { get; set; }

    [BsonElement("linh_vuc_phu_trach")]
    public string? LinhVucPhuTrach { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;

    [BsonElement("ngay_tao")]
    public DateTime NgayTao { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class ManagerPhanCongBanDocument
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

    [BsonElement("nguoi_phan_cong_id")]
    public ObjectId? NguoiPhanCongId { get; set; }

    [BsonElement("ghi_chu")]
    public string? GhiChu { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class ManagerLoaiTourDocument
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
public sealed class ManagerDiaDiemDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tinh_thanh_id")]
    public ObjectId TinhThanhId { get; set; }

    [BsonElement("ten_dia_diem")]
    public string TenDiaDiem { get; set; } = string.Empty;

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
public sealed class ManagerTinhThanhDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ten_tinh_thanh")]
    public string TenTinhThanh { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
public sealed class ManagerTourDocument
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

    [BsonElement("nguoi_tao_id")]
    public ObjectId NguoiTaoId { get; set; }

    [BsonElement("nguoi_duyet_id")]
    public ObjectId? NguoiDuyetId { get; set; }

    [BsonElement("ngay_tao")]
    public DateTime NgayTao { get; set; }

    [BsonElement("ngay_duyet")]
    public DateTime? NgayDuyet { get; set; }

    [BsonElement("ly_do_tu_choi")]
    public string? LyDoTuChoi { get; set; }

    [BsonElement("anh_bia")]
    public string? AnhBia { get; set; }

    [BsonElement("hinh_anh")]
    public List<TourImageEmbeddedDocument>? HinhAnh { get; set; }
}

[BsonIgnoreExtraElements]
public sealed class ManagerTourDiaDiemDocument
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
public sealed class ManagerDotKhoiHanhDocument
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
public sealed class ManagerLichTrinhDocument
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
public sealed class ManagerPhanCongHdvDocument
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
