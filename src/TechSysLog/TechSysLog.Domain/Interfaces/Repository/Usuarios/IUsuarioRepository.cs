using TechSysLog.Domain.Entities.Usuarios;

namespace TechSysLog.Domain.Interfaces.Repository.Usuarios
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> Incluir(Usuario usuario);
        Task<List<Usuario>> Obter();
        Task<Usuario?> ObterPorLogin(string email, string senha);
    }
}
