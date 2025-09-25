using Mongo = MongoDB.Driver;
using MongoDB.Bson;
using ServerCleanArch.Src.Infrastructure.Tools;

public class MongoClient
{
    public static Mongo.MongoClient Client { get; private set; } = null!;
    public static Mongo.IMongoDatabase DB { get; private set; } = null!;

    public static async Task Connect()
    {
        var DB_HOST = Env.Get("DB_HOST");
        var DB_NAME = Env.Get("DB_NAME");
        var DB_MIN_POOLS = Env.Get("DB_MIN_POOLS");
        var DB_MAX_POOLS = Env.Get("DB_MAX_POOLS");

        var settings = Mongo.MongoClientSettings.FromConnectionString(DB_HOST);
        settings.MinConnectionPoolSize = int.Parse(DB_MIN_POOLS);
        settings.MaxConnectionPoolSize = int.Parse(DB_MAX_POOLS);

        Client = new Mongo.MongoClient(settings);
        DB = Client.GetDatabase(DB_NAME);
        await DB.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));

        Console.WriteLine($"Connected with DB {DB_NAME}");
    }
}