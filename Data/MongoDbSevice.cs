using MongoDB.Driver;

namespace WQUIAPI.Data;

public class MongoDbSevice
{
    private readonly IMongoDatabase? _database;
    private readonly IConfiguration _configuration;
    
    public MongoDbSevice(IConfiguration configuration)
    {
        _configuration = configuration;
        
        var _connectionString = _configuration.GetConnectionString("DefaultConnection") ?? throw new Exception("Connection string not found");
        
        var mongoUrl = MongoUrl.Create(_connectionString);
        var mongoClient = new MongoClient(mongoUrl);
        _database = mongoClient.GetDatabase(mongoUrl.DatabaseName);
    }
    
    public IMongoDatabase? Database => _database ?? throw new Exception("Database not found");
}