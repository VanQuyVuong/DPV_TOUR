using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// BSON document matching the official VAI_TRO collection in Schema V2.
/// </summary>
[BsonIgnoreExtraElements]
public sealed class VaiTroDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ma_vai_tro")]
    public string MaVaiTro { get; set; } = string.Empty;

    [BsonElement("ten_vai_tro")]
    public string TenVaiTro { get; set; } = string.Empty;

    [BsonElement("mo_ta")]
    public string? MoTa { get; set; }
}
