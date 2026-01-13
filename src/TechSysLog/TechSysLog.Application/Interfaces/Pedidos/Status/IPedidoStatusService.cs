using TechSysLog.Application.DTOs.Responses.Pedidos.Status;

namespace TechSysLog.Application.Interfaces.Pedidos.Status
{
    public interface IPedidoStatusService
    {
        Task<List<PedidoStatusResponse>> Obter();
    }
}
