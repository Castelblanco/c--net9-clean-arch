using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class OrderDAL
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public required string _id { get; set; }
    public required string name { get; set; }
    public required List<ProductDAL> products { get; set; }
    public float total_price { get; set; }
    public DateTimeOffset created_at { get; set; }
    public DateTimeOffset updated_at { get; set; }
}