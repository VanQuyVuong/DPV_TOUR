using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// BSON document matching the official TAI_KHOAN collection in Schema V2.
/// </summary>
[BsonIgnoreExtraElements]
public sealed class TaiKhoanDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ten_dang_nhap")]
    public string TenDangNhap { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;

    [BsonElement("lan_dang_nhap_cuoi")]
    public DateTime? LanDangNhapCuoi { get; set; }

    [BsonElement("ngay_tao")]
    public DateTime NgayTao { get; set; }

    [BsonElement("ngay_cap_nhat")]
    public DateTime NgayCapNhat { get; set; }

    [BsonElement("email_da_xac_thuc")]
    public bool? EmailDaXacThuc { get; set; }

    [BsonElement("so_dien_thoai")]
    public string? SoDienThoai { get; set; }

    [BsonElement("so_lan_dang_nhap_that_bai")]
    public int? SoLanDangNhapThatBai { get; set; }

    [BsonElement("khoa_den")]
    public DateTime? KhoaDen { get; set; }
}
