using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechSysLog.Application.Interfaces.Enderecos;

namespace TechSysLog.API.Controllers.Enderecos
{
    [ApiController]
    [Authorize]
    [Route("api/endereco")]
    public class EnderecoController : Controller
    {
        private readonly IEnderecoService _enderecoService;

        public EnderecoController
        (
            IEnderecoService enderecoService
        )
        {
            _enderecoService = enderecoService;
        }

        [HttpGet("obter-por-cep")]
        public async Task<IActionResult> ObterPorCEPAsync(string cep)
        {
            cep = cep.Trim().Replace("-", "");

            return Ok(await _enderecoService.ObterPorCep(cep));
        }
    }
}
