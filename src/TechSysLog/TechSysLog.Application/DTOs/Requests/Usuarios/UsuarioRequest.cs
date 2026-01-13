namespace TechSysLog.Application.DTOs.Requests.Usuarios
{
    public class UsuarioRequest
    {
        public int? Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }

        public UsuarioRequest()
        {
            Nome = string.Empty;
            Email = string.Empty;
            Senha = string.Empty;
        }
    }
}
