using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// BSON document matching the official HO_SO_NHAN_SU collection in Schema V2.
/// </summary>
[BsonIgnoreExtraElements]
public sealed class HoSoNhanSuDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tai_khoan_id")]
    public ObjectId TaiKhoanId { get; set; }

    [BsonElement("ma_nhan_su")]
    public string MaNhanSu { get; set; } = string.Empty;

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

    [BsonElement("ngay_vao_lam")]
    public DateTime? NgayVaoLam { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;

    [BsonElement("ghi_chu")]
    public string? GhiChu { get; set; }
}
