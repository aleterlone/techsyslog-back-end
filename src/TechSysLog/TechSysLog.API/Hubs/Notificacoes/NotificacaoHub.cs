using Microsoft.AspNetCore.SignalR;
using TechSysLog.Application.DTOs.Responses.Notificacoes;

namespace TechSysLog.API.Hubs.Pedidos
{
    public class NotificacaoHub : Hub
    {
        public NotificacaoHub()
        {
            
        }

        public async Task Notificacao(NotificacaoResponse? notificacao, IHubContext<NotificacaoHub> hubContext)
        {
            if (notificacao != null)
            {
                await hubContext.Clients.All.SendAsync("Notificacao", notificacao);
            }
        }
    }
}
