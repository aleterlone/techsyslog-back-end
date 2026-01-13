using TechSysLog.Domain.Entities.Usuarios;
using TechSysLog.Domain.Interfaces.Repository.Usuarios;

namespace TechSysLog.Infrastructure.Data.Repository.Usuarios
{
    public class UsuarioRepository : IUsuarioRepository
    {
        public UsuarioRepository
        (

        )
        {
            
        }

        public async Task<Usuario?> Incluir(Usuario usuario)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Usuario>> Obter()
        {
            throw new NotImplementedException();
        }

        public async Task<Usuario?> ObterPorLogin(string email, string senha)
        {
            throw new NotImplementedException();
        }
    }
}
