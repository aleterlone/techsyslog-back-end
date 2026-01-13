using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TechSysLog.Infrastructure.Data.Contexts.MongoDb.Settings;

namespace TechSysLog.Infrastructure.Data.Contexts.MongoDB
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoDbSettings> options)
        {
            MongoDbSettings settings = options.Value;
            
            MongoClient client = new MongoClient(settings.ConnectionString);

            _database = client.GetDatabase(settings.Database);
        }
    }
}
