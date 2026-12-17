using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

[BsonIgnoreExtraElements]
public sealed class DepartureDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tour_id")]
    public ObjectId TourId { get; set; }

    [BsonElement("start_date")]
    public DateTime StartDateUtc { get; set; }

    [BsonElement("capacity")]
    public int Capacity { get; set; }

    [BsonElement("status")]
    public string Status { get; set; } = string.Empty;
}
