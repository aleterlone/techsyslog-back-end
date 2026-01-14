using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TechSysLog.Domain.Entities.Usuarios;

namespace TechSysLog.Infrastructure.Data.Persistences.Entities.Usuarios
{
    public class UsuarioDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }

        public UsuarioDocument()
        {
            Nome = string.Empty;
            Email = string.Empty;
            Senha = string.Empty;
        }

        public Usuario Mapear()
        {
            return new Usuario
            {
                Id = Id!,
                Nome = Nome,
                Email = Email,
                Senha = Senha
            };
        }
    }
}
