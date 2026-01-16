using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TechSysLog.API.Hubs.Pedidos;
using TechSysLog.Application.DTOs.Requests.Pedidos;
using TechSysLog.Application.DTOs.Responses.Notificacoes;
using TechSysLog.Application.DTOs.Responses.Pedidos;
using TechSysLog.Application.Interfaces.Pedidos;

namespace TechSysLog.API.Controllers.Pedidos
{
    [ApiController]
    [Authorize]
    [Route("api/pedido")]
    public class PedidoController : Controller
    {
        private readonly IHubContext<NotificacaoHub> _notificacaoHub;

        private readonly IPedidoService _pedidoService;

        public PedidoController
        (
            IHubContext<NotificacaoHub> notificacaoHub,

            IPedidoService pedidoService
        )
        {
            _notificacaoHub = notificacaoHub;

            _pedidoService = pedidoService;
        }

        [HttpPut("alterar-pedido-status-por-id")]
        public async Task<IActionResult> AlterarPedidoStatusPorIdAsync(PedidoSinteticoAlterarStatusRequest pedido_sintetico_alterar_status)
        {
            try
            {
                return Ok(await _pedidoService.AlterarPedidoStatusPorId(pedido_sintetico_alterar_status));
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpPost("incluir")]
        public async Task<IActionResult> IncluirAsync(PedidoSinteticoRequest pedido_sintetico)
        {
            try
            {
                PedidoSinteticoResponse? response = await _pedidoService.Incluir(pedido_sintetico);

                // Hub

                NotificacaoHub notificacaoHub = new NotificacaoHub();

                NotificacaoResponse notificacao = new NotificacaoResponse()
                {
                    PedidoSintetico = response
                };

                await notificacaoHub.Notificacao(notificacao, _notificacaoHub);

                return Ok(response);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet("obter")]
        public async Task<IActionResult> ObterAsync()
        {
            try
            {
                List<PedidoSinteticoResponse> response = await _pedidoService.Obter();

                return Ok(response);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
    }
}
