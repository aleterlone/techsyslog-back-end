using TechSysLog.Application.DTOs.Requests.Usuarios;
using TechSysLog.Application.DTOs.Responses.Usuarios;

namespace TechSysLog.Application.Interfaces.Usuarios
{
    public interface IUsuarioService
    {
        Task<UsuarioResponse?> Incluir(UsuarioRequest usuario);
        Task<List<UsuarioResponse>> Obter();
        Task<UsuarioResponse?> ObterPorLogin(string email, string senha);
    }
}
