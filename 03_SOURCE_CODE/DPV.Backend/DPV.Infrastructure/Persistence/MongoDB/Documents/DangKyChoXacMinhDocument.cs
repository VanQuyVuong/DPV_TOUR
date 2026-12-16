using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// MongoDB BSON document matching the official DANG_KY_CHO_XAC_MINH collection
/// in Schema V2 (57 collections).
/// </summary>
[BsonIgnoreExtraElements]
public sealed class DangKyChoXacMinhDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ten_dang_nhap")]
    public string TenDangNhap { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [BsonElement("otp_hash")]
    public string OtpHash { get; set; } = string.Empty;

    [BsonElement("thoi_gian_het_han_otp")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime ThoiGianHetHanOtp { get; set; }

    [BsonElement("so_lan_nhap_sai")]
    public int SoLanNhapSai { get; set; }

    [BsonElement("so_lan_gui_otp")]
    public int SoLanGuiOtp { get; set; }

    [BsonElement("thoi_gian_gui_lai_tiep_theo")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime ThoiGianGuiLaiTiepTheo { get; set; }

    [BsonElement("trang_thai_gui_otp")]
    public string TrangThaiGuiOtp { get; set; } = string.Empty;

    [BsonElement("otp_hash_truoc")]
    public string? OtpHashTruoc { get; set; }

    [BsonElement("thoi_gian_het_han_otp_truoc")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? ThoiGianHetHanOtpTruoc { get; set; }

    [BsonElement("so_lan_nhap_sai_truoc")]
    public int? SoLanNhapSaiTruoc { get; set; }

    [BsonElement("ngay_tao")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime NgayTao { get; set; }

    [BsonElement("ngay_cap_nhat")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime NgayCapNhat { get; set; }

    [BsonElement("thoi_gian_het_han")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime ThoiGianHetHan { get; set; }
}
