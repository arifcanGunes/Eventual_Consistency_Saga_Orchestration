using MongoDB.Driver;

namespace Stock.Service.Services;

public class MongoDBService
{
    private IMongoDatabase _database;

    public MongoDBService(IConfiguration config)
    {
        MongoClient client = new MongoClient(config.GetConnectionString("MongoDB"));
        _database = client.GetDatabase("StockDB");
    }

    public IMongoCollection<T> GetCollection<T>() => _database.GetCollection<T>(typeof(T).Name.ToLowerInvariant());
}