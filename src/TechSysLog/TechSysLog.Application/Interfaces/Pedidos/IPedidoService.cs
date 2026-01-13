using TechSysLog.Application.DTOs.Requests.Pedidos;
using TechSysLog.Application.DTOs.Responses.Pedidos;

namespace TechSysLog.Application.Interfaces.Pedidos
{
    public interface IPedidoService
    {
        Task<PedidoSinteticoResponse?> Incluir(PedidoSinteticoRequest pedido_sintetico);
        Task<List<PedidoSinteticoResponse>> Obter();
    }
}
