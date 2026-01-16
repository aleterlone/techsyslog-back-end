using TechSysLog.Application.DTOs.Responses.Pedidos;

namespace TechSysLog.Application.DTOs.Responses.Notificacoes
{
    public class NotificacaoResponse
    {
        public bool Lida { get; set; }
        public PedidoSinteticoResponse? PedidoSintetico { get; set; }

        public NotificacaoResponse()
        {
            
        }
    }
}
