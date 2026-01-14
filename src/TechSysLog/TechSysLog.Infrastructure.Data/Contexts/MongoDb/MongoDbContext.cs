using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TechSysLog.Infrastructure.Data.Contexts.MongoDb.Settings;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos.Status;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Usuarios;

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
        
        public IMongoCollection<PedidoStatusDocument> PedidoStatus => _database.GetCollection<PedidoStatusDocument>("pedido_status");
        public IMongoCollection<PedidoSinteticoDocument> PedidoSintetico => _database.GetCollection<PedidoSinteticoDocument>("pedido_sintetico");
        public IMongoCollection<UsuarioDocument> Usuario => _database.GetCollection<UsuarioDocument>("usuario");
    }
}
