namespace TechSysLog.Infrastructure.Data.Contexts.MongoDb.Settings
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; }
        public string Database { get; set; }

        public MongoDbSettings()
        {
            ConnectionString = string.Empty;
            Database = string.Empty;
        }
    }
}
