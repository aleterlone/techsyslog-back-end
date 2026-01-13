using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TechSysLog.API.Controllers.Enderecos
{
    [ApiController]
    [Authorize]
    [Route("api/endereco")]
    public class EnderecoController : Controller
    {
        [HttpGet("obter-por-cep")]
        public IActionResult ObterPorCEPAsync()
        {
            return View();
        }
    }
}
