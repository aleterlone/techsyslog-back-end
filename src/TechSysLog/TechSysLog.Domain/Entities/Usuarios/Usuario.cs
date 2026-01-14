namespace TechSysLog.Domain.Entities.Usuarios
{
    public class Usuario
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }

        public Usuario()
        {
            Id = string.Empty;
            Nome = string.Empty;
            Email = string.Empty;
            Senha = string.Empty;
        }
    }
}
