using MongoDB.Bson.Serialization.Attributes;

namespace TechSysLog.Infrastructure.Data.Persistences.Entities.Usuarios
{
    public class UsuarioDocument
    {
        [BsonId]
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }

        public UsuarioDocument()
        {
            Nome = string.Empty;
            Email = string.Empty;
            Senha = string.Empty;
        }
    }
}
