using TechSysLog.Domain.Entities.Pedidos.Status;

namespace TechSysLog.Domain.Interfaces.Repository.Pedidos.Status
{
    public interface IPedidoStatusRepository
    {
        Task<List<PedidoStatus>> Obter();
    }
}
