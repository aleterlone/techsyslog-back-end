using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TechSysLog.Application.DTOs.Requests.Auth;
using TechSysLog.Application.DTOs.Requests.Usuarios;
using TechSysLog.Application.DTOs.Responses.Auth;
using TechSysLog.Application.DTOs.Responses.Usuarios;
using TechSysLog.Application.Interfaces.Usuarios;

namespace TechSysLog.API.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        private readonly string jwtChave = "techsyslog_techsyslog_techsyslog"; // Temporário
        
        private readonly IUsuarioService _usuarioService;

        public AuthController
        (
            IUsuarioService usuarioService
        )
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(AuthLoginRequest auth_login)
        {
            try
            {
                UsuarioResponse? usuario = await _usuarioService.ObterPorLogin(auth_login.Email, auth_login.Senha);

                AuthTokenResponse response = new AuthTokenResponse();

                if (usuario != null)
                {
                    Claim[] claims =
                    [
                        new Claim(JwtRegisteredClaimNames.NameId, usuario.Id),
                        new Claim(JwtRegisteredClaimNames.Name, usuario.Nome)
                    ];

                    // Chave

                    SymmetricSecurityKey chave = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtChave));

                    // Credenciais

                    SigningCredentials credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

                    JwtSecurityToken token = new JwtSecurityToken(
                                                    claims: claims,
                                                    expires: DateTime.UtcNow.AddHours(1),
                                                    signingCredentials: credenciais
                                                );

                    response = new AuthTokenResponse
                    {
                        Token = new JwtSecurityTokenHandler().WriteToken(token)
                    };
                }
                else
                {
                    response = new AuthTokenResponse
                    {
                        Token = null
                    };
                }

                return Ok(response);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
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
    }
}
