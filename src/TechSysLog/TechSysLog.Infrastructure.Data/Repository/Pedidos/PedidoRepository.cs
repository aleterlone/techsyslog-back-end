using TechSysLog.Domain.Entities.Pedidos;
using TechSysLog.Domain.Interfaces.Repository.Pedidos;

namespace TechSysLog.Infrastructure.Data.Repository.Pedidos
{
    public class PedidoRepository : IPedidoRepository
    {
        public PedidoRepository
        (

        )
        {
            
        }

        public async Task<PedidoSintetico?> Incluir(PedidoSintetico pedido_sintetico)
        {
            throw new NotImplementedException();
        }

        public async Task<List<PedidoSintetico>> Obter()
        {
            throw new NotImplementedException();
        }
    }
}
