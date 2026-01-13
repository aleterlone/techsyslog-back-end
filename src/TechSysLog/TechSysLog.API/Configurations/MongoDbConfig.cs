using TechSysLog.Infrastructure.Data.Contexts.MongoDb.Settings;
using TechSysLog.Infrastructure.Data.Contexts.MongoDB;

namespace TechSysLog.API.Configurations
{
    public class MongoDbConfig
    {
        public static void AddMongoDbConfiguration(IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MongoDbSettings>(
                configuration.GetSection("MongoDb")
            );

            services.AddSingleton<MongoDbContext>();
        }
    }
}
