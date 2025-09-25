using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

public interface IAuthKeysDAL
{
    public string _id { get; set; }
    public string resource_id { get; set; }
    public string public_key { get; set; }
    public string private_key { get; set; }
}

public class AuthKeysDAL : IAuthKeysDAL
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string _id { get; set; } = null!;
    public string resource_id { get; set; } = null!;
    public string public_key { get; set; } = null!;
    public string private_key { get; set; } = null!;
}