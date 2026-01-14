using MongoDB.Driver;
using TechSysLog.Domain.Entities.Pedidos.Status;
using TechSysLog.Domain.Interfaces.Repository.Pedidos.Status;
using TechSysLog.Infrastructure.Data.Contexts.MongoDB;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos.Status;

namespace TechSysLog.Infrastructure.Data.Repository.Pedidos.Status
{
    public class PedidoStatusRepository : IPedidoStatusRepository
    {
        private readonly MongoDbContext _context;

        public PedidoStatusRepository
        (
            MongoDbContext context
        )
        {
            _context = context;
        }

        public async Task<List<PedidoStatus>> Obter()
        {
            List<PedidoStatusDocument> documents = await _context.PedidoStatus
                                                                .Find(Builders<PedidoStatusDocument>.Filter.Empty)
                                                                .ToListAsync();

            return documents
                    .Select(d => d.Mapear())
                    .ToList();
        }
    }
}
