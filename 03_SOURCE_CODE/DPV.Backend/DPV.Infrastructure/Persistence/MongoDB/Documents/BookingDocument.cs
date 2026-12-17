using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

[BsonIgnoreExtraElements]
public sealed class BookingDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("code")]
    public string Code { get; set; } = string.Empty;

    [BsonElement("customer_id")]
    public ObjectId CustomerId { get; set; }

    [BsonElement("departure_id")]
    public ObjectId DepartureId { get; set; }

    [BsonElement("status")]
    public string Status { get; set; } = string.Empty;

    [BsonElement("created_at")]
    public DateTime CreatedAtUtc { get; set; }
}
