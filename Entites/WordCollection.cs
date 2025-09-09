using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WQUIAPI.Entites;

public class WordCollection
{
    [BsonId]
    [BsonElement("_id"), BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }
    
    [BsonElement("parentId")]
    public string? ParentId { get; set; }
    
    [BsonElement("name")] 
    public string? Name { get; set; }
    
    [BsonElement("description")]
    public string? Description { get; set; }
    
    [BsonElement("color")]
    public string? Color { get; set; }
    
    [BsonElement("createdAt")]
    public DateTime? CreatedAt { get; set; }
    
    [BsonElement("wordsList")]
    public List<Word>? WordsList { get; set; } = new List<Word>();
}