using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// Read-projection BSON document matching the official KHACH_HANG collection in Schema V2.
/// </summary>
[BsonIgnoreExtraElements]
public sealed class KhachHangDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tai_khoan_id")]
    public ObjectId TaiKhoanId { get; set; }

    [BsonElement("ma_khach_hang")]
    public string MaKhachHang { get; set; } = string.Empty;

    [BsonElement("ho_ten")]
    public string HoTen { get; set; } = string.Empty;

    [BsonElement("so_dien_thoai")]
    public string? SoDienThoai { get; set; }

    [BsonElement("quoc_tich")]
    public string? QuocTich { get; set; }

    [BsonElement("ngay_tao")]
    public DateTime NgayTao { get; set; }
}
