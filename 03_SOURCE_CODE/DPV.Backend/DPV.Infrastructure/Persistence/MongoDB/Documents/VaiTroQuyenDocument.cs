using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// BSON document matching the official VAI_TRO_QUYEN collection in Schema V2.
/// </summary>
[BsonIgnoreExtraElements]
public sealed class VaiTroQuyenDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("vai_tro_id")]
    public ObjectId VaiTroId { get; set; }

    [BsonElement("quyen_id")]
    public ObjectId QuyenId { get; set; }
}
