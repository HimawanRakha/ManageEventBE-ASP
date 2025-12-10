using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ManageEventBackend.Models
{
  [BsonIgnoreExtraElements]
    public class Event
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("title")]
        public string Title { get; set; } = null!;

        [BsonElement("description")]
        public string Description { get; set; } = null!;

        [BsonElement("date")]
        public DateTime Date { get; set; }

        [BsonElement("time")]
        public string Time { get; set; } = null!;

        [BsonElement("images")]
        public List<string>? Images { get; set; }

        [BsonElement("location")]
        public string Location { get; set; } = null!;

        [BsonElement("spsLink")]
        public string? SpsLink { get; set; }

        [BsonElement("creatorId")]
        public string? CreatorId { get; set; }

        [BsonElement("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}