using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechSysLog.Application.DTOs.Requests.Pedidos;
using TechSysLog.Application.DTOs.Responses.Pedidos;
using TechSysLog.Application.Interfaces.Pedidos;

namespace TechSysLog.API.Controllers.Pedidos
{
    [ApiController]
    [Authorize]
    [Route("api/pedido")]
    public class PedidoController : Controller
    {
        private readonly IPedidoService _pedidoService;

        public PedidoController
        (
            IPedidoService pedidoService
        )
        {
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
