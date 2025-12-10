using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ManageEventBackend.Models
{
  [BsonIgnoreExtraElements]
    public class Registration
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("userId")]
        public string UserId { get; set; } = null!;

        [BsonElement("eventId")]
        public string EventId { get; set; } = null!;

        [BsonElement("registeredAt")]
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}