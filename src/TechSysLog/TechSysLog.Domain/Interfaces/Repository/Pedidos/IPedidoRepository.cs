using TechSysLog.Domain.Entities.Pedidos;

namespace TechSysLog.Domain.Interfaces.Repository.Pedidos
{
    public interface IPedidoRepository
    {
        Task<PedidoSintetico?> Incluir(PedidoSintetico pedido_sintetico);
        Task<List<PedidoSintetico>> Obter();
    }
}
