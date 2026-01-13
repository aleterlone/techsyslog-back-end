using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechSysLog.Application.DTOs.Responses.Pedidos.Status;
using TechSysLog.Application.Interfaces.Pedidos.Status;

namespace TechSysLog.API.Controllers.Pedidos.Status
{
    [ApiController]
    [Authorize]
    [Route("api/pedido-status")]
    public class PedidoStatusController : Controller
    {
        private readonly IPedidoStatusService _pedidoStatusService;

        public PedidoStatusController
        (
            IPedidoStatusService pedidoStatusService
        )
        {
            _pedidoStatusService = pedidoStatusService;
        }

        [HttpGet("obter")]
        public async Task<IActionResult> ObterAsync()
        {
            try
            {
                List<PedidoStatusResponse> response = await _pedidoStatusService.Obter();

                return Ok(response);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
    }
}
