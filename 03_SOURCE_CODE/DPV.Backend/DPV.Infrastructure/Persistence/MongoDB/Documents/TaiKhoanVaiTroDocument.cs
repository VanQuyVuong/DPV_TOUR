using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// BSON document matching the official TAI_KHOAN_VAI_TRO collection in Schema V2.
/// </summary>
[BsonIgnoreExtraElements]
public sealed class TaiKhoanVaiTroDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tai_khoan_id")]
    public ObjectId TaiKhoanId { get; set; }

    [BsonElement("vai_tro_id")]
    public ObjectId VaiTroId { get; set; }

    [BsonElement("ngay_gan")]
    public DateTime NgayGan { get; set; }

    [BsonElement("ngay_ket_thuc")]
    public DateTime? NgayKetThuc { get; set; }

    [BsonElement("nguoi_gan_id")]
    public ObjectId? NguoiGanId { get; set; }

    [BsonElement("ly_do")]
    public string? LyDo { get; set; }
}
