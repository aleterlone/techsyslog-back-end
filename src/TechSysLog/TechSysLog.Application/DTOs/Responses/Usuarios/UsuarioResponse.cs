namespace TechSysLog.Application.DTOs.Responses.Usuarios
{
    public class UsuarioResponse
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }

        public UsuarioResponse()
        {
            Id = string.Empty;
            Nome = string.Empty;
            Email = string.Empty;
        }
    }
}
