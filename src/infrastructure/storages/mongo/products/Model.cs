using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class ProductDAL
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string _id { get; set; } = null!;
    public string name { get; set; } = null!;
    public float price { get; set; }
    public int count { get; set; }
}