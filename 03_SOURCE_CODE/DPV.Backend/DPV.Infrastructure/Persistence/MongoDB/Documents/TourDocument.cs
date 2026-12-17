using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

[BsonIgnoreExtraElements]
public sealed class TourDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("code")]
    public string Code { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("department_id")]
    public ObjectId DepartmentId { get; set; }

    [BsonElement("status")]
    public string Status { get; set; } = string.Empty;
}
