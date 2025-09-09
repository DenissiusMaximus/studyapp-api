using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WQUIAPI.Entites;

[BsonIgnoreExtraElements]
public class Word
{
    [BsonId]
    [BsonElement("_id"), BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string? Name { get; set; }
    [BsonElement("definition")]
    public string? Definition { get; set; }
}