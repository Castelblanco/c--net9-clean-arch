using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public interface IUserDAL
{
    public string _id { get; set; }
    public string first_name { get; set; }
    public string last_name { get; set; }
    public string email { get; set; }
    public string password { get; set; }
    public DateTimeOffset created_at { get; set; }
    public DateTimeOffset updated_at { get; set; }
    public DateTimeOffset? deleted_at { get; set; }
}

public class UserDAL : IUserDAL
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string _id { get; set; } = null!;
    public string first_name { get; set; } = null!;
    public string last_name { get; set; } = null!;
    public string email { get; set; } = null!;
    public string password { get; set; } = null!;
    public DateTimeOffset created_at { get; set; }
    public DateTimeOffset updated_at { get; set; }
    public DateTimeOffset? deleted_at { get; set; }
}