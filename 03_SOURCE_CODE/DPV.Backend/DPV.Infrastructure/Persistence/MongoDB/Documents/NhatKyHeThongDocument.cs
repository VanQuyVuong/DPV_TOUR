using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// BSON document matching the exact 12 fields of NHAT_KY_HE_THONG in Schema V2.
/// </summary>
[BsonIgnoreExtraElements]
public sealed class NhatKyHeThongDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tai_khoan_id")]
    public ObjectId? TaiKhoanId { get; set; }

    [BsonElement("hanh_dong")]
    public string HanhDong { get; set; } = string.Empty;

    [BsonElement("ten_bang")]
    public string? TenBang { get; set; }

    [BsonElement("id_ban_ghi")]
    public ObjectId? IdBanGhi { get; set; }

    [BsonElement("du_lieu_cu")]
    public BsonDocument? DuLieuCu { get; set; }

    [BsonElement("du_lieu_moi")]
    public BsonDocument? DuLieuMoi { get; set; }

    [BsonElement("dia_chi_ip")]
    public string? DiaChiIp { get; set; }

    [BsonElement("ngay_tao")]
    public DateTime NgayTao { get; set; }

    [BsonElement("resource_type")]
    public string? ResourceType { get; set; }

    [BsonElement("resource_id")]
    public ObjectId? ResourceId { get; set; }

    [BsonElement("ket_qua")]
    public string? KetQua { get; set; }

    [BsonElement("correlation_id")]
    public string? CorrelationId { get; set; }
}
