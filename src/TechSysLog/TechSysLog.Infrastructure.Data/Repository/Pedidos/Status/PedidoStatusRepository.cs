using TechSysLog.Domain.Entities.Pedidos.Status;
using TechSysLog.Domain.Interfaces.Repository.Pedidos.Status;

namespace TechSysLog.Infrastructure.Data.Repository.Pedidos.Status
{
    public class PedidoStatusRepository : IPedidoStatusRepository
    {
        public PedidoStatusRepository
        (

        )
        {
            
        }

        public async Task<List<PedidoStatus>> Obter()
        {
            throw new NotImplementedException();
        }
    }
}
