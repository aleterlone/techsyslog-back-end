using TechSysLog.Domain.Entities.Pedidos;
using TechSysLog.Domain.Entities.Pedidos.Status;

namespace TechSysLog.Domain.Interfaces.Repository.Pedidos
{
    public interface IPedidoRepository
    {
        Task<bool> AlterarPedidoStatusPorId(string id, PedidoStatus pedido_status, DateTime? dt_entrega);
        Task<PedidoSintetico?> Incluir(PedidoSintetico pedido_sintetico);
        Task<List<PedidoSintetico>> Obter();
    }
}
