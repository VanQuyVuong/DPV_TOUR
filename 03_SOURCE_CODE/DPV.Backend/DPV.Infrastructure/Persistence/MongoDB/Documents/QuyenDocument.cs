using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// BSON document matching the official QUYEN collection in Schema V2.
/// </summary>
[BsonIgnoreExtraElements]
public sealed class QuyenDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ma_quyen")]
    public string MaQuyen { get; set; } = string.Empty;

    [BsonElement("ten_quyen")]
    public string TenQuyen { get; set; } = string.Empty;

    [BsonElement("nhom_quyen")]
    public string? NhomQuyen { get; set; }

    [BsonElement("mo_ta")]
    public string? MoTa { get; set; }
}
