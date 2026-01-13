using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechSysLog.Application.DTOs.Requests.Usuarios;
using TechSysLog.Application.DTOs.Responses.Usuarios;
using TechSysLog.Application.Interfaces.Usuarios;

namespace TechSysLog.API.Controllers.Usuarios
{
    [ApiController]
    [Authorize]
    [Route("api/usuario")]
    public class UsuarioController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController
        (
            IUsuarioService usuarioService
        )
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("incluir")]
        public async Task<IActionResult> Incluir(UsuarioRequest usuario)
        {
            try
            {
                UsuarioResponse? response = await _usuarioService.Incluir(usuario);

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
                List<UsuarioResponse> response = await _usuarioService.Obter();

                return Ok(response);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
    }
}
