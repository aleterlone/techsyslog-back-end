using MongoDB.Driver;
using TechSysLog.Domain.Entities.Usuarios;
using TechSysLog.Domain.Interfaces.Repository.Usuarios;
using TechSysLog.Infrastructure.Data.Contexts.MongoDB;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Usuarios;

namespace TechSysLog.Infrastructure.Data.Repository.Usuarios
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly MongoDbContext _context;

        public UsuarioRepository
        (
            MongoDbContext context
        )
        {
            _context = context;
        }

        public async Task<Usuario> Incluir(Usuario usuario)
        {
            UsuarioDocument document = new UsuarioDocument();

            document.Nome = usuario.Nome.Trim();
            document.Email = usuario.Email.Trim().ToLower();
            document.Senha = usuario.Senha;

            await _context.Usuario.InsertOneAsync(document);

            return document.Mapear();
        }

        public async Task<List<Usuario>> Obter()
        {
            List<UsuarioDocument> documents = await _context.Usuario
                                                        .Find(Builders<UsuarioDocument>.Filter.Empty)
                                                        .ToListAsync();

            return documents
                    .Select(d => d.Mapear())
                    .OrderBy(d => d.Nome)
                    .ToList();
        }

        public async Task<Usuario?> ObterPorLogin(string email, string senha)
        {
            email = email.Trim().ToLower();

            UsuarioDocument? document = await _context.Usuario
                                                .Find(u => 
                                                    u.Email == email &&
                                                    u.Senha == senha
                                                )
                                                .FirstOrDefaultAsync();
            if (document != null)
            {
                return document.Mapear();
            }

            return null;
        }
    }
}
